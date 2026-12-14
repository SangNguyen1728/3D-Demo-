using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CueBallController : MonoBehaviour
{
    [Header("English (Spin) Settings")]
    public float ballRadius = 0.0285f;
    public float sensitivity = 0.5f;
    public Vector2 spinValues = Vector2.zero;

    [Header("Spin Physics — Tinh chỉnh độ chân thực")]
    [Tooltip("Lực ma sát chuyển spin thành chuyển động sau khi bi chạm bi khác")]
    public float spinToVelocityFactor = 2.5f;

    [Tooltip("Tốc độ giảm spin theo thời gian (giả lập ma sát bi-bàn)")]
    public float spinDecayRate = 0.8f;

    [Tooltip("Ngưỡng tốc độ để coi bi đã dừng — dưới ngưỡng này spin ngừng tác động")]
    public float minSpeedForSpinEffect = 0.05f;

    [Tooltip("Độ mạnh bẻ cong đường đi do side-spin")]
    public float curveStrength = 0.3f;

    private Rigidbody rb;
    private Collider myCollider;
    private PocketTowPs pocketManager;
    private CueStickController stick;

    // Lưu lại spin lúc đánh để áp dụng sau va chạm
    private Vector2 storedSpinAtHit = Vector2.zero;
    private bool hasStoredSpin = false;

    [Header("Ball Scale Effect — Phóng to / Thu nhỏ khi lăn")]
    [Tooltip("Object con chứa MeshRenderer (KHÔNG kéo object gốc có Collider vào đây!)")]
    public Transform visualTransform;

    [Tooltip("Config quyết định loại bi này là bình thường / to / nhỏ / xuyên bi / hồi vị")]
    public BallScaleConfig scaleConfig;

    private float currentScaleMultiplier = 1f;
    private float targetScaleMultiplier = 1f;
    private bool wasRolling = false;

    // 🆕 Vị trí bi cái lúc bắt đầu cú đánh — dùng cho tính năng Hồi Vị
    private Vector3 shotStartPosition;

    // 🆕 Danh sách Collider đang bị tắt va chạm tạm thời — dùng cho tính năng Xuyên Bi
    private List<Collider> ignoredCollidersThisShot = new List<Collider>();

    private bool abilityFiredThisShot = false;   // cú đánh này đã kích hoạt kỹ năng chưa (tối đa 1 lần / cú đánh)
    private bool returnArmed = false;            // Hồi Vị đã được kích hoạt chưa (cuối cú đánh mới dịch chuyển)
    private Coroutine phaseRoutine;              // coroutine Xuyên Bi đang chạy (để dọn đúng cách)

    //[Header("Từ Trường Hút / Đẩy")]
    //[Tooltip("Script từ trường — để trống sẽ tự lấy trên cùng object")]
    //public BallForceFieldAbility forceField;

    private bool stopArmed = false;                        // đã 'nạp' bằng chạm màn hình (chỉ dùng khi Stop Requires Tap)
    private bool frozenByAbility = false;                  // bi cái đang bị khoá đứng yên
    private RigidbodyConstraints constraintsBeforeFreeze;

    [Header("Blink — Nhấp nháy báo hiệu được đặt bi")]
    [Tooltip("Tổng thời gian nhấp nháy (giây), nên để 3–5s")]
    public float blinkDuration = 4f;
    [Tooltip("Mỗi lần bật/tắt cách nhau bao nhiêu giây")]
    public float blinkInterval = 0.25f;

    private Renderer[] cueBallRenderers;
    private Coroutine blinkRoutine;

    //void Awake()
    //{
    //    if (forceField == null) forceField = GetComponent<BallForceFieldAbility>();
    //}

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        myCollider = GetComponent<Collider>();

        pocketManager = Object.FindFirstObjectByType<PocketTowPs>();
        stick = Object.FindFirstObjectByType<CueStickController>();

        if (BallInventoryManager.Instance != null)
            BallInventoryManager.Instance.RegisterCueBall(this);
    }

    void FixedUpdate()
    {
        ApplySpinPhysics();
        HandleBallScaleEffect();
    }

    // ================================
    // 📏 SCALE EFFECT KHI LĂN / DỪNG
    // ================================
    private void HandleBallScaleEffect()
    {
        //if (rb == null || visualTransform == null || scaleConfig == null) return;

        //if (scaleConfig.mode == BallScaleMode.None) return;

        //float speed = rb.linearVelocity.magnitude;
        //bool isRolling = speed > scaleConfig.rollingSpeedThreshold;

        //if (isRolling && !wasRolling)
        //{
        //    targetScaleMultiplier = scaleConfig.mode == BallScaleMode.AlwaysGrow
        //        ? (1f + scaleConfig.scaleChangeAmount)
        //        : (1f - scaleConfig.scaleChangeAmount);

        //    Debug.Log($"[CueBallController] Bắt đầu lăn -> Mode: {scaleConfig.mode} x{targetScaleMultiplier}");
        //}
        //else if (!isRolling && wasRolling)
        //{
        //    targetScaleMultiplier = 1f;

        //    Debug.Log("[CueBallController] Bi dừng -> Trả về scale gốc");
        //}

        //wasRolling = isRolling;

        //currentScaleMultiplier = Mathf.Lerp(
        //    currentScaleMultiplier,
        //    targetScaleMultiplier,
        //    Time.fixedDeltaTime * scaleConfig.scaleLerpSpeed
        //);

        //visualTransform.localScale = Vector3.one * currentScaleMultiplier;
        //visualTransform.rotation = Quaternion.identity;
        //visualTransform.position = transform.position + Vector3.up * (ballRadius * (currentScaleMultiplier - 1f));

        if (rb == null || visualTransform == null || scaleConfig == null) return;

        if (scaleConfig.mode == BallScaleMode.None) return;

        float speed = rb.linearVelocity.magnitude;
        bool isRolling = speed > scaleConfig.rollingSpeedThreshold;

        // 🆕 Không còn tự phóng/thu khi bắt đầu lăn — chỉ đổi target khi ActivateAbility() chạy (chạm màn hình)
        // Vừa dừng lại -> trả về scale gốc
        if (!isRolling && wasRolling)
        {
            targetScaleMultiplier = 1f;

            Debug.Log("[CueBallController] Bi dừng -> Trả về scale gốc");
        }

        wasRolling = isRolling;

        currentScaleMultiplier = Mathf.Lerp(
            currentScaleMultiplier,
            targetScaleMultiplier,
            Time.fixedDeltaTime * scaleConfig.scaleLerpSpeed
        );

        visualTransform.localScale = Vector3.one * currentScaleMultiplier;
        visualTransform.rotation = Quaternion.identity;
        visualTransform.position = transform.position + Vector3.up * (ballRadius * (currentScaleMultiplier - 1f));
    }

    // Gọi hàm này để đổi loại bi đang dùng (từ BallInventoryManager)
    public void ApplyScaleConfig(BallScaleConfig newConfig)
    {
        //scaleConfig = newConfig;

        //currentScaleMultiplier = 1f;
        //targetScaleMultiplier = 1f;
        //wasRolling = false;

        //if (visualTransform != null)
        //{
        //    visualTransform.localScale = Vector3.one;
        //    visualTransform.position = transform.position;
        //    visualTransform.rotation = Quaternion.identity;
        //}

        //Debug.Log($"[CueBallController] Áp dụng config mới: {(newConfig != null ? newConfig.mode.ToString() : "null")}");

        EndPhaseThrough();   // 🆕 dọn hiệu ứng Xuyên Bi còn sót (nếu có) trước khi đổi bi

        //if (forceField != null) forceField.Stop();
        if (BallForceFieldAbility.Instance != null) BallForceFieldAbility.Instance.Stop();

        ReleaseFreeze();

        scaleConfig = newConfig;
        //if (newConfig != null && newConfig.enableForceField) EnsureForceField();
        if (newConfig != null && newConfig.enableForceField) BallForceFieldAbility.GetOrCreate();

        currentScaleMultiplier = 1f;
        targetScaleMultiplier = 1f;
        wasRolling = false;

        // 🆕 Đổi bi -> xoá trạng thái kích hoạt cũ
        abilityFiredThisShot = false;
        returnArmed = false;

        if (visualTransform != null)
        {
            visualTransform.localScale = Vector3.one;
            visualTransform.position = transform.position;
            visualTransform.rotation = Quaternion.identity;
        }

        Debug.Log($"[CueBallController] Áp dụng config mới: {(newConfig != null ? newConfig.displayName : "null")}");
    }

    // ================================
    // 👻 XUYÊN BI
    // ================================
    //private void TryStartPhaseThrough()
    //{
    //    if (scaleConfig == null || !scaleConfig.enablePhaseThrough) return;
    //    if (myCollider == null || stick == null) return;

    //    StopAllCoroutines(); // tránh chồng 2 coroutine xuyên bi nếu lỡ đánh liên tiếp quá nhanh
    //    StartCoroutine(PhaseThroughRoutine(scaleConfig.phaseThroughDuration));
    //}

    //private IEnumerator PhaseThroughRoutine(float duration)
    //{
    //    ignoredCollidersThisShot.Clear();

    //    foreach (Rigidbody ballRb in stick.balls)
    //    {
    //        if (ballRb == null) continue;

    //        Collider col = ballRb.GetComponent<Collider>();
    //        if (col == null) continue;

    //        Physics.IgnoreCollision(myCollider, col, true);
    //        ignoredCollidersThisShot.Add(col);
    //    }

    //    Debug.Log($"[CueBallController] Bắt đầu XUYÊN BI trong {duration}s");

    //    yield return new WaitForSeconds(duration);

    //    foreach (Collider col in ignoredCollidersThisShot)
    //    {
    //        if (col != null)
    //            Physics.IgnoreCollision(myCollider, col, false);
    //    }

    //    ignoredCollidersThisShot.Clear();

    //    Debug.Log("[CueBallController] Hết XUYÊN BI -> va chạm bình thường trở lại");
    //}

    // 👻 XUYÊN BI (bắt đầu khi người chơi chạm màn hình)
    // ================================
    private void StartPhaseThrough()
    {
        if (myCollider == null || stick == null) return;

        EndPhaseThrough();   // dọn hiệu ứng cũ (nếu còn) trước khi bắt đầu cái mới

        phaseRoutine = StartCoroutine(PhaseThroughRoutine(scaleConfig.phaseThroughDuration));
    }

    private void EndPhaseThrough()
    {
        if (phaseRoutine != null)
        {
            StopCoroutine(phaseRoutine);
            phaseRoutine = null;
        }

        RestoreIgnoredCollisions();
    }

    private void RestoreIgnoredCollisions()
    {
        foreach (Collider col in ignoredCollidersThisShot)
        {
            if (col != null && myCollider != null)
                Physics.IgnoreCollision(myCollider, col, false);
        }

        ignoredCollidersThisShot.Clear();
    }

    private IEnumerator PhaseThroughRoutine(float duration)
    {
        ignoredCollidersThisShot.Clear();

        foreach (Rigidbody ballRb in stick.balls)
        {
            if (ballRb == null) continue;

            Collider col = ballRb.GetComponent<Collider>();
            if (col == null) continue;

            Physics.IgnoreCollision(myCollider, col, true);
            ignoredCollidersThisShot.Add(col);
        }

        Debug.Log($"[CueBallController] Bắt đầu XUYÊN BI trong {duration}s ({ignoredCollidersThisShot.Count} bi)");

        yield return new WaitForSeconds(duration);

        phaseRoutine = null;
        RestoreIgnoredCollisions();

        Debug.Log("[CueBallController] Hết XUYÊN BI -> va chạm bình thường trở lại");
    }

    // ================================
    // 🔄 HỒI VỊ SAU CÚ ĐÁNH
    // ================================
    // Gọi từ CueStickController ngay sau khi 1 cú đánh xử lý xong hoàn toàn
    public void TryReturnToShotPosition()
    {
        //if (scaleConfig == null || !scaleConfig.enableReturnToShotPosition) return;

        //Collider[] nearbyColliders = Physics.OverlapSphere(shotStartPosition, scaleConfig.minSafeDistanceFromOtherBalls);

        //foreach (Collider col in nearbyColliders)
        //{
        //    BallNo ball = col.GetComponent<BallNo>();

        //    if (ball != null && !ball.isCueBall)
        //    {
        //        Debug.Log("[CueBallController] Có bi mục tiêu quá gần vị trí cũ -> HỦY hồi vị");
        //        return;
        //    }
        //}

        //if (rb != null)
        //{
        //    rb.linearVelocity = Vector3.zero;
        //    rb.angularVelocity = Vector3.zero;
        //}

        //transform.position = shotStartPosition;

        //Debug.Log("[CueBallController] Đã HỒI VỊ bi trắng về vị trí đánh trước đó");

        if (scaleConfig == null || !scaleConfig.enableReturnToShotPosition) return;

        // 🆕 Chỉ hồi vị nếu người chơi đã chạm màn hình kích hoạt trong cú đánh này
        if (!returnArmed)
        {
            Debug.Log("[CueBallController] Hồi Vị chưa được kích hoạt (không chạm màn hình) -> bỏ qua");
            return;
        }

        returnArmed = false;

        Collider[] nearbyColliders = Physics.OverlapSphere(shotStartPosition, scaleConfig.minSafeDistanceFromOtherBalls);

        foreach (Collider col in nearbyColliders)
        {
            BallNo ball = col.GetComponent<BallNo>();

            if (ball != null && !ball.isCueBall)
            {
                Debug.Log("[CueBallController] Có bi mục tiêu quá gần vị trí cũ -> HỦY hồi vị");
                return;
            }
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        transform.position = shotStartPosition;

        Debug.Log("[CueBallController] Đã HỒI VỊ bi trắng về vị trí đánh trước đó");
    }

    // ✋ KÍCH HOẠT KỸ NĂNG (gọi khi người chơi chạm màn hình lúc bi đang lăn)
    // ================================
    //public bool HasActivatableAbility =>
    //    scaleConfig != null &&
    //    (scaleConfig.mode != BallScaleMode.None ||
    //     scaleConfig.enablePhaseThrough ||
    //     scaleConfig.enableReturnToShotPosition);

    //private void EnsureForceField()
    //{
    //    if (forceField != null) return;

    //    forceField = GetComponent<BallForceFieldAbility>();
    //    if (forceField != null) return;

    //    Debug.LogWarning("[CueBallController] Bi cái CHƯA có BallForceFieldAbility -> TỰ THÊM component lúc chạy (nên gắn sẵn vào prefab bi cái)");
    //    forceField = gameObject.AddComponent<BallForceFieldAbility>();
    //}

    public bool HasActivatableAbility =>
       scaleConfig != null &&
       (scaleConfig.mode != BallScaleMode.None ||
        scaleConfig.enablePhaseThrough ||
        scaleConfig.enableReturnToShotPosition ||
        scaleConfig.enableForceField ||
        (scaleConfig.enableStopOnHit && scaleConfig.stopRequiresTap));

    public bool ActivateAbility(out string reason)
    {
        reason = "";

        if (!HasActivatableAbility)
        {
            reason = "bi đang chọn không có kỹ năng";
            return false;
        }

        if (abilityFiredThisShot)
        {
            reason = "đã kích hoạt trong cú đánh này rồi";
            return false;
        }

        if (rb == null || rb.linearVelocity.magnitude <= scaleConfig.rollingSpeedThreshold)
        {
            reason = "bi trắng đang không lăn";
            return false;
        }

        abilityFiredThisShot = true;

        // Phóng To / Thu Nhỏ: bắt đầu đổi scale từ thời điểm chạm
        //if (scaleConfig.mode != BallScaleMode.None)
        //{
        //    targetScaleMultiplier = scaleConfig.mode == BallScaleMode.AlwaysGrow
        //        ? (1f + scaleConfig.scaleChangeAmount)
        //        : (1f - scaleConfig.scaleChangeAmount);
        //}

        if (scaleConfig.enableForceField)
        {
            if (stick == null) stick = Object.FindFirstObjectByType<CueStickController>();

            BallForceFieldAbility.GetOrCreate().Activate(scaleConfig, stick != null ? stick.balls : null);
            Debug.Log("[CueBallController] Đã gửi lệnh kích hoạt tới hệ thống từ trường riêng");
        }

        // Xuyên Bi: bắt đầu đếm 3s từ thời điểm chạm
        if (scaleConfig.enablePhaseThrough)
            StartPhaseThrough();

        // Hồi Vị: đánh dấu, cuối cú đánh mới dịch chuyển
        if (scaleConfig.enableReturnToShotPosition)
            returnArmed = true;

        // 🆕 Từ trường Hút / Đẩy: bắt đầu đếm 1s từ thời điểm chạm
        //if (scaleConfig.enableForceField)
        //{
        //    if (forceField == null)
        //        Debug.LogError("[CueBallController] Bi có từ trường nhưng THIẾU BallForceFieldAbility trên object bi cái!");
        //    else
        //        forceField.Activate(scaleConfig, stick != null ? stick.balls : null);
        //}

        if (scaleConfig.enableForceField)
        {
            //EnsureForceField();
            if (stick == null) stick = Object.FindFirstObjectByType<CueStickController>();
           // forceField.Activate(scaleConfig, stick != null ? stick.balls : null);
        }

        // 🆕 Bi Đứng Yên: chạm màn hình để 'nạp' (chỉ khi bật Stop Requires Tap)
        if (scaleConfig.enableStopOnHit && scaleConfig.stopRequiresTap)
        {
            stopArmed = true;
            Debug.Log("[CueBallController] Bi Đứng Yên đã được NẠP — va chạm bi mục tiêu kế tiếp sẽ đứng yên");
        }

        Debug.Log($"[CueBallController] KÍCH HOẠT kỹ năng: {scaleConfig.displayName}");
        return true;
    }

    // ================================
    // 🎯 ENGLISH INPUT
    // ================================
    public void UpdateEnglish(float x, float y)
    {
        spinValues += new Vector2(x, y) * sensitivity;
        LimitSpin();
    }

    public void SetEnglishExplicit(Vector2 input)
    {
        spinValues = input;
        LimitSpin();
    }

    private void LimitSpin()
    {
        if (spinValues.magnitude > 1f) spinValues = spinValues.normalized;
    }

    public Vector3 GetHitOffset(Transform pivot)
    {
        return (pivot.right * spinValues.x * ballRadius) + (pivot.up * spinValues.y * ballRadius);
    }

    public void ResetEnglish() => spinValues = Vector2.zero;

    // ================================
    // 🔥 LƯU SPIN TRƯỚC CÚ ĐÁNH
    // ================================
    public void StoreSpinForShot()
    {
        storedSpinAtHit = spinValues;
        hasStoredSpin = storedSpinAtHit.magnitude > 0.01f;

        if (hasStoredSpin)
            Debug.Log($"[CueBallController] Lưu spin cho cú đánh này: {storedSpinAtHit}");

        // 🆕 Lưu vị trí xuất phát cú đánh (dùng cho Hồi Vị)
        shotStartPosition = transform.position;

        // 🆕 Kích hoạt Xuyên Bi nếu config đang bật
        //TryStartPhaseThrough();

        ReleaseFreeze();

        abilityFiredThisShot = false;
        returnArmed = false;
    }

    public void StartBlink()
    {
        StopBlink();
        blinkRoutine = StartCoroutine(BlinkRoutine());
    }

    public void StopBlink()
    {
        if (blinkRoutine != null)
        {
            StopCoroutine(blinkRoutine);
            blinkRoutine = null;
        }
        SetRenderersEnabled(true); // luôn trả bi về trạng thái hiện
    }

    private IEnumerator BlinkRoutine()
    {
        Debug.Log($"[CueBallController] ✨ Bắt đầu nhấp nháy {blinkDuration}s");

        float elapsed = 0f;
        bool visible = true;

        while (elapsed < blinkDuration)
        {
            visible = !visible;
            SetRenderersEnabled(visible);
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        SetRenderersEnabled(true);
        blinkRoutine = null;
        Debug.Log("[CueBallController] Hết thời gian nhấp nháy");
    }

    private void SetRenderersEnabled(bool on)
    {
        if (cueBallRenderers == null)
        {
            // Chỉ lấy các renderer đang bật, tránh vô tình bật lại renderer bạn cố ý tắt
            cueBallRenderers = System.Array.FindAll(GetComponentsInChildren<Renderer>(), r => r.enabled);
        }

        foreach (Renderer r in cueBallRenderers)
            if (r != null) r.enabled = on;
    }

    // Phòng trường hợp object bị tắt giữa lúc đang nhấp nháy -> bi không bị kẹt trạng thái ẩn
    void OnDisable()
    {
        if (cueBallRenderers != null) SetRenderersEnabled(true);
    }

    private void TryFreezeAfterHit(BallNo hitBall)
    {
        if (scaleConfig == null || !scaleConfig.enableStopOnHit) return;
        if (frozenByAbility || rb == null) return;

        // Chỉ hoạt động trong cú đánh (giống NotifyFirstCollision)
        if (stick == null ||
            (stick.shotState != CueStickController.ShotState.Shooting &&
             stick.shotState != CueStickController.ShotState.BallsMoving))
            return;

        if (scaleConfig.stopRequiresTap && !stopArmed)
        {
            Debug.Log("[CueBallController] Bi Đứng Yên: va chạm bi mục tiêu nhưng CHƯA nạp (chưa chạm màn hình) -> bỏ qua");
            return;
        }

        constraintsBeforeFreeze = rb.constraints;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.constraints = RigidbodyConstraints.FreezeAll;

        // Huỷ spin đã lưu để không còn lực cong / follow-draw
        hasStoredSpin = false;
        storedSpinAtHit = Vector2.zero;

        frozenByAbility = true;

        Debug.Log($"[CueBallController] BI ĐỨNG YÊN: va chạm bi số {hitBall.ballNumber} -> khoá bi cái tại chỗ tới hết cú đánh");
    }

    private void ReleaseFreeze()
    {
        stopArmed = false;

        if (!frozenByAbility) return;
        frozenByAbility = false;

        if (rb != null)
        {
            rb.constraints = constraintsBeforeFreeze;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        Debug.Log("[CueBallController] Hết BI ĐỨNG YÊN -> trả lại constraints gốc, bi cái di chuyển bình thường");
    }

    public void StopBall()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        hasStoredSpin = false;
        storedSpinAtHit = Vector2.zero;
    }

    // ================================
    // 💥 VA CHẠM
    // ================================
    private void OnCollisionEnter(Collision collision)
    {
        //if (stick != null) stick.NotifyFirstCollision(collision.gameObject);

        //BallNo otherBall = collision.gameObject.GetComponent<BallNo>();
        //if (otherBall != null && !otherBall.isCueBall && hasStoredSpin)
        //{
        //    ApplySpinEffectOnCollision(collision);
        //}

        if (stick != null) stick.NotifyFirstCollision(collision.gameObject);

        if (BallForceFieldAbility.Instance != null)
            BallForceFieldAbility.Instance.NotifyCueBallCollision(collision);

        BallNo otherBall = collision.gameObject.GetComponent<BallNo>();
        if (otherBall != null && !otherBall.isCueBall && hasStoredSpin)
        {
            ApplySpinEffectOnCollision(collision);
        }

        // 🆕 Bi Đứng Yên: va chạm bi mục tiêu -> khoá bi cái
        if (otherBall != null && !otherBall.isCueBall)
        {
            TryFreezeAfterHit(otherBall);
        }
    }

    // ================================
    // 🌀 SPIN PHYSICS
    // ================================
    private void ApplySpinPhysics()
    {
        if (rb == null || !hasStoredSpin) return;

        float speed = rb.linearVelocity.magnitude;

        if (speed < minSpeedForSpinEffect)
        {
            hasStoredSpin = false;
            return;
        }

        if (Mathf.Abs(storedSpinAtHit.x) > 0.05f)
        {
            Vector3 moveDir = rb.linearVelocity.normalized;
            Vector3 curveDir = Vector3.Cross(Vector3.up, moveDir);
            rb.AddForce(curveDir * storedSpinAtHit.x * curveStrength, ForceMode.Acceleration);
        }

        storedSpinAtHit *= (1f - spinDecayRate * Time.fixedDeltaTime);
    }

    // ================================
    // 🎱 FOLLOW / DRAW SAU VA CHẠM
    // ================================
    private void ApplySpinEffectOnCollision(Collision collision)
    {
        if (rb == null) return;

        float topSpin = storedSpinAtHit.y;

        if (Mathf.Abs(topSpin) < 0.05f) return;

        Vector3 contactNormal = collision.GetContact(0).normal;
        Vector3 forwardDir = -contactNormal;

        Vector3 spinForce = forwardDir * topSpin * spinToVelocityFactor;

        //StartCoroutine(ApplyDelayedSpinForce(spinForce));

        Debug.Log($"[CueBallController] Áp dụng spin effect: topSpin={topSpin}, force={spinForce}");
    }
}
