using UnityEngine;

public class TargetBallFinder : MonoBehaviour
{
    //public Transform GetTargetBallTransform()



    //public void UpdateTargetBall()


    //    foreach (BallNo b in balls)




    public PocketTowPs pocketManager;
    public Transform currentTarget;

    public Transform GetTargetBallTransform()
    {
        if (pocketManager == null) return null;

        string targetTag = "BallNo." + pocketManager.targetBallNumber;
        GameObject targetObj = GameObject.FindGameObjectWithTag(targetTag);

        return targetObj != null ? targetObj.transform : null;
    }

    public void UpdateTargetBall()
    {
        if (pocketManager == null)
        {
            Debug.LogWarning("[TargetBallFinder] Thiếu PocketTowPs!");
            return;
        }

        // ĐỔI — không tự quét bi nhỏ nhất nữa, dùng đúng targetBallNumber
        currentTarget = GetTargetBallTransform();

        Debug.Log("Target mới: " + pocketManager.targetBallNumber);
    }
}
