using System.Collections.Generic;
using UnityEngine;

public class BallForceFieldAbility : MonoBehaviour
{
    //public static BallForceFieldAbility Instance { get; private set; }

    //private const string SystemObjectName = "BallForceFieldSystem";

    //private bool dormant;           // true = component CŨ gắn trên bi cái (sẽ tự huỷ)
    //private bool settingsImported;  // hệ thống đã nhận cài đặt từ component cũ chưa

    ///// <summary>true nếu đây là hệ thống riêng (không phải component cũ trên bi cái)</summary>
    //public bool IsPersistentSystem => !dormant;

    //public static BallForceFieldAbility GetOrCreate()
    //{
    //    if (Instance != null) return Instance;

    //    GameObject go = new GameObject(SystemObjectName);
    //    return go.AddComponent<BallForceFieldAbility>(); // Awake sẽ gán Instance
    //}

    //[Tooltip("Bán kính dự phòng cho vòng hiển thị, chỉ dùng khi Collider bi cái đang tắt và không tìm thấy Renderer")]
    //public float fallbackBallRadius = 0.0285f;

    //[Header("Bi mục tiêu")]
    //[Tooltip("Số của các bi KHÔNG bị hút/đẩy (mặc định: bi 8). Bi trắng luôn bị bỏ qua")]
    //public int[] excludedBallNumbers = { 8 };

    //[Tooltip("Khoảng hở (theo tỉ lệ bán kính bi cái) coi là 'đã chạm' — chỉ là DỰ PHÒNG cho trường hợp bi đã dính sát bi cái từ đầu, nên để nhỏ (0.01). " +
    //         "Nếu tắt 'Attract Bounce On Contact' thì đây là mức hở mà bi Hút ngừng hút")]
    //public float contactGapRatio = 0.01f;

    //[Tooltip("Lực ở mép vùng so với lực khi sát bi cái (0.7 = 70%). Dùng chung cho Hút và Đẩy. Đừng để quá thấp: lực quá nhỏ sẽ bị 'stopThreshold' của CueStickController triệt tiêu")]
    //[Range(0f, 1f)] public float edgeForceFactor = 0.5f;

    //[Header("Vòng hiển thị")]
    //[Tooltip("Material cho vòng (shader Sprites/Default). Để trống sẽ tự tạo từ Sprites/Default")]
    //public Material ringMaterial;
    //public int ringSegments = 64;

    //[Tooltip("Độ dày vòng viền theo tỉ lệ bán kính bi cái (0.25 = khá rõ)")]
    //[Range(0.02f, 0.6f)] public float ringWidthRatio = 0.25f;

    //[Tooltip("Nâng vòng khỏi mặt bàn (theo tỉ lệ bán kính bi cái) để tránh bị nuốt vào mặt bàn")]
    //public float ringLiftRatio = 0.12f;

    //[Header("Vòng hiển thị — độ rõ")]
    //[Tooltip("Độ sáng thấp nhất của vòng viền khi nhấp nháy (1 = không nhấp nháy, sáng đều)")]
    //[Range(0.1f, 1f)] public float ringMinAlpha = 0.65f;

    //[Tooltip("Bật đĩa tô mờ phủ kín vùng ảnh hưởng")]
    //public bool showFillDisc = true;

    //[Tooltip("Độ đậm của đĩa tô (0.2 = mờ nhẹ)")]
    //[Range(0f, 0.6f)] public float fillAlpha = 0.2f;

    //[Tooltip("Bật các vòng sóng chạy: Hút = chạy VÀO bi trắng, Đẩy = chạy RA mép vùng")]
    //public bool showFlowWaves = true;

    //[Tooltip("Số vòng sóng chạy cùng lúc")]
    //[Range(1, 4)] public int flowWaveCount = 2;

    //[Tooltip("Tốc độ sóng (số lần chạy hết vùng mỗi giây)")]
    //public float flowWaveSpeed = 1.5f;

    //[Header("Xem trước khi chọn bi")]
    //[Tooltip("Hiện vòng mờ quanh bi trắng ngay khi chọn bi Hút/Đẩy lúc đang ngắm, để biết bi đã được 'nạp'. Khi chạm màn hình kích hoạt, vòng sáng lên đầy đủ")]
    //public bool showPreviewWhenSelected = true;

    //[Tooltip("Độ đậm của vòng xem trước (0.45 = mờ vừa)")]
    //[Range(0.05f, 1f)] public float previewAlpha = 0.45f;

    //[Header("Bi cái rơi lỗ / respawn")]
    //[Tooltip("Bật: khi bi cái đang ở dưới mặt bàn (rơi lỗ) hoặc đang bị tắt, đồng hồ kỹ năng TẠM DỪNG, vòng giữ nguyên trên mặt bàn. " +
    //         "Bi cái về lại bàn thì kỹ năng chạy tiếp. Tắt: đồng hồ vẫn chạy bình thường (kỹ năng có thể hết giờ trong lúc bi rơi)")]
    //public bool pauseTimerWhenBallPotted = true;

    //[Tooltip("Tổng thời gian tạm dừng tối đa mỗi lần kích hoạt (giây). Hết mức này mà bi cái chưa về bàn thì kỹ năng tắt, tránh kẹt vô hạn")]
    //public float maxPausedSeconds = 3f;

    //[Header("Độ cao vòng (so với mặt bàn)")]
    //[Tooltip("Nâng vòng thêm một khoảng tuyệt đối (mét) so với mặt bàn, cộng với Ring Lift Ratio. Nếu vòng bị chìm dưới mặt nỉ hãy tăng dần (0.004 -> 0.01 -> 0.02)")]
    //public float ringHeightOffset = 0.004f;

    //[Tooltip("Bật: không tự dò mặt bàn, dùng đúng giá trị Manual Table Y bên dưới (chắc chắn nhất nếu tự dò vẫn sai)")]
    //public bool useManualTableY = false;

    //[Tooltip("Độ cao Y của mặt bàn (mét) = đáy bi cái khi nằm yên trên bàn = (Y tâm bi) - (bán kính bi). Xem trong log [FF-DIAG] / 'Ghi nhớ độ cao mặt bàn'")]
    //public float manualTableY = 0f;

    //[Header("Debug")]
    //[Tooltip("In log [FF-DIAG] định kỳ khi từ trường đang chạy (trạng thái vòng, bi cái, độ cao mặt bàn). Tắt khi phát hành")]
    //public bool debugDiagnostics = true;

    //[Tooltip("Chu kỳ in log [FF-DIAG] (giây)")]
    //public float diagnosticInterval = 0.15f;

    //public bool IsActive { get; private set; }

    //private class TargetState
    //{
    //    public Rigidbody rb;
    //    public Collider col;
    //    public bool done; // đã được hút tới + va chạm + bật ra -> không hút nữa
    //}

    //private BallScaleConfig cfg;   // config đang hoạt động (sau khi chạm kích hoạt)
    //private CueStickController stick;
    //private float endTime;
    //private float activateTime;
    //private float nextFindTime;
    //private float nextDiagTime;
    //private bool visibilityChecked;
    //private bool previewShown;

    //// Tạm dừng khi bi cái rơi lỗ
    //private bool isPaused;
    //private float pausedTotal;

    //// Bi cái HIỆN TẠI (lấy từ CueStickController.cueBall mỗi frame)
    //private Rigidbody cueBody;
    //private Collider cueCol;
    //private Vector3 cueVelocityBeforeStep; // vận tốc bi cái ngay TRƯỚC bước vật lý hiện tại (để giữ đường đi sau va chạm)

    //// Độ cao mặt bàn + vị trí cuối của bi cái khi còn trên bàn
    //private float tableSurfaceY;
    //private bool hasTableSurfaceY;
    //private bool wasUnderTable;
    //private bool hasLastGeometry;
    //private Vector3 lastCenter;
    //private float lastRadius;

    //// Hiển thị
    //private LineRenderer ring;
    //private readonly List<LineRenderer> waves = new List<LineRenderer>();
    //private GameObject fillObj;
    //private MeshRenderer fillRenderer;
    //private Mesh fillMesh;
    //private MaterialPropertyBlock mpb;
    //private Vector3[] ringPoints;

    //// Bi mục tiêu
    //private readonly List<TargetState> targets = new List<TargetState>();
    //private readonly Dictionary<Rigidbody, TargetState> targetLookup = new Dictionary<Rigidbody, TargetState>();
    //private readonly HashSet<Rigidbody> affectedTotal = new HashSet<Rigidbody>();
    //private int bouncedCount;

    //// ================================
    //// 🔧 VÒNG ĐỜI
    //// ================================
    //void Awake()
    //{
    //    // Component KIỂU CŨ gắn trên bi cái -> chuyển sang hệ thống riêng (không phụ thuộc vòng đời bi cái)
    //    if (GetComponent<CueBallController>() != null)
    //    {
    //        dormant = true;

    //        BallForceFieldAbility system = GetOrCreate();
    //        if (!system.settingsImported)
    //        {
    //            system.CopySettingsFrom(this); // giữ nguyên cài đặt bạn đã chỉnh trong Inspector
    //            system.settingsImported = true;
    //        }

    //        Debug.Log($"[BallForceFieldAbility] Component trên bi cái '{name}' là kiểu CŨ -> chuyển sang hệ thống riêng '{SystemObjectName}' (giữ nguyên cài đặt). Component này tự huỷ. " +
    //                  "(Nên gỡ component này khỏi prefab bi cái)");
    //        Destroy(this);
    //        return;
    //    }

    //    if (Instance != null && Instance != this)
    //    {
    //        Debug.LogWarning($"[BallForceFieldAbility] Đã có hệ thống từ trường '{Instance.name}' -> huỷ bản trùng '{name}'");
    //        Destroy(gameObject); // đã có hệ thống rồi
    //        return;
    //    }

    //    Instance = this;
    //    lastRadius = fallbackBallRadius;
    //    BuildVisuals();

    //    Debug.Log($"[BallForceFieldAbility] KHỞI TẠO hệ thống từ trường riêng '{name}' (instanceID {GetInstanceID()}) — không phụ thuộc vòng đời của bi cái");
    //}

    //void Start()
    //{
    //    if (dormant) return;
    //    stick = FindFirstObjectByType<CueStickController>();
    //}

    //void OnDisable()
    //{
    //    if (dormant) return;

    //    StopInternal("hệ thống từ trường bị tắt");
    //    previewShown = false;
    //    SetVisualsVisible(false, false);
    //}

    //void OnEnable()
    //{
    //    if (dormant) return;

    //    previewShown = false;
    //    if (ring == null && Instance == this) EnsureVisuals();
    //}

    //void OnDestroy()
    //{
    //    if (dormant) return;

    //    if (Instance == this) Instance = null;
    //    DestroyVisuals();
    //}

    //// Nhận cài đặt từ component cũ trên bi cái
    //private void CopySettingsFrom(BallForceFieldAbility other)
    //{
    //    JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(other), this);

    //    // Hình dạng vòng có thể đã đổi (số đoạn, số sóng...) -> dựng lại
    //    DestroyVisuals();
    //    BuildVisuals();
    //}

    //// ================================
    //// 🎱 BI CÁI HIỆN TẠI
    //// ================================
    //// Luôn lấy bi cái theo CueStickController.cueBall (game dùng mỗi frame nên luôn đúng, kể cả sau khi bi rơi lỗ / được tạo lại)
    //private void RefreshCueBall()
    //{
    //    if (stick == null) stick = FindFirstObjectByType<CueStickController>();

    //    Rigidbody current = stick != null ? stick.cueBall : null;

    //    // Dự phòng: tự tìm bi cái đang bật (giới hạn 2 lần/giây để không tốn)
    //    if (current == null && Time.unscaledTime >= nextFindTime)
    //    {
    //        nextFindTime = Time.unscaledTime + 0.5f;

    //        CueBallController cbc = FindFirstObjectByType<CueBallController>();
    //        if (cbc != null) current = cbc.GetComponent<Rigidbody>();
    //    }

    //    if (current != cueBody)
    //    {
    //        cueBody = current;
    //        cueCol = current != null ? current.GetComponent<Collider>() : null;

    //        if (current != null)
    //            Debug.Log($"[BallForceFieldAbility] Bi cái hiện tại: '{current.name}' (instanceID {current.GetInstanceID()})");
    //        else
    //            Debug.Log("[BallForceFieldAbility] Chưa có bi cái (CueStickController.cueBall null)");
    //    }
    //}

    //// Tâm + bán kính bi cái dùng cho vòng và lực. Có dự phòng nếu Collider đang tắt (bounds sẽ bằng 0)
    //private bool GetCueGeometry(out Vector3 center, out float radius)
    //{
    //    center = Vector3.zero;
    //    radius = 0f;

