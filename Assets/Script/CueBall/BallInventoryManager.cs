using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine;
using System.Text;

public class BallInventoryManager : MonoBehaviour
{

    //[Header("Refs")]

    //[Header("Configs")]

    //[Header("Cooldown")]
    //[Tooltip("Số cú đánh CỦA CHÍNH NGƯỜI DÙNG mà 1 bi đặc biệt bị khoá sau khi được dùng (mỗi người chơi đếm riêng)")]

    //[Header("Khoá chọn bi ở những cú đầu")]
    //[Tooltip("Số cú đánh đầu trận KHÔNG cho chọn bi đặc biệt (1 = chỉ cú phá bi). Đếm chung cả trận")]

    //[Header("Dynamic Panel — tự tạo nút theo loadout từ HomeScene")]
    //[Tooltip("Kéo BallSelectionPanel vào đây")]
    //[Tooltip("Kéo prefab BallSelectionButtonPrefab (asset trong Project) vào đây")]

    //[Header("Kích hoạt kỹ năng bằng chạm màn hình")]
    //[Tooltip("Bật: chạm màn hình khi bi trắng đang lăn sẽ kích hoạt kỹ năng của bi đã chọn")]

    //[Tooltip("Bật: chạm trúng nút / thanh trượt / joystick (UI tương tác được) thì KHÔNG tính là chạm kích hoạt")]

    //[Tooltip("UI tương tác được nhưng phủ từ tỉ lệ này của màn hình trở lên (VD: nền/dim/khung của cửa sổ skill) sẽ KHÔNG tính là 'chạm UI', vẫn kích hoạt kỹ năng")]
    //[Range(0.05f, 1f)] public float largeUiBackgroundFraction = 0.35f;

    //[Header("Debug")]
    //[Tooltip("Hiện kết quả mỗi lần chạm (vì sao kỹ năng được / không được kích hoạt) ngay trên màn hình trong 4 giây. Tắt khi phát hành")]

    //[Tooltip("Hiện trạng thái bi đang chọn, lượt người chơi, cooldown từng người và vòng hiển thị ở góc dưới bên trái màn hình. Tắt khi phát hành")]






    //public int ActivePlayer
    //    get










    //void Awake()

    //void Start()

    //    else
    //                ? SceneLoader.Instance.SelectedBallLoadout

    //        foreach (BallScaleConfig config in loadout)







    //public bool IsOnCooldown(BallScaleConfig config)

    //public bool IsOnCooldown(BallScaleConfig config, int player)

    //public int GetCooldownRemaining(BallScaleConfig config)

    //public int GetCooldownRemaining(BallScaleConfig config, int player)

    //public bool CanSelect()

    //public bool SelectBall(BallScaleConfig config)

    //private bool SelectBall(BallScaleConfig config, bool forced)

    //    if (!forced)
    //        if (IsSelectionLocked)

    //        if (!CanSelect())

    //        if (IsOnCooldown(config))


    //    else



    //    if (!forced)


    //public void ResetToNormalForNextShot()




    //    foreach (BallScaleConfig key in keys)








    //private void TrackShotAndPlayer()




    //    if (!activePlayerInitialized)





    //void Update()











    //        else if (specialSelected)


    //    if (cueBallController.ActivateAbility(out string reason))
    //    else









    //    if (IsLargeBackground(handler, out float fraction))


    //private bool IsLargeBackground(GameObject go, out float fraction)







    //private bool ResolveRefs()




    //public void RegisterCueBall(CueBallController cueBall)




    //private void ReportTap(string message)

    //private string DescribeCooldowns(int player)


    //void OnGUI()


    //    if (showRingStatusOnScreen)

    //private string BuildRingStatus()




    public static BallInventoryManager Instance { get; private set; }

    [Header("Refs")]
    public CueBallController cueBallController;
    public CueStickController cueStickController;

    [Header("Configs")]
    public BallScaleConfig normalConfig;

    [Header("Cooldown")]
    [Tooltip("Số cú đánh CỦA CHÍNH NGƯỜI DÙNG mà 1 bi đặc biệt bị khoá sau khi được dùng (mỗi người chơi đếm riêng)")]
    public int cooldownTurns = 2;

