using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Encapsulates the skill selection state machine logic.
/// Extracted from SkillSelectionManager to reduce god-class responsibilities.
/// </summary>
public class SkillSelectionState
{
    public enum State { Idle, Delay, Selecting, Ready, Targeting, Performing, Closed }

    // References
    private readonly SkillSelectionManager _manager;
    private readonly PocketTowPs _pocket;
    private readonly CueStickController _cueStick;

    // Configuration
    private readonly float _delayBeforeWindow;
    private readonly float _selectionDuration;
    private readonly int _firstShotWithWindow;
    private readonly bool _hideIfNobodyCanAfford;
    private readonly bool _freezeTurnTimerWhileLocked;
    private readonly bool _freezeTurnTimerDuringSkill;
    private readonly float _unusedGrabPenaltyFlat;
    private readonly float _readyDuration;
    private readonly bool _sharedSkillTime;
    private readonly float _targetingDuration;
    private readonly bool _cancelPenalizes;
    private readonly bool _lockTurnPlayerWhileOutOfTurnSkill;
    private readonly bool _lockShotDuringSkillPhase;
    private readonly bool _verboseLog;

    // State
    public State CurrentState { get; private set; } = State.Idle;
    public int TurnPlayer { get; private set; }
    public float TimeLeft { get; private set; }
    public int ReadyPlayer { get; private set; }
    public int ReadySlot { get; private set; }
    public float ReadyTimeLeft { get; private set; }

    public BaseSkills TargetingSkill { get; private set; }
    public float TargetingTimeLeft { get; private set; }
    public BaseSkills PerformingSkill { get; private set; }

    public float SkillTimeLeft =>
        (CurrentState == State.Targeting && !_sharedSkillTime) ? TargetingTimeLeft : ReadyTimeLeft;

    public float SkillTimeTotal =>
        (CurrentState == State.Targeting && !_sharedSkillTime) ? _targetingDuration : _currentUseTotal;

    public BaseSkills BadgeSkill { get; private set; }
    public int BadgePlayer { get; private set; }
    public bool BadgeVisible => BadgeSkill != null && _pocket != null && _pocket.currentPlayer == BadgePlayer;

    public bool LockFeedbackActive { get; private set; }
    public int LockedPlayer { get; private set; }
    public int LockedSlot { get; private set; }
    public float LockedPenalty { get; private set; }
    public float LockFeedbackTime { get; private set; } = -999f;

    public bool IsSkillPhaseActive =>
        CurrentState == State.Delay ||
        CurrentState == State.Selecting ||
        CurrentState == State.Ready ||
        CurrentState == State.Targeting ||
        CurrentState == State.Performing;

    public bool IsOutOfTurnSkillPending =>
        _lockTurnPlayerWhileOutOfTurnSkill &&
        (CurrentState == State.Ready || CurrentState == State.Targeting || CurrentState == State.Performing) &&
        ReadyPlayer != TurnPlayer;

    private int _shotsStarted;
    public int ShotsStarted => _shotsStarted;
    public bool WindowEnabledForNextShot => _shotsStarted + 1 >= _firstShotWithWindow;

    private readonly bool[,] _usable = new bool[3, 4];
    private int _readyFrame = -1;
    private int _targetingFrame = -1;
    private int _performingFrame = -1;
    private bool _timerFrozenByUs = false;
    private float _lastPenaltyTaken = 0f;
    private bool _previewCommitted = false;
    private bool _setupCompleted = false;
    private bool _setupAuto = false;
    private float _autoPaidCost = 0f;
    private float _currentUseTotal = 7f;

    private bool _orphanWarned = false;

