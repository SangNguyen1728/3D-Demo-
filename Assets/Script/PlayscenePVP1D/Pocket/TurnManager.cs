using System;
using System.Collections;
using UnityEngine;

public class TurnManager
{
    public int CurrentPlayer { get; private set; } = 1;
    public float TimeRemaining { get; private set; }
    public float TotalTimeInput { get; set; } = 30f;
    public int ShotCount { get; private set; }
    public bool IsFirstShot => ShotCount <= 1;

    private bool _switchingTurn;
    private bool _shotAlreadyResolved;

    public bool ShotAlreadyResolved
    {
        get => _shotAlreadyResolved;
        set => _shotAlreadyResolved = value;
    }

    public event Action<int> OnTurnSwitched;

    public TurnManager(float totalTimeInput = 30f)
    {
        TotalTimeInput = totalTimeInput;
        TimeRemaining = totalTimeInput;
    }

    public void RegisterStartShot()
    {
        ShotCount++;
        _shotAlreadyResolved = false;
        _switchingTurn = false;
    }

    public int SwitchTurn()
    {
        if (_switchingTurn) return CurrentPlayer;

        _switchingTurn = true;
        int previousPlayer = CurrentPlayer;
        CurrentPlayer = (CurrentPlayer == 1) ? 2 : 1;

        TimeRemaining = TotalTimeInput;

        Debug.Log(
            $"<color=orange>[TurnManager] TURN SWITCH: P{previousPlayer} -> P{CurrentPlayer}</color>"
        );

        OnTurnSwitched?.Invoke(CurrentPlayer);
        return CurrentPlayer;
    }

    public bool UpdateTimer(bool stopTimer, ref bool shotAlreadyResolved)
    {
        if (stopTimer) return false;

        if (TimeRemaining > 0f)
        {
            TimeRemaining -= Time.deltaTime;
        }
        else
        {
            TimeRemaining = 0f;
            if (!_switchingTurn && !shotAlreadyResolved)
            {
                shotAlreadyResolved = true;
                SwitchTurn();
                return true;
            }
        }

        return false;
    }

    public int SecondsRemaining => Mathf.Clamp(Mathf.FloorToInt(TimeRemaining), 0, 99);

    public void ResetGame()
    {
        CurrentPlayer = 1;
        ShotCount = 0;
        TimeRemaining = TotalTimeInput;
        _shotAlreadyResolved = false;
        _switchingTurn = false;
    }

    public IEnumerator UnlockSwitchTurnRoutine(float delay = 0.5f)
    {
        yield return new WaitForSeconds(delay);
        _switchingTurn = false;
    }
}