    [Header("Khoá chọn bi ở những cú đầu")]
    [Tooltip("Số cú đánh đầu trận KHÔNG cho chọn bi đặc biệt (1 = chỉ cú phá bi). Đếm chung cả trận")]
    public int lockedFirstShots = 1;

    [Header("Dynamic Panel — tự tạo nút theo loadout từ HomeScene")]
    [Tooltip("Kéo BallSelectionPanel vào đây")]
    public Transform buttonsContainer;
    [Tooltip("Kéo prefab BallSelectionButtonPrefab (asset trong Project) vào đây")]
    public GameObject ballButtonPrefab;

    [Header("Kích hoạt kỹ năng bằng chạm màn hình")]
    [Tooltip("Bật: chạm màn hình khi bi trắng đang lăn sẽ kích hoạt kỹ năng của bi đã chọn")]
    public bool tapToActivate = true;

    [Tooltip("Bật: chạm trúng nút / thanh trượt / joystick (UI tương tác được) thì KHÔNG tính là chạm kích hoạt")]
    public bool ignoreTapOverInteractiveUI = true;

    [Tooltip("UI tương tác được nhưng phủ từ tỉ lệ này của màn hình trở lên (VD: nền/dim/khung của cửa sổ skill) sẽ KHÔNG tính là 'chạm UI', vẫn kích hoạt kỹ năng")]
    [Range(0.05f, 1f)] public float largeUiBackgroundFraction = 0.35f;

    [Header("Debug")]
    [Tooltip("Hiện kết quả mỗi lần chạm (vì sao kỹ năng được / không được kích hoạt) ngay trên màn hình trong 4 giây. Tắt khi phát hành")]
    public bool showTapDebugOnScreen = true;

    [Tooltip("Hiện trạng thái bi đang chọn, lượt người chơi, cooldown từng người và vòng hiển thị ở góc dưới bên trái màn hình. Tắt khi phát hành")]
    public bool showRingStatusOnScreen = true;

    private string lastTapMessage = "";
    private float lastTapMessageTime = -100f;

    public BallScaleConfig CurrentConfig { get; private set; }

    public bool IsUserSelection { get; private set; }

    public int ShotsCompleted { get; private set; }
    public bool IsSelectionLocked => ShotsCompleted < lockedFirstShots;

    // 👥 TRẠNG THÁI THEO TỪNG NGƯỜI CHƠI
    private readonly Dictionary<int, Dictionary<BallScaleConfig, int>> cooldownsByPlayer =
        new Dictionary<int, Dictionary<BallScaleConfig, int>>();

    // Người đang tới lượt — đọc TRỰC TIẾP từ PocketTowPs.currentPlayer nên luôn đúng, không phải đồng bộ tay
    public int ActivePlayer
    {
        get
        {
            if (cueStickController != null && cueStickController.pocketManager != null)
                return cueStickController.pocketManager.currentPlayer;
            return 1;
        }
    }

    private int shotOwner;
    private bool hasShotOwner;
    private CueStickController.ShotState lastShotState = CueStickController.ShotState.Idle;

    private int lastActivePlayer;
    private bool activePlayerInitialized;

    private List<RaycastResult> uiRaycastResults = new List<RaycastResult>();
    private readonly Vector3[] uiCorners = new Vector3[4];

    // UI đăng ký để tự cập nhật highlight khi đổi bi đang chọn
    public event Action<BallScaleConfig> OnBallSelected;

    public event Action OnCooldownChanged;

    // Chỉ bắn khi NGƯỜI CHƠI chủ động chọn bi thành công (không bắn khi hệ thống tự reset)
    public event Action OnUserSelectedBall;

    // Bắn khi kỹ năng vừa được kích hoạt bằng chạm màn hình (dùng cho gợi ý TAP sau này)
    public event Action OnAbilityActivated;

    public event Action<bool> OnSelectionLockChanged;

    public event Action<int> OnActivePlayerChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        BallForceFieldAbility.GetOrCreate();

        if (ballButtonPrefab == null || buttonsContainer == null)
        {
            Debug.LogError("[BallInventoryManager] THIẾU Ball Button Prefab hoặc Buttons Container trong Inspector!");
        }
        else
        {
            // Dựng nút theo loadout của người đang tới lượt
            BuildButtons(GetLoadout(ActivePlayer));
        }