    public SkillSelectionState(SkillSelectionManager manager, PocketTowPs pocket, CueStickController cueStick,
        float delayBeforeWindow, float selectionDuration, int firstShotWithWindow, bool hideIfNobodyCanAfford,
        bool freezeTurnTimerWhileLocked, bool freezeTurnTimerDuringSkill, float unusedGrabPenaltyFlat,
        float readyDuration, bool sharedSkillTime, float targetingDuration, bool cancelPenalizes,
        bool lockTurnPlayerWhileOutOfTurnSkill, bool lockShotDuringSkillPhase, bool verboseLog)
    {
        _manager = manager;
        _pocket = pocket;
        _cueStick = cueStick;
        _delayBeforeWindow = delayBeforeWindow;
        _selectionDuration = selectionDuration;
        _firstShotWithWindow = firstShotWithWindow;
        _hideIfNobodyCanAfford = hideIfNobodyCanAfford;
        _freezeTurnTimerWhileLocked = freezeTurnTimerWhileLocked;
        _freezeTurnTimerDuringSkill = freezeTurnTimerDuringSkill;
        _unusedGrabPenaltyFlat = unusedGrabPenaltyFlat;
        _readyDuration = readyDuration;
        _sharedSkillTime = sharedSkillTime;
        _targetingDuration = targetingDuration;
        _cancelPenalizes = cancelPenalizes;
        _lockTurnPlayerWhileOutOfTurnSkill = lockTurnPlayerWhileOutOfTurnSkill;
        _lockShotDuringSkillPhase = lockShotDuringSkillPhase;
        _verboseLog = verboseLog;
        _currentUseTotal = readyDuration;
    }

    // ============ PUBLIC API ============

    public void BeginSelection(int turnPlayerNumber)
    {
        ClearLockFeedback();

        if (_pocket != null && _pocket.gameEnd)
        {
            Log("BeginSelection bị bỏ qua: game đã kết thúc");
            return;
        }

        if (!WindowEnabledForNextShot)
        {
            CurrentState = State.Idle;
            Log($"BeginSelection bị bỏ qua: mới đánh {_shotsStarted} cú, cửa sổ bắt đầu từ cú thứ {_firstShotWithWindow}");
            return;
        }

        RevokeAllGrants();
        ReadyPlayer = 0;
        ReadySlot = 0;
        TargetingSkill = null;
        PerformingSkill = null;
        TurnPlayer = turnPlayerNumber;

        if (_delayBeforeWindow > 0f)
        {
            CurrentState = State.Delay;
            TimeLeft = _delayBeforeWindow;
            FreezeTurnTimer(true);
            Log($"DELAY {_delayBeforeWindow}s trước khi mở cửa sổ | lượt P{TurnPlayer}");
        }
        else
        {
            OpenWindow();
        }
    }

    public void OnShotStarted()
    {
        ClearLockFeedback();

        if (BadgeSkill != null && _pocket != null && _pocket.currentPlayer == BadgePlayer) ClearBadge();

        _shotsStarted++;
        Log($"SHOT STARTED | cú đánh thứ {_shotsStarted}");

        bool hadSkill = CurrentState == State.Ready || CurrentState == State.Targeting || CurrentState == State.Performing;
        int readyP = ReadyPlayer;

        RevokeAllGrants();

        if (CurrentState == State.Delay || CurrentState == State.Selecting || hadSkill)
        {
            CloseWindow(hadSkill
                ? $"cú đánh đã thực hiện, P{readyP} không dùng skill"
                : "cú đánh đã được thực hiện",
                penalizeUnused: hadSkill);
        }
    }

    // ============ QUEUE INTEGRATION ============

    // Called from SkillSelectionQueue.ProcessQueue
    public void ResolveSelecting(RequestKind kind, int player, int slot)
    {
        if (kind != RequestKind.Grab)
        {
            Log($"P{player} {kind}: chưa có skill nào được giành -> bỏ qua");
            return;
        }

        if (GetSkill(player, slot) == null)
        {
            Log($"P{player} slot{slot}: không có skill -> bỏ qua");
            return;
        }

        if (!CanAfford(player, slot))
        {
            Log($"P{player} slot{slot}: thiếu stamina (đang tối) -> bỏ qua");
            return;
        }

        if (!IsUsable(player, slot))
        {
            Log($"P{player} slot{slot}: không dùng được lúc này -> bỏ qua");
            return;
        }

        MakeReady(player, slot);
    }

