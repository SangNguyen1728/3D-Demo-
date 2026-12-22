using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class ScreenOrientationManager : MonoBehaviour
{
    public enum OrientationMode { LandscapeOnly, PortraitOnly, AutoAll }

    public static ScreenOrientationManager Instance { get; private set; }

    /// <summary>Bắn ra khi kích thước/hướng/safe area đổi, hoặc scene mới được fit xong.</summary>
    public static event System.Action OnScreenChanged;

    [Header("Orientation")]
    [SerializeField] private OrientationMode mode = OrientationMode.LandscapeOnly;

    [Header("Camera Fit (chỉ chạy ở scene có TableCenter)")]
    [Tooltip("Kích thước vùng cần thấy mặc định: X = chiều dài, Y = chiều rộng (gồm thành bàn + lề)")]
    [SerializeField] private Vector2 defaultTableSize = new Vector2(10f, 5.5f);
    [SerializeField, Range(0f, 0.5f)] private float padding = 0.1f;
    [SerializeField] private bool tableLongSideIsHorizontal = true;

    [Header("Tên object cần tìm trong mỗi scene")]
    [SerializeField] private string safeAreaRootName = "SafeAreaRoot";
    [SerializeField] private string tableCenterName = "TableCenter";

    [Header("Debug")]
    [SerializeField] private bool debugLog = true;

    // Tham chiếu của scene hiện tại (tự tìm lại khi đổi scene)
    private Camera cam;
    private RectTransform safeAreaRoot;
    private Transform tableCenter;
    private Vector2 tableSize;

    // Trạng thái lần trước để phát hiện thay đổi
    private int lastWidth, lastHeight;
    private ScreenOrientation lastOrientation;
    private Rect lastSafeArea;

    // ------------------------------------------------------------------
    // BOOTSTRAP: nếu bấm Play thẳng từ scene khác Home, vẫn có manager
    // ------------------------------------------------------------------
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;
        var go = new GameObject("ScreenManager (Auto)");
        go.AddComponent<ScreenOrientationManager>();
        Debug.Log("[ScreenMgr] Không có ScreenManager trong scene đầu -> tự tạo.");
    }

    // ------------------------------------------------------------------
    // API cho game mode: đổi kích thước bàn (gọi trong Start của mode)
    // ------------------------------------------------------------------
    public static void SetTableSize(Vector2 size)
    {
        if (Instance == null)
        {
            Debug.LogWarning("[ScreenMgr] SetTableSize: chưa có Instance.");
            return;
        }
        Instance.tableSize = size;
        Instance.RefreshAll("SetTableSize");
    }

    // ------------------------------------------------------------------
    // LIFECYCLE
    // ------------------------------------------------------------------
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.Log("[ScreenMgr] Đã có Instance, hủy bản trùng: " + name);
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        tableSize = defaultTableSize;
        ApplyOrientationSettings();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    private void Start()
    {
        // Scene đầu tiên: sceneLoaded đã bắn trước khi đăng ký, nên tự xử lý ở đây
        FindSceneObjects();
        RefreshAll("Start");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode loadMode)
    {
        // Mỗi scene mới: reset về size mặc định, tìm lại object, fit lại
        // (game mode có thể gọi SetTableSize sau đó trong Start của nó)
        tableSize = defaultTableSize;
        FindSceneObjects();

        if (debugLog)
            Debug.Log($"[ScreenMgr] Scene loaded: {scene.name} | cam = {(cam ? cam.name : "NULL")} | " +
                      $"safeAreaRoot = {(safeAreaRoot ? "OK" : "none")} | tableCenter = {(tableCenter ? "OK" : "none")}");

        RefreshAll("Scene " + scene.name);
    }

    private void Update()
    {
        // Phát hiện thay đổi MỖI FRAME vì Screen.width/height có thể cập nhật trễ sau khi xoay
        if (Screen.width != lastWidth ||
            Screen.height != lastHeight ||
            Screen.orientation != lastOrientation ||
            Screen.safeArea != lastSafeArea)
        {
            RefreshAll("Screen changed");
        }
    }

    // ------------------------------------------------------------------
    // TÌM OBJECT CỦA SCENE HIỆN TẠI
    // ------------------------------------------------------------------
    private void FindSceneObjects()
    {
        cam = Camera.main;

        var saGo = GameObject.Find(safeAreaRootName);
        safeAreaRoot = saGo != null ? saGo.GetComponent<RectTransform>() : null;

        var tcGo = GameObject.Find(tableCenterName);
        tableCenter = tcGo != null ? tcGo.transform : null;
    }

    // ------------------------------------------------------------------
    // 1) ORIENTATION
    // ------------------------------------------------------------------
    private void ApplyOrientationSettings()
    {
        switch (mode)
        {
            case OrientationMode.LandscapeOnly:
                Screen.autorotateToLandscapeLeft = true;
                Screen.autorotateToLandscapeRight = true;
                Screen.autorotateToPortrait = false;
                Screen.autorotateToPortraitUpsideDown = false;
                break;
            case OrientationMode.PortraitOnly:
                Screen.autorotateToLandscapeLeft = false;
                Screen.autorotateToLandscapeRight = false;
                Screen.autorotateToPortrait = true;
                Screen.autorotateToPortraitUpsideDown = true;
                break;
            case OrientationMode.AutoAll:
                Screen.autorotateToLandscapeLeft = true;
                Screen.autorotateToLandscapeRight = true;
                Screen.autorotateToPortrait = true;
                Screen.autorotateToPortraitUpsideDown = true;
                break;
        }

        Screen.orientation = ScreenOrientation.AutoRotation;

        if (debugLog)
            Debug.Log($"[ScreenMgr] Orientation mode = {mode} | Screen.orientation = {Screen.orientation}");
    }

    // ------------------------------------------------------------------
    // 2) REFRESH
    // ------------------------------------------------------------------
    private void RefreshAll(string reason)
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;
        lastOrientation = Screen.orientation;
        lastSafeArea = Screen.safeArea;

        // Object có thể bị hủy/tạo lại (vd: camera spawn muộn) -> tìm lại nếu mất
        if (cam == null) cam = Camera.main;

        if (debugLog)
        {
            Debug.Log($"[ScreenMgr] ({reason}) Size = {Screen.width}x{Screen.height} | " +
                      $"Aspect = {(float)Screen.width / Screen.height:F3} | " +
                      $"Orientation = {Screen.orientation} | SafeArea = {Screen.safeArea}");
        }

        ApplySafeArea();
        FitCameraToTable();

        OnScreenChanged?.Invoke();
    }

    // ------------------------------------------------------------------
    // 3) SAFE AREA
    // ------------------------------------------------------------------
    private void ApplySafeArea()
    {
        if (safeAreaRoot == null) return;
        if (Screen.width <= 0 || Screen.height <= 0) return;

        Rect sa = Screen.safeArea;
        Vector2 anchorMin = sa.position;
        Vector2 anchorMax = sa.position + sa.size;
        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;

        safeAreaRoot.anchorMin = anchorMin;
        safeAreaRoot.anchorMax = anchorMax;
        safeAreaRoot.offsetMin = Vector2.zero;
        safeAreaRoot.offsetMax = Vector2.zero;

        if (debugLog)
            Debug.Log($"[ScreenMgr] SafeArea anchors: min = {anchorMin}, max = {anchorMax}");
    }

    // ------------------------------------------------------------------
    // 4) CAMERA FIT (chỉ khi scene có TableCenter)
    // ------------------------------------------------------------------
    private void FitCameraToTable()
    {
        if (cam == null || tableCenter == null) return; // Home/Loading: bỏ qua
        if (Screen.height <= 0) return;

        float aspect = (float)Screen.width / Screen.height;

        float needW = (tableLongSideIsHorizontal ? tableSize.x : tableSize.y) * (1f + padding);
        float needH = (tableLongSideIsHorizontal ? tableSize.y : tableSize.x) * (1f + padding);

        if (cam.orthographic)
        {
            float sizeByHeight = needH * 0.5f;
            float sizeByWidth = (needW * 0.5f) / aspect;
            cam.orthographicSize = Mathf.Max(sizeByHeight, sizeByWidth);

            if (debugLog)
                Debug.Log($"[ScreenMgr] Ortho size = {cam.orthographicSize:F3} " +
                          $"(byH = {sizeByHeight:F3}, byW = {sizeByWidth:F3}) | tableSize = {tableSize}");
        }
        else
        {
            float vFovRad = cam.fieldOfView * Mathf.Deg2Rad;
            float distByHeight = (needH * 0.5f) / Mathf.Tan(vFovRad * 0.5f);
            float hFovRad = 2f * Mathf.Atan(Mathf.Tan(vFovRad * 0.5f) * aspect);
            float distByWidth = (needW * 0.5f) / Mathf.Tan(hFovRad * 0.5f);
            float dist = Mathf.Max(distByHeight, distByWidth);

            cam.transform.position = tableCenter.position - cam.transform.forward * dist;

            if (debugLog)
                Debug.Log($"[ScreenMgr] Perspective dist = {dist:F3} " +
                          $"(byH = {distByHeight:F3}, byW = {distByWidth:F3}) | tableSize = {tableSize}");
        }
    }
}
