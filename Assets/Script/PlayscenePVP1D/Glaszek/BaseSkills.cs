using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public enum SkillTargetingType
{
    Toggle,   // bật tắt: áp dụng ngay, không cần chế độ chọn
    Area,     // chọn vùng
    Target    // chọn mục tiêu (bi)
}

public struct SkillTargetData
{
    public Vector3 position;   // Area: tâm vùng. Target: vị trí bi được chọn
    public BallNo ball;        // Target: bi được chọn
}

public abstract class BaseSkills : ScriptableObject
{
    public string skillName;
    public int skillID;
    public Sprite icon;
    public int level = 1;
    public string skill_ID;
    public Sprite skillIcon;
    public float cooldown;

    // phục vụ UI chọn skill ở HomeScene, không ảnh hưởng logic gameplay
    [TextArea] public string description;
    public int requiredLevel = 1;

    [Header("Stamina")]
    public int staminaCost = 0;

    [TextArea(2, 4)]
    public string skillDescription;

    public enum SkillType
    {
        Active,
        Passive
    }

    [Header("Phân loại phép")]
    [Tooltip("Toggle = áp dụng ngay khi dùng. Target = người chơi chọn bi mục tiêu rồi Duyệt.")]
    public SkillTargetingType targetingType = SkillTargetingType.Toggle;

    [Tooltip("Chỉ cho Toggle: hiện logo skill dưới joystick cho tới khi bắt đầu cú đánh kế tiếp (dùng cho phép áp dụng vào gậy kế tiếp).")]
    public bool showLogoUntilNextShot = false;

    [Tooltip("Chỉ cho Target: dòng gợi ý hiện ở màn chọn (vd: 'Chọn bi của đối thủ'). Để trống sẽ dùng chữ mặc định.")]
    public string targetingHint = "";

    [Tooltip("Chỉ cho Target: bật = XEM TRƯỚC TRỰC TIẾP, kết quả của skill chạy theo bi đang chọn (Duyệt = chốt, Hủy = thu hồi). Tắt = skill chỉ chạy sau khi Duyệt. Chỉ có tác dụng khi skill đã viết BeginPreview / UpdatePreview.")]
    public bool livePreview = false;

    [Header("Dùng ngoài lượt")]
    [Tooltip("true = người chơi NGOÀI lượt giành được skill này vẫn được dùng. Tắt cho skill chưa an toàn khi dùng ngoài lượt (ví dụ code còn dùng pocket.currentPlayer). Tắt thì skill bị tối ở hàng của người ngoài lượt.")]
    public bool usableOutOfTurn = true;

    [Header("Thời gian dùng")]
    [Tooltip("Thời gian (giây) từ lúc giành tới lúc dùng XONG cho riêng skill này (gồm cả chọn bi / thao tác thêm). 0 = dùng chung Ready Duration của SkillSelectionManager.")]
    public float useDurationOverride = 0f;

    public bool IsTargetSkill => targetingType == SkillTargetingType.Target;

    public abstract void Activate(GameObject player, GlaszekManager manager);
    public abstract void OnTurnEnd(GlaszekManager manager);

    public virtual bool CanUse(GameObject player, GlaszekManager manager)
    {
        if (!IsTargetSkill) return true;

        foreach (BallNo b in BallRegistry.All)
        {
            if (b == null || b.isCueBall || !b.gameObject.activeInHierarchy) continue;
            if (IsValidTarget(b, manager)) return true;
        }
        return false;
    }

    public virtual bool IsValidTarget(BallNo ball, GlaszekManager manager) { return true; }

    public virtual void ActivateWithTarget(GameObject player, GlaszekManager manager, SkillTargetData data)
    {
        if (IsTargetSkill)
            Debug.LogWarning($"[{name}] Loại Target nhưng chưa ghi đè ActivateWithTarget -> gọi Activate thường");
        Activate(player, manager);
    }


    public virtual void BeginPreview(GameObject player, GlaszekManager manager, SkillTargetData data) { }

    public virtual void UpdatePreview(GlaszekManager manager, SkillTargetData data) { }

    public virtual void CommitPreview(GameObject player, GlaszekManager manager, SkillTargetData data)
    {
        CancelPreview(manager);
        ActivateWithTarget(player, manager, data);
    }

    public virtual void CancelPreview(GlaszekManager manager) { }

    public virtual bool HasSetupStep => false;

    public virtual bool IsSetupRunning(GlaszekManager manager) { return false; }

    public virtual void CancelSetup(GlaszekManager manager) { }
}
