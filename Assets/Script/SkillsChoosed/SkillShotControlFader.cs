using UnityEngine;

/// <summary>
/// Fades shot controls (power slider, joystick, etc.) in/out based on skill phase state.
/// Extracted from SkillSelectionUI to reduce god-class responsibilities.
/// </summary>
public class SkillShotControlFader : MonoBehaviour
{
    [Header("Điều khiển cú đánh: ẩn khi đang chọn skill / đang đánh, hiện lại khi sẵn sàng đánh")]
    [Tooltip("Kéo vào: thanh lực, joystick english, panel chọn bi. Nên là object GỐC của từng thứ.")]
    public GameObject[] shotControls = new GameObject[0];
    [Tooltip("Tốc độ mờ dần / hiện dần. 0 = đổi tức thì")]
    public float controlsFadeSpeed = 10f;
    [Tooltip("Để trống sẽ tự tìm")]
    public CueStickController cueStick;

    [Header("Joystick nhường chỗ cho nút skill (cùng một vị trí)")]
    [Tooltip("Object nhường chỗ trong lúc skill READY. Mỗi object ở đây PHẢI cũng nằm trong danh sách Shot Controls.")]
    public GameObject[] hideWhileSkillReady = new GameObject[0];

    private CanvasGroup[] _shotControlGroups = new CanvasGroup[0];
    private bool[] _hideInReady = new bool[0];
    private bool _shotControlsVisibleLast = true;
    private bool _lastSkillReady = false;

    public void SetManager(SkillSelectionManager manager)
    {
        if (cueStick == null) cueStick = GameServices.CueStickController;
        if (cueStick == null) Debug.LogWarning("[SkillShotControlFader] Không tìm thấy CueStickController");
    }

    public void InitShotControls()
    {
        if (shotControls == null) shotControls = new GameObject[0];

        _shotControlGroups = new CanvasGroup[shotControls.Length];
        _hideInReady = new bool[shotControls.Length];

        for (int i = 0; i < shotControls.Length; i++)
        {
            GameObject go = shotControls[i];
            if (go == null)
            {
                Debug.LogWarning($"[SkillShotControlFader] shotControls[{i}] đang trống");
                continue;
            }

            CanvasGroup cg = go.GetComponent<CanvasGroup>();
            if (cg == null) cg = go.AddComponent<CanvasGroup>();
            _shotControlGroups[i] = cg;

            if (hideWhileSkillReady != null)
            {
                for (int k = 0; k < hideWhileSkillReady.Length; k++)
                    if (hideWhileSkillReady[k] == go) _hideInReady[i] = true;
            }
        }

        if (hideWhileSkillReady != null)
        {
            for (int k = 0; k < hideWhileSkillReady.Length; k++)
            {
                GameObject h = hideWhileSkillReady[k];
                if (h == null) continue;

                bool found = false;
                for (int i = 0; i < shotControls.Length; i++)
                    if (shotControls[i] == h) found = true;

                if (!found)
                    Debug.LogWarning($"[SkillShotControlFader] '{h.name}' nằm trong Hide While Skill Ready nhưng KHÔNG nằm trong Shot Controls -> không có tác dụng.");
            }
        }
    }

    public void UpdateShotControls()
    {
        if (cueStick == null || _shotControlGroups == null) return;

        bool baseVisible = cueStick.ShotControlsVisible;
        bool skillPhase = SkillSelectionManager.ShouldHideStickAndJoystick();

        if (baseVisible != _shotControlsVisibleLast)
        {
            _shotControlsVisibleLast = baseVisible;
            Debug.Log($"[SkillShotControlFader] Điều khiển cú đánh {(baseVisible ? "HIỆN" : "ẨN")} | skillState={SkillSelectionManager.Instance.CurrentState}");
        }

        if (skillPhase != _lastSkillReady)
        {
            _lastSkillReady = skillPhase;
            Debug.Log(skillPhase
                ? "[SkillShotControlFader] Giai đoạn skill BẮT ĐẦU: joystick ẨN cho tới khi skill kết thúc"
                : "[SkillShotControlFader] Giai đoạn skill KẾT THÚC: joystick được phép HIỆN lại");
        }

        for (int i = 0; i < _shotControlGroups.Length; i++)
        {
            CanvasGroup cg = _shotControlGroups[i];
            if (cg == null) continue;

            bool visible = baseVisible && !(_hideInReady[i] && skillPhase);

            float target = visible ? 1f : 0f;
            cg.alpha = controlsFadeSpeed > 0f
                ? Mathf.MoveTowards(cg.alpha, target, Time.unscaledDeltaTime * controlsFadeSpeed)
                : target;

            cg.blocksRaycasts = visible;
            cg.interactable = visible;
        }
    }
}
