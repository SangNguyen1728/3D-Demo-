using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;


[DefaultExecutionOrder(10000)]
public class SkillTargetingController : MonoBehaviour
{
    //[Header("Tham chiếu (để trống sẽ tự tìm)")]
    //public SkillSelectionManager manager;
    //public CueStickController cueStick;

    //[Header("UI (kéo từ Hierarchy)")]
    //public CanvasGroup rootGroup;
    //public SkillJoystick joystick;
    //public Button confirmButton;
    //public Button cancelButton;
    //public Image skillLogo;
    //public TMP_Text hintText;
    //public TMP_Text timerText;
    //[Tooltip("Vòng bám bi đang chọn (anchor + pivot ở giữa, Raycast Target TẮT)")]
    //public RectTransform reticle;
    //public Image reticleImage;
    //[Tooltip("Tùy chọn: kéo VÒNG NGOÀI của joystick English vào đây. Joystick chọn sẽ nhảy tới đúng tâm vòng đó khi hiện")]
    //public RectTransform joystickAnchor;

    //[Header("Đánh dấu các bi có thể chọn (tùy chọn)")]
    //[Tooltip("Mẫu (Image, nên kèm Button, TẮT sẵn) được nhân bản cho mỗi bi hợp lệ. Để trống = không đánh dấu.")]
    //public RectTransform candidateTemplate;
    //[Tooltip("Kích thước vòng đánh dấu (đơn vị UI)")]
    //public float candidateRingSize = 60f;
    //public Color candidateColor = new Color(1f, 1f, 1f, 0.4f);
    //[Tooltip("true = chạm vào vòng của bi để chọn luôn (cần mẫu có component Button)")]
    //public bool tapToSelect = true;

    //[Header("Chọn bằng joystick")]
    //[Tooltip("Kích thước vòng bám bi đang chọn (đơn vị UI)")]
    //public float targetRingSize = 90f;
    //[Tooltip("Gạt quá ngưỡng này mới tính là 1 lần chuyển bi")]
    //public float navThreshold = 0.6f;
    //[Tooltip("Phải thả về dưới ngưỡng này thì lần gạt sau mới tính")]
    //public float navReleaseThreshold = 0.3f;
    //[Range(20f, 89f)]
    //[Tooltip("Chỉ xét bi nằm trong góc này quanh hướng gạt")]
    //public float navAngleLimit = 70f;

    //[Header("Màu vòng bi đang chọn")]
    //public Color validColor = new Color(0.2f, 1f, 0.4f, 0.6f);
    //public Color invalidColor = new Color(1f, 0.25f, 0.25f, 0.6f);

    //[Header("Chữ mặc định (khi skill không có Targeting Hint)")]
    //public string targetHint = "Chọn mục tiêu";

    //[Header("Debug")]
    //public bool verboseLog = true;

    //private bool wasActive;
    //private BaseSkills skill;
    //private BallNo targetBall;
    //private readonly List<BallNo> candidates = new List<BallNo>();
    //private readonly List<RectTransform> markers = new List<RectTransform>();
    //private bool navLatched;
    //private BallNo lastPreviewBall;

    //// ================================================================
    //private void Awake()
    //{
    //    if (manager == null) manager = FindFirstObjectByType<SkillSelectionManager>();
    //    if (manager == null) Debug.LogError("[SkillTargeting] Không tìm thấy SkillSelectionManager!");
    //    if (cueStick == null) cueStick = FindFirstObjectByType<CueStickController>();

    //    if (confirmButton != null) confirmButton.onClick.AddListener(OnConfirmClicked);
    //    if (cancelButton != null) cancelButton.onClick.AddListener(OnCancelClicked);

    //    if (candidateTemplate != null) candidateTemplate.gameObject.SetActive(false);

    //    SetRootVisible(false);
    //}

    //private void OnConfirmClicked()
    //{
    //    if (manager == null || skill == null || manager.CurrentState != SkillSelectionManager.State.Targeting) return;
    //    manager.RequestConfirm(manager.ReadyPlayer, BuildData());
    //}

    //private void OnCancelClicked()
    //{
    //    if (manager == null || manager.CurrentState != SkillSelectionManager.State.Targeting) return;
    //    manager.RequestCancel(manager.ReadyPlayer);
    //}

    //private SkillTargetData BuildData()
    //{
    //    SkillTargetData d = new SkillTargetData();
    //    d.ball = targetBall;
    //    return d;
    //}

    //// ================================================================
    //private void LateUpdate()
    //{
    //    if (manager == null) return;

    //    bool active = manager.CurrentState == SkillSelectionManager.State.Targeting;

    //    if (active && !wasActive) OnEnter();
    //    else if (!active && wasActive) OnExit();
    //    wasActive = active;

    //    SetRootVisible(active);
    //    if (!active || skill == null) return;

    //    Camera cam = GetCamera();
    //    if (cam == null) return;

    //    UpdateTarget(cam);
    //    UpdateCandidateMarkers(cam);

    //    //if (timerText != null)
    //    //    timerText.text = manager.targetingDuration > 0f ? Mathf.CeilToInt(manager.TargetingTimeLeft).ToString() : "";

    //    if (timerText != null)
    //        timerText.text = manager.SkillTimeTotal > 0f ? Mathf.CeilToInt(manager.SkillTimeLeft).ToString() : "";
    //}

    //private void OnEnter()
    //{
    //    skill = manager.TargetingSkill;
    //    navLatched = false;

    //    if (skill == null)
    //    {
    //        Debug.LogWarning("[SkillTargeting] Vào chế độ chọn nhưng manager không có TargetingSkill");
    //        return;
    //    }

    //    SnapToAnchor(joystick != null ? joystick.transform as RectTransform : null);
    //    if (joystick != null) joystick.ResetValue();

