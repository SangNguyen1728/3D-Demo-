using UnityEngine;
using System.Collections.Generic;

public class CharacterSpawner : MonoBehaviour
{
    //private void Awake()
    //        ? SceneLoader.Instance.SelectedSkillLoadout




    //private void ApplySkillLoadout(PlayerSkillController controller, SkillLoadout loadout)




    private void Awake()
    {
        SkillLoadout loadout = (SceneLoader.Instance != null)
            ? SceneLoader.Instance.SelectedSkillLoadout
            : null;

        IReadOnlyList<PlayerSkillController> allControllers = PlayerSkillControllerRegistry.All;

        if (allControllers.Count == 0)
        {
            Debug.LogError("[CharacterSpawner] Không tìm thấy PlayerSkillController nào trong PlayScene!");
            return;
        }

        foreach (var controller in allControllers)
        {
            ApplySkillLoadout(controller, loadout);
        }
    }

    private void ApplySkillLoadout(PlayerSkillController controller, SkillLoadout loadout)
    {
        if (loadout == null || !loadout.IsComplete())
        {
            Debug.LogWarning("[CharacterSpawner] Loadout không đầy đủ, giữ nguyên loadout mặc định trên PlayerSkillController.");
            return;
        }

        PlayerSkillLoadout runtimeLoadout = ScriptableObject.CreateInstance<PlayerSkillLoadout>();
        runtimeLoadout.slot1 = loadout.skill1Variant;
        runtimeLoadout.slot2 = loadout.skill2Variant;
        runtimeLoadout.slot3 = loadout.skill3Variant;

        controller.loadout = runtimeLoadout;
    }
}