    //    if (cueBody == null) return false;

    //    center = cueBody.transform.position;

    //    if (cueCol != null && cueCol.enabled && cueCol.gameObject.activeInHierarchy)
    //    {
    //        center = cueCol.bounds.center;
    //        radius = cueCol.bounds.extents.x;
    //    }

    //    if (radius < 0.0001f)
    //    {
    //        Renderer rend = cueBody.GetComponentInChildren<Renderer>();
    //        if (rend != null && rend.bounds.extents.x > 0.0001f)
    //        {
    //            center = rend.bounds.center;
    //            radius = rend.bounds.extents.x;
    //        }
    //        else
    //        {
    //            radius = fallbackBallRadius;
    //        }
    //    }

    //    return true;
    //}

    //// ================================
    //// 📏 ĐỘ CAO MẶT BÀN + NEO VÒNG
    //// ================================
    //// Ghi nhớ độ cao mặt bàn khi bi nằm yên trên bàn -> vòng luôn vẽ ở độ cao này, không chìm theo bi cái khi rơi lỗ
    //private void TrackTableHeight(Vector3 center, float radius)
    //{
    //    // 1) Giá trị nhập tay (chắc chắn nhất)
    //    if (useManualTableY)
    //    {
    //        if (!hasTableSurfaceY || Mathf.Abs(tableSurfaceY - manualTableY) > 0.00001f)
    //        {
    //            tableSurfaceY = manualTableY;
    //            hasTableSurfaceY = true;
    //            Debug.Log($"[BallForceFieldAbility] Dùng độ cao mặt bàn NHẬP TAY y = {tableSurfaceY:F4}");
    //        }
    //        return;
    //    }

    //    // 2) Tự dò theo các bi mục tiêu đang nằm yên (luôn nằm trên mặt bàn) — tự sửa nếu từng ghi nhớ sai
    //    if (ScanTableHeightFromTargets()) return;

    //    // 3) Dự phòng: dùng bi cái khi nằm yên trên bàn
    //    if (cueBody == null || !cueBody.gameObject.activeInHierarchy) return;

    //    float bottom = center.y - radius;
    //    bool resting = !cueBody.isKinematic && Mathf.Abs(cueBody.linearVelocity.y) < 0.05f;

    //    if (!hasTableSurfaceY)
    //    {
    //        if (resting)
    //        {
    //            tableSurfaceY = bottom;
    //            hasTableSurfaceY = true;
    //            Debug.Log($"[BallForceFieldAbility] Ghi nhớ độ cao mặt bàn y = {tableSurfaceY:F4} (từ bi cái)");
    //        }
    //        else
    //        {
    //            TryTableHeightFromTargets();
    //        }
    //        return;
    //    }

    //    // Chỉ tinh chỉnh khi bi đang nằm gần mặt bàn (không cập nhật khi bi đang ở dưới lỗ)
    //    if (resting && Mathf.Abs(bottom - tableSurfaceY) < radius)
    //        tableSurfaceY = bottom;
    //}

    //private readonly List<float> tableSamples = new List<float>();
    //private float nextTableScanTime;
    //private bool lastTableScanOk;

    //// Dò mặt bàn = giá trị giữa (median) của đáy các bi mục tiêu đang nằm yên. Quét 4 lần/giây.
    //private bool ScanTableHeightFromTargets()
    //{
    //    if (stick == null || stick.balls == null) return false;

    //    if (hasTableSurfaceY && Time.unscaledTime < nextTableScanTime) return lastTableScanOk;
    //    nextTableScanTime = Time.unscaledTime + 0.25f;

    //    tableSamples.Clear();

    //    foreach (Rigidbody rb in stick.balls)
    //    {
    //        if (rb == null || rb == cueBody || !rb.gameObject.activeInHierarchy || rb.isKinematic) continue;
    //        if (rb.linearVelocity.sqrMagnitude > 0.01f) continue; // chỉ lấy bi đang nằm yên

    //        Collider col = rb.GetComponent<Collider>();
    //        if (col == null || !col.enabled) continue;

    //        tableSamples.Add(col.bounds.min.y);
    //    }

    //    lastTableScanOk = tableSamples.Count > 0;
    //    if (!lastTableScanOk) return false;

    //    tableSamples.Sort();
    //    float median = tableSamples[tableSamples.Count / 2];

    //    if (!hasTableSurfaceY || Mathf.Abs(median - tableSurfaceY) > 0.001f)
    //    {
    //        Debug.Log($"[BallForceFieldAbility] Cập nhật độ cao mặt bàn y = {(hasTableSurfaceY ? tableSurfaceY.ToString("F4") : "(chưa có)")} -> {median:F4} (từ {tableSamples.Count} bi mục tiêu đang nằm yên)");
    //        tableSurfaceY = median;
    //        hasTableSurfaceY = true;
    //    }

    //    return true;
    //}

    //// Dự phòng: lấy độ cao mặt bàn từ 1 bi mục tiêu đang nằm yên trên bàn
    //private void TryTableHeightFromTargets()
    //{
    //    if (stick == null || stick.balls == null) return;

    //    foreach (Rigidbody rb in stick.balls)
    //    {
    //        if (rb == null || rb == cueBody || !rb.gameObject.activeInHierarchy || rb.isKinematic) continue;
    //        if (Mathf.Abs(rb.linearVelocity.y) > 0.05f) continue;

    //        Collider col = rb.GetComponent<Collider>();
    //        if (col == null || !col.enabled) continue;

    //        tableSurfaceY = col.bounds.min.y;
    //        hasTableSurfaceY = true;
    //        Debug.Log($"[BallForceFieldAbility] Ghi nhớ độ cao mặt bàn y = {tableSurfaceY:F4} (từ bi '{rb.name}')");
    //        return;
    //    }
    //}

    //private bool IsUnderTable(Vector3 center, float radius)
    //{
    //    if (!hasTableSurfaceY) return false;
    //    return (center.y - radius) < tableSurfaceY - radius * 0.5f;
    //}

    //private float GetRingBaseY(Vector3 center, float radius)
    //{
    //    return (hasTableSurfaceY ? tableSurfaceY : center.y - radius) + ringHeightOffset;
    //}

    //// Vị trí + bán kính dùng để vẽ vòng.
    //// Bi cái còn trên bàn -> theo bi. Bi cái rơi lỗ / bị tắt -> giữ vị trí cuối trên bàn.
    //// unavailable = true khi đang dùng vị trí cũ (bi rơi lỗ / bị tắt)
    //private bool GetRingAnchor(out Vector3 center, out float radius, out bool unavailable)
    //{
    //    unavailable = false;
    //    center = lastCenter;
    //    radius = lastRadius;

    //    Vector3 c = Vector3.zero;
    //    float r = 0f;
    //    bool live = cueBody != null && cueBody.gameObject.activeInHierarchy && GetCueGeometry(out c, out r);

    //    if (live)
    //    {
    //        TrackTableHeight(c, r);

    //        bool under = IsUnderTable(c, r);
    //        if (under != wasUnderTable)
    //        {
    //            wasUnderTable = under;
    //            Debug.Log(under
    //                ? $"[BallForceFieldAbility] Bi cái đang DƯỚI mặt bàn (đáy bi y = {c.y - r:F3}, mặt bàn y = {tableSurfaceY:F3}) -> vòng giữ nguyên trên mặt bàn tại vị trí cuối"
    //                : $"[BallForceFieldAbility] Bi cái đã TRỞ LẠI mặt bàn -> vòng chạy theo bi | đáy bi y = {c.y - r:F4} | mặt bàn y = {tableSurfaceY:F4} | vòng y = {GetRingBaseY(c, r):F4}");
    //        }

    //        if (!under)
    //        {
    //            lastCenter = c;
    //            lastRadius = r;
    //            hasLastGeometry = true;
    //            center = c;
    //            radius = r;
    //            return true;
    //        }

    //        unavailable = true;
    //        return hasLastGeometry;
    //    }

    //    unavailable = true;
    //    return hasLastGeometry;
    //}

    //// ================================
    //// ⚡ KÍCH HOẠT (gọi từ CueBallController.ActivateAbility)
    //// ================================
    //public void Activate(BallScaleConfig config, List<Rigidbody> balls)
    //{
    //    if (dormant) return;

    //    if (config == null || !config.enableForceField)
    //    {
    //        Debug.LogWarning("[BallForceFieldAbility] Activate bị gọi nhưng config không bật Enable Force Field");
    //        return;
    //    }

    //    RefreshCueBall();

    //    if (cueBody == null)
    //    {
    //        Debug.LogError("[BallForceFieldAbility] Không thể kích hoạt: không tìm thấy bi cái (CueStickController.cueBall null)");
    //        return;
    //    }

    //    StopInternal("kích hoạt lại");

    //    cfg = config;
    //    BuildTargets(balls);

    //    endTime = Time.time + cfg.forceFieldDuration;
    //    activateTime = Time.time;
    //    visibilityChecked = false;
    //    IsActive = true;
    //    previewShown = false;
    //    isPaused = false;
    //    pausedTotal = 0f;
    //    wasUnderTable = false;
    //    affectedTotal.Clear();
    //    bouncedCount = 0;
    //    cueVelocityBeforeStep = cueBody.linearVelocity;

    //    EnsureVisuals();          // vòng bị huỷ thì tạo lại
    //    SetVisualsVisible(true, true);

    //    GetRingAnchor(out Vector3 c, out float r, out bool unavailable);

    //    string bounceInfo = (cfg.forceFieldMode == ForceFieldMode.Attract && cfg.attractBounceOnContact)
    //        ? $" | HÚT-VA CHẠM-BẬT RA (tốc độ bật tối thiểu {cfg.attractBounceSpeed})"
    //        : "";

    //    Debug.Log($"[BallForceFieldAbility] BẬT từ trường {cfg.forceFieldMode} '{cfg.displayName}' | {cfg.forceFieldDuration}s | " +
    //              $"đường kính bi cái = {r * 2f:F3} -> đường kính vùng = {r * 2f * cfg.forceFieldDiameterMultiplier:F3} | " +
    //              $"lực = {cfg.forceFieldStrength} (mép = {cfg.forceFieldStrength * edgeForceFactor:F1}) | {targets.Count} bi mục tiêu hợp lệ{bounceInfo}");

    //    Debug.Log($"[BallForceFieldAbility] Vòng hiển thị: viền={(ring != null && ring.enabled)}, đĩa tô={(fillObj != null && fillObj.activeSelf)}, " +
    //              $"sóng={waves.Count} | bi cái '{cueBody.name}' tại {c} | bán kính bi = {r:F3} | mặt bàn y = {(hasTableSurfaceY ? tableSurfaceY.ToString("F3") : "CHƯA CÓ")} | " +
    //              $"tạm dừng khi rơi lỗ = {pauseTimerWhenBallPotted} (tối đa {maxPausedSeconds}s)");
    //}

    //// Gọi từ CueBallController.ApplyScaleConfig (đổi bi / reset sau cú đánh)
    //public void Stop()
    //{
    //    if (dormant) return;
    //    StopInternal("bị dừng từ CueBallController");
    //}

    //private void StopInternal(string why)
    //{
    //    if (!IsActive) return;

    //    IsActive = false;
    //    isPaused = false;
    //    targets.Clear();
    //    targetLookup.Clear();
    //    SetVisualsVisible(false, false);

    //    Debug.Log($"[BallForceFieldAbility] TẮT từ trường ({why}) — đã tác động {affectedTotal.Count} bi, bật ra sau va chạm {bouncedCount} bi | tổng thời gian tạm dừng {pausedTotal:F2}s");
    //}

    //// Lập danh sách bi mục tiêu từ CueStickController.balls (bỏ bi trắng + bi bị loại trừ như bi 8)
    //private void BuildTargets(List<Rigidbody> balls)
    //{
    //    targets.Clear();
    //    targetLookup.Clear();

    //    if (balls == null)
    //    {
    //        Debug.LogWarning("[BallForceFieldAbility] Danh sách bi (CueStickController.balls) null -> không có bi nào bị tác động (vòng vẫn hiển thị)");
    //        return;
    //    }

    //    foreach (Rigidbody rb in balls)
    //    {
    //        if (rb == null || rb == cueBody) continue;
    //        if (!rb.gameObject.activeInHierarchy) continue;

    //        BallNo no = rb.GetComponent<BallNo>();
    //        if (no != null)
    //        {
    //            if (no.isCueBall) continue;