    //    if (skillLogo != null)
    //    {
    //        Sprite sp = skill.icon != null ? skill.icon : skill.skillIcon;
    //        skillLogo.sprite = sp;
    //        skillLogo.enabled = sp != null;
    //    }

    //    if (hintText != null)
    //        hintText.text = string.IsNullOrEmpty(skill.targetingHint) ? targetHint : skill.targetingHint;

    //    GlaszekManager g = PlayerManagerRegistry.Get(manager.ReadyPlayer);

    //    BuildCandidates(g);
    //    EnsureMarkers(candidates.Count);

    //    // Chọn sẵn bi gần bi trắng nhất
    //    Vector3 from = cueStick != null && cueStick.cueBall != null ? cueStick.cueBall.position : Vector3.zero;
    //    targetBall = FindNearestTo(from);

    //    Log($"VÀO chọn MỤC TIÊU | {skill.skillName} | {candidates.Count} bi hợp lệ | chọn sẵn: {(targetBall != null ? targetBall.name : "none")} | livePreview={skill.livePreview}");

    //    // Xem trước trực tiếp: tạo bản xem trước tại bi ban đầu
    //    lastPreviewBall = targetBall;
    //    if (skill.livePreview)
    //    {
    //        skill.BeginPreview(g != null ? g.gameObject : null, g, BuildData());
    //        Log("BeginPreview");
    //    }
    //}

    //private void OnExit()
    //{
    //    if (joystick != null) joystick.ResetValue();
    //    HideAllMarkers();
    //    skill = null;
    //    targetBall = null;
    //    candidates.Clear();
    //    Log("THOÁT chế độ chọn");
    //}

    //// ================================================================
    //// CHỌN MỤC TIÊU
    //// ================================================================
    //private void UpdateTarget(Camera cam)
    //{
    //    Vector2 v = joystick != null ? joystick.Value : Vector2.zero;
    //    float mag = v.magnitude;

    //    if (mag < navReleaseThreshold)
    //    {
    //        navLatched = false;
    //    }
    //    else if (mag >= navThreshold && !navLatched)
    //    {
    //        navLatched = true;
    //        NavigateTarget(cam, v / mag);
    //    }

    //    bool valid = targetBall != null && targetBall.gameObject.activeInHierarchy;
    //    if (confirmButton != null) confirmButton.interactable = valid;
    //    SetReticleColor(valid);

    //    NotifyPreview();

    //    if (reticle == null) return;

    //    if (!valid) { SetReticleVisible(false); return; }

    //    Vector3 sp = cam.WorldToScreenPoint(targetBall.transform.position);
    //    if (sp.z <= 0f) { SetReticleVisible(false); return; }

    //    SetReticleVisible(true);
    //    reticle.position = new Vector3(sp.x, sp.y, 0f);
    //    reticle.sizeDelta = Vector2.one * targetRingSize;
    //}

    //private void BuildCandidates(GlaszekManager g)
    //{
    //    candidates.Clear();

    //    BallNo[] all = FindObjectsByType<BallNo>(FindObjectsSortMode.None);
    //    for (int i = 0; i < all.Length; i++)
    //    {
    //        BallNo b = all[i];
    //        if (b == null || b.isCueBall || !b.gameObject.activeInHierarchy) continue;
    //        if (!skill.IsValidTarget(b, g)) continue;
    //        candidates.Add(b);
    //    }
    //}

    //private BallNo FindNearestTo(Vector3 p)
    //{
    //    BallNo best = null;
    //    float bestSq = float.MaxValue;

    //    for (int i = 0; i < candidates.Count; i++)
    //    {
    //        BallNo c = candidates[i];
    //        if (c == null || !c.gameObject.activeInHierarchy) continue;

    //        Vector3 d = c.transform.position - p;
    //        d.y = 0f;
    //        float sq = d.sqrMagnitude;
    //        if (sq < bestSq) { bestSq = sq; best = c; }
    //    }

    //    return best;
    //}

    //// Chọn bi gần nhất theo HƯỚNG GẠT trên màn hình (như điều hướng bằng tay cầm)
    //private void NavigateTarget(Camera cam, Vector2 dir)
    //{
    //    if (candidates.Count == 0) return;

    //    if (targetBall == null || !targetBall.gameObject.activeInHierarchy)
    //    {
    //        targetBall = FindNearestTo(Vector3.zero);
    //        return;
    //    }

    //    Vector3 cur = cam.WorldToScreenPoint(targetBall.transform.position);
    //    float cosLimit = Mathf.Cos(navAngleLimit * Mathf.Deg2Rad);

    //    BallNo best = null;
    //    float bestScore = float.MaxValue;

    //    for (int i = 0; i < candidates.Count; i++)
    //    {
    //        BallNo c = candidates[i];
    //        if (c == null || c == targetBall || !c.gameObject.activeInHierarchy) continue;

    //        Vector3 sp = cam.WorldToScreenPoint(c.transform.position);
    //        if (sp.z <= 0f) continue;

    //        Vector2 delta = new Vector2(sp.x - cur.x, sp.y - cur.y);
    //        float dist = delta.magnitude;
    //        if (dist < 1f) continue;

    //        float cos = Vector2.Dot(delta / dist, dir);
    //        if (cos < cosLimit) continue;

    //        float score = dist * (1.5f - cos); // gần + đúng hướng thì điểm thấp
    //        if (score < bestScore) { bestScore = score; best = c; }
    //    }

    //    if (best != null)
    //    {
    //        targetBall = best;
    //        Log($"Chuyển mục tiêu -> {best.name} (gạt {dir})");
    //    }
    //    else
    //    {
    //        Log($"Không có bi nào theo hướng gạt {dir}");
    //    }
    //}

