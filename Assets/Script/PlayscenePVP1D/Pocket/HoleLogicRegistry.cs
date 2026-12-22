using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central registry for all HoleLogic components.
/// HoleLogic instances register themselves in Awake/OnEnable and unregister in OnDestroy/OnDisable.
/// </summary>
public static class HoleLogicRegistry
{
    private static readonly List<HoleLogic> allHoles = new List<HoleLogic>();
    private static readonly List<HoleLogic> activeHoles = new List<HoleLogic>();

    public static int Count => allHoles.Count;
    public static int ActiveCount => activeHoles.Count;

    public static IReadOnlyList<HoleLogic> All => allHoles;
    public static IReadOnlyList<HoleLogic> Active => activeHoles;

    /// <summary>Find an active hole by skill ID and owner player number.</summary>
    public static HoleLogic FindActiveBySkillID(int skillID, int ownerPlayer)
    {
        foreach (var h in allHoles)
        {
            if (h == null) continue;
            if (!h.gameObject.activeInHierarchy) continue;
            if (h.ownerSkillID == skillID && h.ownerPlayer == ownerPlayer)
                return h;
        }
        return null;
    }

    internal static void Register(HoleLogic hole)
    {
        if (hole == null) return;
        if (allHoles.Contains(hole)) return;

        allHoles.Add(hole);
        if (hole.gameObject.activeInHierarchy)
            activeHoles.Add(hole);
    }

    internal static void Unregister(HoleLogic hole)
    {
        if (hole == null) return;
        allHoles.Remove(hole);
        activeHoles.Remove(hole);
    }

    internal static void OnHoleActivated(HoleLogic hole)
    {
        if (hole == null) return;
        if (!activeHoles.Contains(hole))
            activeHoles.Add(hole);
    }

    internal static void OnHoleDeactivated(HoleLogic hole)
    {
        if (hole == null) return;
        activeHoles.Remove(hole);
    }

    public static void Clear()
    {
        allHoles.Clear();
        activeHoles.Clear();
    }
}