    //            if (IsExcluded(no.ballNumber))
    //            {
    //                Debug.Log($"[BallForceFieldAbility] Bỏ qua bi số {no.ballNumber} (nằm trong danh sách loại trừ)");
    //                continue;
    //            }
    //        }

    //        Collider col = rb.GetComponent<Collider>();
    //        if (col == null) continue;

    //        TargetState st = new TargetState { rb = rb, col = col, done = false };
    //        targets.Add(st);
    //        targetLookup[rb] = st;
    //    }
    //}

    //private bool IsExcluded(int ballNumber)
    //{
    //    if (excludedBallNumbers == null) return false;

    //    for (int i = 0; i < excludedBallNumbers.Length; i++)
    //        if (excludedBallNumbers[i] == ballNumber) return true;

    //    return false;
    //}

    //// ================================
    //// 💥 VA CHẠM THẬT GIỮA BI TRẮNG VÀ BI MỤC TIÊU (chỉ cho chế độ Hút)
    //// Gọi từ CueBallController.OnCollisionEnter
    //// ================================
    //public void NotifyCueBallCollision(Collision collision)
    //{
    //    if (dormant || !IsActive || cfg == null) return;
    //    if (cfg.forceFieldMode != ForceFieldMode.Attract || !cfg.attractBounceOnContact) return;

    //    Rigidbody other = collision.rigidbody;
    //    if (other == null) return;

    //    if (targetLookup.TryGetValue(other, out TargetState st) && !st.done)
    //        BounceTarget(st, "va chạm thật với bi trắng", true);
    //}

    //// Bi mục tiêu bị bật ra khỏi bi trắng, đánh dấu đã xong (không bị hút lại)
    //private void BounceTarget(TargetState st, string how, bool fromRealCollision)
    //{
    //    st.done = true;

    //    if (st.rb == null || st.col == null || cueBody == null) return;

    //    GetCueGeometry(out Vector3 cueCenter, out float _);

    //    Vector3 away = st.col.bounds.center - cueCenter;
    //    away.y = 0f;
    //    away = away.sqrMagnitude > 0.000001f ? away.normalized : Vector3.right;

    //    // (a) Giữ đường đi bi trắng: trả vận tốc bi trắng về giá trị TRƯỚC va chạm (không bị lệch/cong bởi cú va)
    //    bool keptCue = false;
    //    Vector3 cueVel = cueBody.linearVelocity;

    //    if (fromRealCollision && cfg.attractKeepCuePath)
    //    {
    //        cueBody.linearVelocity = cueVelocityBeforeStep;
    //        cueVel = cueVelocityBeforeStep;
    //        keptCue = true;
    //    }

    //    // (b) Bật ra TƯƠNG ĐỐI so với bi trắng: giữ nguyên kết quả vật lý, chỉ bổ sung nếu bi chưa rời đủ nhanh
    //    Vector3 v = st.rb.linearVelocity;
    //    Vector3 rel = v - cueVel;
    //    rel.y = 0f;
    //    float relAlong = Vector3.Dot(rel, away);

    //    if (relAlong < cfg.attractBounceSpeed)
    //        v += away * (cfg.attractBounceSpeed - relAlong);

    //    st.rb.linearVelocity = v;
    //    bouncedCount++;

    //    Debug.Log($"[BallForceFieldAbility] Bi '{st.rb.name}' đã được hút tới ({how}) -> BẬT RA: tốc độ tương đối tối thiểu {cfg.attractBounceSpeed} " +
    //              $"(trước đó {relAlong:F2}) | giữ đường đi bi trắng = {keptCue} | không bị hút lại");
    //}

    //// ================================
    //// 🧲 LỰC HÚT / ĐẨY (mỗi bước vật lý)
    //// ================================
    //void FixedUpdate()
    //{
    //    if (dormant || !IsActive) return;

    //    RefreshCueBall();

    //    if (cfg == null || cueBody == null)
    //    {
    //        StopInternal("mất config hoặc bi cái (null)");
    //        return;
    //    }

    //    bool live = cueBody.gameObject.activeInHierarchy;
    //    Vector3 center = lastCenter;
    //    float cueRadius = lastRadius;
    //    bool underTable = false;

    //    if (live)
    //    {
    //        GetCueGeometry(out center, out cueRadius);
    //        TrackTableHeight(center, cueRadius);
    //        underTable = IsUnderTable(center, cueRadius);
    //    }

    //    bool unavailable = !live || underTable;

    //    // ---- Bi cái đang rơi lỗ / bị tắt / chờ respawn ----
    //    if (unavailable)
    //    {
    //        if (pauseTimerWhenBallPotted)
    //        {
    //            if (pausedTotal >= maxPausedSeconds)
    //            {
    //                StopInternal($"bi cái không về bàn sau {maxPausedSeconds}s");
    //                return;
    //            }

    //            endTime += Time.fixedDeltaTime;
    //            pausedTotal += Time.fixedDeltaTime;

    //            if (!isPaused)
    //            {
    //                isPaused = true;
    //                Debug.Log($"[BallForceFieldAbility] TẠM DỪNG kỹ năng: bi cái {(live ? "đang dưới mặt bàn (rơi lỗ)" : "đang bị tắt")} | còn {Mathf.Max(0f, endTime - Time.time):F2}s");
    //            }
    //            return;
    //        }

    //        // Không tạm dừng: đồng hồ vẫn chạy
    //        if (!live)
    //        {
    //            StopInternal("bi cái bị tắt (không bật tạm dừng)");
    //            return;
    //        }

    //        if (Time.time >= endTime)
    //        {
    //            StopInternal("hết thời gian (bi cái đang rơi lỗ)");
    //            return;
    //        }

    //        return; // bi dưới bàn: không tác dụng lực
    //    }

    //    if (isPaused)
    //    {
    //        isPaused = false;
    //        Debug.Log($"[BallForceFieldAbility] TIẾP TỤC kỹ năng: bi cái đã về mặt bàn | còn {Mathf.Max(0f, endTime - Time.time):F2}s | đã tạm dừng {pausedTotal:F2}s");
    //    }

    //    if (Time.time >= endTime)
    //    {
    //        StopInternal("hết thời gian");
    //        return;
    //    }

    //    // Ghi lại vận tốc bi cái TRƯỚC bước vật lý này (dùng để giữ đường đi bi cái sau va chạm)
    //    cueVelocityBeforeStep = cueBody.linearVelocity;

    //    // Đường kính vùng = multiplier × đường kính bi cái  =>  bán kính vùng = multiplier × bán kính bi cái
    //    float zoneRadius = cueRadius * cfg.forceFieldDiameterMultiplier;
    //    float maxGap = Mathf.Max(zoneRadius - cueRadius, 0.0001f); // khoảng hở bề mặt tối đa còn nằm trong vùng
    //    float contactGap = cueRadius * contactGapRatio;
    //    bool attract = cfg.forceFieldMode == ForceFieldMode.Attract;
    //    bool bounceMode = attract && cfg.attractBounceOnContact;

    //    for (int i = 0; i < targets.Count; i++)
    //    {
    //        TargetState t = targets[i];

    //        if (t.done) continue; // đã hút + bật ra rồi -> thả tự do

    //        // Bi đã rơi lỗ / bị huỷ / bị tắt -> bỏ qua
    //        if (t.rb == null || t.col == null || !t.rb.gameObject.activeInHierarchy || t.rb.isKinematic) continue;

    //        // Chỉ tính trên mặt phẳng bàn (XZ)
    //        Vector3 delta = t.col.bounds.center - center;
    //        delta.y = 0f;
    //        float dist = delta.magnitude;
    //        if (dist < 0.0001f) continue;

    //        float targetRadius = t.col.bounds.extents.x;
    //        float gap = dist - cueRadius - targetRadius; // khoảng hở giữa 2 mặt bi

    //        if (gap > maxGap) continue; // bi chưa lọt vào vùng

    //        if (attract && gap <= contactGap)
    //        {
    //            // Dự phòng: bi đã dính sát bi trắng mà chưa có sự kiện va chạm (VD: đã chạm từ lúc bật kỹ năng)
    //            if (bounceMode) BounceTarget(t, "đã dính sát bi trắng", false);
    //            continue; // chế độ hút-giữ cũ: ngừng hút khi dính sát
    //        }

    //        Vector3 dir = delta / dist;   // hướng từ bi cái ra bi mục tiêu
    //        if (attract) dir = -dir;      // hút = hướng ngược lại

    //        // Càng sát bi cái lực càng mạnh, ra mép vùng thì còn edgeForceFactor
    //        float k = Mathf.Clamp01(gap / maxGap);
    //        float factor = Mathf.Lerp(1f, edgeForceFactor, k);

    //        t.rb.AddForce(dir * cfg.forceFieldStrength * factor, ForceMode.Acceleration);

    //        if (affectedTotal.Add(t.rb))
    //            Debug.Log($"[BallForceFieldAbility] Bi '{t.rb.name}' vào vùng từ trường (hở bề mặt {gap:F3}, lực {cfg.forceFieldStrength * factor:F1})");
    //    }
    //}

    //// ================================
    //// 🎨 HIỂN THỊ: vòng viền + đĩa tô + sóng chạy
    //// ================================
    //private void BuildVisuals()
    //{
    //    mpb = new MaterialPropertyBlock();
    //    ringPoints = new Vector3[ringSegments];

    //    Material mat = ringMaterial;
    //    if (mat == null)
    //    {
    //        Shader sh = Shader.Find("Sprites/Default");
    //        if (sh != null) mat = new Material(sh);
    //        else Debug.LogError("[BallForceFieldAbility] Không tìm thấy shader Sprites/Default — hãy gán Ring Material trong Inspector!");
    //    }

    //    ring = CreateLine("ForceFieldRing", mat);

    //    waves.Clear();
    //    for (int i = 0; i < flowWaveCount; i++)
    //        waves.Add(CreateLine("ForceFieldWave" + i, mat));

    //    BuildFillDisc(mat);
    //    SetVisualsVisible(false, false);
    //}

    //// Vòng còn nguyên (không bị huỷ bởi script/scene khác) hay không
    //private bool VisualsValid()
    //{
    //    if (ring == null || fillObj == null || fillRenderer == null) return false;

    //    for (int i = 0; i < waves.Count; i++)
    //        if (waves[i] == null) return false;

    //    return true;
    //}

    //// Nếu vòng bị mất -> tạo lại để lần sau vẫn hiển thị
    //private void EnsureVisuals()
    //{
    //    if (VisualsValid()) return;

    //    Debug.LogWarning("[BallForceFieldAbility] Vòng hiển thị bị huỷ/mất -> TẠO LẠI");
    //    DestroyVisuals();
    //    BuildVisuals();
    //}

    //private void DestroyVisuals()
    //{
    //    if (ring != null) Destroy(ring.gameObject);
    //    ring = null;

    //    foreach (LineRenderer w in waves)
    //        if (w != null) Destroy(w.gameObject);
    //    waves.Clear();

    //    if (fillObj != null) Destroy(fillObj);
    //    fillObj = null;
    //    fillRenderer = null;

    //    if (fillMesh != null) Destroy(fillMesh);
    //    fillMesh = null;
    //}

    //private LineRenderer CreateLine(string objName, Material mat)
    //{
    //    GameObject go = new GameObject(objName);

    //    LineRenderer lr = go.AddComponent<LineRenderer>();
    //    lr.loop = true;
    //    lr.useWorldSpace = true;
    //    lr.positionCount = ringSegments;
    //    lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    //    lr.receiveShadows = false;
    //    lr.allowOcclusionWhenDynamic = false; // không bị occlusion culling loại bỏ
    //    lr.sortingOrder = 50;
    //    if (mat != null) lr.sharedMaterial = mat;
    //    lr.enabled = false;
    //    return lr;
    //}

    //// Đĩa tô: tam giác quạt bán kính 1 đơn vị, phóng theo bán kính vùng mỗi frame
    //private void BuildFillDisc(Material mat)
    //{
    //    fillObj = new GameObject("ForceFieldFill");

    //    MeshFilter mf = fillObj.AddComponent<MeshFilter>();
    //    fillRenderer = fillObj.AddComponent<MeshRenderer>();
    //    fillRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    //    fillRenderer.receiveShadows = false;
    //    fillRenderer.allowOcclusionWhenDynamic = false;
    //    fillRenderer.sortingOrder = 49;
    //    if (mat != null) fillRenderer.sharedMaterial = mat;

    //    int n = ringSegments;
    //    Vector3[] verts = new Vector3[n + 1];
    //    Vector2[] uvs = new Vector2[n + 1];
    //    Color[] cols = new Color[n + 1];
    //    int[] tris = new int[n * 3];