    //// ================================================================
    //// ĐÁNH DẤU CÁC BI CÓ THỂ CHỌN + CHẠM ĐỂ CHỌN
    //// ================================================================
    //private void EnsureMarkers(int count)
    //{
    //    if (candidateTemplate == null) return;

    //    while (markers.Count < count)
    //    {
    //        RectTransform m = Instantiate(candidateTemplate, candidateTemplate.parent);
    //        m.name = $"CandidateMarker_{markers.Count}";
    //        m.SetSiblingIndex(candidateTemplate.GetSiblingIndex() + 1); // nằm DƯỚI vòng Reticle và các nút

    //        Image img = m.GetComponent<Image>();
    //        if (img != null)
    //        {
    //            img.color = candidateColor;
    //            img.raycastTarget = tapToSelect;
    //        }

    //        Button b = m.GetComponent<Button>();
    //        if (b != null)
    //        {
    //            int idx = markers.Count;
    //            b.onClick.RemoveAllListeners();
    //            if (tapToSelect) b.onClick.AddListener(() => OnMarkerClicked(idx));
    //            else b.interactable = false;
    //        }

    //        m.gameObject.SetActive(false);
    //        markers.Add(m);
    //    }
    //}

    //private void UpdateCandidateMarkers(Camera cam)
    //{
    //    for (int i = 0; i < markers.Count; i++)
    //    {
    //        RectTransform m = markers[i];
    //        if (m == null) continue;

    //        bool show = false;

    //        if (i < candidates.Count)
    //        {
    //            BallNo b = candidates[i];

    //            // Bi đang chọn đã có vòng lớn (Reticle) nên không vẽ thêm vòng mờ
    //            if (b != null && b.gameObject.activeInHierarchy && b != targetBall)
    //            {
    //                Vector3 sp = cam.WorldToScreenPoint(b.transform.position);
    //                if (sp.z > 0f)
    //                {
    //                    m.position = new Vector3(sp.x, sp.y, 0f);
    //                    m.sizeDelta = Vector2.one * candidateRingSize;
    //                    show = true;
    //                }
    //            }
    //        }

    //        if (m.gameObject.activeSelf != show) m.gameObject.SetActive(show);
    //    }
    //}

    //private void HideAllMarkers()
    //{
    //    for (int i = 0; i < markers.Count; i++)
    //        if (markers[i] != null && markers[i].gameObject.activeSelf) markers[i].gameObject.SetActive(false);
    //}

    //private void OnMarkerClicked(int idx)
    //{
    //    if (manager == null || skill == null || manager.CurrentState != SkillSelectionManager.State.Targeting) return;
    //    if (idx < 0 || idx >= candidates.Count) return;

    //    BallNo b = candidates[idx];
    //    if (b == null || !b.gameObject.activeInHierarchy) return;

    //    targetBall = b;
    //    Log($"Chạm chọn mục tiêu -> {b.name}");
    //}

    //// ================================================================
    //// XEM TRƯỚC TRỰC TIẾP
    //// ================================================================
    //private void NotifyPreview()
    //{
    //    if (skill == null || !skill.livePreview) return;
    //    if (targetBall == lastPreviewBall) return;

    //    lastPreviewBall = targetBall;
    //    GlaszekManager g = PlayerManagerRegistry.Get(manager.ReadyPlayer);
    //    skill.UpdatePreview(g, BuildData());
    //}

    //// ================================================================
    //// HELPERS
    //// ================================================================
    //private Camera GetCamera()
    //{
    //    if (cueStick != null && cueStick.mainCamera != null) return cueStick.mainCamera;
    //    return Camera.main;
    //}

    //private void SetRootVisible(bool visible)
    //{
    //    if (rootGroup == null) return;
    //    rootGroup.alpha = visible ? 1f : 0f;
    //    rootGroup.blocksRaycasts = visible;
    //    rootGroup.interactable = visible;
    //}

    //private void SetReticleVisible(bool visible)
    //{
    //    if (reticleImage != null && reticleImage.enabled != visible) reticleImage.enabled = visible;
    //}

    //private void SetReticleColor(bool valid)
    //{
    //    if (reticleImage != null) reticleImage.color = valid ? validColor : invalidColor;
    //}

    //private void SnapToAnchor(RectTransform rt)
    //{
    //    if (rt == null || joystickAnchor == null) return;

    //    Vector3 anchorCenter = joystickAnchor.TransformPoint(joystickAnchor.rect.center);
    //    Vector3 center = rt.TransformPoint(rt.rect.center);
    //    rt.position += anchorCenter - center;
    //}

    //private void Log(string msg)
    //{
    //    if (verboseLog) Debug.Log($"[SkillTargeting] {msg}");
    //}

    [Header("Tham chiếu (để trống sẽ tự tìm)")]
    public SkillSelectionManager manager;
    public CueStickController cueStick;

    [Header("UI (kéo từ Hierarchy)")]
    public CanvasGroup rootGroup;
    public SkillJoystick joystick;
    public Button confirmButton;
    public Button cancelButton;
    public Image skillLogo;
    public TMP_Text hintText;
    public TMP_Text timerText;
    [Tooltip("Vòng bám bi đang chọn (anchor + pivot ở giữa, Raycast Target TẮT)")]
    public RectTransform reticle;
    public Image reticleImage;
    [Tooltip("Tùy chọn: kéo VÒNG NGOÀI của joystick English vào đây. Joystick chọn sẽ nhảy tới đúng tâm vòng đó khi hiện")]
    public RectTransform joystickAnchor;