    public void ResolveReady(RequestKind kind, int player)
    {
        if (kind != RequestKind.Use)
        {
            Log($"P{player} {kind}: không hợp lệ ở trạng thái READY -> bỏ qua");
            return;
        }

        if (player != ReadyPlayer)
        {
            Log($"P{player} USE: không phải người đã giành (P{ReadyPlayer}) -> bỏ qua");
            return;
        }

        if (Time.frameCount == _readyFrame)
        {
            Log("USE cùng frame với lúc giành -> bỏ qua");
            return;
        }

        UseReady();
    }

    public void ResolveTargeting(RequestKind kind, int player, SkillTargetData data)
    {
        if (kind != RequestKind.Confirm && kind != RequestKind.Cancel)
        {
            Log($"P{player} {kind}: không hợp lệ ở chế độ chọn -> bỏ qua");
            return;
        }

        if (player != ReadyPlayer)
        {
            Log($"P{player} {kind}: không phải người đang chọn (P{ReadyPlayer}) -> bỏ qua");
            return;
        }

        if (Time.frameCount == _targetingFrame)
        {
            Log($"{kind} cùng frame với lúc vào chế độ chọn -> bỏ qua");
            return;
        }

        if (kind == RequestKind.Confirm) ConfirmTargeting(data);
        else CancelTargeting("người chơi bấm Hủy");
    }

    // ============ TICK ============

    public void Tick()
    {
        switch (CurrentState)
        {
            case State.Delay:
                if (ShouldAbort()) return;
                TimeLeft -= Time.deltaTime;
                if (TimeLeft <= 0f) OpenWindow();
                break;

            case State.Selecting:
                if (ShouldAbort()) return;
                TimeLeft -= Time.deltaTime;
                if (TimeLeft <= 0f)
                {
                    TimeLeft = 0f;
                    CloseWindow("hết giờ, không ai giành");
                }
                break;

            case State.Ready:
                if (ShouldAbort()) return;
                TickUseTimer();
                break;

            case State.Targeting:
                if (ShouldAbort()) return;

                if (_sharedSkillTime)
                {
                    if (_currentUseTotal > 0f)
                    {
                        ReadyTimeLeft -= Time.deltaTime;
                        TargetingTimeLeft = ReadyTimeLeft;
                        if (ReadyTimeLeft <= 0f)
                        {
                            ReadyTimeLeft = 0f;
                            TargetingTimeLeft = 0f;
                            CancelTargeting($"hết {_currentUseTotal:0.#}s");
                        }
                    }
                }
                else if (_targetingDuration > 0f)
                {
                    TargetingTimeLeft -= Time.deltaTime;
                    if (TargetingTimeLeft <= 0f)
                    {
                        TargetingTimeLeft = 0f;
                        CancelTargeting($"hết {_targetingDuration:0.#}s chọn");
                    }
                }
                break;

            case State.Performing:
                if (ShouldAbort()) return;

                if (PerformingSkill != null && Time.frameCount > _performingFrame)
                {
                    GlaszekManager g = PlayerManagerRegistry.Get(ReadyPlayer);
                    if (!SetupStillRunning(g))
                    {
                        CompleteSetup();
                        if (Time.frameCount - _performingFrame <= 2)
                            Debug.LogWarning("[SkillSelect] Bước thao tác kết thúc chỉ sau <= 2 frame");
                        return;
                    }
                }

                TickUseTimer();
                break;
        }
    }

    private bool TickUseTimer()
    {
        if (_currentUseTotal <= 0f) return false;

        ReadyTimeLeft -= Time.deltaTime;
        if (ReadyTimeLeft > 0f) return false;

        ReadyTimeLeft = 0f;

        int p = ReadyPlayer;
        int s = ReadySlot;
        string what = CurrentState == State.Performing ? "đang thao tác dở" : "giữ skill";

        CloseWindow($"P{p} hết {_currentUseTotal:0.#}s ({what}) mà chưa dùng xong -> phạt và khóa skill", penalizeUnused: true);
        RaiseLockFeedback(p, s, _lastPenaltyTaken);
        return true;
    }

    private bool ShouldAbort()
    {
        if (_pocket == null) return false;

        if (_pocket.gameEnd)
        {
            CloseWindow("game kết thúc");
            return true;
        }

        if (_pocket.currentPlayer != TurnPlayer)
        {
            CloseWindow($"đổi lượt (P{TurnPlayer} -> P{_pocket.currentPlayer})", penalizeUnused: true);
            return true;
        }

        return false;
    }

