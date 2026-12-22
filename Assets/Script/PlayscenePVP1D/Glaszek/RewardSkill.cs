using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Reward Skill", menuName = "Skills/Reward")]
public class RewardSkill : BaseSkills
{
    //public override void Activate(GameObject player, GlaszekManager manager)







    //System.Collections.IEnumerator WaitPlacementDone()

    //public override void OnTurnEnd(GlaszekManager manager)



    //private HoleLogic FindActiveHoleBySkillID(GlaszekManager manager, int id)
    //    foreach (var h in all)

    public override void Activate(GameObject player, GlaszekManager manager)
    {
        bool isEdge = false;
        GameObject hole = manager.ActivateHole(isEdge, false);
        HoleLogic logic = hole.GetComponent<HoleLogic>();

        if (skillID == 3)
            logic.Init(false, false, 0f, 2, 1);
        else if (skillID == 4)
            logic.Init(true, false, 0f, 1, 2);
        else if (skillID == 6)
            logic.Init(false, true, 2500f, 1, 1);

        logic.ownerSkillID = skillID;
        logic.ownerPlayer = manager.playerNumber; // MỚI

        manager.StartCoroutine(WaitPlacementDone());
    }

    public override bool HasSetupStep => true;

    public override bool IsSetupRunning(GlaszekManager manager)
    {
        return HolePlacementController.Instance != null && HolePlacementController.Instance.IsBusy;
    }

    public override void CancelSetup(GlaszekManager manager)
    {
        if (HolePlacementController.Instance != null)
            HolePlacementController.Instance.CancelPlacement();
    }

    System.Collections.IEnumerator WaitPlacementDone()
    {
        yield return new WaitUntil(() => !HolePlacementController.Instance.IsPlacing);
    }

    public override void OnTurnEnd(GlaszekManager manager)
    {
        HoleLogic logic = FindActiveHoleBySkillID(manager, skillID);
        if (logic == null) return;

        logic.ReduceTurn();

        if (logic.IsExpired() || logic.IsCompleted())
            manager.DisableHoleAfterDelay(logic.gameObject, 5f);
    }

    private HoleLogic FindActiveHoleBySkillID(GlaszekManager manager, int id)
    {
        return HoleLogicRegistry.FindActiveBySkillID(id, manager.playerNumber);
    }
}