    [Header("Bi PHÁT SÁNG: mọi bi có thể chọn đều có quầng sáng nhấp nháy")]
    public bool glowCandidates = true;
    public Color glowColor = new Color(1f, 0.92f, 0.35f, 1f);
    public Color glowSelectedColor = new Color(0.35f, 1f, 0.5f, 1f);
    [Tooltip("Đường kính quầng sáng = đường kính bi x số này")]
    public float glowScale = 2.2f;
    [Tooltip("Như trên, cho bi đang được chọn")]
    public float glowSelectedScale = 2.9f;
    [Range(0f, 1f)] public float glowMinAlpha = 0.45f;
    [Range(0f, 1f)] public float glowMaxAlpha = 0.95f;
    public float glowPulseSpeed = 4f;
    [Tooltip("Tăng lên nếu quầng sáng bị vật khác che")]
    public int glowSortingOrder = 50;

    [Header("Chọn bằng cách CHẠM vào bi đang phát sáng")]
    public bool tapSelectBalls = true;
    [Tooltip("Chạm cách tâm bi trong bán kính này (pixel ở màn 1080p) là trúng. Tăng nếu ngón tay hay trượt")]
    public float tapRadiusPixels = 80f;
    [Tooltip("true = chạm lại đúng bi đang chọn là Duyệt luôn")]
    public bool tapSelectedAgainToConfirm = true;
    [Tooltip("true = tự chọn sẵn bi gần bi trắng nhất khi vào chế độ chọn. false = người chơi phải tự chạm")]
    public bool preselectTarget = false;

    [Header("Sau khi đã chọn 1 bi")]
    [Tooltip("Độ sáng (0..1) của các bi hợp lệ CÒN LẠI sau khi đã chọn 1 bi. 0 = tắt hẳn quầng sáng, chỉ bi đang chọn sáng.")]
    [Range(0f, 1f)] public float othersGlowAfterPick = 0f;
    [Tooltip("true = chạm vào chỗ trống (không trúng bi nào) sẽ BỎ CHỌN, các bi hợp lệ sáng lại để chọn bi khác")]
    public bool tapEmptyToClear = true;

    [Header("Vòng bám bi đang chọn (Reticle)")]
    [Tooltip("false = KHÔNG vẽ ô/vòng UI quanh bi đang chọn, chỉ dùng quầng sáng 3D (khuyến nghị). true = vẽ thêm Reticle (gán sprite hình tròn cho đẹp)")]
    public bool showReticle = false;

    [Header("Quầng sáng của bi đang chọn")]
    [Tooltip("true = quầng của bi đang chọn nằm PHẲNG TRÊN MẶT BÀN, ngay DƯỚI bi (không che thân bi). false = quầng đứng hướng về camera như các bi khác.")]
    public bool selectedGlowUnderBall = true;
    [Tooltip("Độ đậm tối đa (0..1) của quầng bi đang chọn. Thấp hơn để bi nổi lên khỏi nền.")]
    [Range(0f, 1f)] public float selectedGlowAlpha = 0.55f;
    [Tooltip("Nâng quầng khỏi mặt bàn (tỉ lệ theo đường kính bi). Nếu không thấy quầng thì tăng lên một chút (vd 0.05); nếu quầng đè lên bi thì giảm.")]
    [Range(0f, 0.3f)] public float selectedGlowLift = 0.03f;

    [Header("Joystick chọn mục tiêu")]
    [Tooltip("false = ẨN joystick (không hiện, không nhận gạt) trong chế độ chọn. Tạm ẩn trong lúc chờ creator quyết định giữ hay bỏ. Bật lại bằng ô này, không cần sửa code.")]
    public bool showJoystick = false;

    [Header("Vòng UI đánh dấu bi (tùy chọn, có thể bỏ khi đã có quầng sáng)")]
    [Tooltip("Mẫu (Image, nên kèm Button, TẮT sẵn) nhân bản cho mỗi bi hợp lệ. Để trống = không dùng.")]
    public RectTransform candidateTemplate;
    public float candidateRingSize = 60f;
    public Color candidateColor = new Color(1f, 1f, 1f, 0.4f);
    [Tooltip("true = chạm vào vòng UI của bi để chọn (cần mẫu có component Button)")]
    public bool tapToSelect = true;

    [Header("Chọn bằng joystick")]
    [Tooltip("Kích thước vòng bám bi đang chọn (đơn vị UI)")]
    public float targetRingSize = 90f;
    [Tooltip("Gạt quá ngưỡng này mới tính là 1 lần chuyển bi")]
    public float navThreshold = 0.6f;
    [Tooltip("Phải thả về dưới ngưỡng này thì lần gạt sau mới tính")]
    public float navReleaseThreshold = 0.3f;
    [Range(20f, 89f)]
    [Tooltip("Chỉ xét bi nằm trong góc này quanh hướng gạt")]
    public float navAngleLimit = 70f;

    [Header("Màu vòng bám bi đang chọn")]
    public Color validColor = new Color(0.2f, 1f, 0.4f, 0.6f);
    public Color invalidColor = new Color(1f, 0.25f, 0.25f, 0.6f);

    [Header("Chữ mặc định (khi skill không có Targeting Hint)")]
    public string targetHint = "Chọn bi đang phát sáng";

    [Header("Debug")]
    public bool verboseLog = true;

    private class Halo
    {
        public SpriteRenderer sr;
        public float diameter;
    }

    private bool wasActive;
    private BaseSkills skill;
    private BallNo targetBall;
    private readonly List<BallNo> candidates = new List<BallNo>();
    private readonly List<RectTransform> markers = new List<RectTransform>();
    private readonly Dictionary<BallNo, Halo> halos = new Dictionary<BallNo, Halo>();
    private readonly List<RaycastResult> uiHits = new List<RaycastResult>();
    private Transform glowRoot;
    private bool navLatched;
    private BallNo lastPreviewBall;
    private static Sprite glowSprite;