    // ============ STATE STEPS ============

    private void OpenWindow()
    {
        RefreshUsableCache();

        if (_hideIfNobodyCanAfford && !AnyoneCanAfford())
        {
            FreezeTurnTimer(false);
            CurrentState = State.Idle;
            Log("Không ai đủ stamina / không dùng được skill nào -> không mở cửa sổ");
            return;
        }

        CurrentState = State.Selecting;
        TimeLeft = _selectionDuration;
        FreezeTurnTimer(true);

        Log($"=== MỞ CỬA SỔ {_selectionDuration}s | lượt P{TurnPlayer} | KHÓA xoay ngắm + đánh ===");
        for (int p = 1; p <= 2; p++)
        {
            for (int s = 1; s <= 3; s++)
            {
                BaseSkills sk = GetSkill(p, s);
                string nm = sk != null ? sk.skillName : "NULL";
                int cost = sk != null ? sk.staminaCost : 0;
                string type = sk != null ? sk.targetingType.ToString() + (sk.HasSetupStep ? "+thao tác" : "") : "-";
                Log($"   P{p} slot{s}: {nm} [{type}] | cost={cost} | đủ stamina={CanAfford(p, s)} | dùng được={_usable[p, s]}");
            }
        }
    }

    private void RefreshUsableCache()
    {
        for (int p = 1; p <= 2; p++)
            for (int s = 1; s <= 3; s++)
                _usable[p, s] = ComputeUsable(p, s);
    }

    private bool ComputeUsable(int player, int slot)
    {
        BaseSkills sk = GetSkill(player, slot);
        if (sk == null) return false;

        if (player != TurnPlayer && !sk.usableOutOfTurn) return false;

        GlaszekManager g = PlayerManagerRegistry.Get(player);
        if (g == null) return true;
        return sk.CanUse(g.gameObject, g);
    }

    private void MakeReady(int player, int slot)
    {
        ReadyPlayer = player;
        ReadySlot = slot;
        CurrentState = State.Ready;
        _readyFrame = Time.frameCount;

        BaseSkills sk = GetSkill(player, slot);
        _currentUseTotal = (sk != null && sk.useDurationOverride > 0f) ? sk.useDurationOverride : _readyDuration;
        ReadyTimeLeft = _currentUseTotal;

        bool outOfTurn = player != TurnPlayer;

        bool keepFrozen = _freezeTurnTimerDuringSkill || (outOfTurn && _lockTurnPlayerWhileOutOfTurnSkill);
        if (!keepFrozen) FreezeTurnTimer(false);

        PlayerSkillController psc = GetPSC(player);
        if (psc != null) psc.GrantSlot(slot);

        Post($"P{player} grabbed {(sk != null ? sk.skillName : "skill")}{(outOfTurn ? " (out of turn)" : "")}");
        Log($"READY P{player} slot{slot} | có {_currentUseTotal:0.#}s để dùng XONG | chưa trừ stamina");
    }

    private void UseReady()
    {
        BaseSkills skill = GetSkill(ReadyPlayer, ReadySlot);
        if (skill == null)
        {
            CloseWindow("lỗi: không có skill ở slot đang giữ");
            return;
        }

        if (skill.IsTargetSkill) BeginTargeting(skill);
        else if (skill.HasSetupStep) BeginPerforming(skill);
        else UseNow(skill, false, default(SkillTargetData));
    }

    private void BeginPerforming(BaseSkills skill)
    {
        PlayerSkillController psc = GetPSC(ReadyPlayer);
        if (psc == null)
        {
            Debug.LogError("[SkillSelect] Không tìm thấy PlayerSkillController để dùng skill!");
            CloseWindow("lỗi: thiếu PlayerSkillController");
            return;
        }

        if (!psc.TryBeginSetupSlot(ReadySlot))
        {
            Debug.LogWarning("[SkillSelect] TryBeginSetupSlot thất bại -> đóng cửa sổ");
            CloseWindow("không bắt đầu được skill");
            return;
        }

        CurrentState = State.Performing;
        PerformingSkill = skill;
        _setupCompleted = false;
        _setupAuto = false;
        _autoPaidCost = 0f;
        _performingFrame = Time.frameCount;
        FreezeTurnTimer(true);

        Post(string.IsNullOrEmpty(skill.targetingHint) ? "Finish the action before time runs out" : skill.targetingHint);
        Log($"=== VÀO THAO TÁC: P{ReadyPlayer} | {skill.skillName} | còn {ReadyTimeLeft:0.#}s ===");
    }

