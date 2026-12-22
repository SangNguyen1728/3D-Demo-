using UnityEngine;
using System.Collections;
using static BeelzitaBallBehavior;
[CreateAssetMenu(fileName = "New Mouse Skill", menuName = "Skills/Mouse")]
public class MouseSkill : BaseSkills
{
    //public override void Activate(GameObject player, GlaszekManager manager)

    //        };
    //        };


    //private IEnumerator WaitPlacementDone()

    //public override void OnTurnEnd(GlaszekManager manager)



    //private HoleLogic FindActiveHoleBySkillID(int id)





    public override void Activate(GameObject player, GlaszekManager manager)
    {
        Debug.Log($"[MouseSkill] Activate skillID={skillID}");

        BeelzitaManager bm = BeelzitaManager.Instance;
        if (bm == null) { Debug.LogError("[MouseSkill] Thiếu BeelzitaManager!"); return; }

        PocketTowPs pocket = GameServices.PocketTowPs;
        int currentPlayer = pocket != null ? pocket.currentPlayer : 1;



        if (skillID == 11)
        {
            GameObject ball = bm.GetLastEnemyPocketedBall(currentPlayer);
            if (ball == null) { Debug.LogWarning("[Chuột 1.0] Không có bi địch trong lỗ!"); return; }

            bm.RespawnBall(ball, 300f, bm.GetRespawnPosition(), (b) =>
            {
                // MỚI — đánh dấu luôn tính là bi đối thủ khi ăn về sau
                SkillBallMarker marker = b.GetComponent<SkillBallMarker>() ?? b.AddComponent<SkillBallMarker>();
                marker.isEnemyBall = true;
            });
            Debug.Log("[Chuột 1.0] Móc bi địch lên HP=300");
        }
        else if (skillID == 12)
        {
            GameObject ball = bm.GetLastEnemyPocketedBall(currentPlayer);
            if (ball == null) { Debug.LogWarning("[Chuột Tơ 1.1] Không có bi địch trong lỗ!"); return; }

            bm.RespawnBall(ball, 300f, bm.GetRespawnPosition(), (b) =>
            {
                // MỚI
                SkillBallMarker marker = b.GetComponent<SkillBallMarker>() ?? b.AddComponent<SkillBallMarker>();
                marker.isEnemyBall = true;

                BuffManager buff = BuffManagerRegistry.Get(currentPlayer);
                if (buff != null)
                    buff.AddDefBuff(700f, 3);
                Debug.Log("[Chuột Tơ 1.1] +700DEF/3 lượt");
            });
        }
        //        rớt lỗ → móc lên lại trừ 300HP, lặp đến khi hết máu
        else if (skillID == 13)
        {
            GameObject ball = bm.GetLastEnemyPocketedBall(currentPlayer);
            if (ball == null) { Debug.LogWarning("[Chuột Già 1.2] Không có bi địch trong lỗ!"); return; }

            bm.RespawnBall(ball, 1000f, bm.GetRespawnPosition(), (b) =>
            {
                BeelzitaBallBehavior behavior =
                    b.GetComponent<BeelzitaBallBehavior>() ??
                    b.AddComponent<BeelzitaBallBehavior>();

                behavior.Init(BeelzitaBallType.MouseSkill12, bm, currentPlayer);
                Debug.Log("[Chuột Già 1.2] HP=1000, sẽ móc lên khi rớt lỗ");
            });
        }
        else
        {
            Debug.LogWarning($"[MouseSkill] skillID={skillID} không khớp!");
        }
    }

    public override void OnTurnEnd(GlaszekManager manager)
    {
        BuffManager buff = BuffManagerRegistry.Get(manager.playerNumber); // ĐỔI
        if (buff != null)
            buff.TickTurn();
    }
}
