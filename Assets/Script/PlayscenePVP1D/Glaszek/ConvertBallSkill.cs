using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Convert Ball Skill", menuName = "Skills/Convert Ball")]
public class ConvertBallSkill : BaseSkills
{ public enum ConvertDirection
    {
        MyBallToOpponent = 0,   // chuyển bi CỦA MÌNH sang đối thủ
        OpponentBallToMe = 1    // chuyển bi của đối thủ sang mình
    }

    [Header("Hướng chuyển")]
    [Tooltip("MyBallToOpponent: các bi của bạn phát sáng, bi được chọn thành bi của đối thủ. OpponentBallToMe: ngược lại. Bi 8 và bi trắng không bao giờ bị tác động.")]
    public ConvertDirection direction = ConvertDirection.MyBallToOpponent;

    [Header("Flash Settings")]
    public int flashCount = 5;          // số lần nhấp nháy
    public float flashInterval = 0.12f; // tốc độ nhấp nháy

    public override void Activate(GameObject player, GlaszekManager manager)
    {
        PocketTowPs pocket = GameServices.PocketTowPs;
        if (pocket == null) return;

        int user = UserOf(manager, pocket);

        List<BallNo> valid = new List<BallNo>();
        foreach (BallNo ball in BallRegistry.All)
        {
            if (IsCandidate(pocket, ball, user)) valid.Add(ball);
        }

        if (valid.Count == 0)
        {
            Debug.Log("CONVERT SKILL: Không có bi hợp lệ để convert");
            return;
        }

        BallNo targetBall = valid[Random.Range(0, valid.Count)];
        Debug.Log($"CONVERT SKILL: P{user} sẽ convert bi số {targetBall.ballNumber} ({direction})");

        manager.StartCoroutine(FlashAndConvert(targetBall, pocket, user));
    }

    public override bool IsValidTarget(BallNo ball, GlaszekManager manager)
    {
        PocketTowPs pocket = GameServices.PocketTowPs;
        if (pocket == null) return false;

        return IsCandidate(pocket, ball, UserOf(manager, pocket));
    }

    public override void ActivateWithTarget(GameObject player, GlaszekManager manager, SkillTargetData data)
    {
        if (data.ball == null)
        {
            Debug.LogWarning("CONVERT SKILL: không có bi được chọn");
            return;
        }

        PocketTowPs pocket = GameServices.PocketTowPs;
        if (pocket == null) return;

        int user = UserOf(manager, pocket);
        Debug.Log($"CONVERT SKILL (chọn tay): P{user} convert bi số {data.ball.ballNumber} ({direction})");
        manager.StartCoroutine(FlashAndConvert(data.ball, pocket, user));
    }

    // Bi hợp lệ: không phải bi trắng, không phải bi 8, còn trên bàn, đã chia nhóm, và đúng phía theo Direction
    private bool IsCandidate(PocketTowPs pocket, BallNo ball, int user)
    {
        if (ball == null || ball.isCueBall) return false;
        if (ball.ballNumber == 8) return false;
        if (!ball.gameObject.activeInHierarchy) return false;
        if (!pocket.groupAssigned) return false;

        bool own = IsOwnBall(pocket, ball, user);
        return direction == ConvertDirection.MyBallToOpponent ? own : !own;
    }

    private IEnumerator FlashAndConvert(BallNo ball, PocketTowPs pocket, int user)
    {



        //else







        BallOwnership ownership = ball.GetComponent<BallOwnership>();
        if (ownership == null || ownership.targetRenderer == null)
            yield break;

        int toPlayer = direction == ConvertDirection.MyBallToOpponent ? OpponentOf(user) : user;

        BallOwnership.BallGroup userGroup = GetPlayerGroup(pocket, user);
        BallOwnership.BallGroup toGroup;

        if (direction == ConvertDirection.OpponentBallToMe)
            toGroup = userGroup;
        else
            toGroup = Opposite(userGroup != BallOwnership.BallGroup.None ? userGroup : ownership.currentGroup);

        Material newMat = GetMaterial(ownership, toGroup);
        if (newMat == null)
        {
            Debug.LogWarning("CONVERT SKILL: Không xác định được material mới");
            yield break;
        }

        Renderer rend = ownership.targetRenderer;
        Material originalMat = rend.material;

        ownership.currentGroup = toGroup;
        ownership.ConvertToPlayer(toPlayer);
        Debug.Log($"CONVERT SKILL: Bi {ball.ballNumber} -> Player {toPlayer} (nhóm {toGroup}), đang nhấp nháy...");

        // MỚI: cập nhật bi mục tiêu hiển thị
        pocket.UpdateNextTarget();

        for (int i = 0; i < flashCount; i++)
        {
            if (rend == null) break;
            rend.material = newMat;
            yield return new WaitForSeconds(flashInterval);

            if (rend == null) break;
            rend.material = originalMat;
            yield return new WaitForSeconds(flashInterval);
        }

        if (rend != null) rend.material = newMat;

        pocket.NotifyBallOwnershipChanged();

        Debug.Log($"CONVERT SKILL: Bi {ball.ballNumber} đã xong hiệu ứng, HUD đã được báo vẽ lại");
    }

    private static Material GetMaterial(BallOwnership ownership, BallOwnership.BallGroup group)
    {
        if (group == BallOwnership.BallGroup.Solid) return ownership.solidMat;
        if (group == BallOwnership.BallGroup.Stripe) return ownership.stripeMat;
        return null;
    }

    private static BallOwnership.BallGroup Opposite(BallOwnership.BallGroup g)
    {
        if (g == BallOwnership.BallGroup.Solid) return BallOwnership.BallGroup.Stripe;
        if (g == BallOwnership.BallGroup.Stripe) return BallOwnership.BallGroup.Solid;
        return BallOwnership.BallGroup.None;
    }

    private BallOwnership.BallGroup GetPlayerGroup(PocketTowPs pocket, int user)
    {
        foreach (BallNo b in BallRegistry.All)
        {
            if (b.isCueBall) continue;
            if (!b.gameObject.activeInHierarchy) continue;

            if (IsOwnBall(pocket, b, user))
            {
                BallOwnership ow = b.GetComponent<BallOwnership>();
                if (ow != null && ow.currentGroup != BallOwnership.BallGroup.None)
                    return ow.currentGroup;
            }
        }

        return BallOwnership.BallGroup.None;
    }

    private static int UserOf(GlaszekManager manager, PocketTowPs pocket)
    {
        return manager != null ? manager.playerNumber : pocket.currentPlayer;
    }

    private static int OpponentOf(int player)
    {
        return player == 1 ? 2 : 1;
    }

    private static bool IsOwnBall(PocketTowPs pocket, BallNo ball, int user)
    {
        int saved = pocket.currentPlayer;
        pocket.currentPlayer = user;
        bool own = pocket.IsPlayersBall(ball);
        pocket.currentPlayer = saved;
        return own;
    }

    public override void OnTurnEnd(GlaszekManager manager) { }
}