    private bool SetupStillRunning(GlaszekManager g)
    {
        if (_setupAuto)
            return HolePlacementController.Instance != null && HolePlacementController.Instance.IsBusy;

        return PerformingSkill != null && PerformingSkill.IsSetupRunning(g);
    }

    private void CancelSetupNow(GlaszekManager g)
    {
        if (_setupAuto)
        {
            if (HolePlacementController.Instance != null)
                HolePlacementController.Instance.CancelPlacement();

            if (_autoPaidCost > 0f)
            {
                StaminaManager st = StaminaManagerRegistry.Get(ReadyPlayer);
                if (st != null) st.AddStamina(_autoPaidCost);
                Log($"Hoàn lại {_autoPaidCost:0.##} stamina");
            }
            return;
        }

        if (PerformingSkill != null) PerformingSkill.CancelSetup(g);
    }

    private void CompleteSetup()
    {
        BaseSkills skill = PerformingSkill;
        PlayerSkillController psc = GetPSC(ReadyPlayer);
        float paid = _setupAuto ? _autoPaidCost : (psc != null ? psc.ChargeSetupCost(ReadySlot) : 0f);

        _setupCompleted = true;

        if (skill != null && !skill.IsTargetSkill && skill.showLogoUntilNextShot)
            SetBadge(skill, ReadyPlayer);

        Post($"P{ReadyPlayer} used {(skill != null ? skill.skillName : "skill")}");
        Log($"BƯỚC THAO TÁC XONG: P{ReadyPlayer} | {(skill != null ? skill.skillName : "?")} | trừ {paid:0.##} stamina");
        CloseWindow("skill đã được dùng (bước thao tác xong)");
    }

    private void BeginTargeting(BaseSkills skill)
    {
        GlaszekManager g = PlayerManagerRegistry.Get(ReadyPlayer);
        if (g != null && !skill.CanUse(g.gameObject, g))
        {
            Post("No valid target");
            Log($"{skill.skillName}: không còn mục tiêu hợp lệ -> vẫn ở READY");
            return;
        }

        CurrentState = State.Targeting;
        TargetingSkill = skill;
        TargetingTimeLeft = _sharedSkillTime ? ReadyTimeLeft : _targetingDuration;
        _targetingFrame = Time.frameCount;
        _previewCommitted = false;
        FreezeTurnTimer(true);

        Log($"=== VÀO CHẾ ĐỘ CHỌN | P{ReadyPlayer} | {skill.skillName} | còn {TargetingTimeLeft:0.#}s ===");
    }

    private void ConfirmTargeting(SkillTargetData data)
    {
        BaseSkills skill = GetSkill(ReadyPlayer, ReadySlot);
        GlaszekManager g = PlayerManagerRegistry.Get(ReadyPlayer);

        if (skill == null || g == null)
        {
            CancelTargeting("thiếu skill hoặc manager");
            return;
        }

        bool valid = data.ball != null && data.ball.gameObject.activeInHierarchy && skill.IsValidTarget(data.ball, g);

        if (!valid)
        {
            Post("Invalid selection");
            Log($"CONFIRM không hợp lệ -> vẫn ở chế độ chọn");
            return;
        }

        UseNow(skill, true, data);
    }

    private void CancelTargeting(string reason)
    {
        BaseSkills skill = GetSkill(ReadyPlayer, ReadySlot);
        Post($"P{ReadyPlayer} cancelled {(skill != null ? skill.skillName : "skill")}");
        CloseWindow($"P{ReadyPlayer} hủy chọn: {reason}", penalizeUnused: _cancelPenalizes);
    }

