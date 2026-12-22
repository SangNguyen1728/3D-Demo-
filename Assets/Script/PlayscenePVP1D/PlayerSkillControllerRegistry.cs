using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central registry for all PlayerSkillController components.
/// PlayerSkillController instances register themselves in Awake/OnEnable and unregister in OnDestroy/OnDisable.
/// </summary>
public static class PlayerSkillControllerRegistry
{
    private static readonly List<PlayerSkillController> allControllers = new List<PlayerSkillController>();
    private static readonly List<PlayerSkillController> activeControllers = new List<PlayerSkillController>();

    public static int Count => allControllers.Count;
    public static int ActiveCount => activeControllers.Count;

    public static IReadOnlyList<PlayerSkillController> All => allControllers;
    public static IReadOnlyList<PlayerSkillController> Active => activeControllers;

    internal static void Register(PlayerSkillController controller)
    {
        if (controller == null) return;
        if (allControllers.Contains(controller)) return;

        allControllers.Add(controller);
        if (controller.gameObject.activeInHierarchy)
            activeControllers.Add(controller);
    }

    internal static void Unregister(PlayerSkillController controller)
    {
        if (controller == null) return;
        allControllers.Remove(controller);
        activeControllers.Remove(controller);
    }

    internal static void OnControllerActivated(PlayerSkillController controller)
    {
        if (controller == null) return;
        if (!activeControllers.Contains(controller))
            activeControllers.Add(controller);
    }

    internal static void OnControllerDeactivated(PlayerSkillController controller)
    {
        if (controller == null) return;
        activeControllers.Remove(controller);
    }

    public static void Clear()
    {
        allControllers.Clear();
        activeControllers.Clear();
    }
}