    //    verts[0] = Vector3.zero;
    //    uvs[0] = new Vector2(0.5f, 0.5f);
    //    cols[0] = Color.white;

    //    for (int i = 0; i < n; i++)
    //    {
    //        float a = (float)i / n * Mathf.PI * 2f;
    //        verts[i + 1] = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
    //        uvs[i + 1] = new Vector2(0.5f, 0.5f);
    //        cols[i + 1] = Color.white;

    //        tris[i * 3] = 0;
    //        tris[i * 3 + 1] = i + 1;
    //        tris[i * 3 + 2] = (i + 1) % n + 1;
    //    }

    //    fillMesh = new Mesh { name = "ForceFieldFillDisc" };
    //    fillMesh.vertices = verts;
    //    fillMesh.uv = uvs;
    //    fillMesh.colors = cols;
    //    fillMesh.triangles = tris;
    //    fillMesh.RecalculateBounds();
    //    mf.sharedMesh = fillMesh;

    //    fillObj.SetActive(false);
    //}

    //private void SetVisualsVisible(bool on, bool withWaves)
    //{
    //    if (ring != null) ring.enabled = on;

    //    for (int i = 0; i < waves.Count; i++)
    //        if (waves[i] != null) waves[i].enabled = on && withWaves && showFlowWaves;

    //    if (fillObj != null) fillObj.SetActive(on && showFillDisc);
    //}

    //private void DrawCircle(LineRenderer lr, Vector3 center, float y, float radius)
    //{
    //    if (lr == null || float.IsNaN(radius) || radius <= 0f) return;

    //    for (int i = 0; i < ringSegments; i++)
    //    {
    //        float a = (float)i / ringSegments * Mathf.PI * 2f;
    //        ringPoints[i] = new Vector3(center.x + Mathf.Cos(a) * radius, y, center.z + Mathf.Sin(a) * radius);
    //    }
    //    lr.SetPositions(ringPoints);
    //}

    //private static Color WithAlpha(Color c, float a)
    //{
    //    c.a = Mathf.Clamp01(a);
    //    return c;
    //}

    //private void SetFillColor(Color col)
    //{
    //    if (fillRenderer == null) return;

    //    fillRenderer.GetPropertyBlock(mpb);
    //    mpb.SetColor("_Color", col);
    //    mpb.SetColor("_BaseColor", col);
    //    fillRenderer.SetPropertyBlock(mpb);
    //}

    //void LateUpdate()
    //{
    //    if (dormant) return;

    //    RefreshCueBall();

    //    if (IsActive && cfg != null)
    //        UpdateActiveVisuals();
    //    else
    //        UpdatePreviewVisuals();
    //}

    //// ---- Đang hoạt động (sau khi chạm màn hình): viền + đĩa tô + sóng chạy ----
    //private void UpdateActiveVisuals()
    //{
    //    // Tự phục hồi: vòng bị huỷ -> tạo lại; bị script khác tắt -> bật lại
    //    if (!VisualsValid())
    //    {
    //        EnsureVisuals();
    //        SetVisualsVisible(true, true);
    //    }
    //    else
    //    {
    //        if (!ring.enabled) ring.enabled = true;
    //        if (showFillDisc && !fillObj.activeSelf) fillObj.SetActive(true);
    //    }

    //    if (ring == null) return;
    //    if (!GetRingAnchor(out Vector3 c, out float r, out bool unavailable)) return;

    //    float zoneRadius = r * cfg.forceFieldDiameterMultiplier;

    //    float baseY = GetRingBaseY(c, r);                // luôn là mặt bàn, không chìm theo bi cái
    //    float yRing = baseY + r * ringLiftRatio;
    //    float yFill = baseY + r * ringLiftRatio * 0.6f;  // đĩa tô thấp hơn vòng 1 chút

    //    LogDiagnostics(c, r, zoneRadius, baseY, unavailable);

    //    // Mờ dần 0.2s cuối (không mờ khi đang tạm dừng)
    //    float fade = isPaused ? 1f : Mathf.Clamp01((endTime - Time.time) / 0.2f);
    //    Color baseCol = cfg.forceFieldColor;
    //    float lineWidth = r * ringWidthRatio;

    //    // 1) Vòng viền ngoài (nhấp nháy giữa ringMinAlpha và 1)
    //    float pulse = Mathf.Lerp(ringMinAlpha, 1f, 0.5f + 0.5f * Mathf.Sin(Time.time * 10f));
    //    DrawCircle(ring, c, yRing, zoneRadius);
    //    ring.widthMultiplier = lineWidth;
    //    Color ringCol = WithAlpha(baseCol, baseCol.a * pulse * fade);
    //    ring.startColor = ringCol;
    //    ring.endColor = ringCol;

    //    // 2) Đĩa tô mờ phủ kín vùng
    //    if (showFillDisc && fillObj != null)
    //    {
    //        fillObj.transform.position = new Vector3(c.x, yFill, c.z);
    //        fillObj.transform.localScale = new Vector3(zoneRadius, 1f, zoneRadius);
    //        SetFillColor(WithAlpha(baseCol, baseCol.a * fillAlpha * fade));
    //    }

    //    // 3) Sóng chạy: Hút = từ mép vào bi trắng, Đẩy = từ bi trắng ra mép
    //    if (showFlowWaves)
    //    {
    //        bool attract = cfg.forceFieldMode == ForceFieldMode.Attract;

    //        for (int i = 0; i < waves.Count; i++)
    //        {
    //            LineRenderer w = waves[i];
    //            if (w == null) continue;
    //            if (!w.enabled) w.enabled = true;

    //            float phase = Mathf.Repeat(Time.time * flowWaveSpeed + (float)i / waves.Count, 1f);
    //            float f = attract ? 1f - phase : phase;
    //            float radius = Mathf.Lerp(r * 1.05f, zoneRadius, f);

    //            DrawCircle(w, c, yRing, radius);
    //            w.widthMultiplier = lineWidth * 0.6f;

    //            // Mờ ở 2 đầu hành trình, đậm ở giữa
    //            float a = Mathf.Sin(phase * Mathf.PI) * 0.9f;
    //            Color wc = WithAlpha(baseCol, baseCol.a * a * fade);
    //            w.startColor = wc;
    //            w.endColor = wc;
    //        }
    //    }

    //    // Kiểm tra camera có thực sự nhìn thấy vòng không (chỉ 1 lần mỗi lần kích hoạt)
    //    if (!visibilityChecked && Time.time - activateTime > 0.15f)
    //    {
    //        visibilityChecked = true;

    //        if (ring.isVisible)
    //            Debug.Log("[BallForceFieldAbility] Kiểm tra hiển thị: camera NHÌN THẤY vòng viền");
    //        else
    //            Debug.LogWarning($"[BallForceFieldAbility] Kiểm tra hiển thị: camera KHÔNG nhìn thấy vòng viền (isVisible=False) | tâm = {c} | " +
    //                             $"bán kính vùng = {zoneRadius:F3} | kiểm tra Culling Mask của camera và vị trí/độ cao của bi cái");
    //    }
    //}

    //// ---- Xem trước khi chọn bi Hút/Đẩy lúc đang ngắm (mờ, không có sóng) ----
    //// Đọc trạng thái TRỰC TIẾP từ BallInventoryManager mỗi frame (không dùng sự kiện) nên không bao giờ bị lỡ.
    //private void UpdatePreviewVisuals()
    //{
    //    if (GetPreviewBlockReason() != null)
    //    {
    //        if (previewShown)
    //        {
    //            SetVisualsVisible(false, false);
    //            previewShown = false;
    //        }
    //        return;
    //    }

    //    if (!VisualsValid()) EnsureVisuals();
    //    if (ring == null) return;
    //    if (!GetRingAnchor(out Vector3 c, out float r, out bool unavailable)) return;

    //    BallScaleConfig sel = BallInventoryManager.Instance.CurrentConfig;
    //    float zoneRadius = r * sel.forceFieldDiameterMultiplier;

    //    float baseY = GetRingBaseY(c, r);
    //    float yRing = baseY + r * ringLiftRatio;
    //    float yFill = baseY + r * ringLiftRatio * 0.6f;

    //    Color baseCol = sel.forceFieldColor;

    //    DrawCircle(ring, c, yRing, zoneRadius);
    //    ring.widthMultiplier = r * ringWidthRatio * 0.8f;
    //    Color ringCol = WithAlpha(baseCol, baseCol.a * previewAlpha);
    //    ring.startColor = ringCol;
    //    ring.endColor = ringCol;

    //    if (showFillDisc && fillObj != null)
    //    {
    //        fillObj.transform.position = new Vector3(c.x, yFill, c.z);
    //        fillObj.transform.localScale = new Vector3(zoneRadius, 1f, zoneRadius);
    //        SetFillColor(WithAlpha(baseCol, baseCol.a * fillAlpha * 0.6f));
    //    }

    //    SetVisualsVisible(true, false);

    //    if (!previewShown)
    //    {
    //        previewShown = true;
    //        Debug.Log($"[BallForceFieldAbility] Hiện vòng XEM TRƯỚC cho bi '{sel.displayName}' (chạm màn hình khi bi đang lăn để kích hoạt)");
    //    }
    //}

    //// null = được phép hiện vòng xem trước; khác null = lý do đang bị ẩn
    //private string GetPreviewBlockReason()
    //{
    //    if (!showPreviewWhenSelected) return "tuỳ chọn Show Preview When Selected đang TẮT";
    //    if (!enabled) return "hệ thống từ trường đang bị tắt";

    //    RefreshCueBall();
    //    if (cueBody == null) return "không tìm thấy bi cái (CueStickController.cueBall null)";
    //    if (!cueBody.gameObject.activeInHierarchy) return $"object bi cái '{cueBody.name}' đang bị TẮT";

    //    BallInventoryManager mgr = BallInventoryManager.Instance;
    //    if (mgr == null) return "không có BallInventoryManager";

    //    BallScaleConfig sel = mgr.CurrentConfig;
    //    if (sel == null) return "chưa có bi nào được chọn";
    //    if (!sel.enableForceField) return $"bi đang chọn '{sel.displayName}' không phải Hút/Đẩy";
    //    if (!mgr.IsUserSelection) return $"bi '{sel.displayName}' chưa được người chơi chọn (hệ thống vừa reset)";

    //    if (stick == null) stick = FindFirstObjectByType<CueStickController>();
    //    if (stick != null)
    //    {
    //        if (stick.hitPeriod) return "đang trong cú đánh (hitPeriod)";

    //        if (stick.shotState == CueStickController.ShotState.Shooting ||
    //            stick.shotState == CueStickController.ShotState.BallsMoving)
    //            return $"trạng thái cú đánh = {stick.shotState}";
    //    }

    //    return null;
    //}

    //// ================================
    //// 🧪 DEBUG
    //// ================================
    //private void LogDiagnostics(Vector3 c, float r, float zoneRadius, float baseY, bool unavailable)
    //{
    //    if (!debugDiagnostics || Time.unscaledTime < nextDiagTime) return;
    //    nextDiagTime = Time.unscaledTime + diagnosticInterval;

    //    bool cueActive = cueBody != null && cueBody.gameObject.activeInHierarchy;
    //    string vy = cueBody != null ? cueBody.linearVelocity.y.ToString("F2") : "?";
    //    string scale = cueBody != null ? cueBody.transform.lossyScale.x.ToString("F3") : "?";
    //    string layer = cueBody != null ? LayerMask.LayerToName(cueBody.gameObject.layer) : "?";

    //    Debug.Log(
    //        $"[FF-DIAG] còn={Mathf.Max(0f, endTime - Time.time):F2}s | tạmDừng={isPaused} ({pausedTotal:F2}s) | biKhôngKhảDụng={unavailable} | " +
    //        $"cueActive={cueActive} | colEnabled={(cueCol != null && cueCol.enabled)} | " +
    //        $"tâmVòng={c.ToString("F2")} | vyBi={vy} | r={r:F4} | zone={zoneRadius:F4} | scale={scale} | layer={layer} | " +
    //        $"baseY={baseY:F3} | bàn={(hasTableSurfaceY ? tableSurfaceY.ToString("F3") : "CHƯA CÓ")} | " +
    //        $"ring.enabled={(ring != null && ring.enabled)} | ring.visible={(ring != null && ring.isVisible)} | fill={(fillObj != null && fillObj.activeSelf)}");
    //}

    //// Mô tả trạng thái hiển thị (BallInventoryManager hiện lên màn hình để debug)
    //public string GetStatus()
    //{
    //    if (dormant) return "Từ trường: component CŨ trên bi cái (đang chuyển sang hệ thống riêng)";

