using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Renders skill selection slots (skill1, skill2, skill3) for both players.
/// Extracted from SkillSelectionUI to reduce god-class responsibilities.
/// </summary>
public class SkillSlotRenderer : MonoBehaviour
{
    public enum LockedDisplayMode { Off, Flash, UntilShot }

    [System.Serializable]
    public class SlotUI
    {
        public Button button;
        public Image icon;
        public TMP_Text nameText;
        public TMP_Text costText;
        [Tooltip("Lớp phủ tối + icon khóa, bật khi skill bị khóa")]
        public GameObject lockOverlay;
        [Tooltip("Viền/hiệu ứng đỏ, chỉ bật cho skill đã giành nhưng hết hạn")]
        public GameObject expiredHighlight;

        [System.NonSerialized] public CanvasGroup group;
        [System.NonSerialized] public Graphic graphic;
        [System.NonSerialized] public Color baseColor = Color.white;
    }

    [Header("Slots: đúng thứ tự Skill1, Skill2, Skill3")]
    public SlotUI[] player1Slots = new SlotUI[3];
    public SlotUI[] player2Slots = new SlotUI[3];

    [Header("Look: bình thường")]
    public float litAlpha = 1f;
    public float dimAlpha = 0.3f;

    [Header("Look: skill bị khóa (cooldown) - mặc định TẮT")]
    [Tooltip("Off = không hiện gì. Flash = hiện vài giây rồi ẩn. UntilShot = giữ tới khi bắt đầu cú đánh.")]
    public LockedDisplayMode lockedDisplay = LockedDisplayMode.Off;
    public float lockedFlashSeconds = 2.5f;
    public float lockedAlpha = 0.45f;
    public Color lockedTint = new Color(0.45f, 0.45f, 0.45f, 1f);
    public Color expiredTint = new Color(0.9f, 0.25f, 0.25f, 1f);
    public float pulseSpeed = 6f;

    private SkillSelectionManager _manager;

    public void SetManager(SkillSelectionManager manager)
    {
        _manager = manager;
    }

    public void InitSlots(SlotUI[] slots, int player)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            SlotUI slot = slots[i];
            if (slot == null || slot.button == null)
            {
                Debug.LogWarning($"[SkillSlotRenderer] P{player} slot{i + 1} chưa gán Button!");
                continue;
            }

            slot.group = slot.button.GetComponent<CanvasGroup>();
            if (slot.group == null) slot.group = slot.button.gameObject.AddComponent<CanvasGroup>();

            slot.graphic = slot.button.targetGraphic;
            if (slot.graphic != null) slot.baseColor = slot.graphic.color;

            if (slot.lockOverlay != null) slot.lockOverlay.SetActive(false);
            if (slot.expiredHighlight != null) slot.expiredHighlight.SetActive(false);

            int p = player;
            int s = i + 1;
            slot.button.onClick.AddListener(() =>
            {
                if (_manager != null) _manager.RequestSkill(p, s);
            });
        }
    }

    public void RefreshSkillInfo()
    {
        FillInfo(player1Slots, 1);
        FillInfo(player2Slots, 2);
    }

    private void FillInfo(SlotUI[] slots, int player)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            SlotUI slot = slots[i];
            if (slot == null || slot.button == null) continue;

            BaseSkills skill = _manager.GetSkill(player, i + 1);
            slot.button.gameObject.SetActive(skill != null);
            if (skill == null) continue;

            if (slot.nameText != null) slot.nameText.text = skill.skillName;
            if (slot.costText != null) slot.costText.text = skill.staminaCost.ToString();
            if (slot.icon != null)
            {
                Sprite sp = skill.icon != null ? skill.icon : skill.skillIcon;
                slot.icon.sprite = sp;
                slot.icon.enabled = sp != null;
            }
        }
    }

    public void RefreshSlots(SlotUI[] slots, int player)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            SlotUI slot = slots[i];
            if (slot == null || slot.button == null || !slot.button.gameObject.activeSelf) continue;

            bool lit = _manager.IsSlotLit(player, i + 1);
            slot.button.interactable = lit;
            if (slot.group != null) slot.group.alpha = lit ? litAlpha : dimAlpha;

            if (slot.graphic != null) slot.graphic.color = slot.baseColor;
            if (slot.lockOverlay != null) slot.lockOverlay.SetActive(false);
            if (slot.expiredHighlight != null) slot.expiredHighlight.SetActive(false);
        }
    }

    public void RefreshSlotsLocked(SlotUI[] slots, int player)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            SlotUI slot = slots[i];
            if (slot == null || slot.button == null || !slot.button.gameObject.activeSelf) continue;

            bool expired = _manager.LockedPlayer == player && _manager.LockedSlot == i + 1;
            slot.button.interactable = false;

            if (expired)
            {
                float pulse = 0.85f + 0.15f * Mathf.Sin(Time.unscaledTime * pulseSpeed);
                if (slot.group != null) slot.group.alpha = pulse;
                if (slot.graphic != null) slot.graphic.color = expiredTint;
                if (slot.costText != null)
                    slot.costText.text = _manager.LockedPenalty > 0f ? $"LOCKED -{_manager.LockedPenalty:0.#}" : "LOCKED";
            }
            else
            {
                if (slot.group != null) slot.group.alpha = lockedAlpha;
                if (slot.graphic != null) slot.graphic.color = lockedTint;
            }

            if (slot.lockOverlay != null) slot.lockOverlay.SetActive(true);
            if (slot.expiredHighlight != null) slot.expiredHighlight.SetActive(expired);
        }
    }

    public bool ShouldShowLocked()
    {
        if (lockedDisplay == LockedDisplayMode.Off || !_manager.LockFeedbackActive) return false;
        if (lockedDisplay == LockedDisplayMode.UntilShot) return true;
        return Time.unscaledTime - _manager.LockFeedbackTime < lockedFlashSeconds;
    }
}