    // ================================================================
    private void Awake()
    {
        if (manager == null) manager = FindFirstObjectByType<SkillSelectionManager>();
        if (manager == null) Debug.LogError("[SkillTargeting] Không tìm thấy SkillSelectionManager!");
        if (cueStick == null) cueStick = FindFirstObjectByType<CueStickController>();

        if (confirmButton != null) confirmButton.onClick.AddListener(OnConfirmClicked);
        if (cancelButton != null) cancelButton.onClick.AddListener(OnCancelClicked);

        if (candidateTemplate != null) candidateTemplate.gameObject.SetActive(false);

        SetRootVisible(false);
    }

    private void OnDestroy()
    {
        if (glowRoot != null) Destroy(glowRoot.gameObject);
    }

    private void OnConfirmClicked()
    {
        if (manager == null || skill == null || manager.CurrentState != SkillSelectionManager.State.Targeting) return;
        manager.RequestConfirm(manager.ReadyPlayer, BuildData());
    }

    private void OnCancelClicked()
    {
        if (manager == null || manager.CurrentState != SkillSelectionManager.State.Targeting) return;
        manager.RequestCancel(manager.ReadyPlayer);
    }

    private SkillTargetData BuildData()
    {
        SkillTargetData d = new SkillTargetData();
        d.ball = targetBall;
        return d;
    }

    // ================================================================
    private void LateUpdate()
    {
        if (manager == null) return;

        bool active = manager.CurrentState == SkillSelectionManager.State.Targeting;

        if (active && !wasActive) OnEnter();
        else if (!active && wasActive) OnExit();
        wasActive = active;

        SetRootVisible(active);
        if (!active || skill == null) return;

        Camera cam = GetCamera();
        if (cam == null) return;

        HandleTapSelect(cam);
        UpdateTarget(cam);
        UpdateGlows(cam);
        UpdateCandidateMarkers(cam);

        if (timerText != null)
            timerText.text = manager.SkillTimeTotal > 0f ? Mathf.CeilToInt(manager.SkillTimeLeft).ToString() : "";
    }

    private void OnEnter()
    {
        skill = manager.TargetingSkill;
        navLatched = false;

        if (skill == null)
        {
            Debug.LogWarning("[SkillTargeting] Vào chế độ chọn nhưng manager không có TargetingSkill");
            return;
        }

        SnapToAnchor(joystick != null ? joystick.transform as RectTransform : null);
        if (joystick != null) joystick.ResetValue();

        if (joystick != null) joystick.gameObject.SetActive(showJoystick);

        if (skillLogo != null)
        {
            Sprite sp = skill.icon != null ? skill.icon : skill.skillIcon;
            skillLogo.sprite = sp;
            skillLogo.enabled = sp != null;
        }

        if (hintText != null)
            hintText.text = string.IsNullOrEmpty(skill.targetingHint) ? targetHint : skill.targetingHint;

        GlaszekManager g = PlayerManagerRegistry.Get(manager.ReadyPlayer);

        BuildCandidates(g);
        EnsureMarkers(candidates.Count);
        EnsureHalos();

        targetBall = preselectTarget ? FindNearestTo(CueBallPos()) : null;

        Log($"VÀO chọn MỤC TIÊU | {skill.skillName} | {candidates.Count} bi hợp lệ (đang phát sáng) | chọn sẵn: {(targetBall != null ? targetBall.name : "không")} | livePreview={skill.livePreview}");

        // Xem trước trực tiếp: tạo bản xem trước tại bi ban đầu (có thể chưa có bi nào được chọn)
        lastPreviewBall = targetBall;
        if (skill.livePreview)
        {
            skill.BeginPreview(g != null ? g.gameObject : null, g, BuildData());
            Log("BeginPreview");
        }
    }

    private void OnExit()
    {
        if (joystick != null) joystick.ResetValue();
        HideAllMarkers();
        HideAllGlows();
        SetReticleVisible(false);
        skill = null;
        targetBall = null;
        candidates.Clear();
        Log("THOÁT chế độ chọn");
    }

    // ================================================================
    // CHỌN MỤC TIÊU
    // ================================================================
    private void UpdateTarget(Camera cam)
    {
        //Vector2 v = joystick != null ? joystick.Value : Vector2.zero;
        Vector2 v = (showJoystick && joystick != null) ? joystick.Value : Vector2.zero;
        float mag = v.magnitude;

        if (mag < navReleaseThreshold)
        {
            navLatched = false;
        }
        else if (mag >= navThreshold && !navLatched)
        {
            navLatched = true;
            NavigateTarget(cam, v / mag);
        }

        bool valid = targetBall != null && targetBall.gameObject.activeInHierarchy;
        if (confirmButton != null) confirmButton.interactable = valid;
        SetReticleColor(valid);

        NotifyPreview();

        //if (reticle == null) return;
        if (!showReticle) { SetReticleVisible(false); return; }

        if (reticle == null) return;

        if (!valid) { SetReticleVisible(false); return; }

        Vector3 sp = cam.WorldToScreenPoint(targetBall.transform.position);
        if (sp.z <= 0f) { SetReticleVisible(false); return; }

        SetReticleVisible(true);
        reticle.position = new Vector3(sp.x, sp.y, 0f);
        reticle.sizeDelta = Vector2.one * targetRingSize;
    }

    private void BuildCandidates(GlaszekManager g)
    {
        candidates.Clear();

        BallNo[] all = FindObjectsByType<BallNo>(FindObjectsSortMode.None);
        for (int i = 0; i < all.Length; i++)
        {
            BallNo b = all[i];
            if (b == null || b.isCueBall || !b.gameObject.activeInHierarchy) continue;
            if (!skill.IsValidTarget(b, g)) continue;
            candidates.Add(b);
        }
    }