    //    if (IsActive)
    //    {
    //        string tableY = hasTableSurfaceY ? tableSurfaceY.ToString("F3") : "?";
    //        bool seen = ring != null && ring.isVisible;
    //        return $"Từ trường: ĐANG CHẠY ({Mathf.Max(0f, endTime - Time.time):F1}s) | tạm dừng={isPaused} | mặt bàn y={tableY} | camera thấy vòng={seen}";
    //    }

    //    string reason = GetPreviewBlockReason();
    //    return reason == null ? "Vòng xem trước: HIỆN" : "Vòng xem trước: ẨN — " + reason;
    //}

    public static BallForceFieldAbility Instance { get; private set; }

    private const string SystemObjectName = "BallForceFieldSystem";

    private bool dormant;           // true = component CŨ gắn trên bi cái (sẽ tự huỷ)
    private bool settingsImported;  // hệ thống đã nhận cài đặt từ component cũ chưa

    /// <summary>true nếu đây là hệ thống riêng (không phải component cũ trên bi cái)</summary>
    public bool IsPersistentSystem => !dormant;

    public static BallForceFieldAbility GetOrCreate()
    {
        if (Instance != null) return Instance;

        GameObject go = new GameObject(SystemObjectName);
        return go.AddComponent<BallForceFieldAbility>(); // Awake sẽ gán Instance
    }

    [Tooltip("Bán kính dự phòng cho vòng hiển thị, chỉ dùng khi Collider bi cái đang tắt và không tìm thấy Renderer")]
    public float fallbackBallRadius = 0.0285f;

    [Header("Bi mục tiêu")]
    [Tooltip("Số của các bi KHÔNG bị hút/đẩy (mặc định: bi 8). Bi trắng luôn bị bỏ qua")]
    public int[] excludedBallNumbers = { 8 };

    [Tooltip("Khoảng hở (theo tỉ lệ bán kính bi cái) coi là 'đã chạm' — chỉ là DỰ PHÒNG cho trường hợp bi đã dính sát bi cái từ đầu, nên để nhỏ (0.01). " +
             "Nếu tắt 'Attract Bounce On Contact' thì đây là mức hở mà bi Hút ngừng hút")]
    public float contactGapRatio = 0.01f;

    [Tooltip("Lực ở mép vùng so với lực khi sát bi cái (0.7 = 70%). Dùng chung cho Hút và Đẩy. Đừng để quá thấp: lực quá nhỏ sẽ bị 'stopThreshold' của CueStickController triệt tiêu")]
    [Range(0f, 1f)] public float edgeForceFactor = 0.5f;

    [Header("Vòng hiển thị")]
    [Tooltip("Material cho vòng (shader Sprites/Default). Để trống sẽ tự tạo từ Sprites/Default")]
    public Material ringMaterial;
    public int ringSegments = 64;

    [Tooltip("Độ dày vòng viền theo tỉ lệ bán kính bi cái (0.25 = khá rõ)")]
    [Range(0.02f, 0.6f)] public float ringWidthRatio = 0.25f;

    [Tooltip("Nâng vòng khỏi mặt bàn (theo tỉ lệ bán kính bi cái) để tránh bị nuốt vào mặt bàn")]
    public float ringLiftRatio = 0.12f;

    [Header("Vòng hiển thị — độ rõ")]
    [Tooltip("Độ sáng thấp nhất của vòng viền khi nhấp nháy (1 = không nhấp nháy, sáng đều)")]
    [Range(0.1f, 1f)] public float ringMinAlpha = 0.65f;

    [Tooltip("Bật đĩa tô mờ phủ kín vùng ảnh hưởng")]
    public bool showFillDisc = true;

    [Tooltip("Độ đậm của đĩa tô (0.2 = mờ nhẹ)")]
    [Range(0f, 0.6f)] public float fillAlpha = 0.2f;

    [Tooltip("Bật các vòng sóng chạy: Hút = chạy VÀO bi trắng, Đẩy = chạy RA mép vùng")]
    public bool showFlowWaves = true;

    [Tooltip("Số vòng sóng chạy cùng lúc")]
    [Range(1, 4)] public int flowWaveCount = 2;

    [Tooltip("Tốc độ sóng (số lần chạy hết vùng mỗi giây)")]
    public float flowWaveSpeed = 1.5f;

    [Header("Xem trước khi chọn bi")]
    [Tooltip("Hiện vòng mờ quanh bi trắng ngay khi chọn bi Hút/Đẩy lúc đang ngắm, để biết bi đã được 'nạp'. Khi chạm màn hình kích hoạt, vòng sáng lên đầy đủ")]
    public bool showPreviewWhenSelected = true;

    [Tooltip("Độ đậm của vòng xem trước (0.45 = mờ vừa)")]
    [Range(0.05f, 1f)] public float previewAlpha = 0.45f;

    [Header("Bi cái rơi lỗ / respawn")]
    [Tooltip("Bật: khi bi cái đang ở dưới mặt bàn (rơi lỗ) hoặc đang bị tắt, đồng hồ kỹ năng TẠM DỪNG, vòng giữ nguyên trên mặt bàn. " +
             "Bi cái về lại bàn thì kỹ năng chạy tiếp. Tắt: đồng hồ vẫn chạy bình thường (kỹ năng có thể hết giờ trong lúc bi rơi)")]
    public bool pauseTimerWhenBallPotted = true;

    [Tooltip("Tổng thời gian tạm dừng tối đa mỗi lần kích hoạt (giây). Hết mức này mà bi cái chưa về bàn thì kỹ năng tắt, tránh kẹt vô hạn")]
    public float maxPausedSeconds = 3f;

    [Header("Độ cao vòng (so với mặt bàn)")]
    [Tooltip("Nâng vòng thêm một khoảng tuyệt đối (mét) so với mặt bàn, cộng với Ring Lift Ratio. Nếu vòng bị chìm dưới mặt nỉ hãy tăng dần (0.004 -> 0.01 -> 0.02)")]
    public float ringHeightOffset = 0.004f;

    [Tooltip("Bật: không tự dò mặt bàn, dùng đúng giá trị Manual Table Y bên dưới (chắc chắn nhất nếu tự dò vẫn sai)")]
    public bool useManualTableY = false;

    [Tooltip("Độ cao Y của mặt bàn (mét) = đáy bi cái khi nằm yên trên bàn = (Y tâm bi) - (bán kính bi). Xem trong log [FF-DIAG] / 'Ghi nhớ độ cao mặt bàn'")]
    public float manualTableY = 0f;

    [Header("Lực hút / đẩy — tinh chỉnh")]
    [Tooltip("Nhân thêm vào lực của config (1 = giữ nguyên). Tăng khi thấy hút/đẩy yếu mà chưa muốn sửa asset BallScaleConfig")]
    public float forceMultiplier = 1f;

    [Tooltip("Bật: gia tốc không bao giờ thấp hơn mức tối thiểu để bi mục tiêu không bị 'stopThreshold' của CueStickController triệt tiêu (bi chậm hơn ngưỡng đó bị ép về 0 mỗi frame)")]
    public bool overcomeStopThreshold = true;

    [Tooltip("Hệ số an toàn so với stopThreshold (1.5 = vượt ngưỡng 50%)")]
    public float stopThresholdSafety = 1.5f;

    [Header("Debug")]
    [Tooltip("In log [FF-DIAG] định kỳ khi từ trường đang chạy (trạng thái vòng, bi cái, độ cao mặt bàn). Tắt khi phát hành")]
    public bool debugDiagnostics = true;

    [Tooltip("Chu kỳ in log [FF-DIAG] (giây)")]
    public float diagnosticInterval = 0.15f;

    public bool IsActive { get; private set; }

    private class TargetState
    {
        public Rigidbody rb;
        public Collider col;
        public bool done; // đã được hút tới + va chạm + bật ra -> không hút nữa

        // Chỉ để debug log [FF-PULL]
        public bool inZone;
        public float enterTime;
        public float enterSpeed;
        public float peakSpeed;
    }

    private BallScaleConfig cfg;   // config đang hoạt động (sau khi chạm kích hoạt)
    private CueStickController stick;
    private float endTime;
    private float activateTime;
    private float nextFindTime;
    private float nextDiagTime;
    private bool visibilityChecked;
    private bool previewShown;

    // Tạm dừng khi bi cái rơi lỗ
    private bool isPaused;
    private float pausedTotal;

    // Bi cái HIỆN TẠI (lấy từ CueStickController.cueBall mỗi frame)
    private Rigidbody cueBody;
    private Collider cueCol;
    private Vector3 cueVelocityBeforeStep; // vận tốc bi cái ngay TRƯỚC bước vật lý hiện tại (để giữ đường đi sau va chạm)

    // Độ cao mặt bàn + vị trí cuối của bi cái khi còn trên bàn
    private float tableSurfaceY;
    private bool hasTableSurfaceY;
    private bool wasUnderTable;
    private bool hasLastGeometry;
    private Vector3 lastCenter;
    private float lastRadius;

    // Hiển thị
    private LineRenderer ring;
    private readonly List<LineRenderer> waves = new List<LineRenderer>();
    private GameObject fillObj;
    private MeshRenderer fillRenderer;
    private Mesh fillMesh;
    private MaterialPropertyBlock mpb;
    private Vector3[] ringPoints;

    // Bi mục tiêu
    private readonly List<TargetState> targets = new List<TargetState>();
    private readonly Dictionary<Rigidbody, TargetState> targetLookup = new Dictionary<Rigidbody, TargetState>();
    private readonly HashSet<Rigidbody> affectedTotal = new HashSet<Rigidbody>();
    private int bouncedCount;

