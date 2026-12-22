using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Renders skill use buttons (skill HUD buttons that appear when READY).
/// Extracted from SkillSelectionUI to reduce god-class responsibilities.
/// </summary>
public class SkillUseButtonRenderer : MonoBehaviour
{
    [System.Serializable]
    public class UseButtonUI
    {
        public Button button;
        [Tooltip("Text (TMP) con của nút: sẽ hiện tên skill thật của người đang giữ skill")]
        public TMP_Text label;
        [Tooltip("Image con để hiện icon skill")]
        public Image icon;
        [Tooltip("Image kiểu Filled / Radial 360 nằm trong nút, hiện vòng đếm ngược thời gian dùng skill")]
        public Image cooldownFill;

        [System.NonSerialized] public CanvasGroup group;
        [System.NonSerialized] public bool shown;
    }

    [Header("Nút skill HUD (3 nút tròn bên trái): chỉ hiện khi giành được skill")]
    [Tooltip("Nút dùng skill, đúng thứ tự slot 1, 2, 3. Nếu P2 không có bộ riêng thì đây là bộ DÙNG CHUNG cho cả hai người")]
    public UseButtonUI[] player1UseButtons = new UseButtonUI[3];
    [Tooltip("Nút dùng skill của P2. Để Size = 0 (trống) nếu cả hai người dùng chung bộ nút của P1")]
    public UseButtonUI[] player2UseButtons = new UseButtonUI[0];

    [Tooltip("true = khi người NGOÀI lượt giữ skill, chữ trên nút HUD thêm tên người đó (vd 'P2: Rabbit 2.1')")]
    public bool showOwnerWhenOutOfTurn = true;

    [Header("Joystick nhường chỗ cho nút skill (cùng một vị trí)")]
    [Tooltip("Object nhường chỗ trong lúc skill READY (kéo joystick vào đây). Mỗi object ở đây PHẢI cũng nằm trong danh sách Shot Controls.")]
    public GameObject[] hideWhileSkillReady = new GameObject[0];
    [Tooltip("Mốc vị trí: kéo VÒNG NGOÀI của joystick (hình tròn cam) vào đây. Nút skill sẽ tự nhảy tới đúng tâm vòng này khi hiện.")]
    public RectTransform joystickAnchor;
    [Tooltip("true = nút skill cũng co giãn bằng đúng kích thước vòng joystick")]
    public bool matchJoystickSize = false;

    private SkillSelectionManager _manager;
    private bool[] _hideInReady = new bool[0];

    public void SetManager(SkillSelectionManager manager)
    {
        _manager = manager;
    }

    public void InitUseButtons(UseButtonUI[] buttons)
    {
        if (buttons == null) return;

        for (int i = 0; i < buttons.Length; i++)
        {
            UseButtonUI ub = buttons[i];
            if (ub == null || ub.button == null) continue;

            ub.group = ub.button.GetComponent<CanvasGroup>();
            if (ub.group == null) ub.group = ub.button.gameObject.AddComponent<CanvasGroup>();

            int persistent = ub.button.onClick.GetPersistentEventCount();
            for (int k = 0; k < persistent; k++)
                ub.button.onClick.SetPersistentListenerState(k, UnityEventCallState.Off);
            if (persistent > 0)
                Debug.Log($"[SkillUseButtonRenderer] Đã tắt {persistent} lệnh On Click cũ trên nút '{ub.button.name}'");

            ub.button.onClick.AddListener(() =>
            {
                if (_manager != null) _manager.RequestUse(_manager.ReadyPlayer);
            });

            SetUseButtonVisible(ub, false);
        }
    }

    public void SetHideInReady(bool[] hideInReady)
    {
        _hideInReady = hideInReady;
    }

    public void UpdateUseButtons(SkillSelectionState.State st)
    {
        bool ready = st == SkillSelectionState.State.Ready;
        bool shared = !HasAnyButton(player2UseButtons);

        ApplyUseButtons(player1UseButtons, ready, shared ? 0 : 1);
        if (!shared) ApplyUseButtons(player2UseButtons, ready, 2);
    }

    private void ApplyUseButtons(UseButtonUI[] buttons, bool ready, int forPlayer)
    {
        if (buttons == null) return;

        for (int i = 0; i < buttons.Length; i++)
        {
            UseButtonUI ub = buttons[i];
            if (ub == null || ub.button == null) continue;

            bool show = ready
                        && _manager.ReadySlot == i + 1
                        && (forPlayer == 0 || _manager.ReadyPlayer == forPlayer);

            SetUseButtonVisible(ub, show);
            if (!show) continue;

            BaseSkills skill = _manager.GetSkill(_manager.ReadyPlayer, i + 1);
            if (skill != null)
            {
                if (ub.label != null)
                {
                    bool outOfTurn = _manager.ReadyPlayer != _manager.TurnPlayer;
                    string text = (showOwnerWhenOutOfTurn && outOfTurn) ? $"P{_manager.ReadyPlayer}: {skill.skillName}" : skill.skillName;
                    if (ub.label.text != text) ub.label.text = text;
                }

                if (ub.icon != null)
                {
                    Sprite sp = skill.icon != null ? skill.icon : skill.skillIcon;
                    if (ub.icon.sprite != sp) ub.icon.sprite = sp;
                    ub.icon.enabled = sp != null;
                }
            }

            if (ub.cooldownFill != null)
            {
                float total = _manager.SkillTimeTotal;
                ub.cooldownFill.fillAmount = total > 0f ? Mathf.Clamp01(_manager.SkillTimeLeft / total) : 1f;
            }
        }
    }

    private void SetUseButtonVisible(UseButtonUI ub, bool visible)
    {
        if (ub.group == null) return;

        if (ub.shown != visible)
        {
            ub.shown = visible;
            if (visible) SnapToJoystick(ub);
            Debug.Log($"[SkillUseButtonRenderer] Nút HUD '{ub.button.name}' {(visible ? "HIỆN" : "ẨN")} | skillState={(_manager != null ? _manager.CurrentState.ToString() : "?")}");
        }

        ub.group.alpha = visible ? 1f : 0f;
        ub.group.blocksRaycasts = visible;
        ub.group.interactable = visible;
    }

    private void SnapToJoystick(UseButtonUI ub)
    {
        if (joystickAnchor == null || ub.button == null) return;

        RectTransform rt = ub.button.transform as RectTransform;
        if (rt == null) return;

        if (matchJoystickSize)
        {
            float sx = rt.lossyScale.x != 0f ? joystickAnchor.lossyScale.x / rt.lossyScale.x : 1f;
            float sy = rt.lossyScale.y != 0f ? joystickAnchor.lossyScale.y / rt.lossyScale.y : 1f;
            rt.sizeDelta = new Vector2(joystickAnchor.rect.width * sx, joystickAnchor.rect.height * sy);
        }

        Vector3 anchorCenter = joystickAnchor.TransformPoint(joystickAnchor.rect.center);
        Vector3 buttonCenter = rt.TransformPoint(rt.rect.center);
        rt.position += anchorCenter - buttonCenter;
    }

    private static bool HasAnyButton(UseButtonUI[] buttons)
    {
        if (buttons == null) return false;
        for (int i = 0; i < buttons.Length; i++)
            if (buttons[i] != null && buttons[i].button != null) return true;
        return false;
    }
}
