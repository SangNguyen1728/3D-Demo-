using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Unity.Cinemachine;
using System;

public class CueStickController : MonoBehaviour
{
    public enum ShotState
    {
        Idle,
        Shooting,
        BallsMoving,
        WaitingEvents,
        Resolving
    }

    [Header("Dependencies")]
    public PocketTowPs pocketManager;
    public Camera mainCamera;
    public Rigidbody cueBall;
    public List<Rigidbody> balls;
    public GameObject aimingLine;
    public CueBallController englishController;
    public Transform cueStickPivot, stickTransform;

    [Header("Shot Settle")]
    public float shotSettleDelay = 1.25f;

    [Header("Settings")]
    public float hitForceAmount = 30f;
    public float stickHitSpeed = 15f;
    public float stopThreshold = 0.08f;

    [Header("Ball-in-Hand")]
    public Vector3 tableMinBounds = new Vector3(-3.5f, 0f, -1.7f);
    public Vector3 tableMaxBounds = new Vector3(3.5f, 0f, 1.7f);
    [Tooltip("Vùng chạm quanh bi (pixel) để bắt đầu kéo bi, dùng cho camera sau cơ")]
    public float minBallTouchRadiusPx = 60f;
    [Tooltip("Camera sau cơ: kéo hết chiều cao màn hình thì bi đi bao nhiêu đơn vị thế giới")]
    public float stickCamDragWorldPerScreenHeight = 4f;

    private Collider cueBallCol;
    private Vector3 lastDragMousePos;
    private readonly Collider[] overlapBuffer = new Collider[8];

    private float topRotationSensitivity = 0.8f, camStickRotationSensitivity = 5f;

    [Header("Logic State")]
    public bool isMoving = false;
    public bool hitPeriod = false;
    public ShotState shotState = ShotState.Idle;

    [Header("Camera & Visuals")]
    public CinemachineCamera cameraOnTop;
    public CinemachineCamera cameraOnStick;
    public bool isOnTopCameraActive = false;
    private Transform stickVisual;
    private Vector3 stickLocalOrigin, lastMousePosition, stickPullBack;

    [Header("UI")]
    public Slider powerSlider;
    private float sliderHitForce;
    internal CueStickInput inputSystem;

    public Animator powerSliderAnim;
    public TargetBallFinder targetFinder;

    public bool stopTimer = false;

    public bool initialMoveCueBall = false, moveCueBallAllow = true;

    public bool isDraggingStick = false, isDraggingCueBall = false;

    public bool ShotControlsVisible =>
        shotState == ShotState.Idle && !hitPeriod && !IsInputLocked;

    private bool lastInputLocked = false;
    private bool allowRotateStickWhileSlider;

    private bool lastStickHidden = false;

    // Extracted shot controller
    private CueShotController _shotController;

    void Start()
    {
        inputSystem = GetComponent<CueStickInput>();
        stickVisual = transform.GetChild(0);
        stickLocalOrigin = stickVisual.localPosition;

        if (targetFinder == null)
            targetFinder = GetComponent<TargetBallFinder>();

        englishController = cueBall.GetComponent<CueBallController>();

        if (pocketManager == null) pocketManager = GameServices.PocketTowPs;
        if (englishController == null) englishController = cueBall.GetComponent<CueBallController>();

        cameraOnTop.Priority = 10;
        cameraOnStick.Priority = 20;

        initialMoveCueBall = true;
        moveCueBallAllow = true;

        // Initialize extracted shot controller
        _shotController = new CueShotController(this, pocketManager,
            englishController, targetFinder);
    }

    void Update()
    {
        bool lockedNow = IsInputLocked;
        if (lockedNow != lastInputLocked)
        {
            lastInputLocked = lockedNow;
            if (powerSlider != null) powerSlider.interactable = !lockedNow;
            Debug.Log($"[CueStickController] Input {(lockedNow ? "KHÓA" : "MỞ")} | state={shotState}");
        }

        bool movingNow = !AreAllBallsStopped();

        // Delegate shot state machine to CueShotController
        _shotController.UpdateShotState(movingNow);
        shotState = (ShotState)_shotController.CurrentState;
        hitPeriod = _shotController.HitPeriod;
        isMoving = _shotController.IsMoving;

        HandleMouseInput();

        if (!isMoving && !hitPeriod)
        {
            bool hideStick = IsStickHiddenBySkill;
            if (hideStick != lastStickHidden)
            {
                lastStickHidden = hideStick;
                Debug.Log($"[CueStickController] Gậy 3D {(hideStick ? "ẨN" : "HIỆN")} (giai đoạn skill) | shotState={shotState}");
            }
            SetStickVisibility(!hideStick);
            transform.position = cueBall.position;

            if (!isOnTopCameraActive && inputSystem.IsDragging && !inputSystem.IsEnglishMode && !IsInputLocked)
            {
                transform.Rotate(Vector3.up, inputSystem.RotationDelta, Space.World);
            }

            UpdateStickVisualPosition();
        }
        else if (!hitPeriod)
        {
            SetStickVisibility(false);
        }
    }

