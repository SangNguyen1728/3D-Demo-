using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages the toggle skill badge logo shown under joystick.
/// Extracted from SkillSelectionUI to reduce god-class responsibilities.
/// </summary>
public class SkillBadgeUI : MonoBehaviour
{
    [Header("Logo phép Toggle (dưới joystick, tới khi bắt đầu cú đánh kế tiếp)")]
    [Tooltip("Object chứa logo (ẩn mặc định). Đặt nó DƯỚI joystick trong Editor.")]
    public GameObject toggleBadge;
    public Image toggleBadgeIcon;
    public TMP_Text toggleBadgeLabel;

    private SkillSelectionManager _manager;
    private bool _badgeShownLast = false;

    public void SetManager(SkillSelectionManager manager)
    {
        _manager = manager;
    }

    public void UpdateToggleBadge()
    {
        if (toggleBadge == null || _manager == null) return;

        BaseSkills skill = _manager.BadgeSkill;
        bool show = skill != null && _manager.BadgeVisible;

        if (show != _badgeShownLast)
        {
            _badgeShownLast = show;
            toggleBadge.SetActive(show);
            Debug.Log($"[SkillBadgeUI] Logo bật tắt {(show ? "HIỆN: " + skill.skillName : "ẨN")}");
        }

        if (!show) return;

        if (toggleBadgeIcon != null)
        {
            Sprite sp = skill.icon != null ? skill.icon : skill.skillIcon;
            toggleBadgeIcon.sprite = sp;
            toggleBadgeIcon.enabled = sp != null;
        }

        if (toggleBadgeLabel != null && toggleBadgeLabel.text != skill.skillName)
            toggleBadgeLabel.text = skill.skillName;
    }
}
