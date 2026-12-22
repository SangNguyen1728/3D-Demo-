using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "New Rabbit Skill", menuName = "Skills/Rabbit")]
public class RabbitSkill : BaseSkills
{
    //public override void Activate(GameObject player, GlaszekManager manager)

    //        };


    //private IEnumerator WaitPlacementDone()

    //public override void OnTurnEnd(GlaszekManager manager)



    //private HoleLogic FindActiveHoleBySkillID(int id)




    public GameObject ballPrefab;

    public override void Activate(GameObject player, GlaszekManager manager)
    {
        Debug.Log($"[RabbitSkill] Activate skillID={skillID}");

        BeelzitaManager bm = BeelzitaManager.Instance;
        if (bm == null) { Debug.LogError("[RabbitSkill] Thiếu BeelzitaManager!"); return; }
        if (ballPrefab == null) { Debug.LogError("[RabbitSkill] Thiếu ballPrefab!"); return; }

        PocketTowPs pocket = GameServices.PocketTowPs;
        int currentPlayer = pocket != null ? pocket.currentPlayer : 1;
        Vector3 spawnPos = bm.GetRespawnPosition();

        if (skillID == 14)
        {
            GameObject ball = bm.SpawnSkillBall(
                ballPrefab, spawnPos, 1000f,
                isEnemy: false, ownerSkillID: skillID);

            BeelzitaBallBehavior behavior =
                ball.AddComponent<BeelzitaBallBehavior>();
            behavior.Init(BeelzitaBallType.RabbitSkill20, bm, currentPlayer, turns: 3);

            Debug.Log("[Thỏ 2.0] Bi neutral spawn, 3 lượt");
        }
        //        miễn sát thương từ người dùng skill
        else if (skillID == 15)
        {
            GameObject ball = bm.SpawnSkillBall(
                ballPrefab, spawnPos, 1000f,
                isEnemy: true, ownerSkillID: skillID);

            BeelzitaBallBehavior behavior =
                ball.AddComponent<BeelzitaBallBehavior>();
            behavior.Init(BeelzitaBallType.RabbitSkill21, bm, currentPlayer);

            Debug.Log("[Thỏ Tơ 2.1] Bi địch 1000HP spawn");
        }
        else if (skillID == 16)
        {
            GameObject ball = bm.SpawnSkillBall(
                ballPrefab, spawnPos, 1000f,
                isEnemy: true, ownerSkillID: skillID);

            BeelzitaBallBehavior behavior =
                ball.AddComponent<BeelzitaBallBehavior>();
            behavior.Init(BeelzitaBallType.RabbitSkill22, bm, currentPlayer);

            Debug.Log("[Thỏ Già 2.2] Bi địch 1000HP spawn");
        }
        else
        {
            Debug.LogWarning($"[RabbitSkill] skillID={skillID} không khớp!");
        }
    }

    public override void OnTurnEnd(GlaszekManager manager) { }
}