    public bool IsInputLocked
    {
        get
        {
            SkillSelectionManager ssm = SkillSelectionManager.Instance;
            if (ssm == null) return false;

            if (ssm.IsSelecting || ssm.IsInDelay || ssm.IsTargeting || ssm.IsPerforming) return true;
            if (ssm.lockShotDuringSkillPhase && ssm.IsSkillPhaseActive) return true;
            if (ssm.IsOutOfTurnSkillPending) return true;

            return ssm.WindowEnabledForNextShot &&
                   (shotState == ShotState.WaitingEvents || shotState == ShotState.Resolving);
        }
    }

    private void HandleMouseInput()
    {
        if (!moveCueBallAllow || hitPeriod || isMoving)
        {
            isDraggingCueBall = false;
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            if (!overUI && IsPointerOnCueBall(Input.mousePosition))
            {
                isDraggingCueBall = true;
                lastDragMousePos = Input.mousePosition;

                if (englishController != null) englishController.StopBlink();

                Debug.Log("[CueStickController] Bắt đầu kéo bi cái | camera trên cao = " + isOnTopCameraActive);
                lastDragMousePos = Input.mousePosition;
            }
        }

        if (isDraggingCueBall && Input.GetMouseButton(0))
        {
            Vector3 target = isOnTopCameraActive ? GetDragPosTopCamera() : GetDragPosStickCamera();
            target = ClampToTable(target);

            if (!IsBlockedByOtherBall(target))
            {
                cueBall.position = target;
                cueBall.linearVelocity = Vector3.zero;
                cueBall.angularVelocity = Vector3.zero;
            }

            lastDragMousePos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0) && isDraggingCueBall)
        {
            isDraggingCueBall = false;
            Debug.Log("[CueStickController] Thả bi cái tại " + cueBall.position);
            StartCoroutine(AutoAimAfterPlacement());
        }
    }

    private Vector3 GetDragPosTopCamera()
    {
        Plane plane = new Plane(Vector3.up, new Vector3(0f, cueBall.position.y, 0f));
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        return plane.Raycast(ray, out float d) ? ray.GetPoint(d) : cueBall.position;
    }

    private Vector3 GetDragPosStickCamera()
    {
        Vector2 delta = (Vector2)Input.mousePosition - (Vector2)lastDragMousePos;

        Vector3 camRight = mainCamera.transform.right; camRight.y = 0f; camRight.Normalize();
        Vector3 camFwd = mainCamera.transform.forward; camFwd.y = 0f; camFwd.Normalize();

        float k = stickCamDragWorldPerScreenHeight / Screen.height;
        return cueBall.position + (camRight * delta.x + camFwd * delta.y) * k;
    }

    public bool IsPointerOnCueBall(Vector3 screenPos)
    {
        if (mainCamera == null || cueBall == null) return false;

        Vector3 sp = mainCamera.WorldToScreenPoint(cueBall.position);
        if (sp.z <= 0f) return false;

        Vector3 edge = mainCamera.WorldToScreenPoint(cueBall.position + mainCamera.transform.right * GetCueBallWorldRadius());
        float pxRadius = Mathf.Max(Mathf.Abs(edge.x - sp.x) * 2.5f, minBallTouchRadiusPx);

        return ((Vector2)screenPos - (Vector2)sp).sqrMagnitude <= pxRadius * pxRadius;
    }

    private float GetCueBallWorldRadius()
    {
        if (cueBallCol == null) cueBallCol = cueBall.GetComponent<Collider>();
        if (cueBallCol != null) return cueBallCol.bounds.extents.x;
        return englishController != null ? englishController.ballRadius : 0.0285f;
    }

    private Vector3 ClampToTable(Vector3 p)
    {
        float r = GetCueBallWorldRadius();
        float minX = initialMoveCueBall ? 2f : tableMinBounds.x + r;

        float x = Mathf.Clamp(p.x, minX, tableMaxBounds.x - r);
        float z = Mathf.Clamp(p.z, tableMinBounds.z + r, tableMaxBounds.z - r);
        return new Vector3(x, cueBall.position.y, z);
    }

    private bool IsBlockedByOtherBall(Vector3 pos)
    {
        int count = Physics.OverlapSphereNonAlloc(pos, GetCueBallWorldRadius() * 0.98f, overlapBuffer);
        for (int i = 0; i < count; i++)
        {
            BallNo b = overlapBuffer[i].GetComponent<BallNo>();
            if (b != null && !b.isCueBall) return true;
        }
        return false;
    }

    private IEnumerator AutoAimAfterPlacement()
    {
        yield return null;

        if (targetFinder != null)
        {
            targetFinder.UpdateTargetBall();

            if (targetFinder.currentTarget != null)
            {
                transform.position = cueBall.position;
                PointAtTarget(targetFinder.currentTarget);
                Debug.Log("[CueStickController] Đã tự chỉnh cơ vào bi mục tiêu sau khi đặt bi cái");
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 c = (tableMinBounds + tableMaxBounds) * 0.5f;
        c.y = cueBall != null ? cueBall.position.y : 1.18f;
        Vector3 s = tableMaxBounds - tableMinBounds;
        s.y = 0.01f;
        Gizmos.DrawWireCube(c, s);
    }

    private void AdjustStickPivotToCueBall()
    {
        if (AreAllBallsStopped())
        {
            cueStickPivot.position = Vector3.MoveTowards(cueStickPivot.position, cueBall.position, Time.deltaTime);

            if (allowRotateStickWhileSlider)
            {
                stickTransform.localPosition = Vector3.MoveTowards(stickTransform.localPosition, stickLocalOrigin, Time.deltaTime);
            }
        }
    }

    private Vector3 GetMouseWorldPosition()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, cueStickPivot.position);
        return plane.Raycast(ray, out float dist) ? ray.GetPoint(dist) : Vector3.zero;
    }

    private void UpdateStickVisualPosition()
    {
        Vector3 englishOffset = (englishController != null) ? englishController.GetHitOffset(transform) : Vector3.zero;
        float pullBack = (powerSlider != null) ? powerSlider.value * 0.8f : 0f;
        stickVisual.localPosition = stickLocalOrigin + (Vector3.back * pullBack) + transform.InverseTransformDirection(englishOffset);
    }

    public void NotifyFirstCollision(GameObject hitObject)
    {
        _shotController.NotifyFirstCollision(hitObject);
    }

    public IEnumerator HitCueBall()
    {
        return _shotController.HitCueBall(sliderHitForce, transform, stickLocalOrigin, stickVisual);
    }

    public bool IsStickHiddenBySkill
    {
        get
        {
            if (SkillSelectionManager.ShouldHideStickAndJoystick()) return true;

            SkillSelectionManager ssm = SkillSelectionManager.Instance;
            if (ssm == null) return false;

            return ssm.WindowEnabledForNextShot &&
                   (shotState == ShotState.WaitingEvents || shotState == ShotState.Resolving);
        }
    }

    public void OnSliderValueChange()
    {
        if (isMoving || hitPeriod || IsInputLocked) return;
        sliderHitForce = hitForceAmount * powerSlider.value;
    }

    public void OnSliderReleased()
    {
        if (IsInputLocked)
        {
            sliderHitForce = 0f;
            if (powerSlider != null) powerSlider.value = 0f;
            return;
        }
        if (isMoving || hitPeriod) return;

        if (sliderHitForce > 0.5f)
        {
            StartCoroutine(HitCueBall());
            StartCoroutine(ResetSlider());
            stopTimer = true;
        }
    }

    private IEnumerator ResetSlider()
    {
        while (powerSlider.value > 0) { powerSlider.value = Mathf.MoveTowards(powerSlider.value, 0, Time.deltaTime * 2f); yield return null; }
    }

    public void CameraTransition()
    {
        isOnTopCameraActive = !isOnTopCameraActive;
        cameraOnTop.Priority = isOnTopCameraActive ? 20 : 1;
        cameraOnStick.Priority = isOnTopCameraActive ? 1 : 20;
    }

    public bool AreAllBallsStopped()
    {
        return _shotController.AreAllBallsStopped();
    }

    private void SetStickVisibility(bool visible)
    {
        if (stickVisual.gameObject.activeSelf != visible) stickVisual.gameObject.SetActive(visible);
        if (aimingLine != null && aimingLine.activeSelf != visible) aimingLine.SetActive(visible);
    }

    public void PointAtTarget(Transform target)
    {
        if (target == null || cueBall == null) return;

        Vector3 direction = target.position - cueBall.position;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
            Debug.Log($"Gậy đã tự động hướng vào bi số: {pocketManager.targetBallNumber}</color>");
        }
    }
}
