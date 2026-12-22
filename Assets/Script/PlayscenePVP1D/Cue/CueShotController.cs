using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CueShotController
{
    public enum ShotState
    {
        Idle,
        Shooting,
        BallsMoving,
        WaitingEvents,
        Resolving
    }

    private readonly CueStickController _stick;
    private readonly PocketTowPs _pocket;
    private readonly CueBallController _english;
    private readonly TargetBallFinder _targetFinder;
    private readonly SkillSelectionManager _skillSelection;

    public ShotState CurrentState { get; private set; } = ShotState.Idle;
    public bool IsMoving { get; private set; }
    public bool HitPeriod { get; private set; }
    public bool HasProcessedShot { get; private set; } = true;
    public bool WaitingShotResult { get; private set; }
    public bool FirstCollisionDetected { get; private set; }
    public bool HitTargetBallFirst { get; private set; }

    private readonly float _shotSettleDelay = 1.25f;
    private readonly float _stickHitSpeed = 15f;
    private Coroutine _waitProcessRoutine;

    public CueShotController(CueStickController stick, PocketTowPs pocket,
        CueBallController english, TargetBallFinder targetFinder)
    {
        _stick = stick;
        _pocket = pocket;
        _english = english;
        _targetFinder = targetFinder;
    }

    public void UpdateShotState(bool isMovingNow)
    {
        IsMoving = isMovingNow;

        switch (CurrentState)
        {
            case ShotState.Idle:
                IsMoving = false;
                break;

            case ShotState.Shooting:
                if (isMovingNow)
                {
                    CurrentState = ShotState.BallsMoving;
                    Debug.Log("STATE -> BALLS MOVING");
                }
                break;

            case ShotState.BallsMoving:
                if (!isMovingNow)
                {
                    CurrentState = ShotState.WaitingEvents;
                    Debug.Log("STATE -> WAITING EVENTS");
                    _stick.StartCoroutine(WaitAfterBallsStopped());
                }
                break;
        }
    }

    private IEnumerator WaitAfterBallsStopped()
    {
        Debug.Log("WAITING EVENTS STABILIZE");

        PocketTowPs pocket = _pocket;
        if (pocket == null)
            yield break;

        float stableTimer = 0f;
        float lastEventTime = pocket.lastBallEventTime;

        while (stableTimer < 1.0f)
        {
            if (!AreAllBallsStopped())
            {
                Debug.Log("BALL MOVED AGAIN");
                CurrentState = ShotState.BallsMoving;
                yield break;
            }

            if (lastEventTime != pocket.lastBallEventTime)
            {
                lastEventTime = pocket.lastBallEventTime;
                stableTimer = 0f;
                Debug.Log("NEW BALL EVENT DETECTED");
            }
            else
            {
                if (pocket.HasPendingEvents())
                {
                    stableTimer = 0f;
                }
                else
                {
                    stableTimer += Time.deltaTime;
                }
            }

            yield return null;
        }

        CurrentState = ShotState.Resolving;
        Debug.Log("STATE -> RESOLVING");

        OnAllBallsStoppedAction();

        yield return null;
        if (CurrentState == ShotState.Resolving)
        {
            CurrentState = ShotState.Idle;
        }

        Debug.Log("<color=green>SHOT COMPLETELY RESOLVED</color>");
        Debug.Log("STATE -> IDLE");
    }

    public void NotifyFirstCollision(GameObject hitObject)
    {
        if (CurrentState != ShotState.Shooting && CurrentState != ShotState.BallsMoving)
            return;

        if (FirstCollisionDetected) return;

        BallNo ball = hitObject.GetComponent<BallNo>();
        if (ball == null) return;
        if (ball.isCueBall) return;

        FirstCollisionDetected = true;
        int hitBallNumber = ball.ballNumber;
        Debug.Log("FIRST HIT BALL = " + hitBallNumber);

        if (_pocket != null)
        {
            bool validFirstHit;

            if (_pocket.gameMode == PocketTowPs.PoolGameMode.NineBall)
            {
                validFirstHit = (hitBallNumber == _pocket.targetBallNumber);
            }
            else
            {
                validFirstHit = _pocket.IsValidFirstHit8Ball(hitBallNumber);
            }

            HitTargetBallFirst = validFirstHit;
            _pocket.SetHitResult(validFirstHit);

            Debug.Log("TARGET BALL = " + _pocket.targetBallNumber);
            Debug.Log("HIT TARGET ? " + HitTargetBallFirst);
        }
    }

    public IEnumerator HitCueBall(float sliderHitForce, Transform stickTransform,
        Vector3 stickLocalOrigin, Transform stickVisual)
    {
        if (_skillSelection != null &&
            (_skillSelection.IsSelecting || _skillSelection.IsInDelay ||
             _skillSelection.IsTargeting || _skillSelection.IsPerforming))
        {
            Debug.LogWarning("[CueShotController] HitCueBall blocked: skill window active");
            yield break;
        }

        HitPeriod = true;
        HasProcessedShot = false;
        if (_pocket != null)
            _pocket.shotAlreadyResolved = false;

        SkillSelectionManager ssm = SkillSelectionManager.Instance;
        if (ssm != null)
            ssm.OnShotStarted();

        WaitingShotResult = true;
        FirstCollisionDetected = false;
        HitTargetBallFirst = false;
        _stick.moveCueBallAllow = false;
        _stick.initialMoveCueBall = false;

        if (_english != null) _english.StopBlink();

        if (_pocket != null)
            _pocket.RegisterStartShot();

        CurrentState = ShotState.Shooting;

        // 1. Stick hit visual
        Vector3 englishOffset = _english != null ? _english.GetHitOffset(stickTransform) : Vector3.zero;
        Vector3 hitPositionInLocal = stickLocalOrigin + stickTransform.InverseTransformDirection(englishOffset);

        float t = 0;
        Vector3 startPos = stickVisual.localPosition;
        while (t < 1f)
        {
            stickVisual.localPosition = Vector3.Lerp(startPos, hitPositionInLocal, t);
            t += Time.deltaTime * _stickHitSpeed;
            yield return null;
        }

        if (_english != null)
            _english.StoreSpinForShot();

        // 2. Apply physics force
        Vector3 worldHitPoint = _stick.cueBall.position + englishOffset;
        worldHitPoint -= stickTransform.forward *
            (_english != null ? _english.ballRadius : 0.0285f);
        _stick.cueBall.AddForceAtPosition(stickTransform.forward * sliderHitForce,
            worldHitPoint, ForceMode.Impulse);

        GlaszekManager currentManager = _pocket != null
            ? PlayerManagerRegistry.Get(_pocket.currentPlayer) : null;
        if (currentManager != null)
        {
            currentManager.NotifyShotStarted();
        }

        yield return new WaitForSeconds(0.1f);
        HitPeriod = false;
    }

    private void OnAllBallsStoppedAction()
    {
        if (CurrentState != ShotState.Resolving)
        {
            Debug.Log("NOT RESOLVING STATE");
            return;
        }

        if (HasProcessedShot)
        {
            Debug.Log("SHOT ALREADY PROCESSED");
            return;
        }

        Debug.Log("<color=cyan>All balls stopped. Processing shot result...</color>");

        GlaszekManager gm2 = _pocket != null
            ? PlayerManagerRegistry.Get(_pocket.currentPlayer) : null;
        if (gm2 != null) gm2.NotifyBallStopped();

        FixedShieldSkill shield = GameServices.FixedShieldSkill;
        if (shield != null)
        {
            shield.OnTurnEnd();
        }

        if (_pocket != null)
        {
            Debug.Log("<color=cyan>Send Hit Result = " + HitTargetBallFirst + "</color>");
            _pocket.HandleStrokeResult();
        }

        _stick.StartCoroutine(UpdateTargetDelayed());

        if (_english != null)
        {
            _english.ResetEnglish();
            Debug.Log("Reset SpinValues to (0,0).");
        }

        if (_stick.inputSystem != null && _stick.inputSystem.englishJoystick != null)
        {
            _stick.inputSystem.englishJoystick.handle.anchoredPosition = Vector2.zero;
        }

        HasProcessedShot = true;
        _stick.StartCoroutine(UnlockShotProcess());
        WaitingShotResult = false;
        FirstCollisionDetected = false;

        _stick.stopTimer = false;

        _stick.transform.position = _stick.cueBall.position;

        GameManager gm = GameServices.GameManager;
        if (gm != null) gm.PrepareNextTurn();

        if (_english != null)
        {
            _english.TryReturnToShotPosition();
        }

        Debug.Log("<color=green>Ready for next shot!</color>");

        if (SkillSelectionManager.Instance != null && _pocket != null)
            SkillSelectionManager.Instance.BeginSelection(_pocket.currentPlayer);

        if (BallInventoryManager.Instance != null)
        {
            BallInventoryManager.Instance.ResetToNormalForNextShot();
        }
    }

    private IEnumerator UnlockShotProcess()
    {
        yield return null;
        HasProcessedShot = false;
    }

    private IEnumerator UpdateTargetDelayed()
    {
        yield return new WaitForSeconds(0.05f);

        if (_targetFinder != null)
        {
            _targetFinder.UpdateTargetBall();
        }

        yield return null;

        if (_targetFinder != null && _targetFinder.currentTarget != null)
        {
            _stick.PointAtTarget(_targetFinder.currentTarget);
        }
    }

    private IEnumerator ProcessShotDelayed()
    {
        if (HasProcessedShot)
            yield break;

        yield return new WaitForSeconds(0.2f);

        Debug.Log("PROCESS SHOT DELAYED");

        if (_pocket != null)
        {
            _pocket.SetHitResult(HitTargetBallFirst);
            _pocket.HandleStrokeResult();
        }

        HasProcessedShot = true;
        FirstCollisionDetected = false;
        HitTargetBallFirst = false;

        _stick.stopTimer = false;

        _stick.transform.position = _stick.cueBall.position;

        TriggerExplodeBalls();
    }

    private void TriggerExplodeBalls()
    {
        foreach (BallHealth b in BallHealthRegistry.All)
        {
            b.Explode();
        }
    }

    public bool AreAllBallsStopped()
    {
        if (CheckAndStopBall(_stick.cueBall)) return false;

        for (int i = _stick.balls.Count - 1; i >= 0; i--)
        {
            Rigidbody ball = _stick.balls[i];

            if (ball == null)
            {
                _stick.balls.RemoveAt(i);
                continue;
            }

            if (!ball.gameObject.activeInHierarchy)
            {
                continue;
            }

            if (CheckAndStopBall(ball))
                return false;
        }

        return true;
    }

    private bool CheckAndStopBall(Rigidbody rb)
    {
        float speed = rb.linearVelocity.magnitude;
        if (speed > 0 && speed < _stick.stopThreshold)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        return speed > _stick.stopThreshold;
    }

    public void Reset()
    {
        CurrentState = ShotState.Idle;
        IsMoving = false;
        HitPeriod = false;
        HasProcessedShot = true;
        WaitingShotResult = false;
        FirstCollisionDetected = false;
        HitTargetBallFirst = false;
    }
}
