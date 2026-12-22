using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central registry for all BeelzitaBallBehavior components.
/// BeelzitaBallBehavior instances register themselves in Awake/OnEnable and unregister in OnDestroy/OnDisable.
/// </summary>
public static class BeelzitaBallBehaviorRegistry
{
    private static readonly List<BeelzitaBallBehavior> allBehaviors = new List<BeelzitaBallBehavior>();
    private static readonly List<BeelzitaBallBehavior> activeBehaviors = new List<BeelzitaBallBehavior>();

    public static int Count => allBehaviors.Count;
    public static int ActiveCount => activeBehaviors.Count;

    public static IReadOnlyList<BeelzitaBallBehavior> All => allBehaviors;
    public static IReadOnlyList<BeelzitaBallBehavior> Active => activeBehaviors;

    internal static void Register(BeelzitaBallBehavior behavior)
    {
        if (behavior == null) return;
        if (allBehaviors.Contains(behavior)) return;

        allBehaviors.Add(behavior);
        if (behavior.gameObject.activeInHierarchy)
            activeBehaviors.Add(behavior);
    }

    internal static void Unregister(BeelzitaBallBehavior behavior)
    {
        if (behavior == null) return;
        allBehaviors.Remove(behavior);
        activeBehaviors.Remove(behavior);
    }

    internal static void OnBehaviorActivated(BeelzitaBallBehavior behavior)
    {
        if (behavior == null) return;
        if (!activeBehaviors.Contains(behavior))
            activeBehaviors.Add(behavior);
    }

    internal static void OnBehaviorDeactivated(BeelzitaBallBehavior behavior)
    {
        if (behavior == null) return;
        activeBehaviors.Remove(behavior);
    }

    public static void Clear()
    {
        allBehaviors.Clear();
        activeBehaviors.Clear();
    }
}
