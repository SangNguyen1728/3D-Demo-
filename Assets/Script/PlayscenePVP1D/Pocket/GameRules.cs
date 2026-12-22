using System.Collections.Generic;
using UnityEngine;

public enum PoolGameMode
{
    NineBall,
    EightBall
}

public abstract class GameRules
{
    public abstract bool IsValidFirstHit(int ballNumber, int currentPlayer,
        string player1Group, string player2Group, bool groupAssigned);

    public abstract bool HasClearedGroup(int player,
        string player1Group, string player2Group, bool groupAssigned);

    public abstract int GetTargetBall(int currentPlayer,
        string player1Group, string player2Group, bool groupAssigned);

    public abstract bool CheckWinCondition(int ballNumber, bool isFoul,
        bool groupAssigned, bool clearedGroup, bool hitTargetFirst, bool cueBallPocketed);
}

public class EightBallRules : GameRules
{
    private static bool NumberInGroup(int nr, string group)
    {
        if (group == "SOLID") return nr >= 1 && nr <= 7;
        if (group == "STRIPE") return nr >= 9 && nr <= 15;
        return false;
    }

    public override bool IsValidFirstHit(int ballNumber, int currentPlayer,
        string player1Group, string player2Group, bool groupAssigned)
    {
        if (!groupAssigned) return ballNumber != 8;

        string group = currentPlayer == 1 ? player1Group : player2Group;
        if (HasClearedGroup(currentPlayer, player1Group, player2Group, groupAssigned))
            return ballNumber == 8;

        if (ballNumber == 8) return false;
        return NumberInGroup(ballNumber, group);
    }

    public override bool HasClearedGroup(int player,
        string player1Group, string player2Group, bool groupAssigned)
    {
        if (!groupAssigned) return false;

        string group = player == 1 ? player1Group : player2Group;

        foreach (BallNo b in BallRegistry.All)
        {
            if (!b.gameObject.activeInHierarchy) continue;
            if (b.isCueBall) continue;
            int nr = b.ballNumber;
            if (nr == 8) continue;
            if (!NumberInGroup(nr, group)) continue;
            return false;
        }
        return true;
    }

    public override int GetTargetBall(int currentPlayer,
        string player1Group, string player2Group, bool groupAssigned)
    {
        string group = currentPlayer == 1 ? player1Group : player2Group;

        if (HasClearedGroup(currentPlayer, player1Group, player2Group, groupAssigned))
            return 8;

        foreach (BallNo b in BallRegistry.All)
        {
            if (b.isCueBall) continue;
            if (!b.gameObject.activeInHierarchy) continue;

            BallOwnership ow = b.GetComponent<BallOwnership>();
            if (ow != null && ow.isConverted)
            {
                if (ow.ownerPlayer == currentPlayer)
                    return b.ballNumber;
                continue;
            }

            int nr = b.ballNumber;
            if (nr == 8) continue;
            if (!NumberInGroup(nr, group)) continue;
            return nr;
        }
        return 0;
    }

    public override bool CheckWinCondition(int ballNumber, bool isFoul,
        bool groupAssigned, bool clearedGroup, bool hitTargetFirst, bool cueBallPocketed)
    {
        if (ballNumber != 8) return false;
        if (isFoul || cueBallPocketed) return false;
        if (!groupAssigned || !clearedGroup || !hitTargetFirst) return false;
        return true;
    }
}

public class NineBallGameRules : GameRules
{
    public int GetCurrentTargetBall(List<int> pottedBalls)
    {
        for (int i = 1; i <= 9; i++)
        {
            if (!pottedBalls.Contains(i)) return i;
        }
        return 9;
    }

    public bool IsValidHit(int firstBallHit, int currentTarget)
    {
        return firstBallHit == currentTarget;
    }

    public bool CheckWinConditionNine(int ballPotted, bool isFoul)
    {
        return (ballPotted == 9 && !isFoul);
    }

    public bool IsLegalHit(int firstBallTouched, int targetBall)
    {
        return firstBallTouched == targetBall;
    }

    public override bool IsValidFirstHit(int ballNumber, int currentPlayer,
        string player1Group, string player2Group, bool groupAssigned)
    {
        foreach (BallNo b in BallRegistry.All)
        {
            if (b.isCueBall) continue;
            if (!b.gameObject.activeInHierarchy) continue;
            if (b.ballNumber < ballNumber) return false;
        }
        return ballNumber > 0;
    }

    public override bool HasClearedGroup(int player,
        string player1Group, string player2Group, bool groupAssigned)
    {
        int remaining = 0;
        foreach (BallNo b in BallRegistry.All)
        {
            if (b.isCueBall) continue;
            if (!b.gameObject.activeInHierarchy) continue;
            remaining++;
        }
        return remaining <= 1;
    }

    public override int GetTargetBall(int currentPlayer,
        string player1Group, string player2Group, bool groupAssigned)
    {
        int minBall = int.MaxValue;
        foreach (BallNo b in BallRegistry.All)
        {
            if (b.isCueBall) continue;
            if (!b.gameObject.activeInHierarchy) continue;
            if (b.ballNumber < minBall) minBall = b.ballNumber;
        }
        return minBall != int.MaxValue ? minBall : 0;
    }

    public override bool CheckWinCondition(int ballNumber, bool isFoul,
        bool groupAssigned, bool clearedGroup, bool hitTargetFirst, bool cueBallPocketed)
    {
        return (ballNumber == 9 && !isFoul && !cueBallPocketed);
    }
}
