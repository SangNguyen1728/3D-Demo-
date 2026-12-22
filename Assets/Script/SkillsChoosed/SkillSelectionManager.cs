using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Thin MonoBehaviour wrapper for skill selection.
/// Delegates state machine logic to SkillSelectionState and queue processing inline.
/// Extracted from the original 1200+ line god class.
/// </summary>
public class SkillSelectionManager : MonoBehaviour
{
    public static SkillSelectionManager Instance { get; private set; }

    [Header("References (để trống sẽ tự tìm)")]
    public PocketTowPs pocket;
    public CueStickController cueStick;

    [Header("Timing")]
    [Tooltip("Chờ thêm sau khi bi dừng.")]
    public float delayBeforeWindow = 0f;
    public float selectionDuration = 3f;

    [Header("Khi nào có cửa sổ")]
    [Tooltip("Cửa sổ chỉ mở từ cú đánh thứ N trở đi.")]
    public int firstShotWithWindow = 3;
    [Tooltip("true = nếu không ai đủ stamina thì không mở cửa sổ.")]
    public bool hideIfNobodyCanAfford = false;

    [Header("Đồng hồ lượt")]
    [Tooltip("Đóng băng đồng hồ lượt trong lúc khóa input.")]
    public bool freezeTurnTimerWhileLocked = true;
    [Tooltip("Đồng hồ lượt chỉ chạy sau khi giai đoạn dùng skill kết thúc.")]
    public bool freezeTurnTimerDuringSkill = true;

    [Header("Phạt khi giành skill mà không dùng")]
    [Tooltip("Số stamina bị trừ cố định nếu giành skill nhưng không dùng.")]
    public float unusedGrabPenaltyFlat = 20f;

    [Header("Thời hạn dùng skill đã giành")]
    [Tooltip("Số giây từ lúc giành tới lúc dùng xong.")]
    public float readyDuration = 7f;
    [Tooltip("true = ngân sách thời gian chung cho giữ skill + chọn bi.")]
    public bool sharedSkillTime = true;

    [Header("Chọn mục tiêu")]
    [Tooltip("Chỉ dùng khi Shared Skill Time TẮT.")]
    public float targetingDuration = 10f;
    [Tooltip("true = bấm Hủy hoặc hết giờ thì bị phạt.")]
    public bool cancelPenalizes = true;

    [Header("Skill giành ngoài lượt")]
    [Tooltip("Người NGOÀI lượt giữ skill -> người trong lượt bị khóa.")]
    public bool lockTurnPlayerWhileOutOfTurnSkill = true;

    [Header("Giai đoạn skill: gậy + joystick")]
    [Tooltip("true = trong CẢ giai đoạn skill khóa luôn ngắm + đánh.")]
    public bool lockShotDuringSkillPhase = false;

    [Header("Debug")]
    public bool verboseLog = true;

    // Public state proxies (delegated to _state)
    public SkillSelectionState.State CurrentState => _state.CurrentState;
    public int TurnPlayer => _state.TurnPlayer;
    public float TimeLeft => _state.TimeLeft;
    public int ReadyPlayer => _state.ReadyPlayer;
    public int ReadySlot => _state.ReadySlot;
    public float ReadyTimeLeft => _state.ReadyTimeLeft;

    public BaseSkills TargetingSkill => _state.TargetingSkill;
    public float TargetingTimeLeft => _state.TargetingTimeLeft;
    public BaseSkills PerformingSkill => _state.PerformingSkill;

    public float SkillTimeLeft => _state.SkillTimeLeft;
    public float SkillTimeTotal => _state.SkillTimeTotal;

    public BaseSkills BadgeSkill => _state.BadgeSkill;
    public int BadgePlayer => _state.BadgePlayer;
    public bool BadgeVisible => _state.BadgeVisible;

    public bool LockFeedbackActive => _state.LockFeedbackActive;
    public int LockedPlayer => _state.LockedPlayer;
    public int LockedSlot => _state.LockedSlot;
    public float LockedPenalty => _state.LockedPenalty;
    public float LockFeedbackTime => _state.LockFeedbackTime;

    public int ShotsStarted => _state.ShotsStarted;
    public bool WindowEnabledForNextShot => _state.WindowEnabledForNextShot;

    public bool IsInDelay => CurrentState == SkillSelectionState.State.Delay;
    public bool IsSelecting => CurrentState == SkillSelectionState.State.Selecting;
    public bool IsTargeting => CurrentState == SkillSelectionState.State.Targeting;
    public bool IsPerforming => CurrentState == SkillSelectionState.State.Performing;