    // ================================
    // 🔧 VÒNG ĐỜI
    // ================================
    void Awake()
    {
        // Component KIỂU CŨ gắn trên bi cái -> chuyển sang hệ thống riêng (không phụ thuộc vòng đời bi cái)
        if (GetComponent<CueBallController>() != null)
        {
            dormant = true;

            BallForceFieldAbility system = GetOrCreate();
            if (!system.settingsImported)
            {
                system.CopySettingsFrom(this); // giữ nguyên cài đặt bạn đã chỉnh trong Inspector
                system.settingsImported = true;
            }

            Debug.Log($"[BallForceFieldAbility] Component trên bi cái '{name}' là kiểu CŨ -> chuyển sang hệ thống riêng '{SystemObjectName}' (giữ nguyên cài đặt). Component này tự huỷ. " +
                      "(Nên gỡ component này khỏi prefab bi cái)");
            Destroy(this);
            return;
        }

        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"[BallForceFieldAbility] Đã có hệ thống từ trường '{Instance.name}' -> huỷ bản trùng '{name}'");
            Destroy(gameObject); // đã có hệ thống rồi
            return;
        }

        Instance = this;
        lastRadius = fallbackBallRadius;
        BuildVisuals();

        Debug.Log($"[BallForceFieldAbility] KHỞI TẠO hệ thống từ trường riêng '{name}' (instanceID {GetInstanceID()}) — không phụ thuộc vòng đời của bi cái");
    }

    void Start()
    {
        if (dormant) return;
        stick = FindFirstObjectByType<CueStickController>();
    }

    void OnDisable()
    {
        if (dormant) return;

        StopInternal("hệ thống từ trường bị tắt");
        previewShown = false;
        SetVisualsVisible(false, false);
    }

    void OnEnable()
    {
        if (dormant) return;

        previewShown = false;
        if (ring == null && Instance == this) EnsureVisuals();
    }

    void OnDestroy()
    {
        if (dormant) return;

        if (Instance == this) Instance = null;
        DestroyVisuals();
    }

    // Nhận cài đặt từ component cũ trên bi cái
    private void CopySettingsFrom(BallForceFieldAbility other)
    {
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(other), this);

        // Hình dạng vòng có thể đã đổi (số đoạn, số sóng...) -> dựng lại
        DestroyVisuals();
        BuildVisuals();
    }

    // ================================
    // 🎱 BI CÁI HIỆN TẠI
    // ================================
    // Luôn lấy bi cái theo CueStickController.cueBall (game dùng mỗi frame nên luôn đúng, kể cả sau khi bi rơi lỗ / được tạo lại)
    private void RefreshCueBall()
    {
        if (stick == null) stick = FindFirstObjectByType<CueStickController>();

        Rigidbody current = stick != null ? stick.cueBall : null;

        // Dự phòng: tự tìm bi cái đang bật (giới hạn 2 lần/giây để không tốn)
        if (current == null && Time.unscaledTime >= nextFindTime)
        {
            nextFindTime = Time.unscaledTime + 0.5f;

            CueBallController cbc = FindFirstObjectByType<CueBallController>();
            if (cbc != null) current = cbc.GetComponent<Rigidbody>();
        }

        if (current != cueBody)
        {
            cueBody = current;
            cueCol = current != null ? current.GetComponent<Collider>() : null;

            if (current != null)
                Debug.Log($"[BallForceFieldAbility] Bi cái hiện tại: '{current.name}' (instanceID {current.GetInstanceID()})");
            else
                Debug.Log("[BallForceFieldAbility] Chưa có bi cái (CueStickController.cueBall null)");
        }
    }

    // Tâm + bán kính bi cái dùng cho vòng và lực. Có dự phòng nếu Collider đang tắt (bounds sẽ bằng 0)
    private bool GetCueGeometry(out Vector3 center, out float radius)
    {
        center = Vector3.zero;
        radius = 0f;

        if (cueBody == null) return false;

        center = cueBody.transform.position;

        if (cueCol != null && cueCol.enabled && cueCol.gameObject.activeInHierarchy)
        {
            center = cueCol.bounds.center;
            radius = cueCol.bounds.extents.x;
        }

        if (radius < 0.0001f)
        {
            Renderer rend = cueBody.GetComponentInChildren<Renderer>();
            if (rend != null && rend.bounds.extents.x > 0.0001f)
            {
                center = rend.bounds.center;
                radius = rend.bounds.extents.x;
            }
            else
            {
                radius = fallbackBallRadius;
            }
        }

        return true;
    }

    // ================================
    // 📏 ĐỘ CAO MẶT BÀN + NEO VÒNG
    // ================================
    // Ghi nhớ độ cao mặt bàn khi bi nằm yên trên bàn -> vòng luôn vẽ ở độ cao này, không chìm theo bi cái khi rơi lỗ
    private void TrackTableHeight(Vector3 center, float radius)
    {
        // 1) Giá trị nhập tay (chắc chắn nhất)
        if (useManualTableY)
        {
            if (!hasTableSurfaceY || Mathf.Abs(tableSurfaceY - manualTableY) > 0.00001f)
            {
                tableSurfaceY = manualTableY;
                hasTableSurfaceY = true;
                Debug.Log($"[BallForceFieldAbility] Dùng độ cao mặt bàn NHẬP TAY y = {tableSurfaceY:F4}");
            }
            return;
        }

        // 2) Tự dò theo các bi mục tiêu đang nằm yên (luôn nằm trên mặt bàn) — tự sửa nếu từng ghi nhớ sai
        if (ScanTableHeightFromTargets()) return;

        // 3) Dự phòng: dùng bi cái khi nằm yên trên bàn
        if (cueBody == null || !cueBody.gameObject.activeInHierarchy) return;

        float bottom = center.y - radius;
        bool resting = !cueBody.isKinematic && Mathf.Abs(cueBody.linearVelocity.y) < 0.05f;

        if (!hasTableSurfaceY)
        {
            if (resting)
            {
                tableSurfaceY = bottom;
                hasTableSurfaceY = true;
                Debug.Log($"[BallForceFieldAbility] Ghi nhớ độ cao mặt bàn y = {tableSurfaceY:F4} (từ bi cái)");
            }
            else
            {
                TryTableHeightFromTargets();
            }
            return;
        }

        // Chỉ tinh chỉnh khi bi đang nằm gần mặt bàn (không cập nhật khi bi đang ở dưới lỗ)
        if (resting && Mathf.Abs(bottom - tableSurfaceY) < radius)
            tableSurfaceY = bottom;
    }

    private readonly List<float> tableSamples = new List<float>();
    private float nextTableScanTime;
    private bool lastTableScanOk;

    // Dò mặt bàn = giá trị giữa (median) của đáy các bi mục tiêu đang nằm yên. Quét 4 lần/giây.
    private bool ScanTableHeightFromTargets()
    {
        if (stick == null || stick.balls == null) return false;

        if (hasTableSurfaceY && Time.unscaledTime < nextTableScanTime) return lastTableScanOk;
        nextTableScanTime = Time.unscaledTime + 0.25f;

        tableSamples.Clear();

        foreach (Rigidbody rb in stick.balls)
        {
            if (rb == null || rb == cueBody || !rb.gameObject.activeInHierarchy || rb.isKinematic) continue;
            if (rb.linearVelocity.sqrMagnitude > 0.01f) continue; // chỉ lấy bi đang nằm yên

            Collider col = rb.GetComponent<Collider>();
            if (col == null || !col.enabled) continue;

            tableSamples.Add(col.bounds.min.y);
        }

        lastTableScanOk = tableSamples.Count > 0;
        if (!lastTableScanOk) return false;

        tableSamples.Sort();
        float median = tableSamples[tableSamples.Count / 2];

        if (!hasTableSurfaceY || Mathf.Abs(median - tableSurfaceY) > 0.001f)
        {
            Debug.Log($"[BallForceFieldAbility] Cập nhật độ cao mặt bàn y = {(hasTableSurfaceY ? tableSurfaceY.ToString("F4") : "(chưa có)")} -> {median:F4} (từ {tableSamples.Count} bi mục tiêu đang nằm yên)");
            tableSurfaceY = median;
            hasTableSurfaceY = true;
        }

        return true;
    }

    // Dự phòng: lấy độ cao mặt bàn từ 1 bi mục tiêu đang nằm yên trên bàn
    private void TryTableHeightFromTargets()
    {
        if (stick == null || stick.balls == null) return;

        foreach (Rigidbody rb in stick.balls)
        {
            if (rb == null || rb == cueBody || !rb.gameObject.activeInHierarchy || rb.isKinematic) continue;
            if (Mathf.Abs(rb.linearVelocity.y) > 0.05f) continue;

            Collider col = rb.GetComponent<Collider>();
            if (col == null || !col.enabled) continue;

            tableSurfaceY = col.bounds.min.y;
            hasTableSurfaceY = true;
            Debug.Log($"[BallForceFieldAbility] Ghi nhớ độ cao mặt bàn y = {tableSurfaceY:F4} (từ bi '{rb.name}')");
            return;
        }
    }

    private bool IsUnderTable(Vector3 center, float radius)
    {
        if (!hasTableSurfaceY) return false;
        return (center.y - radius) < tableSurfaceY - radius * 0.5f;
    }

    private float GetRingBaseY(Vector3 center, float radius)
    {
        return (hasTableSurfaceY ? tableSurfaceY : center.y - radius) + ringHeightOffset;
    }

    // Vị trí + bán kính dùng để vẽ vòng.
    // Bi cái còn trên bàn -> theo bi. Bi cái rơi lỗ / bị tắt -> giữ vị trí cuối trên bàn.
    // unavailable = true khi đang dùng vị trí cũ (bi rơi lỗ / bị tắt)
    private bool GetRingAnchor(out Vector3 center, out float radius, out bool unavailable)
    {
        unavailable = false;
        center = lastCenter;
        radius = lastRadius;

        Vector3 c = Vector3.zero;
        float r = 0f;
        bool live = cueBody != null && cueBody.gameObject.activeInHierarchy && GetCueGeometry(out c, out r);

        if (live)
        {
            TrackTableHeight(c, r);

            bool under = IsUnderTable(c, r);
            if (under != wasUnderTable)
            {
                wasUnderTable = under;
                Debug.Log(under
                    ? $"[BallForceFieldAbility] Bi cái đang DƯỚI mặt bàn (đáy bi y = {c.y - r:F3}, mặt bàn y = {tableSurfaceY:F3}) -> vòng giữ nguyên trên mặt bàn tại vị trí cuối"
                    : $"[BallForceFieldAbility] Bi cái đã TRỞ LẠI mặt bàn -> vòng chạy theo bi | đáy bi y = {c.y - r:F4} | mặt bàn y = {tableSurfaceY:F4} | vòng y = {GetRingBaseY(c, r):F4}");
            }

            if (!under)
            {
                lastCenter = c;
                lastRadius = r;
                hasLastGeometry = true;
                center = c;
                radius = r;
                return true;
            }

            unavailable = true;
            return hasLastGeometry;
        }

        unavailable = true;
        return hasLastGeometry;
    }

    // ================================
    // ⚡ KÍCH HOẠT (gọi từ CueBallController.ActivateAbility)
    // ================================
    public void Activate(BallScaleConfig config, List<Rigidbody> balls)
    {
        if (dormant) return;

        if (config == null || !config.enableForceField)
        {
            Debug.LogWarning("[BallForceFieldAbility] Activate bị gọi nhưng config không bật Enable Force Field");
            return;
        }

        RefreshCueBall();

        if (cueBody == null)
        {
            Debug.LogError("[BallForceFieldAbility] Không thể kích hoạt: không tìm thấy bi cái (CueStickController.cueBall null)");
            return;
        }

        StopInternal("kích hoạt lại");

        cfg = config;
        BuildTargets(balls);

        endTime = Time.time + cfg.forceFieldDuration;
        activateTime = Time.time;
        visibilityChecked = false;
        IsActive = true;
        previewShown = false;
        isPaused = false;
        pausedTotal = 0f;
        wasUnderTable = false;
        affectedTotal.Clear();
        bouncedCount = 0;
        cueVelocityBeforeStep = cueBody.linearVelocity;

        EnsureVisuals();          // vòng bị huỷ thì tạo lại
        SetVisualsVisible(true, true);

        GetRingAnchor(out Vector3 c, out float r, out bool unavailable);

        string bounceInfo = (cfg.forceFieldMode == ForceFieldMode.Attract && cfg.attractBounceOnContact)
            ? $" | HÚT-VA CHẠM-BẬT RA (tốc độ bật tối thiểu {cfg.attractBounceSpeed})"
            : "";

        Debug.Log($"[BallForceFieldAbility] BẬT từ trường {cfg.forceFieldMode} '{cfg.displayName}' | {cfg.forceFieldDuration}s | " +
                  $"đường kính bi cái = {r * 2f:F3} -> đường kính vùng = {r * 2f * cfg.forceFieldDiameterMultiplier:F3} | " +
                  $"lực = {cfg.forceFieldStrength} (mép = {cfg.forceFieldStrength * edgeForceFactor:F1}) | {targets.Count} bi mục tiêu hợp lệ{bounceInfo}");

        Debug.Log($"[BallForceFieldAbility] Vòng hiển thị: viền={(ring != null && ring.enabled)}, đĩa tô={(fillObj != null && fillObj.activeSelf)}, " +
                  $"sóng={waves.Count} | bi cái '{cueBody.name}' tại {c} | bán kính bi = {r:F3} | mặt bàn y = {(hasTableSurfaceY ? tableSurfaceY.ToString("F3") : "CHƯA CÓ")} | " +
                  $"tạm dừng khi rơi lỗ = {pauseTimerWhenBallPotted} (tối đa {maxPausedSeconds}s)");
    }

    // Gọi từ CueBallController.ApplyScaleConfig (đổi bi / reset sau cú đánh)
    public void Stop()
    {
        if (dormant) return;
        StopInternal("bị dừng từ CueBallController");
    }

    private void StopInternal(string why)
    {
        if (!IsActive) return;

        IsActive = false;
        isPaused = false;

        for (int i = 0; i < targets.Count; i++)
            if (targets[i].inZone) LogZoneExit(targets[i], "kỹ năng kết thúc khi còn trong vùng");

        targets.Clear();
        targetLookup.Clear();
        SetVisualsVisible(false, false);

        Debug.Log($"[BallForceFieldAbility] TẮT từ trường ({why}) — đã tác động {affectedTotal.Count} bi, bật ra sau va chạm {bouncedCount} bi | tổng thời gian tạm dừng {pausedTotal:F2}s");
    }

    // Lập danh sách bi mục tiêu từ CueStickController.balls (bỏ bi trắng + bi bị loại trừ như bi 8)
    private void BuildTargets(List<Rigidbody> balls)
    {
        targets.Clear();
        targetLookup.Clear();

        if (balls == null)
        {
            Debug.LogWarning("[BallForceFieldAbility] Danh sách bi (CueStickController.balls) null -> không có bi nào bị tác động (vòng vẫn hiển thị)");
            return;
        }

        foreach (Rigidbody rb in balls)
        {
            if (rb == null || rb == cueBody) continue;
            if (!rb.gameObject.activeInHierarchy) continue;

            BallNo no = rb.GetComponent<BallNo>();
            if (no != null)
            {
                if (no.isCueBall) continue;

                if (IsExcluded(no.ballNumber))
                {
                    Debug.Log($"[BallForceFieldAbility] Bỏ qua bi số {no.ballNumber} (nằm trong danh sách loại trừ)");
                    continue;
                }
            }

            Collider col = rb.GetComponent<Collider>();
            if (col == null) continue;

            TargetState st = new TargetState { rb = rb, col = col, done = false };
            targets.Add(st);
            targetLookup[rb] = st;
        }
    }

    private bool IsExcluded(int ballNumber)
    {
        if (excludedBallNumbers == null) return false;

        for (int i = 0; i < excludedBallNumbers.Length; i++)
            if (excludedBallNumbers[i] == ballNumber) return true;

        return false;
    }

    // ================================
    // 💥 VA CHẠM THẬT GIỮA BI TRẮNG VÀ BI MỤC TIÊU (chỉ cho chế độ Hút)
    // Gọi từ CueBallController.OnCollisionEnter
    // ================================
    public void NotifyCueBallCollision(Collision collision)
    {
        if (dormant || !IsActive || cfg == null) return;
        if (cfg.forceFieldMode != ForceFieldMode.Attract || !cfg.attractBounceOnContact) return;

        Rigidbody other = collision.rigidbody;
        if (other == null) return;

        if (targetLookup.TryGetValue(other, out TargetState st) && !st.done)
            BounceTarget(st, "va chạm thật với bi trắng", true);
    }

    // Bi mục tiêu bị bật ra khỏi bi trắng, đánh dấu đã xong (không bị hút lại)
    private void BounceTarget(TargetState st, string how, bool fromRealCollision)
    {
        st.done = true;
        if (st.inZone) LogZoneExit(st, how);

        if (st.rb == null || st.col == null || cueBody == null) return;

        GetCueGeometry(out Vector3 cueCenter, out float _);

        Vector3 away = st.col.bounds.center - cueCenter;
        away.y = 0f;
        away = away.sqrMagnitude > 0.000001f ? away.normalized : Vector3.right;

        // (a) Giữ đường đi bi trắng: trả vận tốc bi trắng về giá trị TRƯỚC va chạm (không bị lệch/cong bởi cú va)
        bool keptCue = false;
        Vector3 cueVel = cueBody.linearVelocity;

        if (fromRealCollision && cfg.attractKeepCuePath)
        {
            cueBody.linearVelocity = cueVelocityBeforeStep;
            cueVel = cueVelocityBeforeStep;
            keptCue = true;
        }

        // (b) Bật ra TƯƠNG ĐỐI so với bi trắng: giữ nguyên kết quả vật lý, chỉ bổ sung nếu bi chưa rời đủ nhanh
        Vector3 v = st.rb.linearVelocity;
        Vector3 rel = v - cueVel;
        rel.y = 0f;
        float relAlong = Vector3.Dot(rel, away);

        if (relAlong < cfg.attractBounceSpeed)
            v += away * (cfg.attractBounceSpeed - relAlong);

        st.rb.linearVelocity = v;
        bouncedCount++;

        Debug.Log($"[BallForceFieldAbility] Bi '{st.rb.name}' đã được hút tới ({how}) -> BẬT RA: tốc độ tương đối tối thiểu {cfg.attractBounceSpeed} " +
                  $"(trước đó {relAlong:F2}) | giữ đường đi bi trắng = {keptCue} | không bị hút lại");
    }

    // ================================
    // 🧲 LỰC HÚT / ĐẨY (mỗi bước vật lý)
    // ================================
    // 🧪 Log tổng kết mỗi lần 1 bi mục tiêu rời vùng: ở trong vùng bao lâu, tốc độ tăng được bao nhiêu
    private void LogZoneExit(TargetState st, string why)
    {
        st.inZone = false;
        if (!debugDiagnostics || st.rb == null) return;

        float inside = Time.time - st.enterTime;
        Debug.Log($"[FF-PULL] Bi '{st.rb.name}' {why}: ở trong vùng {inside:F2}s ({inside / Mathf.Max(Time.fixedDeltaTime, 0.0001f):F0} bước vật lý) | " +
                  $"tốc độ lúc vào {st.enterSpeed:F2} -> đỉnh {st.peakSpeed:F2} m/s | done={st.done}");
    }

    void FixedUpdate()
    {
        if (dormant || !IsActive) return;

        RefreshCueBall();

        if (cfg == null || cueBody == null)
        {
            StopInternal("mất config hoặc bi cái (null)");
            return;
        }

        bool live = cueBody.gameObject.activeInHierarchy;
        Vector3 center = lastCenter;
        float cueRadius = lastRadius;
        bool underTable = false;

        if (live)
        {
            GetCueGeometry(out center, out cueRadius);
            TrackTableHeight(center, cueRadius);
            underTable = IsUnderTable(center, cueRadius);
        }

        bool unavailable = !live || underTable;

        // ---- Bi cái đang rơi lỗ / bị tắt / chờ respawn ----
        if (unavailable)
        {
            if (pauseTimerWhenBallPotted)
            {
                if (pausedTotal >= maxPausedSeconds)
                {
                    StopInternal($"bi cái không về bàn sau {maxPausedSeconds}s");
                    return;
                }

                endTime += Time.fixedDeltaTime;
                pausedTotal += Time.fixedDeltaTime;

                if (!isPaused)
                {
                    isPaused = true;
                    Debug.Log($"[BallForceFieldAbility] TẠM DỪNG kỹ năng: bi cái {(live ? "đang dưới mặt bàn (rơi lỗ)" : "đang bị tắt")} | còn {Mathf.Max(0f, endTime - Time.time):F2}s");
                }
                return;
            }

            // Không tạm dừng: đồng hồ vẫn chạy
            if (!live)
            {
                StopInternal("bi cái bị tắt (không bật tạm dừng)");
                return;
            }

            if (Time.time >= endTime)
            {
                StopInternal("hết thời gian (bi cái đang rơi lỗ)");
                return;
            }

            return; // bi dưới bàn: không tác dụng lực
        }

        if (isPaused)
        {
            isPaused = false;
            Debug.Log($"[BallForceFieldAbility] TIẾP TỤC kỹ năng: bi cái đã về mặt bàn | còn {Mathf.Max(0f, endTime - Time.time):F2}s | đã tạm dừng {pausedTotal:F2}s");
        }

        if (Time.time >= endTime)
        {
            StopInternal("hết thời gian");
            return;
        }

        // Ghi lại vận tốc bi cái TRƯỚC bước vật lý này (dùng để giữ đường đi bi cái sau va chạm)
        cueVelocityBeforeStep = cueBody.linearVelocity;

        // Đường kính vùng = multiplier × đường kính bi cái  =>  bán kính vùng = multiplier × bán kính bi cái
        float zoneRadius = cueRadius * cfg.forceFieldDiameterMultiplier;
        float maxGap = Mathf.Max(zoneRadius - cueRadius, 0.0001f); // khoảng hở bề mặt tối đa còn nằm trong vùng
        float contactGap = cueRadius * contactGapRatio;
        bool attract = cfg.forceFieldMode == ForceFieldMode.Attract;
        bool bounceMode = attract && cfg.attractBounceOnContact;

        for (int i = 0; i < targets.Count; i++)
        {
            TargetState t = targets[i];

            if (t.done) continue; // đã hút + bật ra rồi -> thả tự do

            // Bi đã rơi lỗ / bị huỷ / bị tắt -> bỏ qua
            if (t.rb == null || t.col == null || !t.rb.gameObject.activeInHierarchy || t.rb.isKinematic) continue;

            // Chỉ tính trên mặt phẳng bàn (XZ)
            Vector3 delta = t.col.bounds.center - center;
            delta.y = 0f;
            float dist = delta.magnitude;
            if (dist < 0.0001f) continue;

            float targetRadius = t.col.bounds.extents.x;
            float gap = dist - cueRadius - targetRadius; // khoảng hở giữa 2 mặt bi

            if (gap > maxGap)
            {
                if (t.inZone) LogZoneExit(t, "ra khỏi vùng");
                continue; // bi chưa lọt vào vùng
            }

            if (attract && gap <= contactGap)
            {
                // Dự phòng: bi đã dính sát bi trắng mà chưa có sự kiện va chạm (VD: đã chạm từ lúc bật kỹ năng)
                if (bounceMode) BounceTarget(t, "đã dính sát bi trắng", false);
                continue; // chế độ hút-giữ cũ: ngừng hút khi dính sát
            }

            Vector3 dir = delta / dist;   // hướng từ bi cái ra bi mục tiêu
            if (attract) dir = -dir;      // hút = hướng ngược lại

            // Càng sát bi cái lực càng mạnh, ra mép vùng thì còn edgeForceFactor
            float k = Mathf.Clamp01(gap / maxGap);
            float factor = Mathf.Lerp(1f, edgeForceFactor, k);

            // Gia tốc áp dụng = lực config × hệ số nhân, không thấp hơn mức cần để vượt 'stopThreshold'
            float accel = cfg.forceFieldStrength * factor * forceMultiplier;
            bool clamped = false;

            if (overcomeStopThreshold && stick != null)
            {
                float minAccel = stick.stopThreshold * stopThresholdSafety / Time.fixedDeltaTime;
                if (accel < minAccel)
                {
                    accel = minAccel;
                    clamped = true;
                }
            }

            t.rb.AddForce(dir * accel, ForceMode.Acceleration);

            if (!t.inZone)
            {
                t.inZone = true;
                t.enterTime = Time.time;
                t.enterSpeed = t.rb.linearVelocity.magnitude;
                t.peakSpeed = t.enterSpeed;
            }
            else
            {
                t.peakSpeed = Mathf.Max(t.peakSpeed, t.rb.linearVelocity.magnitude);
            }

            if (affectedTotal.Add(t.rb))
                Debug.Log($"[BallForceFieldAbility] Bi '{t.rb.name}' vào vùng từ trường (hở bề mặt {gap:F3}, gia tốc áp dụng {accel:F1} m/s², " +
                          $"lực theo config {cfg.forceFieldStrength * factor:F1}{(clamped ? " — ĐÃ NÂNG LÊN mức tối thiểu để vượt stopThreshold" : "")})");
        }
    }

    // ================================
    // 🎨 HIỂN THỊ: vòng viền + đĩa tô + sóng chạy
    // ================================
    private void BuildVisuals()
    {
        mpb = new MaterialPropertyBlock();
        ringPoints = new Vector3[ringSegments];

        Material mat = ringMaterial;
        if (mat == null)
        {
            Shader sh = Shader.Find("Sprites/Default");
            if (sh != null) mat = new Material(sh);
            else Debug.LogError("[BallForceFieldAbility] Không tìm thấy shader Sprites/Default — hãy gán Ring Material trong Inspector!");
        }

        ring = CreateLine("ForceFieldRing", mat);

        waves.Clear();
        for (int i = 0; i < flowWaveCount; i++)
            waves.Add(CreateLine("ForceFieldWave" + i, mat));

        BuildFillDisc(mat);
        SetVisualsVisible(false, false);
    }

    // Vòng còn nguyên (không bị huỷ bởi script/scene khác) hay không
    private bool VisualsValid()
    {
        if (ring == null || fillObj == null || fillRenderer == null) return false;

        for (int i = 0; i < waves.Count; i++)
            if (waves[i] == null) return false;

        return true;
    }

    // Nếu vòng bị mất -> tạo lại để lần sau vẫn hiển thị
    private void EnsureVisuals()
    {
        if (VisualsValid()) return;

        Debug.LogWarning("[BallForceFieldAbility] Vòng hiển thị bị huỷ/mất -> TẠO LẠI");
        DestroyVisuals();
        BuildVisuals();
    }

    private void DestroyVisuals()
    {
        if (ring != null) Destroy(ring.gameObject);
        ring = null;

        foreach (LineRenderer w in waves)
            if (w != null) Destroy(w.gameObject);
        waves.Clear();

        if (fillObj != null) Destroy(fillObj);
        fillObj = null;
        fillRenderer = null;

        if (fillMesh != null) Destroy(fillMesh);
        fillMesh = null;
    }

    private LineRenderer CreateLine(string objName, Material mat)
    {
        GameObject go = new GameObject(objName);

        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.loop = true;
        lr.useWorldSpace = true;
        lr.positionCount = ringSegments;
        lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lr.receiveShadows = false;
        lr.allowOcclusionWhenDynamic = false; // không bị occlusion culling loại bỏ
        lr.sortingOrder = 50;
        if (mat != null) lr.sharedMaterial = mat;
        lr.enabled = false;
        return lr;
    }

    // Đĩa tô: tam giác quạt bán kính 1 đơn vị, phóng theo bán kính vùng mỗi frame
    private void BuildFillDisc(Material mat)
    {
        fillObj = new GameObject("ForceFieldFill");

        MeshFilter mf = fillObj.AddComponent<MeshFilter>();
        fillRenderer = fillObj.AddComponent<MeshRenderer>();
        fillRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        fillRenderer.receiveShadows = false;
        fillRenderer.allowOcclusionWhenDynamic = false;
        fillRenderer.sortingOrder = 49;
        if (mat != null) fillRenderer.sharedMaterial = mat;

        int n = ringSegments;
        Vector3[] verts = new Vector3[n + 1];
        Vector2[] uvs = new Vector2[n + 1];
        Color[] cols = new Color[n + 1];
        int[] tris = new int[n * 3];

        verts[0] = Vector3.zero;
        uvs[0] = new Vector2(0.5f, 0.5f);
        cols[0] = Color.white;

        for (int i = 0; i < n; i++)
        {
            float a = (float)i / n * Mathf.PI * 2f;
            verts[i + 1] = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            uvs[i + 1] = new Vector2(0.5f, 0.5f);
            cols[i + 1] = Color.white;

            tris[i * 3] = 0;
            tris[i * 3 + 1] = i + 1;
            tris[i * 3 + 2] = (i + 1) % n + 1;
        }

        fillMesh = new Mesh { name = "ForceFieldFillDisc" };
        fillMesh.vertices = verts;
        fillMesh.uv = uvs;
        fillMesh.colors = cols;
        fillMesh.triangles = tris;
        fillMesh.RecalculateBounds();
        mf.sharedMesh = fillMesh;

        fillObj.SetActive(false);
    }

    private void SetVisualsVisible(bool on, bool withWaves)
    {
        if (ring != null) ring.enabled = on;

        for (int i = 0; i < waves.Count; i++)
            if (waves[i] != null) waves[i].enabled = on && withWaves && showFlowWaves;

        if (fillObj != null) fillObj.SetActive(on && showFillDisc);
    }

    private void DrawCircle(LineRenderer lr, Vector3 center, float y, float radius)
    {
        if (lr == null || float.IsNaN(radius) || radius <= 0f) return;

        for (int i = 0; i < ringSegments; i++)
        {
            float a = (float)i / ringSegments * Mathf.PI * 2f;
            ringPoints[i] = new Vector3(center.x + Mathf.Cos(a) * radius, y, center.z + Mathf.Sin(a) * radius);
        }
        lr.SetPositions(ringPoints);
    }

    private static Color WithAlpha(Color c, float a)
    {
        c.a = Mathf.Clamp01(a);
        return c;
    }

    private void SetFillColor(Color col)
    {
        if (fillRenderer == null) return;

        fillRenderer.GetPropertyBlock(mpb);
        mpb.SetColor("_Color", col);
        mpb.SetColor("_BaseColor", col);
        fillRenderer.SetPropertyBlock(mpb);
    }

    void LateUpdate()
    {
        if (dormant) return;

        RefreshCueBall();

        if (IsActive && cfg != null)
            UpdateActiveVisuals();
        else
            UpdatePreviewVisuals();
    }

    // ---- Đang hoạt động (sau khi chạm màn hình): viền + đĩa tô + sóng chạy ----
    private void UpdateActiveVisuals()
    {
        // Tự phục hồi: vòng bị huỷ -> tạo lại; bị script khác tắt -> bật lại
        if (!VisualsValid())
        {
            EnsureVisuals();
            SetVisualsVisible(true, true);
        }
        else
        {
            if (!ring.enabled) ring.enabled = true;
            if (showFillDisc && !fillObj.activeSelf) fillObj.SetActive(true);
        }

        if (ring == null) return;
        if (!GetRingAnchor(out Vector3 c, out float r, out bool unavailable)) return;

        float zoneRadius = r * cfg.forceFieldDiameterMultiplier;

        float baseY = GetRingBaseY(c, r);                // luôn là mặt bàn, không chìm theo bi cái
        float yRing = baseY + r * ringLiftRatio;
        float yFill = baseY + r * ringLiftRatio * 0.6f;  // đĩa tô thấp hơn vòng 1 chút

        LogDiagnostics(c, r, zoneRadius, baseY, unavailable);

        // Mờ dần 0.2s cuối (không mờ khi đang tạm dừng)
        float fade = isPaused ? 1f : Mathf.Clamp01((endTime - Time.time) / 0.2f);
        Color baseCol = cfg.forceFieldColor;
        float lineWidth = r * ringWidthRatio;

        // 1) Vòng viền ngoài (nhấp nháy giữa ringMinAlpha và 1)
        float pulse = Mathf.Lerp(ringMinAlpha, 1f, 0.5f + 0.5f * Mathf.Sin(Time.time * 10f));
        DrawCircle(ring, c, yRing, zoneRadius);
        ring.widthMultiplier = lineWidth;
        Color ringCol = WithAlpha(baseCol, baseCol.a * pulse * fade);
        ring.startColor = ringCol;
        ring.endColor = ringCol;

        // 2) Đĩa tô mờ phủ kín vùng
        if (showFillDisc && fillObj != null)
        {
            fillObj.transform.position = new Vector3(c.x, yFill, c.z);
            fillObj.transform.localScale = new Vector3(zoneRadius, 1f, zoneRadius);
            SetFillColor(WithAlpha(baseCol, baseCol.a * fillAlpha * fade));
        }

        // 3) Sóng chạy: Hút = từ mép vào bi trắng, Đẩy = từ bi trắng ra mép
        if (showFlowWaves)
        {
            bool attract = cfg.forceFieldMode == ForceFieldMode.Attract;

            for (int i = 0; i < waves.Count; i++)
            {
                LineRenderer w = waves[i];
                if (w == null) continue;
                if (!w.enabled) w.enabled = true;

                float phase = Mathf.Repeat(Time.time * flowWaveSpeed + (float)i / waves.Count, 1f);
                float f = attract ? 1f - phase : phase;
                float radius = Mathf.Lerp(r * 1.05f, zoneRadius, f);

                DrawCircle(w, c, yRing, radius);
                w.widthMultiplier = lineWidth * 0.6f;

                // Mờ ở 2 đầu hành trình, đậm ở giữa
                float a = Mathf.Sin(phase * Mathf.PI) * 0.9f;
                Color wc = WithAlpha(baseCol, baseCol.a * a * fade);
                w.startColor = wc;
                w.endColor = wc;
            }
        }

        // Kiểm tra camera có thực sự nhìn thấy vòng không (chỉ 1 lần mỗi lần kích hoạt)
        if (!visibilityChecked && Time.time - activateTime > 0.15f)
        {
            visibilityChecked = true;

            if (ring.isVisible)
                Debug.Log("[BallForceFieldAbility] Kiểm tra hiển thị: camera NHÌN THẤY vòng viền");
            else
                Debug.LogWarning($"[BallForceFieldAbility] Kiểm tra hiển thị: camera KHÔNG nhìn thấy vòng viền (isVisible=False) | tâm = {c} | " +
                                 $"bán kính vùng = {zoneRadius:F3} | kiểm tra Culling Mask của camera và vị trí/độ cao của bi cái");
        }
    }

    // ---- Xem trước khi chọn bi Hút/Đẩy lúc đang ngắm (mờ, không có sóng) ----
    // Đọc trạng thái TRỰC TIẾP từ BallInventoryManager mỗi frame (không dùng sự kiện) nên không bao giờ bị lỡ.
    private void UpdatePreviewVisuals()
    {
        if (GetPreviewBlockReason() != null)
        {
            if (previewShown)
            {
                SetVisualsVisible(false, false);
                previewShown = false;
            }
            return;
        }

        if (!VisualsValid()) EnsureVisuals();
        if (ring == null) return;
        if (!GetRingAnchor(out Vector3 c, out float r, out bool unavailable)) return;

        BallScaleConfig sel = BallInventoryManager.Instance.CurrentConfig;
        float zoneRadius = r * sel.forceFieldDiameterMultiplier;

        float baseY = GetRingBaseY(c, r);
        float yRing = baseY + r * ringLiftRatio;
        float yFill = baseY + r * ringLiftRatio * 0.6f;

        Color baseCol = sel.forceFieldColor;

        DrawCircle(ring, c, yRing, zoneRadius);
        ring.widthMultiplier = r * ringWidthRatio * 0.8f;
        Color ringCol = WithAlpha(baseCol, baseCol.a * previewAlpha);
        ring.startColor = ringCol;
        ring.endColor = ringCol;

        if (showFillDisc && fillObj != null)
        {
            fillObj.transform.position = new Vector3(c.x, yFill, c.z);
            fillObj.transform.localScale = new Vector3(zoneRadius, 1f, zoneRadius);
            SetFillColor(WithAlpha(baseCol, baseCol.a * fillAlpha * 0.6f));
        }

        SetVisualsVisible(true, false);

        if (!previewShown)
        {
            previewShown = true;
            Debug.Log($"[BallForceFieldAbility] Hiện vòng XEM TRƯỚC cho bi '{sel.displayName}' (chạm màn hình khi bi đang lăn để kích hoạt)");
        }
    }

    // null = được phép hiện vòng xem trước; khác null = lý do đang bị ẩn
    private string GetPreviewBlockReason()
    {
        if (!showPreviewWhenSelected) return "tuỳ chọn Show Preview When Selected đang TẮT";
        if (!enabled) return "hệ thống từ trường đang bị tắt";

        RefreshCueBall();
        if (cueBody == null) return "không tìm thấy bi cái (CueStickController.cueBall null)";
        if (!cueBody.gameObject.activeInHierarchy) return $"object bi cái '{cueBody.name}' đang bị TẮT";

        BallInventoryManager mgr = BallInventoryManager.Instance;
        if (mgr == null) return "không có BallInventoryManager";

        BallScaleConfig sel = mgr.CurrentConfig;
        if (sel == null) return "chưa có bi nào được chọn";
        if (!sel.enableForceField) return $"bi đang chọn '{sel.displayName}' không phải Hút/Đẩy";
        if (!mgr.IsUserSelection) return $"bi '{sel.displayName}' chưa được người chơi chọn (hệ thống vừa reset)";

        if (stick == null) stick = FindFirstObjectByType<CueStickController>();
        if (stick != null)
        {
            if (stick.hitPeriod) return "đang trong cú đánh (hitPeriod)";

            if (stick.shotState == CueStickController.ShotState.Shooting ||
                stick.shotState == CueStickController.ShotState.BallsMoving)
                return $"trạng thái cú đánh = {stick.shotState}";
        }

        return null;
    }

    // ================================
    // 🧪 DEBUG
    // ================================
    private void LogDiagnostics(Vector3 c, float r, float zoneRadius, float baseY, bool unavailable)
    {
        if (!debugDiagnostics || Time.unscaledTime < nextDiagTime) return;
        nextDiagTime = Time.unscaledTime + diagnosticInterval;

        bool cueActive = cueBody != null && cueBody.gameObject.activeInHierarchy;
        string vy = cueBody != null ? cueBody.linearVelocity.y.ToString("F2") : "?";
        string scale = cueBody != null ? cueBody.transform.lossyScale.x.ToString("F3") : "?";
        string layer = cueBody != null ? LayerMask.LayerToName(cueBody.gameObject.layer) : "?";

        Debug.Log(
            $"[FF-DIAG] còn={Mathf.Max(0f, endTime - Time.time):F2}s | tạmDừng={isPaused} ({pausedTotal:F2}s) | biKhôngKhảDụng={unavailable} | " +
            $"cueActive={cueActive} | colEnabled={(cueCol != null && cueCol.enabled)} | " +
            $"tâmVòng={c.ToString("F2")} | vyBi={vy} | r={r:F4} | zone={zoneRadius:F4} | scale={scale} | layer={layer} | " +
            $"baseY={baseY:F3} | bàn={(hasTableSurfaceY ? tableSurfaceY.ToString("F3") : "CHƯA CÓ")} | " +
            $"ring.enabled={(ring != null && ring.enabled)} | ring.visible={(ring != null && ring.isVisible)} | fill={(fillObj != null && fillObj.activeSelf)}");
    }

    // Mô tả trạng thái hiển thị (BallInventoryManager hiện lên màn hình để debug)
    public string GetStatus()
    {
        if (dormant) return "Từ trường: component CŨ trên bi cái (đang chuyển sang hệ thống riêng)";

        if (IsActive)
        {
            string tableY = hasTableSurfaceY ? tableSurfaceY.ToString("F3") : "?";
            bool seen = ring != null && ring.isVisible;
            return $"Từ trường: ĐANG CHẠY ({Mathf.Max(0f, endTime - Time.time):F1}s) | tạm dừng={isPaused} | mặt bàn y={tableY} | camera thấy vòng={seen}";
        }

        string reason = GetPreviewBlockReason();
        return reason == null ? "Vòng xem trước: HIỆN" : "Vòng xem trước: ẨN — " + reason;
    }
}
