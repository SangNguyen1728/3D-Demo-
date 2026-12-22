using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Snake Skill", menuName = "Skills/Snake")]
public class SnakeSkill : BaseSkills
{

    //public override void Activate(GameObject player, GlaszekManager manager)




    //        foreach (BallHealth bh in allBalls)



    //    if (!anyExecuted)

    //public override void OnTurnEnd(GlaszekManager manager)




    public override void Activate(GameObject player, GlaszekManager manager)
    {
        Debug.Log($"[SnakeSkill] Activate skillID={skillID}");

        CueStickController cue =
            GameServices.CueStickController;

        if (cue == null || cue.cueBall == null)
        {
            Debug.LogError("[SnakeSkill] Không tìm thấy bi trắng!");
            return;
        }

        // Gắn tracker vào bi trắng nếu chưa có
        SnakeSkillTracker tracker =
            cue.cueBall.GetComponent<SnakeSkillTracker>() ??
            cue.cueBall.gameObject.AddComponent<SnakeSkillTracker>();

        tracker.Activate();
        Debug.Log("[SnakeSkill] Đã gắn tracker vào bi trắng");
    }

    public override void OnTurnEnd(GlaszekManager manager)
    {
        CueStickController cue =
            GameServices.CueStickController;

        if (cue?.cueBall == null) return;

        SnakeSkillTracker tracker =
            cue.cueBall.GetComponent<SnakeSkillTracker>();

        if (tracker != null)
            tracker.Deactivate();
    }
}

// Gắn vào bi trắng lúc runtime
public class SnakeSkillTracker : MonoBehaviour
{
    private bool isActive = false;
    private List<int> hitOrder = new List<int>();

    private readonly float[] damagePercents = { 0.30f, 0.20f, 0.10f };

    public void Activate()
    {
        isActive = true;
        hitOrder.Clear();
        Debug.Log("[SnakeTracker] Kích hoạt");
    }

    public void Deactivate()
    {
        isActive = false;
        hitOrder.Clear();
        Debug.Log("[SnakeTracker] Tắt");
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isActive) return;
        if (hitOrder.Count >= 3) return;

        BallNo otherBall =
            collision.gameObject.GetComponent<BallNo>();

        if (otherBall == null || otherBall.isCueBall) return;

        // Tránh đếm trùng cùng 1 bi
        if (hitOrder.Contains(otherBall.ballNumber)) return;

        int hitIndex = hitOrder.Count;
        hitOrder.Add(otherBall.ballNumber);

        float percent = damagePercents[hitIndex];

        BallHealth bh = otherBall.GetComponent<BallHealth>();
        if (bh == null) return;

        float damage = bh.maxHealth * percent;
        bh.TakeDamage(damage);

        Debug.Log($"[SnakeTracker] Bi {otherBall.ballNumber} " +
                  $"chạm thứ {hitIndex + 1} → -{percent * 100}% HP ({damage})");

        if (hitOrder.Count >= 3)
        {
            Deactivate();
            Debug.Log("[SnakeTracker] Đủ 3 bi → tắt skill");
        }
    }
}

