using UnityEngine;

/// <summary>
/// Static service locator that caches references to core gameplay systems.
/// Replaces Object.FindFirstObjectByType<T>() calls scattered across the codebase.
/// Call ClearCache() when reloading scenes to release stale references.
/// </summary>
public static class GameServices
{
    private static PocketTowPs _pocketTowPs;
    private static CueStickController _cueStickController;
    private static GameManager _gameManager;
    private static Aiming _aiming;
    private static BallInventoryManager _ballInventoryManager;
    private static CueBallController _cueBallController;
    private static FixedShieldSkill _fixedShieldSkill;

    public static PocketTowPs PocketTowPs
    {
        get
        {
            if (_pocketTowPs == null)
                _pocketTowPs = Object.FindFirstObjectByType<PocketTowPs>();
            return _pocketTowPs;
        }
    }

    public static CueStickController CueStickController
    {
        get
        {
            if (_cueStickController == null)
                _cueStickController = Object.FindFirstObjectByType<CueStickController>();
            return _cueStickController;
        }
    }

    public static GameManager GameManager
    {
        get
        {
            if (_gameManager == null)
                _gameManager = Object.FindFirstObjectByType<GameManager>();
            return _gameManager;
        }
    }

    public static Aiming Aiming
    {
        get
        {
            if (_aiming == null)
                _aiming = Object.FindFirstObjectByType<Aiming>();
            return _aiming;
        }
    }

    public static BallInventoryManager BallInventoryManager
    {
        get
        {
            if (_ballInventoryManager == null)
                _ballInventoryManager = Object.FindFirstObjectByType<BallInventoryManager>();
            return _ballInventoryManager;
        }
    }

    public static CueBallController CueBallController
    {
        get
        {
            if (_cueBallController == null)
            {
                // Try to find cue ball via BallRegistry first
                foreach (BallNo ball in BallRegistry.All)
                {
                    if (ball != null && ball.isCueBall)
                    {
                        _cueBallController = ball.GetComponent<CueBallController>();
                        if (_cueBallController != null) break;
                    }
                }
                if (_cueBallController == null)
                    _cueBallController = Object.FindFirstObjectByType<CueBallController>();
            }
            return _cueBallController;
        }
    }

    public static FixedShieldSkill FixedShieldSkill
    {
        get
        {
            if (_fixedShieldSkill == null)
                _fixedShieldSkill = Object.FindFirstObjectByType<FixedShieldSkill>();
            return _fixedShieldSkill;
        }
    }

    /// <summary>Get any GlaszekManager (Player 1 preferred, then Player 2).</summary>
    public static GlaszekManager AnyGlaszekManager
    {
        get
        {
            var m = PlayerManagerRegistry.Get(1);
            if (m != null) return m;
            return PlayerManagerRegistry.Get(2);
        }
    }

    /// <summary>Get the StaminaManager for a player via the existing registry.</summary>
    public static StaminaManager GetStaminaManager(int playerNumber)
    {
        return StaminaManagerRegistry.Get(playerNumber);
    }

    /// <summary>Clear all cached references. Call on scene reload.</summary>
    public static void ClearCache()
    {
        _pocketTowPs = null;
        _cueStickController = null;
        _gameManager = null;
        _aiming = null;
        _ballInventoryManager = null;
        _cueBallController = null;
        _fixedShieldSkill = null;
    }
}