        if (cueStickController != null)
            lastShotState = cueStickController.shotState;

        // Bi khởi đầu trận luôn là Bình Thường
        SelectBall(normalConfig, forced: true);
    }

    // 🔌 ĐIỂM NỐI 1: LOADOUT THEO NGƯỜI CHƠI
    // Trả về bộ bi mà người chơi `player` được dùng.
    public List<BallScaleConfig> GetLoadout(int player)
    {
        return SceneLoader.Instance != null &&
               SceneLoader.Instance.SelectedBallLoadout != null &&
               SceneLoader.Instance.SelectedBallLoadout.Count > 0
                   ? SceneLoader.Instance.SelectedBallLoadout
                   : new List<BallScaleConfig> { normalConfig };
    }

    private void BuildButtons(List<BallScaleConfig> loadout)
    {
        int created = 0;

        foreach (BallScaleConfig config in loadout)
        {
            if (config == null) continue;

            GameObject btnObj = Instantiate(ballButtonPrefab, buttonsContainer);
            BallSelectionButtonUI btnUI = btnObj.GetComponent<BallSelectionButtonUI>();

            if (btnUI == null)
            {
                Debug.LogError("[BallInventoryManager] Prefab nút KHÔNG có component BallSelectionButtonUI!");
                Destroy(btnObj);
                continue;
            }

            btnUI.config = config;
            created++;
        }

        Debug.Log($"[BallInventoryManager] Đã dựng {created} nút bi (loadout {loadout.Count} bi)");
    }

    // 🔌 ĐIỂM NỐI 2: AI ĐIỀU KHIỂN GHẾ NÀY?
    public bool IsLocallyControlled(int player)
    {
        return true;
    }

    // 👥 COOLDOWN THEO NGƯỜI CHƠI
    private Dictionary<BallScaleConfig, int> GetCooldowns(int player)
    {
        if (!cooldownsByPlayer.TryGetValue(player, out Dictionary<BallScaleConfig, int> dict))
        {
            dict = new Dictionary<BallScaleConfig, int>();
            cooldownsByPlayer[player] = dict;
        }
        return dict;
    }

    // Hỏi cho NGƯỜI ĐANG TỚI LƯỢT (UI dùng bản này)
    public bool IsOnCooldown(BallScaleConfig config)
    {
        return IsOnCooldown(config, ActivePlayer);
    }

    public bool IsOnCooldown(BallScaleConfig config, int player)
    {
        if (config == null) return false;
        Dictionary<BallScaleConfig, int> cd = GetCooldowns(player);
        return cd.TryGetValue(config, out int value) && value > 0;
    }

    public int GetCooldownRemaining(BallScaleConfig config)
    {
        return GetCooldownRemaining(config, ActivePlayer);
    }

    public int GetCooldownRemaining(BallScaleConfig config, int player)
    {
        if (config == null) return 0;
        return GetCooldowns(player).TryGetValue(config, out int value) ? value : 0;
    }

    public bool CanSelect()
    {
        if (IsSelectionLocked) return false;
        if (cueStickController == null) return true;
        return !cueStickController.isMoving && !cueStickController.hitPeriod;
    }

    // Đường chọn bi của NGƯỜI CHƠI TRÊN MÁY (nút UI gọi vào đây).
    public bool SelectBall(BallScaleConfig config)
    {
        return SelectBall(config, forced: false);
    }

    private bool SelectBall(BallScaleConfig config, bool forced)
    {
        if (config == null) return false;

        if (!forced)
        {
            if (IsSelectionLocked)
            {
                Debug.Log($"[BallInventoryManager] Không thể chọn bi: đang khoá (đã đánh {ShotsCompleted}/{lockedFirstShots} cú đầu)");
                return false;
            }

            if (!CanSelect())
            {
                Debug.Log("[BallInventoryManager] Không thể đổi bi lúc này (đang trong cú đánh)");
                return false;
            }

            if (IsOnCooldown(config))
            {
                Debug.Log($"[BallInventoryManager] [P{ActivePlayer}] Bi {config.displayName} đang hồi, còn {GetCooldownRemaining(config)} lượt");
                return false;
            }
        }

        CurrentConfig = config;
        IsUserSelection = !forced;

        ResolveRefs();
        if (cueBallController != null)
            cueBallController.ApplyScaleConfig(config);
        else
            Debug.LogError("[BallInventoryManager] Không tìm thấy bi cái (CueBallController) để áp dụng bi đã chọn!");

        OnBallSelected?.Invoke(config);

        Debug.Log($"[BallInventoryManager] [P{ActivePlayer}] Đã chọn bi: {config.displayName}");

        if (!forced)
            OnUserSelectedBall?.Invoke();

        return true;
    }

    // Gọi từ CueStickController ngay sau khi 1 cú đánh xử lý xong hoàn toàn
    public void ResetToNormalForNextShot()
    {
        int owner = hasShotOwner ? shotOwner : ActivePlayer;
        hasShotOwner = false;

        bool wasLocked = IsSelectionLocked;
        ShotsCompleted++;

        Debug.Log($"[BallInventoryManager] Cú đánh thứ {ShotsCompleted} xong | người đánh = P{owner} | người kế tiếp = P{ActivePlayer} | khoá chọn bi: {wasLocked} -> {IsSelectionLocked}");

        Dictionary<BallScaleConfig, int> cooldowns = GetCooldowns(owner);

        // 1. Giảm cooldown của các bi đang bị khoá CỦA NGƯỜI VỪA ĐÁNH đi 1 lượt
        List<BallScaleConfig> keys = new List<BallScaleConfig>(cooldowns.Keys);
        foreach (BallScaleConfig key in keys)
        {
            cooldowns[key] = Mathf.Max(0, cooldowns[key] - 1);

            if (cooldowns[key] <= 0)
                cooldowns.Remove(key);
        }

        if (CurrentConfig != null && CurrentConfig != normalConfig)
        {
            cooldowns[CurrentConfig] = cooldownTurns;

            Debug.Log($"[BallInventoryManager] [P{owner}] Bi {CurrentConfig.displayName} vào cooldown {cooldownTurns} lượt");
        }

        Debug.Log($"[BallInventoryManager] Cooldown sau cú đánh | P1: {DescribeCooldowns(1)} | P2: {DescribeCooldowns(2)}");

        // 3. Reset lựa chọn về bi bình thường cho lượt kế tiếp
        SelectBall(normalConfig, forced: true);

        OnCooldownChanged?.Invoke();

        if (wasLocked != IsSelectionLocked)
            OnSelectionLockChanged?.Invoke(IsSelectionLocked);
    }

    private void TrackShotAndPlayer()
    {
        if (cueStickController == null) return;

        CueStickController.ShotState state = cueStickController.shotState;

        if (lastShotState == CueStickController.ShotState.Idle && state != CueStickController.ShotState.Idle)
        {
            shotOwner = ActivePlayer;
            hasShotOwner = true;
            Debug.Log($"[BallInventoryManager] Cú đánh bắt đầu | người đánh = P{shotOwner} | bi đang chọn = '{(CurrentConfig != null ? CurrentConfig.displayName : "?")}'");
        }
        lastShotState = state;

        int now = ActivePlayer;

        if (!activePlayerInitialized)
        {
            activePlayerInitialized = true;
            lastActivePlayer = now;
            return;
        }

        if (now == lastActivePlayer) return;

        int old = lastActivePlayer;
        lastActivePlayer = now;
        Debug.Log($"[BallInventoryManager] Đổi lượt: P{old} -> P{now} | cooldown của P{now}: {DescribeCooldowns(now)}");

        if (state == CueStickController.ShotState.Idle && CurrentConfig != normalConfig)
        {
            Debug.Log($"[BallInventoryManager] Đổi lượt khi chưa đánh -> huỷ bi đã chọn '{CurrentConfig.displayName}' của P{old}, về Bình Thường (không tính cooldown)");
            SelectBall(normalConfig, forced: true);
        }

        OnActivePlayerChanged?.Invoke(now);
        OnCooldownChanged?.Invoke();
    }

    // ✋ CHẠM MÀN HÌNH ĐỂ KÍCH HOẠT KỸ NĂNG
    void Update()
    {
        TrackShotAndPlayer();

        if (!tapToActivate) return;

        if (!TryGetTapPosition(out Vector2 tapPos)) return;

        HandleTap(tapPos);
    }

    private bool TryGetTapPosition(out Vector2 position)
    {
        position = Vector2.zero;

        // Cảm ứng: lấy ngón vừa chạm xuống
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);
                if (t.phase == TouchPhase.Began)
                {
                    position = t.position;
                    return true;
                }
            }
            return false;
        }

        if (Input.GetMouseButtonDown(0))
        {
            position = Input.mousePosition;
            return true;
        }

        return false;
    }

    private void HandleTap(Vector2 tapPos)
    {
        ResolveRefs();

        if (cueStickController == null || cueBallController == null)
        {
            ReportTap("THIẾU cueStickController hoặc cueBallController (bi cái bị tạo lại? kéo lại reference trong Inspector của BallInventoryManager)");
            return;
        }

        string ballName = CurrentConfig != null ? CurrentConfig.displayName : "?";
        bool specialSelected = CurrentConfig != null && CurrentConfig != normalConfig;
        CueStickController.ShotState state = cueStickController.shotState;

        if (state != CueStickController.ShotState.BallsMoving)
        {
            if (state != CueStickController.ShotState.Idle)
                ReportTap($"BỎ QUA: trạng thái cú đánh = {state} (cần BallsMoving) | bi đang chọn = '{ballName}'");
            else if (specialSelected)
                Debug.Log($"[BallInventoryManager] [TAP-Idle] Đang ngắm, bi đang chọn = '{ballName}' — chạm sau khi bắn, lúc bi đang lăn, mới kích hoạt");
            return;
        }

        int tapOwner = hasShotOwner ? shotOwner : ActivePlayer;
        if (!IsLocallyControlled(tapOwner))
        {
            ReportTap($"BỎ QUA: lượt của P{tapOwner} không do thiết bị này điều khiển | bi đang chọn = '{ballName}'");
            return;
        }

        if (ignoreTapOverInteractiveUI && IsPointerOverInteractiveUI(tapPos, out string blocker))
        {
            ReportTap($"BỎ QUA: đang chạm vào UI tương tác '{blocker}' | bi đang chọn = '{ballName}'");
            return;
        }

        if (cueBallController.ActivateAbility(out string reason))
        {
            ReportTap($"Chạm màn hình -> đã kích hoạt kỹ năng '{ballName}'");
            OnAbilityActivated?.Invoke();
        }
        else
        {
            ReportTap($"Chạm màn hình nhưng chưa kích hoạt ('{ballName}'): {reason}");
        }
    }

    // Chỉ coi là "chạm UI" khi object trên cùng là thứ tương tác được (nút, slider, joystick...)
    // — nền UI trong suốt, và UI nền phủ gần hết màn hình, không chặn chạm
    private bool IsPointerOverInteractiveUI(Vector2 screenPos, out string blockerName)
    {
        blockerName = "";

        if (EventSystem.current == null) return false;

        PointerEventData data = new PointerEventData(EventSystem.current) { position = screenPos };

        uiRaycastResults.Clear();
        EventSystem.current.RaycastAll(data, uiRaycastResults);

        if (uiRaycastResults.Count == 0) return false;

        GameObject top = uiRaycastResults[0].gameObject;

        GameObject handler = ExecuteEvents.GetEventHandler<IPointerClickHandler>(top);
        if (handler == null) handler = ExecuteEvents.GetEventHandler<IPointerDownHandler>(top);
        if (handler == null) handler = ExecuteEvents.GetEventHandler<IDragHandler>(top);

        if (handler == null) return false;

        if (IsLargeBackground(handler, out float fraction))
        {
            ReportTap($"UI '{handler.name}' phủ {fraction:P0} màn hình -> coi là nền, KHÔNG chặn chạm");
            return false;
        }

        blockerName = handler.name;
        return true;
    }

    private bool IsLargeBackground(GameObject go, out float fraction)
    {
        fraction = 0f;

        RectTransform rt = go.GetComponent<RectTransform>();
        if (rt == null) return false;

        Canvas canvas = go.GetComponentInParent<Canvas>();
        Camera cam = null;
        if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            cam = canvas.worldCamera != null ? canvas.worldCamera : Camera.main;

        rt.GetWorldCorners(uiCorners);

        Vector2 min = RectTransformUtility.WorldToScreenPoint(cam, uiCorners[0]);
        Vector2 max = RectTransformUtility.WorldToScreenPoint(cam, uiCorners[2]);

        float area = Mathf.Abs(max.x - min.x) * Mathf.Abs(max.y - min.y);
        fraction = area / Mathf.Max(1f, (float)Screen.width * Screen.height);

        return fraction >= largeUiBackgroundFraction;
    }

    // Tự tìm lại reference khi bị mất (object cũ đã bị Destroy)
    private bool ResolveRefs()
    {
        if (cueBallController == null)
        {
            cueBallController = GameServices.CueBallController;

            if (cueBallController != null)
                Debug.Log($"[BallInventoryManager] Reference bi cái bị mất -> ĐÃ TÌM LẠI bi cái mới: '{cueBallController.name}'");
        }

        if (cueStickController == null)
            cueStickController = GameServices.CueStickController;

        return cueBallController != null && cueStickController != null;
    }

    public void RegisterCueBall(CueBallController cueBall)
    {
        if (cueBall == null) return;

        cueBallController = cueBall;

        if (CurrentConfig != null)
            cueBall.ApplyScaleConfig(CurrentConfig);

        Debug.Log($"[BallInventoryManager] Bi cái '{cueBall.name}' đã đăng ký | áp lại bi đang chọn: {(CurrentConfig != null ? CurrentConfig.displayName : "(chưa có)")}");
    }

    private void ReportTap(string message)
    {
        lastTapMessage = message;
        lastTapMessageTime = Time.unscaledTime;
        Debug.Log("[BallInventoryManager][TAP] " + message);
    }

    private string DescribeCooldowns(int player)
    {
        Dictionary<BallScaleConfig, int> cd = GetCooldowns(player);
        if (cd.Count == 0) return "không có";

        StringBuilder sb = new StringBuilder();
        foreach (KeyValuePair<BallScaleConfig, int> kv in cd)
        {
            if (sb.Length > 0) sb.Append(", ");
            sb.Append(kv.Key != null ? kv.Key.displayName : "?").Append('=').Append(kv.Value);
        }
        return sb.ToString();
    }

    void OnGUI()
    {
        float scale = Screen.height / 1080f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        if (showTapDebugOnScreen && !string.IsNullOrEmpty(lastTapMessage) && Time.unscaledTime - lastTapMessageTime <= 4f)
        {
            GUIStyle tapStyle = new GUIStyle(GUI.skin.label) { fontSize = 30, wordWrap = true, fontStyle = FontStyle.Bold };
            tapStyle.normal.textColor = Color.yellow;
            GUI.Label(new Rect(24, 24, 1100, 240), "[TAP] " + lastTapMessage, tapStyle);
        }

        if (showRingStatusOnScreen)
        {
            GUIStyle statusStyle = new GUIStyle(GUI.skin.label) { fontSize = 26, wordWrap = true, fontStyle = FontStyle.Bold };
            statusStyle.normal.textColor = Color.cyan;
            GUI.Label(new Rect(24, 1080 - 230, 1500, 210), BuildRingStatus(), statusStyle);
        }
    }

    private string BuildRingStatus()
    {
        string selected = CurrentConfig != null ? CurrentConfig.displayName : "?";

        string cue;
        if (cueBallController == null) cue = "MẤT (reference null)";
        else cue = cueBallController.gameObject.activeInHierarchy ? "BẬT" : "TẮT";

        BallForceFieldAbility ab = BallForceFieldAbility.Instance;
        string ability = ab != null ? ab.GetStatus() : "CHƯA có hệ thống từ trường (BallForceFieldSystem)";

        return $"Lượt: P{ActivePlayer} | Khoá chọn bi: {IsSelectionLocked} (cú {ShotsCompleted}/{lockedFirstShots})\n" +
               $"Cooldown P1: {DescribeCooldowns(1)} | P2: {DescribeCooldowns(2)}\n" +
               $"Bi đang chọn: {selected} (người chơi chọn = {IsUserSelection}) | Bi cái: {cue} | {ability}";
    }
}