    private BallNo FindNearestTo(Vector3 p)
    {
        BallNo best = null;
        float bestSq = float.MaxValue;

        for (int i = 0; i < candidates.Count; i++)
        {
            BallNo c = candidates[i];
            if (c == null || !c.gameObject.activeInHierarchy) continue;

            Vector3 d = c.transform.position - p;
            d.y = 0f;
            float sq = d.sqrMagnitude;
            if (sq < bestSq) { bestSq = sq; best = c; }
        }

        return best;
    }

    private Vector3 CueBallPos()
    {
        return cueStick != null && cueStick.cueBall != null ? cueStick.cueBall.position : Vector3.zero;
    }

    // Chọn bi gần nhất theo HƯỚNG GẠT trên màn hình (như điều hướng bằng tay cầm)
    private void NavigateTarget(Camera cam, Vector2 dir)
    {
        if (candidates.Count == 0) return;

        // Chưa chọn bi nào: gạt lần đầu chọn bi gần bi trắng nhất
        if (targetBall == null || !targetBall.gameObject.activeInHierarchy)
        {
            targetBall = FindNearestTo(CueBallPos());
            Log($"Gạt joystick -> chọn bi gần bi trắng nhất: {(targetBall != null ? targetBall.name : "không có")}");
            return;
        }

        Vector3 cur = cam.WorldToScreenPoint(targetBall.transform.position);
        float cosLimit = Mathf.Cos(navAngleLimit * Mathf.Deg2Rad);

        BallNo best = null;
        float bestScore = float.MaxValue;

        for (int i = 0; i < candidates.Count; i++)
        {
            BallNo c = candidates[i];
            if (c == null || c == targetBall || !c.gameObject.activeInHierarchy) continue;

            Vector3 sp = cam.WorldToScreenPoint(c.transform.position);
            if (sp.z <= 0f) continue;

            Vector2 delta = new Vector2(sp.x - cur.x, sp.y - cur.y);
            float dist = delta.magnitude;
            if (dist < 1f) continue;

            float cos = Vector2.Dot(delta / dist, dir);
            if (cos < cosLimit) continue;

            float score = dist * (1.5f - cos); // gần + đúng hướng thì điểm thấp
            if (score < bestScore) { bestScore = score; best = c; }
        }

        if (best != null)
        {
            targetBall = best;
            Log($"Chuyển mục tiêu -> {best.name} (gạt {dir})");
        }
        else
        {
            Log($"Không có bi nào theo hướng gạt {dir}");
        }
    }

    // ================================================================
    // CHẠM VÀO BI ĐANG PHÁT SÁNG
    // ================================================================
    private void HandleTapSelect(Camera cam)
    {
        if (!tapSelectBalls) return;
        if (!Input.GetMouseButtonDown(0)) return; // trên điện thoại, chạm ngón đầu tiên được Unity giả lập thành chuột trái

        Vector2 pos = Input.mousePosition;

        // Chạm trúng nút / joystick thì để UI tự xử lý
        if (TapBlockedByUI(pos)) return;

        float radius = Mathf.Max(25f, tapRadiusPixels * (Screen.height / 1080f));
        float best = radius;
        BallNo hit = null;

        for (int i = 0; i < candidates.Count; i++)
        {
            BallNo c = candidates[i];
            if (c == null || !c.gameObject.activeInHierarchy) continue;

            Vector3 sp = cam.WorldToScreenPoint(c.transform.position);
            if (sp.z <= 0f) continue;

            float d = Vector2.Distance(pos, new Vector2(sp.x, sp.y));
            if (d < best) { best = d; hit = c; }
        }

        //if (hit == null)
        //{
        //    Log($"Chạm tại {pos} nhưng không trúng bi sáng nào (bán kính {radius:0}px)");
        //    return;
        //}

        if (hit == null)
        {
            // Chạm vào chỗ trống: bỏ chọn, các bi hợp lệ sáng lại để chọn bi khác
            if (tapEmptyToClear && targetBall != null)
            {
                Log($"Chạm chỗ trống tại {pos} -> BỎ CHỌN {targetBall.name}, các bi hợp lệ sáng lại");
                targetBall = null;
                return;
            }

            Log($"Chạm tại {pos} nhưng không trúng bi sáng nào (bán kính {radius:0}px)");
            return;
        }

        // Chạm lại đúng bi đang chọn = Duyệt
        if (tapSelectedAgainToConfirm && hit == targetBall)
        {
            Log($"Chạm lại bi đang chọn ({hit.name}) -> DUYỆT");
            manager.RequestConfirm(manager.ReadyPlayer, BuildData());
            return;
        }

        targetBall = hit;
        Log($"Chạm chọn mục tiêu -> {hit.name}");
    }

    // Chỉ UI TƯƠNG TÁC (nút, joystick, slider...) mới chặn lần chạm; chữ và hình nền HUD thì không
    private bool TapBlockedByUI(Vector2 screenPos)
    {
        if (EventSystem.current == null) return false;

        PointerEventData ped = new PointerEventData(EventSystem.current);
        ped.position = screenPos;

        uiHits.Clear();
        EventSystem.current.RaycastAll(ped, uiHits);

        for (int i = 0; i < uiHits.Count; i++)
        {
            GameObject go = uiHits[i].gameObject;
            if (go == null) continue;

            if (ExecuteEvents.GetEventHandler<IPointerClickHandler>(go) != null ||
                ExecuteEvents.GetEventHandler<IPointerDownHandler>(go) != null ||
                ExecuteEvents.GetEventHandler<IDragHandler>(go) != null)
            {
                Log($"Chạm bị UI '{go.name}' chặn -> không chọn bi");
                return true;
            }
        }

        return false;
    }

