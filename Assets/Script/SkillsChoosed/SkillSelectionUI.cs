using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(100)]
public class SkillSelectionUI : MonoBehaviour
{
    [Header("Manager (để trống sẽ tự tìm)")]
    public SkillSelectionManager manager;

    [Header("Thanh giành skill (panel DUY NHẤT, 6 nút)")]
    public CanvasGroup rootGroup;
    public TMP_Text countdownText;

    [Header("Thông báo")]
    public TMP_Text messageText;
    public float messageDuration = 1.5f;

    // Sub-renderers (assign in Inspector, or auto-find children)
    public SkillSlotRenderer slotRenderer;
    public SkillUseButtonRenderer useButtonRenderer;
    public SkillShotControlFader shotControlFader;
    public SkillBadgeUI badgeUI;

    private SkillSelectionState.State _lastState = SkillSelectionState.State.Idle;

    void Awake()
    {
        if (manager == null) manager = SkillSelectionManager.Instance;
        if (manager == null)
        {
            Debug.LogError("[SkillUI] Không tìm thấy SkillSelectionManager!");
            return;
        }

        // Auto-assign sub-renderers if not set
        if (slotRenderer == null) slotRenderer = GetComponentInChildren<SkillSlotRenderer>();
        if (useButtonRenderer == null) useButtonRenderer = GetComponentInChildren<SkillUseButtonRenderer>();
        if (shotControlFader == null) shotControlFader = GetComponentInChildren<SkillShotControlFader>();
        if (badgeUI == null) badgeUI = GetComponentInChildren<SkillBadgeUI>();

        // Wire managers to sub-renderers
        if (slotRenderer != null) slotRenderer.SetManager(manager);
        if (useButtonRenderer != null) useButtonRenderer.SetManager(manager);
        if (shotControlFader != null) shotControlFader.SetManager(manager);
        if (badgeUI != null) badgeUI.SetManager(manager);

        // Initialize sub-renderers with serialized fields from this GameObject
        InitSubRenderers();

        SetPanelVisible(false, false);
        if (messageText != null) messageText.text = "";
    }

    private void InitSubRenderers()
    {
        // Pass serialized fields from this GameObject to sub-renderers
        if (slotRenderer != null)
        {
            // Copy serialized slot arrays via reflection-free approach:
            // The sub-renderer has its own serialized fields; user should assign them directly
            // in Inspector on the child GameObjects.
        }

        if (useButtonRenderer != null)
        {
            // Similarly, useButtonRenderer has its own serialized fields
        }

        if (shotControlFader != null)
        {
            shotControlFader.InitShotControls();
        }
    }

    void LateUpdate()
    {
        if (manager == null) return;

        SkillSelectionState.State st = manager.CurrentState;
        bool selecting = st == SkillSelectionState.State.Selecting;

        bool showLocked = !selecting
                         && st != SkillSelectionState.State.Ready
                         && st != SkillSelectionState.State.Targeting
                         && st != SkillSelectionState.State.Performing
                         && (slotRenderer != null && slotRenderer.ShouldShowLocked());

        SetPanelVisible(selecting || showLocked, selecting);

        if (useButtonRenderer != null)
            useButtonRenderer.UpdateUseButtons(st);

        if (shotControlFader != null)
            shotControlFader.UpdateShotControls();

        if (badgeUI != null)
            badgeUI.UpdateToggleBadge();

        if (_lastState != st)
        {
            if (selecting && slotRenderer != null)
                slotRenderer.RefreshSkillInfo();
            _lastState = st;
        }

        if (selecting)
        {
            if (slotRenderer != null)
            {
                slotRenderer.RefreshSlots(slotRenderer.player1Slots, 1);
                slotRenderer.RefreshSlots(slotRenderer.player2Slots, 2);
            }

            if (countdownText != null)
                countdownText.text = $"P{manager.TurnPlayer}\n{Mathf.CeilToInt(manager.TimeLeft)}";
        }
        else if (showLocked)
        {
            if (slotRenderer != null)
            {
                slotRenderer.RefreshSlotsLocked(slotRenderer.player1Slots, 1);
                slotRenderer.RefreshSlotsLocked(slotRenderer.player2Slots, 2);
            }

            if (countdownText != null) countdownText.text = "LOCKED";
        }

        if (messageText != null)
        {
            bool show = Time.unscaledTime - manager.LastMessageTime < messageDuration;
            messageText.text = show ? manager.LastMessage : "";
        }
    }

    private void SetPanelVisible(bool visible, bool interactive)
    {
        if (rootGroup == null) return;
        rootGroup.alpha = visible ? 1f : 0f;
        rootGroup.blocksRaycasts = visible && interactive;
        rootGroup.interactable = visible && interactive;
    }
}
