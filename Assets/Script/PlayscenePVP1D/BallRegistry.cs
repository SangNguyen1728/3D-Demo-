using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central registry for all BallNo components. Replaces FindObjectsByType<BallNo>() calls.
/// BallNo instances register themselves in Awake/OnEnable and unregister in OnDestroy/OnDisable.
/// </summary>
public static class BallRegistry
{
    private static readonly List<BallNo> allBalls = new List<BallNo>();
    private static readonly List<BallNo> activeBalls = new List<BallNo>();
    private static readonly Dictionary<int, BallNo> ballsByNumber = new Dictionary<int, BallNo>();

    public static int Count => allBalls.Count;
    public static int ActiveCount => activeBalls.Count;

    /// <summary>Get all registered balls (including inactive)</summary>
    public static IReadOnlyList<BallNo> All => allBalls;

    /// <summary>Get all active balls in hierarchy</summary>
    public static IReadOnlyList<BallNo> Active => activeBalls;

    /// <summary>Get a ball by its number (first active match).</summary>
    public static BallNo Get(int ballNumber)
    {
        if (ballsByNumber.TryGetValue(ballNumber, out var ball) && ball != null)
            return ball;
        return null;
    }

    /// <summary>Get all balls matching a number.</summary>
    public static List<BallNo> GetAll(int ballNumber)
    {
        var result = new List<BallNo>();
        foreach (var ball in allBalls)
        {
            if (ball != null && ball.ballNumber == ballNumber)
                result.Add(ball);
        }
        return result;
    }

    /// <summary>Find the ball with the smallest active number (used by 9-ball target logic).</summary>
    public static BallNo GetSmallestActiveNumber()
    {
        BallNo result = null;
        foreach (var ball in activeBalls)
        {
            if (ball == null || ball.isCueBall) continue;
            if (result == null || ball.ballNumber < result.ballNumber)
                result = ball;
        }
        return result;
    }

    /// <summary>Find a ball by its Transform.</summary>
    public static BallNo GetByTransform(Transform t)
    {
        if (t == null) return null;
        foreach (var ball in allBalls)
        {
            if (ball != null && ball.transform == t)
                return ball;
        }
        return null;
    }

    internal static void Register(BallNo ball)
    {
        if (ball == null) return;
        if (allBalls.Contains(ball)) return;

        allBalls.Add(ball);
        if (ball.gameObject.activeInHierarchy)
        {
            activeBalls.Add(ball);
            IndexByNumber(ball);
        }
    }

    internal static void Unregister(BallNo ball)
    {
        if (ball == null) return;
        allBalls.Remove(ball);
        activeBalls.Remove(ball);

        if (ballsByNumber.ContainsKey(ball.ballNumber) && ballsByNumber[ball.ballNumber] == ball)
        {
            ballsByNumber.Remove(ball.ballNumber);
            ReindexNumber(ball.ballNumber);
        }
    }

    internal static void OnBallActivated(BallNo ball)
    {
        if (ball == null) return;
        if (!activeBalls.Contains(ball))
            activeBalls.Add(ball);
        IndexByNumber(ball);
    }

    internal static void OnBallDeactivated(BallNo ball)
    {
        if (ball == null) return;
        activeBalls.Remove(ball);

        if (ballsByNumber.ContainsKey(ball.ballNumber) && ballsByNumber[ball.ballNumber] == ball)
        {
            ballsByNumber.Remove(ball.ballNumber);
            ReindexNumber(ball.ballNumber);
        }
    }

    private static void IndexByNumber(BallNo ball)
    {
        if (!ballsByNumber.ContainsKey(ball.ballNumber))
            ballsByNumber[ball.ballNumber] = ball;
    }

    private static void ReindexNumber(int number)
    {
        foreach (var b in allBalls)
        {
            if (b != null && b.ballNumber == number && b.gameObject.activeInHierarchy)
            {
                ballsByNumber[number] = b;
                return;
            }
        }
    }

    /// <summary>Clear all entries (useful between scenes or in tests).</summary>
    public static void Clear()
    {
        allBalls.Clear();
        activeBalls.Clear();
        ballsByNumber.Clear();
    }
}