    // ================================================================
    // QUẦNG SÁNG QUANH BI
    // ================================================================
    private void EnsureHalos()
    {
        if (!glowCandidates) return;

        // Dọn quầng của bi đã bị hủy
        List<BallNo> dead = null;
        foreach (KeyValuePair<BallNo, Halo> kv in halos)
        {
            if (kv.Key != null) continue;
            if (dead == null) dead = new List<BallNo>();
            dead.Add(kv.Key);
        }
        if (dead != null)
        {
            for (int i = 0; i < dead.Count; i++)
            {
                Halo old = halos[dead[i]];
                if (old != null && old.sr != null) Destroy(old.sr.gameObject);
                halos.Remove(dead[i]);
            }
        }

        if (glowRoot == null)
        {
            GameObject root = new GameObject("TargetGlowRoot");
            glowRoot = root.transform;
        }

        for (int i = 0; i < candidates.Count; i++)
        {
            BallNo b = candidates[i];
            if (b == null || halos.ContainsKey(b)) continue;

            GameObject go = new GameObject("TargetGlow_" + b.name);
            go.transform.SetParent(glowRoot, false);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetGlowSprite();
            sr.sortingOrder = glowSortingOrder;
            go.SetActive(false);

            Halo h = new Halo();
            h.sr = sr;
            h.diameter = MeasureBall(b);
            halos[b] = h;
        }
    }

    private void UpdateGlows(Camera cam)
    {
        //if (!glowCandidates) return;

        //float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * glowPulseSpeed);
        //bool anySelected = targetBall != null && targetBall.gameObject.activeInHierarchy;

        //foreach (KeyValuePair<BallNo, Halo> kv in halos)
        //{
        //    BallNo b = kv.Key;
        //    Halo h = kv.Value;
        //    if (h == null || h.sr == null) continue;

        //    bool isCandidate = b != null && b.gameObject.activeInHierarchy && candidates.Contains(b);
        //    bool selected = isCandidate && b == targetBall;

        //    // Đã chọn 1 bi: các bi còn lại tắt sáng (hoặc mờ đi theo Others Glow After Pick)
        //    float factor = (!selected && anySelected) ? othersGlowAfterPick : 1f;

        //    if (!isCandidate || factor <= 0.001f)
        //    {
        //        if (h.sr.gameObject.activeSelf) h.sr.gameObject.SetActive(false);
        //        continue;
        //    }

        //    if (!h.sr.gameObject.activeSelf) h.sr.gameObject.SetActive(true);

        //    Transform t = h.sr.transform;
        //    t.position = b.transform.position;
        //    t.rotation = cam.transform.rotation; // luôn hướng về camera

        //    float scale = h.diameter * (selected ? glowSelectedScale : glowScale) * (1f + 0.06f * pulse);
        //    t.localScale = new Vector3(scale, scale, 1f);

        //    Color c = selected ? glowSelectedColor : glowColor;
        //    c.a = Mathf.Lerp(glowMinAlpha, glowMaxAlpha, pulse) * (selected ? 1f : 0.85f) * factor;
        //    h.sr.color = c;
        //}

        if (!glowCandidates) return;

        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * glowPulseSpeed);
        bool anySelected = targetBall != null && targetBall.gameObject.activeInHierarchy;

