using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BallPocketHandler
{
    private readonly CueStickController _cueStick;
    private readonly GameManager _gameManager;
    private readonly Aiming _aiming;

    private readonly List<Collider> _player01PottedBalls = new List<Collider>();
    private readonly List<Collider> _player02PottedBalls = new List<Collider>();
    private readonly List<int> _pottedBalls = new List<int>();

    private int _pendingEvents;
    private bool _gameEnd;
    private bool _cueBallPocketedThisTurn;
    private bool _foulCommittedThisTurn;
    private bool _isNineBallPotted;
    private bool _anyColoredBallDestroyed;
    private bool _anyObjectBallScored;
    private bool _ballPottedThisTurn;
    private bool _scoredOwnGroupBallThisShot;
    private bool _correctBallPotted;
    private bool _hitTargetFirstFromController;
    private bool _targetBallScoredThisTurn;

    private string _player01Name = "PLAYER 1";
    private string _player02Name = "PLAYER 2";

    public event Action<int> OnMatchEnded;

    public BallPocketHandler(CueStickController cueStick, GameManager gameManager, Aiming aiming)
    {
        _cueStick = cueStick;
        _gameManager = gameManager;
        _aiming = aiming;
    }

    #region Pocket Detection

    public void OnBallEnteredPocket(Collider ball, int currentPlayer, int targetBallNumber,
        bool groupAssigned, string player1Group, string player2Group,
        Func<BallNo, bool> isPlayersBall, Action<int, bool, float, float> registerPottedBallForStamina,
        bool isFirstShot, Func<string, int> getBallNumber)
    {
        AddPendingEvent();

        BallHealth deadCheck = ball.GetComponent<BallHealth>();
        if (deadCheck != null && deadCheck.IsDead)
        {
            Debug.Log($"<color=orange>[BallPocketHandler] Bi chết {ball.name} lăn vào lỗ -> chỉ cho biến mất, không tính điểm lần 2</color>");
            ball.gameObject.SetActive(false);
            CompletePendingEvent();
            return;
        }

        if (_gameEnd) return;

        if (ball.CompareTag("CueBall"))
        {
            HandleCueBallPocketedLogic();
            CompletePendingEvent();
            return;
        }

        int nr = getBallNumber(ball.tag);
        if (nr > 0)
        {
            _anyObjectBallScored = true;
            _ballPottedThisTurn = true;

            Debug.Log($"<color=yellow>  + Vào lỗ: Bi số {nr}</color>");

            if (!_pottedBalls.Contains(nr))
                _pottedBalls.Add(nr);

            if (currentPlayer == 1)
                _player01PottedBalls.Add(ball);
            else
                _player02PottedBalls.Add(ball);

            if (nr == targetBallNumber)
            {
                _correctBallPotted = true;
                _hitTargetFirstFromController = true;
                _scoredOwnGroupBallThisShot = true;
            }
            else if (!groupAssigned)
            {
                _correctBallPotted = true;
                _hitTargetFirstFromController = true;
                _scoredOwnGroupBallThisShot = true;
            }
            else if (isPlayersBall(ball.GetComponent<BallNo>()))
            {
                _correctBallPotted = true;
                _hitTargetFirstFromController = true;
                _scoredOwnGroupBallThisShot = true;
                Debug.Log("<color=green>OWN GROUP BALL POTTED</color>");
            }
            else
            {
                Debug.Log("<color=red>WRONG GROUP BALL POTTED</color>");
            }

            if (!isFirstShot)
            {
                BallHealth bh = ball.GetComponent<BallHealth>();
                if (bh != null)
                {
                    SkillBallMarker marker = ball.GetComponent<SkillBallMarker>();
                    bool alwaysOpponent = marker != null && marker.isEnemyBall;
                    bool isOwnBall = !alwaysOpponent && isPlayersBall(ball.GetComponent<BallNo>());

                    if (isOwnBall)
                        registerPottedBallForStamina?.Invoke(currentPlayer, true, bh.maxHealth, bh.GetCurrentHealth());
                    else
                        registerPottedBallForStamina?.Invoke(currentPlayer, false, bh.maxHealth, bh.GetCurrentHealth());
                }
            }

            if ((nr == 9) || (nr == 8))
            {
                _isNineBallPotted = true;
                Debug.Log("<color=yellow>WINNING BALL POCKETED</color>");
            }

            ball.gameObject.SetActive(false);
        }

        CompletePendingEvent();
    }

    public void OnBallDestroyed(GameObject ballObj, int currentPlayer, int targetBallNumber,
        bool groupAssigned, string player1Group, string player2Group,
        Func<BallNo, bool> isPlayersBall, Action<int, bool, float, float> registerPottedBallForStamina,
        bool isFirstShot, Func<string, int> getBallNumber)
    {
        AddPendingEvent();

        if (_gameEnd) return;

        int nr = getBallNumber(ballObj.tag);
        if (nr <= 0) return;

        _anyObjectBallScored = true;
        _scoredOwnGroupBallThisShot = true;
        _anyColoredBallDestroyed = true;
        _ballPottedThisTurn = true;

        Debug.Log("<color=yellow>Bi bị destroy: " + nr + "</color>");

        if (nr == targetBallNumber)
        {
            _correctBallPotted = true;
            _hitTargetFirstFromController = true;

            if (isPlayersBall(ballObj.GetComponent<BallNo>()))
                _scoredOwnGroupBallThisShot = true;

            Debug.Log("TARGET BALL DESTROYED");
        }
        else if (!groupAssigned)
        {
            _scoredOwnGroupBallThisShot = true;
        }
        else if (isPlayersBall(ballObj.GetComponent<BallNo>()))
        {
            _correctBallPotted = true;
            _hitTargetFirstFromController = true;
            _scoredOwnGroupBallThisShot = true;
            Debug.Log("<color=green>OWN GROUP BALL DESTROYED</color>");
        }
        else
        {
            Debug.Log("<color=red>WRONG GROUP BALL DESTROYED</color>");
        }

        if (!_pottedBalls.Contains(nr))
            _pottedBalls.Add(nr);

        if ((nr == 9) || (nr == 8))
        {
            _isNineBallPotted = true;
            Debug.Log("<color=yellow>WINNING BALL DESTROYED</color>");
            CompletePendingEvent();
            return;
        }

        CompletePendingEvent();
    }

    #endregion

    #region Cue Ball Handling

    public void HandleCueBallPocketedLogic()
    {
        _cueBallPocketedThisTurn = true;
        _foulCommittedThisTurn = true;
    }

    public IEnumerator HandleCueBallPottedCoroutine(TextMeshProUGUI foulText, Animator bottomMessagerAnimator,
        TextMeshProUGUI bottomMessagerText, GameObject selectedGroupText)
    {
        _cueStick.moveCueBallAllow = true;

        if (_cueStick.englishController != null)
            _cueStick.englishController.StartBlink();

        if (selectedGroupText != null)
        {
            var anim = selectedGroupText.GetComponent<Animator>();
            if (anim != null && anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 1.0f)
            {
                foulText.GetComponent<Animator>().SetTrigger("ShowTrigger");
            }
        }

        while (bottomMessagerAnimator.GetCurrentAnimatorStateInfo(0).IsName("Button Mesage In") &&
               bottomMessagerAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
        {
            yield return null;
        }

        bottomMessagerAnimator.SetTrigger("ShowTrigger");
        bottomMessagerText.text = "Drag the cue ball to position it anywhere on the table";
    }

    public IEnumerator HideFoulUICoroutine(TextMeshProUGUI foulText)
    {
        yield return new WaitForSecondsRealtime(2f);
        foulText.gameObject.SetActive(false);
    }

    public IEnumerator CannotMoveCueBallCoroutine(Animator bottomMessagerAnimator, TextMeshProUGUI bottomMessagerText)
    {
        while (bottomMessagerAnimator.GetCurrentAnimatorStateInfo(0).IsName("Button Mesage In") &&
               bottomMessagerAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
        {
            yield break;
        }

        bottomMessagerAnimator.SetTrigger("ShowTrigger");
        bottomMessagerText.text = "The Cue Ball is not ready to be move";
    }

    public IEnumerator RespawnCueBallCoroutine(Collider ball)
    {
        yield return new WaitForSeconds(0.2f);

        ball.transform.position = new Vector3(-0.9f, 1.18f, -0.17f);

        CueBallController cueCtrl = ball.GetComponent<CueBallController>();
        if (cueCtrl != null)
            cueCtrl.StopBall();

        Debug.Log("[BallPocketHandler] Bi cái đã về vị trí tạm, chờ hết cú đánh rồi cho đặt lại");
    }

    #endregion

    #region Match End

    public IEnumerator HandleNineBallPottedCoroutine(int currentPlayer,
        TextMeshProUGUI winPlayerText, GameManager gameManager,
        Action savePocketedBalls,
        Action showWinPanel, Action showGameOverPanel,
        Func<bool> isFoulCommitted, Func<bool> hitTargetFirst)
    {
        if (_gameEnd) yield break;

        yield return new WaitForSecondsRealtime(1.5f);

        if (!isFoulCommitted() && hitTargetFirst())
        {
            _gameEnd = true;
            winPlayerText.text = (currentPlayer == 1 ? _player01Name : _player02Name) + " CHIẾN THẮNG!";
            winPlayerText.gameObject.SetActive(true);

            savePocketedBalls?.Invoke();

            Debug.Log($"*********** Player {currentPlayer} ĐÃ THẮNG (Bi 9 hợp lệ)! ***********");
        }
        else
        {
            _isNineBallPotted = false;
        }
    }

    public IEnumerator EndMatchRoutineCoroutine(int winner, string player01Name, string player02Name,
        TextMeshProUGUI winPlayerText, GameManager gameManager,
        Action savePocketedBalls,
        Action showWinPanel, Action showGameOverPanel)
    {
        _gameEnd = true;

        string winnerName = winner == 1 ? player01Name : player02Name;
        winPlayerText.text = winnerName + " WIN";
        winPlayerText.gameObject.SetActive(true);

        savePocketedBalls?.Invoke();

        yield return new WaitForSecondsRealtime(3.3f);

        if (winner == 1)
            showWinPanel?.Invoke();
        else
            showGameOverPanel?.Invoke();

        OnMatchEnded?.Invoke(winner);
    }

    #endregion

    #region Pending Events

    public void AddPendingEvent() => _pendingEvents++;

    public void CompletePendingEvent() => _pendingEvents = Mathf.Max(0, _pendingEvents - 1);

    public bool HasPendingEvents() => _pendingEvents > 0;

    #endregion

    #region Properties

    public bool GameEnd => _gameEnd;
    public bool CueBallPocketedThisTurn => _cueBallPocketedThisTurn;
    public bool FoulCommittedThisTurn => _foulCommittedThisTurn;
    public bool IsNineBallPotted => _isNineBallPotted;
    public bool AnyColoredBallDestroyed => _anyColoredBallDestroyed;
    public bool AnyObjectBallScored => _anyObjectBallScored;
    public bool BallPottedThisTurn => _ballPottedThisTurn;
    public bool CorrectBallPotted => _correctBallPotted;
    public bool HitTargetFirstFromController => _hitTargetFirstFromController;
    public bool ScoredOwnGroupBallThisShot => _scoredOwnGroupBallThisShot;
    public int Player01PottedCount => _player01PottedBalls.Count;
    public int Player02PottedCount => _player02PottedBalls.Count;

    public void SetPlayerNames(string p1, string p2)
    {
        _player01Name = p1;
        _player02Name = p2;
    }

    public void SetGameEnd(bool value) => _gameEnd = value;
    public void SetCueBallPocketed(bool value) => _cueBallPocketedThisTurn = value;
    public void SetFoulCommitted(bool value) => _foulCommittedThisTurn = value;
    public void SetHitTargetFirst(bool value) => _hitTargetFirstFromController = value;

    #endregion
}