    private void UseNow(BaseSkills skill, bool withTarget, SkillTargetData data)
    {
        PlayerSkillController psc = GetPSC(ReadyPlayer);
        if (psc == null)
        {
            Debug.LogError("[SkillSelect] Không tìm thấy PlayerSkillController để dùng skill!");
            CloseWindow("lỗi: thiếu PlayerSkillController");
            return;
        }

        bool ok = withTarget ? psc.TryUseSlotWithTarget(ReadySlot, data) : psc.TryUseSlot(ReadySlot);
        if (ok)
        {
            if (!withTarget && HolePlacementController.Instance != null && HolePlacementController.Instance.IsBusy)
            {
                BeginAutoPerforming(skill);
                return;
            }

            _previewCommitted = true;

            if (!skill.IsTargetSkill && skill.showLogoUntilNextShot)
                SetBadge(skill, ReadyPlayer);

            Post($"P{ReadyPlayer} used {skill.skillName}");
            CloseWindow("skill đã được dùng");
        }
        else
        {
            Debug.LogWarning("[SkillSelect] TryUse thất bại -> đóng cửa sổ");
            CloseWindow("dùng skill thất bại");
        }
    }

    private void BeginAutoPerforming(BaseSkills skill)
    {
        CurrentState = State.Performing;
        PerformingSkill = skill;
        _setupAuto = true;
        _setupCompleted = false;
        _autoPaidCost = skill.staminaCost;
        _performingFrame = Time.frameCount;
        FreezeTurnTimer(true);

        Post(string.IsNullOrEmpty(skill.targetingHint) ? "Finish the action before time runs out" : skill.targetingHint);
        Log($"=== VÀO THAO TÁC (tự phát hiện): P{ReadyPlayer} | {skill.skillName} ===");
    }

    // ============ WINDOW CLOSE ============

    public void CloseWindow(string reason, bool penalizeUnused = false)
    {
        _lastPenaltyTaken = 0f;

        if (CurrentState == State.Targeting && TargetingSkill != null && TargetingSkill.livePreview && !_previewCommitted)
        {
            TargetingSkill.CancelPreview(PlayerManagerRegistry.Get(ReadyPlayer));
            Log($"Thu hồi bản xem trước của {TargetingSkill.skillName}");
        }

        if (CurrentState == State.Performing && PerformingSkill != null && !_setupCompleted)
        {
            CancelSetupNow(PlayerManagerRegistry.Get(ReadyPlayer));
            Log($"Hủy bước thao tác dở dang của {PerformingSkill.skillName}");
        }

        if (penalizeUnused &&
            (CurrentState == State.Ready || CurrentState == State.Targeting || CurrentState == State.Performing))
            ApplyUnusedPenalty();

        RevokeAllGrants();
        TargetingSkill = null;
        PerformingSkill = null;
        CurrentState = State.Closed;
        FreezeTurnTimer(false);
        Log($"=== ĐÓNG CỬA SỔ: {reason} ===");
    }

    private void ApplyUnusedPenalty()
    {
        if (_unusedGrabPenaltyFlat <= 0f) return;

        StaminaManager st = StaminaManagerRegistry.Get(ReadyPlayer);
        if (st == null) return;

        BaseSkills sk = GetSkill(ReadyPlayer, ReadySlot);
        string skillName = sk != null ? sk.skillName : "skill";

        float taken = st.ConsumeUpTo(_unusedGrabPenaltyFlat);
        _lastPenaltyTaken = taken;

        Post($"P{ReadyPlayer} lost {taken:0.#} stamina (skill not used)");
        Log($"PHẠT: P{ReadyPlayer} giành {skillName} không dùng -> trừ {taken:0.##}");
    }

    // ============ BADGE ============

    private void SetBadge(BaseSkills skill, int player)
    {
        BadgeSkill = skill;
        BadgePlayer = player;
        Log($"BADGE: logo {skill.skillName} hiện dưới joystick");
    }

    public void ClearBadge()
    {
        if (BadgeSkill == null) return;
        Log($"BADGE: tắt logo {BadgeSkill.skillName}");
        BadgeSkill = null;
    }

    public void UpdateBadgeLifetime()
    {
        if (BadgeSkill == null || _pocket == null) return;
        if (_pocket.gameEnd) ClearBadge();
    }

