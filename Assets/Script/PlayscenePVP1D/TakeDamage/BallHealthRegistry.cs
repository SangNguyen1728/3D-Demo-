using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central registry for all BallHealth components.
/// BallHealth instances register themselves in Awake/OnEnable and unregister in OnDestroy/OnDisable.
/// </summary>
public static class BallHealthRegistry
{
    private static readonly List<BallHealth> allHealth = new List<BallHealth>();
    private static readonly List<BallHealth> activeHealth = new List<BallHealth>();

    public static int Count => allHealth.Count;
    public static int ActiveCount => activeHealth.Count;

    public static IReadOnlyList<BallHealth> All => allHealth;
    public static IReadOnlyList<BallHealth> Active => activeHealth;

    internal static void Register(BallHealth health)
    {
        if (health == null) return;
        if (allHealth.Contains(health)) return;

        allHealth.Add(health);
        if (health.gameObject.activeInHierarchy)
            activeHealth.Add(health);
    }

    internal static void Unregister(BallHealth health)
    {
        if (health == null) return;
        allHealth.Remove(health);
        activeHealth.Remove(health);
    }

    internal static void OnHealthActivated(BallHealth health)
    {
        if (health == null) return;
        if (!activeHealth.Contains(health))
            activeHealth.Add(health);
    }

    internal static void OnHealthDeactivated(BallHealth health)
    {
        if (health == null) return;
        activeHealth.Remove(health);
    }

    public static void Clear()
    {
        allHealth.Clear();
        activeHealth.Clear();
    }
}