    public bool IsSkillPhaseActive => _state.IsSkillPhaseActive;
    public bool IsOutOfTurnSkillPending => _state.IsOutOfTurnSkillPending;

    public bool HideStickAndJoystick => _state.HideStickAndJoystick;

    // UI message
    public string LastMessage { get; internal set; } = "";
    public float LastMessageTime { get; internal set; } = -999f;

    private SkillSelectionState _state;

    void Awake()
    {
        Instance = this;

        if (pocket == null) pocket = GameServices.PocketTowPs;
        if (pocket == null) Debug.LogError("[SkillSelect] Không tìm thấy PocketTowPs!");

        if (cueStick == null) cueStick = GameServices.CueStickController;
        if (cueStick == null) Debug.LogWarning("[SkillSelect] Không tìm thấy CueStickController");

        _state = new SkillSelectionState(
            manager: this,
            pocket: pocket,
            cueStick: cueStick,
            delayBeforeWindow: delayBeforeWindow,
            selectionDuration: selectionDuration,
            firstShotWithWindow: firstShotWithWindow,
            hideIfNobodyCanAfford: hideIfNobodyCanAfford,
            freezeTurnTimerWhileLocked: freezeTurnTimerWhileLocked,
            freezeTurnTimerDuringSkill: freezeTurnTimerDuringSkill,
            unusedGrabPenaltyFlat: unusedGrabPenaltyFlat,
            readyDuration: readyDuration,
            sharedSkillTime: sharedSkillTime,
            targetingDuration: targetingDuration,
            cancelPenalizes: cancelPenalizes,
            lockTurnPlayerWhileOutOfTurnSkill: lockTurnPlayerWhileOutOfTurnSkill,
            lockShotDuringSkillPhase: lockShotDuringSkillPhase,
            verboseLog: verboseLog
        );
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void LateUpdate()
    {
        if (Time.timeScale <= 0f)
        {
            return;
        }

        _state.Tick();
        _state.UpdateBadgeLifetime();
        _state.WarnIfOrphanPlacement();
    }

    // ============ PUBLIC API ============

    public void BeginSelection(int turnPlayerNumber)
    {
        _queue.Clear();
        _state.BeginSelection(turnPlayerNumber);
    }

    public void OnShotStarted()
    {
        _state.OnShotStarted();
    }

    public void RequestSkill(int player, int slot)
    {
        if (player < 1 || player > 2 || slot < 1 || slot > 3)
        {
            Debug.LogWarning($"[SkillSelect] Request không hợp lệ: P{player} slot{slot}");
            return;
        }

        _queue.Add(new QueuedRequest { player = player, slot = slot, kind = RequestKind.Grab });
        Log($"REQUEST SKILL P{player} slot{slot} | frame {Time.frameCount}");
    }

    public void RequestUse(int player)
    {
        _queue.Add(new QueuedRequest { player = player, slot = 0, kind = RequestKind.Use });
        Log($"REQUEST USE P{player} | frame {Time.frameCount}");
    }

    public void RequestConfirm(int player, SkillTargetData data)
    {
        _queue.Add(new QueuedRequest { player = player, slot = 0, kind = RequestKind.Confirm, data = data });
        Log($"REQUEST CONFIRM P{player} | ball={(data.ball != null ? data.ball.name : "none")} | frame {Time.frameCount}");
    }

    public void RequestCancel(int player)
    {
        _queue.Add(new QueuedRequest { player = player, slot = 0, kind = RequestKind.Cancel });
        Log($"REQUEST CANCEL P{player} | frame {Time.frameCount}");
    }

    public BaseSkills GetSkill(int player, int slot)
    {
        return _state.GetSkill(player, slot);
    }

    public bool CanAfford(int player, int slot)
    {
        return _state.CanAfford(player, slot);
    }

    public bool IsUsable(int player, int slot)
    {
        return _state.IsUsable(player, slot);
    }

    public bool IsSlotLit(int player, int slot)
    {
        return _state.IsSlotLit(player, slot);
    }

    public void ClearBadge()
    {
        _state.ClearBadge();
    }

    // ============ QUEUE PROCESSING ============

    private struct QueuedRequest
    {
        public int player;
        public int slot;
        public RequestKind kind;
        public SkillTargetData data;
    }

    private readonly List<QueuedRequest> _queue = new List<QueuedRequest>();
    private readonly List<QueuedRequest> _workList = new List<QueuedRequest>();

    private void ProcessQueue()
    {
        if (_queue.Count == 0) return;

        if (CurrentState != SkillSelectionState.State.Selecting &&
            CurrentState != SkillSelectionState.State.Ready &&
            CurrentState != SkillSelectionState.State.Targeting)
        {
            Log($"Bỏ qua {_queue.Count} request (state={CurrentState})");
            _queue.Clear();
            return;
        }

        _workList.Clear();
        _workList.AddRange(_queue);
        _queue.Clear();

        bool hasTurn = false, hasOther = false;
        for (int i = 0; i < _workList.Count; i++)
        {
            if (_workList[i].player == TurnPlayer) hasTurn = true; else hasOther = true;
        }
        if (hasTurn && hasOther)
            Log("SAME-FRAME TIE -> ưu tiên người đang có lượt");

        for (int pass = 0; pass < 2; pass++)
        {
            for (int i = 0; i < _workList.Count; i++)
            {
                var r = _workList[i];
                bool isTurnPlayer = r.player == TurnPlayer;
                if ((pass == 0) == isTurnPlayer)
                {
                    switch (r.kind)
                    {
                        case RequestKind.Grab:
                            _state.ResolveSelecting(r.kind, r.player, r.slot);
                            break;
                        case RequestKind.Use:
                            _state.ResolveReady(r.kind, r.player);
                            break;
                        case RequestKind.Confirm:
                        case RequestKind.Cancel:
                            _state.ResolveTargeting(r.kind, r.player, r.data);
                            break;
                    }
                }
            }
        }
    }

    // ============ DEBUG HELPERS ============

    [ContextMenu("DEBUG: +100 stamina cho cả 2 player")]
    private void DebugAddStamina()
    {
        for (int p = 1; p <= 2; p++)
        {
            StaminaManager st = StaminaManagerRegistry.Get(p);
            if (st != null) st.AddStamina(100f);
        }
    }

    [ContextMenu("DEBUG: Mở cửa sổ ngay (cho lượt hiện tại)")]
    private void DebugOpenWindow()
    {
        if (pocket != null) BeginSelection(pocket.currentPlayer);
    }

    [ContextMenu("DEBUG: In trạng thái hiện tại")]
    private void DebugDumpState()
    {
        Debug.Log($"[SkillSelect] STATE={CurrentState} | TurnPlayer=P{TurnPlayer} | " +
                  $"pocket.currentPlayer=P{(pocket != null ? pocket.currentPlayer : -1)} | " +
                  $"shotsStarted={ShotsStarted} | Ready=P{ReadyPlayer}/slot{ReadySlot} | " +
                  $"thời gian còn {ReadyTimeLeft:0.00}/{_state.SkillTimeTotal:0.00} | " +
                  $"Targeting={(TargetingSkill != null ? TargetingSkill.skillName : "none")} | " +
                  $"Performing={(PerformingSkill != null ? PerformingSkill.skillName : "none")} | " +
                  $"Badge={(BadgeSkill != null ? BadgeSkill.skillName : "none")}");

        for (int p = 1; p <= 2; p++)
        {
            PlayerSkillController psc = GetPSC(p);
            StaminaManager st = StaminaManagerRegistry.Get(p);
            Debug.Log($"[SkillSelect]   P{p}: stamina={(st != null ? st.GetCurrentStamina().ToString("F1") : "NULL")} | " +
                      $"{(psc != null ? psc.DebugState() : "PSC NULL")}");

            for (int s = 1; s <= 3; s++)
            {
                BaseSkills sk = GetSkill(p, s);
                Debug.Log($"[SkillSelect]      slot{s}: {(sk != null ? sk.skillName : "NULL")} " +
                          $"[{GetSkillTypeString(sk)}] | cost={(sk != null ? sk.staminaCost : 0)} | " +
                          $"đủ stamina={CanAfford(p, s)} | dùng được={IsUsable(p, s)}");
            }
        }
    }

    private string GetSkillTypeString(BaseSkills sk)
    {
        if (sk == null) return "-";
        return sk.targetingType.ToString() + (sk.HasSetupStep ? "+thao tác" : "");
    }

    public static bool ShouldHideStickAndJoystick()
    {
        HolePlacementController hp = HolePlacementController.Instance;
        if (hp != null && hp.IsBusy) return true;

        SkillSelectionManager m = Instance;
        return m != null && m.IsSkillPhaseActive;
    }

    private PlayerSkillController GetPSC(int player)
    {
        GlaszekManager g = PlayerManagerRegistry.Get(player);
        return g != null ? g.GetComponent<PlayerSkillController>() : null;
    }

    private void Log(string msg)
    {
        if (verboseLog) Debug.Log($"[SkillSelect] {msg}");
        LastMessage = msg;
        LastMessageTime = Time.unscaledTime;
    }
}