        foreach (KeyValuePair<BallNo, Halo> kv in halos)
        {
            BallNo b = kv.Key;
            Halo h = kv.Value;
            if (h == null || h.sr == null) continue;

            bool isCandidate = b != null && b.gameObject.activeInHierarchy && candidates.Contains(b);
            bool selected = isCandidate && b == targetBall;

            // Đã chọn 1 bi: các bi còn lại tắt sáng (hoặc mờ đi theo Others Glow After Pick)
            float factor = (!selected && anySelected) ? othersGlowAfterPick : 1f;

            if (!isCandidate || factor <= 0.001f)
            {
                if (h.sr.gameObject.activeSelf) h.sr.gameObject.SetActive(false);
                continue;
            }

            if (!h.sr.gameObject.activeSelf) h.sr.gameObject.SetActive(true);

            Transform t = h.sr.transform;

            if (selected && selectedGlowUnderBall)
            {
                // Nằm PHẲNG trên mặt bàn, ngay DƯỚI bi: bi che phần giữa nên chỉ thấy vành sáng quanh chân bi
                float radius = h.diameter * 0.5f;
                t.position = b.transform.position + Vector3.down * (radius - h.diameter * selectedGlowLift);
                t.rotation = Quaternion.Euler(90f, 0f, 0f);
            }
            else
            {
                t.position = b.transform.position;
                t.rotation = cam.transform.rotation; // đứng, luôn hướng về camera
            }

            float scale = h.diameter * (selected ? glowSelectedScale : glowScale) * (1f + 0.06f * pulse);
            t.localScale = new Vector3(scale, scale, 1f);

            // Bi mục tiêu: sáng rõ; bi đang chọn: đậm vừa phải để bi nổi lên khỏi nền
            float a = selected
                ? selectedGlowAlpha * (0.85f + 0.15f * pulse)
                : Mathf.Lerp(glowMinAlpha, glowMaxAlpha, pulse);

            Color c = selected ? glowSelectedColor : glowColor;
            c.a = a * factor;
            h.sr.color = c;
        }
    }

    private void HideAllGlows()
    {
        foreach (KeyValuePair<BallNo, Halo> kv in halos)
        {
            Halo h = kv.Value;
            if (h != null && h.sr != null && h.sr.gameObject.activeSelf) h.sr.gameObject.SetActive(false);
        }
    }

    // Đường kính bi trên thế giới (để quầng sáng tự co giãn theo cỡ bi)
    private float MeasureBall(BallNo b)
    {
        Renderer r = null;

        BallOwnership ow = b.GetComponent<BallOwnership>();
        if (ow != null && ow.targetRenderer != null) r = ow.targetRenderer;
        if (r == null) r = b.GetComponentInChildren<Renderer>();

        if (r == null) return 0.25f;

        Vector3 s = r.bounds.size;
        float d = Mathf.Max(s.x, s.z);
        return d > 0.001f ? d : 0.25f;
    }

    // Tạo quầng sáng hình tròn mềm bằng code (không cần asset, không cần shader riêng)
    private static Sprite GetGlowSprite()
    {
        if (glowSprite != null) return glowSprite;

        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        float radius = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), center) / radius;
                float a = Mathf.Clamp01(1f - d);
                a = Mathf.Pow(a, 1.6f); // mềm dần ra mép
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }

        tex.Apply();

        // pixelsPerUnit = size nên sprite rộng đúng 1 đơn vị thế giới (scale = đường kính mong muốn)
        glowSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return glowSprite;
    }

    // ================================================================
    // VÒNG UI ĐÁNH DẤU BI (TÙY CHỌN)
    // ================================================================
    private void EnsureMarkers(int count)
    {
        if (candidateTemplate == null) return;

        while (markers.Count < count)
        {
            RectTransform m = Instantiate(candidateTemplate, candidateTemplate.parent);
            m.name = $"CandidateMarker_{markers.Count}";
            m.SetSiblingIndex(candidateTemplate.GetSiblingIndex() + 1);

            Image img = m.GetComponent<Image>();
            if (img != null)
            {
                img.color = candidateColor;
                img.raycastTarget = tapToSelect;
            }

            Button b = m.GetComponent<Button>();
            if (b != null)
            {
                int idx = markers.Count;
                b.onClick.RemoveAllListeners();
                if (tapToSelect) b.onClick.AddListener(() => OnMarkerClicked(idx));
                else b.interactable = false;
            }

            m.gameObject.SetActive(false);
            markers.Add(m);
        }
    }

    private void UpdateCandidateMarkers(Camera cam)
    {
        bool hideOtherMarkers = targetBall != null && othersGlowAfterPick <= 0.001f;

        for (int i = 0; i < markers.Count; i++)
        {
            RectTransform m = markers[i];
            if (m == null) continue;

            bool show = false;

            if (i < candidates.Count)
            {
                BallNo b = candidates[i];

                //if (b != null && b.gameObject.activeInHierarchy && b != targetBall)
                if (b != null && b.gameObject.activeInHierarchy && b != targetBall && !hideOtherMarkers)
                {
                    Vector3 sp = cam.WorldToScreenPoint(b.transform.position);
                    if (sp.z > 0f)
                    {
                        m.position = new Vector3(sp.x, sp.y, 0f);
                        m.sizeDelta = Vector2.one * candidateRingSize;
                        show = true;
                    }
                }
            }

            if (m.gameObject.activeSelf != show) m.gameObject.SetActive(show);
        }
    }

    private void HideAllMarkers()
    {
        for (int i = 0; i < markers.Count; i++)
            if (markers[i] != null && markers[i].gameObject.activeSelf) markers[i].gameObject.SetActive(false);
    }

    private void OnMarkerClicked(int idx)
    {
        if (manager == null || skill == null || manager.CurrentState != SkillSelectionManager.State.Targeting) return;
        if (idx < 0 || idx >= candidates.Count) return;

        BallNo b = candidates[idx];
        if (b == null || !b.gameObject.activeInHierarchy) return;

        targetBall = b;
        Log($"Chạm vòng UI chọn mục tiêu -> {b.name}");
    }

    // ================================================================
    // XEM TRƯỚC TRỰC TIẾP
    // ================================================================
    private void NotifyPreview()
    {
        if (skill == null || !skill.livePreview) return;
        if (targetBall == lastPreviewBall) return;

        lastPreviewBall = targetBall;
        GlaszekManager g = PlayerManagerRegistry.Get(manager.ReadyPlayer);
        skill.UpdatePreview(g, BuildData());
    }

    // ================================================================
    // HELPERS
    // ================================================================
    private Camera GetCamera()
    {
        if (cueStick != null && cueStick.mainCamera != null) return cueStick.mainCamera;
        return Camera.main;
    }

    private void SetRootVisible(bool visible)
    {
        if (rootGroup == null) return;
        rootGroup.alpha = visible ? 1f : 0f;
        rootGroup.blocksRaycasts = visible;
        rootGroup.interactable = visible;
    }

    private void SetReticleVisible(bool visible)
    {
        //if (reticleImage != null && reticleImage.enabled != visible) reticleImage.enabled = visible;
        if (reticleImage != null)
        {
            if (reticleImage.enabled != visible) reticleImage.enabled = visible;
        }
        else if (reticle != null && reticle.gameObject.activeSelf != visible)
        {
            reticle.gameObject.SetActive(visible);
        }
    }

    private void SetReticleColor(bool valid)
    {
        if (reticleImage != null) reticleImage.color = valid ? validColor : invalidColor;
    }

    private void SnapToAnchor(RectTransform rt)
    {
        if (rt == null || joystickAnchor == null) return;

        Vector3 anchorCenter = joystickAnchor.TransformPoint(joystickAnchor.rect.center);
        Vector3 center = rt.TransformPoint(rt.rect.center);
        rt.position += anchorCenter - center;
    }

    private void Log(string msg)
    {
        if (verboseLog) Debug.Log($"[SkillTargeting] {msg}");
    }
}