    // ============ TURN TIMER ============

    private void FreezeTurnTimer(bool freeze)
    {
        if (_cueStick == null) return;

        if (freeze)
        {
            if (!_freezeTurnTimerWhileLocked || _timerFrozenByUs) return;
            _timerFrozenByUs = true;
            _cueStick.stopTimer = true;
            Log("Đóng băng đồng hồ lượt");
        }
        else if (_timerFrozenByUs)
        {
            _timerFrozenByUs = false;

            if (_pocket == null || !_pocket.gameEnd)
            {
                _cueStick.stopTimer = false;
                Log("Chạy lại đồng hồ lượt");
            }
        }
    }

    // ============ HELPERS ============

    private void RevokeAllGrants()
    {
        for (int p = 1; p <= 2; p++)
        {
            PlayerSkillController psc = GetPSC(p);
            if (psc != null) psc.RevokeGrant();
        }
    }

    private PlayerSkillController GetPSC(int player)
    {
        GlaszekManager g = PlayerManagerRegistry.Get(player);
        return g != null ? g.GetComponent<PlayerSkillController>() : null;
    }

    private void Post(string msg)
    {
        // Post to manager for UI
        _manager.LastMessage = msg;
        _manager.LastMessageTime = Time.unscaledTime;
    }

    private void Log(string msg)
    {
        if (_verboseLog) Debug.Log($"[SkillSelect] {msg}");
        _manager.LastMessage = msg;
        _manager.LastMessageTime = Time.unscaledTime;
    }

    private bool AnyoneCanAfford()
    {
        for (int p = 1; p <= 2; p++)
            for (int s = 1; s <= 3; s++)
                if (CanAfford(p, s) && _usable[p, s]) return true;
        return false;
    }

    public BaseSkills GetSkill(int player, int slot)
    {
        PlayerSkillController psc = GetPSC(player);
        return psc != null ? psc.GetSkill(slot) : null;
    }

    public bool CanAfford(int player, int slot)
    {
        BaseSkills skill = GetSkill(player, slot);
        if (skill == null) return false;

        StaminaManager st = StaminaManagerRegistry.Get(player);
        if (st == null) return true;
        return st.GetCurrentStamina() >= skill.staminaCost;
    }

    public bool IsUsable(int player, int slot)
    {
        if (player < 1 || player > 2 || slot < 1 || slot > 3) return false;
        return _usable[player, slot];
    }

    public bool IsSlotLit(int player, int slot)
    {
        return CurrentState == State.Selecting && CanAfford(player, slot) && IsUsable(player, slot);
    }

    public void WarnIfOrphanPlacement()
    {
        bool busy = HolePlacementController.Instance != null && HolePlacementController.Instance.IsBusy;

        if (busy && CurrentState != State.Performing && !_orphanWarned)
        {
            _orphanWarned = true;
            Debug.LogWarning($"[SkillSelect] ĐANG ĐẶT LỖ nhưng manager ở state={CurrentState}");
        }

        if (!busy) _orphanWarned = false;
    }

    public void ClearLockFeedback()
    {
        if (!LockFeedbackActive) return;
        LockFeedbackActive = false;
        Log("Tắt phản hồi khóa skill");
    }

    public void RaiseLockFeedback(int player, int slot, float penalty)
    {
        LockFeedbackActive = true;
        LockedPlayer = player;
        LockedSlot = slot;
        LockedPenalty = penalty;
        LockFeedbackTime = Time.unscaledTime;
        Log($"LOCK FEEDBACK: skill P{player} slot{slot} bị khóa (phạt {penalty:0.##})");
    }

    public bool HideStickAndJoystick =>
        IsSkillPhaseActive ||
        (HolePlacementController.Instance != null && HolePlacementController.Instance.IsBusy);

    public static bool ShouldHideStickAndJoystick()
    {
        HolePlacementController hp = HolePlacementController.Instance;
        if (hp != null && hp.IsBusy) return true;

        SkillSelectionManager m = SkillSelectionManager.Instance;
        return m != null && m.IsSkillPhaseActive;
    }
}

public enum RequestKind { Grab, Use, Confirm, Cancel }
