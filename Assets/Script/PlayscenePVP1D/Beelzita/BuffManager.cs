using UnityEngine;

public class BuffManager : MonoBehaviour
{


    //void Awake()

    //public void AddDefBuff(float amount, int turns)


    //public void TickTurn()



    [Header("Player Identity")]
    public int playerNumber = 1;

    private float currentDEF = 0f;
    private int defBuffTurnsLeft = 0;

    void Awake()
    {
        BuffManagerRegistry.Register(playerNumber, this);
    }

    public void AddDefBuff(float amount, int turns)
    {
        currentDEF += amount;
        defBuffTurnsLeft = Mathf.Max(defBuffTurnsLeft, turns);
        Debug.Log($"[Buff P{playerNumber}] DEF +{amount}, còn {defBuffTurnsLeft} gậy. Tổng DEF: {currentDEF}");
    }

    public float GetCurrentDEF() => currentDEF;
    public int GetDefTurnsLeft() => defBuffTurnsLeft;

    public void TickTurn()
    {
        if (defBuffTurnsLeft <= 0) return;

        defBuffTurnsLeft--;
        Debug.Log($"[Buff P{playerNumber}] DEF còn {defBuffTurnsLeft} gậy");

        if (defBuffTurnsLeft <= 0)
        {
            currentDEF = 0f;
            Debug.Log($"[Buff P{playerNumber}] DEF buff hết hạn");
        }
    }
}
