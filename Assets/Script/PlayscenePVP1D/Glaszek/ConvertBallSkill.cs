using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Convert Ball Skill", menuName = "Skills/Convert Ball")]
public class ConvertBallSkill : BaseSkills
{

    //[Header("Flash Settings")]
    //public int flashCount = 5;          // số lần nhấp nháy
    //public float flashInterval = 0.12f; // tốc độ nhấp nháy

    //// ===== Toggle: chọn ngẫu nhiên 1 bi của đối thủ =====
    //public override void Activate(GameObject player, GlaszekManager manager)
    //{
    //    PocketTowPs pocket = Object.FindFirstObjectByType<PocketTowPs>();
    //    if (pocket == null) return;

    //    int user = UserOf(manager, pocket);

    //    BallNo[] allBalls = Object.FindObjectsByType<BallNo>(FindObjectsSortMode.None);
    //    List<BallNo> enemyBalls = new List<BallNo>();

    //    foreach (BallNo ball in allBalls)
    //    {
    //        if (ball.isCueBall) continue;
    //        if (!ball.gameObject.activeInHierarchy) continue;

    //        // Bi của đối thủ = bi KHÔNG phải của người DÙNG skill (không phải người đang có lượt)
    //        if (!IsOwnBall(pocket, ball, user))
    //            enemyBalls.Add(ball);
    //    }

    //    if (enemyBalls.Count == 0)
    //    {
    //        Debug.Log("CONVERT SKILL: Không có bi đối thủ để convert");
    //        return;
    //    }

    //    BallNo targetBall = enemyBalls[Random.Range(0, enemyBalls.Count)];
    //    Debug.Log($"CONVERT SKILL: P{user} sẽ convert bi số {targetBall.ballNumber}");

    //    manager.StartCoroutine(FlashAndConvert(targetBall, pocket, user));
    //}

    //// ===== Target: người chơi tự chọn bi của đối thủ =====
    //public override bool IsValidTarget(BallNo ball, GlaszekManager manager)
    //{
    //    if (ball == null || ball.isCueBall || !ball.gameObject.activeInHierarchy) return false;

    //    PocketTowPs pocket = Object.FindFirstObjectByType<PocketTowPs>();
    //    if (pocket == null) return false;

    //    return !IsOwnBall(pocket, ball, UserOf(manager, pocket));
    //}

    //public override void ActivateWithTarget(GameObject player, GlaszekManager manager, SkillTargetData data)
    //{
    //    if (data.ball == null)
    //    {
    //        Debug.LogWarning("CONVERT SKILL: không có bi được chọn");
    //        return;
    //    }

    //    PocketTowPs pocket = Object.FindFirstObjectByType<PocketTowPs>();
    //    if (pocket == null) return;

    //    int user = UserOf(manager, pocket);
    //    Debug.Log($"CONVERT SKILL (chọn tay): P{user} convert bi số {data.ball.ballNumber}");
    //    manager.StartCoroutine(FlashAndConvert(data.ball, pocket, user));
    //}

    //private IEnumerator FlashAndConvert(BallNo ball, PocketTowPs pocket, int user)
    //{
    //    BallOwnership ownership = ball.GetComponent<BallOwnership>();
    //    if (ownership == null || ownership.targetRenderer == null)
    //        yield break;

    //    Renderer rend = ownership.targetRenderer;

    //    // Lưu material gốc (mat của đối thủ)
    //    Material originalMat = rend.material;

    //    // Material MỚI = mat của nhóm bi của người dùng skill
    //    Material newMat = GetConvertedMaterial(ownership, pocket, user);

    //    if (newMat == null)
    //    {
    //        Debug.LogWarning("CONVERT SKILL: Không xác định được material mới");
    //        yield break;
    //    }

    //    // === NHẤP NHÁY: xen kẽ mat cũ <-> mat mới ===
    //    for (int i = 0; i < flashCount; i++)
    //    {
    //        rend.material = newMat;
    //        yield return new WaitForSeconds(flashInterval);

    //        rend.material = originalMat;
    //        yield return new WaitForSeconds(flashInterval);
    //    }

    //    // === DỪNG Ở MAT MỚI + CONVERT OWNERSHIP ===
    //    rend.material = newMat;
    //    ownership.currentGroup = GetPlayerGroup(pocket, user);
    //    ownership.ConvertToPlayer(user);

    //    Debug.Log($"CONVERT SKILL: Bi {ball.ballNumber} đã convert sang Player {user}");
    //}

    //private Material GetConvertedMaterial(BallOwnership ownership, PocketTowPs pocket, int user)
    //{
    //    BallOwnership.BallGroup targetGroup = GetPlayerGroup(pocket, user);

    //    if (targetGroup == BallOwnership.BallGroup.Solid)
    //        return ownership.solidMat;

    //    if (targetGroup == BallOwnership.BallGroup.Stripe)
    //        return ownership.stripeMat;

    //    return null;
    //}

    //// Nhóm bi (đặc / sọc) của người dùng skill: lấy từ 1 bi đang là của họ
    //private BallOwnership.BallGroup GetPlayerGroup(PocketTowPs pocket, int user)
    //{
    //    BallNo[] allBalls = Object.FindObjectsByType<BallNo>(FindObjectsSortMode.None);

    //    foreach (BallNo b in allBalls)
    //    {
    //        if (b.isCueBall) continue;
    //        if (!b.gameObject.activeInHierarchy) continue;

    //        if (IsOwnBall(pocket, b, user))
    //        {
    //            BallOwnership ow = b.GetComponent<BallOwnership>();
    //            if (ow != null && ow.currentGroup != BallOwnership.BallGroup.None)
    //                return ow.currentGroup;
    //        }
    //    }

    //    return BallOwnership.BallGroup.None;
    //}

    //private static int UserOf(GlaszekManager manager, PocketTowPs pocket)
    //{
    //    return manager != null ? manager.playerNumber : pocket.currentPlayer;
    //}

    //// IsPlayersBall tính theo pocket.currentPlayer: tạm đặt thành người dùng skill rồi trả lại NGAY (đồng bộ, cùng frame)
    //private static bool IsOwnBall(PocketTowPs pocket, BallNo ball, int user)
    //{
    //    int saved = pocket.currentPlayer;
    //    pocket.currentPlayer = user;
    //    bool own = pocket.IsPlayersBall(ball);
    //    pocket.currentPlayer = saved;
    //    return own;
    //}

    //public override void OnTurnEnd(GlaszekManager manager) { }

    [Header("Flash Settings")]
    public int flashCount = 5;          // số lần nhấp nháy
    public float flashInterval = 0.12f; // tốc độ nhấp nháy

    [Header("Rules")]
    [Tooltip("Bật: chỉ dùng được khi mình còn >= 2 bi (tránh convert viên cuối để đánh bi 8 ngay)")]
    public bool requireAtLeastTwoOwnBalls = true;

    // ===== Toggle: random 1 bi của mình đưa sang đối thủ =====
    public override void Activate(GameObject player, GlaszekManager manager)
    {
        PocketTowPs pocket = Object.FindFirstObjectByType<PocketTowPs>();
        if (pocket == null)
        {
            Debug.LogWarning("CONVERT SKILL: không tìm thấy PocketTowPs");
            return;
        }

        int user = UserOf(manager, pocket);

        if (!CanUseSkill(pocket, user, true)) return;

        List<BallNo> candidates = new List<BallNo>();
        BallNo[] allBalls = Object.FindObjectsByType<BallNo>(FindObjectsSortMode.None);

        foreach (BallNo ball in allBalls)
        {
            if (IsConvertible(pocket, ball, user))
                candidates.Add(ball);
        }

        if (candidates.Count == 0)
        {
            Debug.Log("CONVERT SKILL: không có bi nào của mình để convert");
            return;
        }

        BallNo target = candidates[Random.Range(0, candidates.Count)];
        Debug.Log($"CONVERT SKILL (random): P{user} tặng bi số {target.ballNumber} cho đối thủ");

        DoConvert(manager, pocket, target, user);
    }

    // ===== Target: người chơi tự chọn bi CỦA MÌNH =====
    public override bool IsValidTarget(BallNo ball, GlaszekManager manager)
    {
        PocketTowPs pocket = Object.FindFirstObjectByType<PocketTowPs>();
        if (pocket == null) return false;

        int user = UserOf(manager, pocket);

        if (!CanUseSkill(pocket, user, false)) return false;

        return IsConvertible(pocket, ball, user);
    }

    public override void ActivateWithTarget(GameObject player, GlaszekManager manager, SkillTargetData data)
    {
        if (data.ball == null)
        {
            Debug.LogWarning("CONVERT SKILL: không có bi được chọn");
            return;
        }

        PocketTowPs pocket = Object.FindFirstObjectByType<PocketTowPs>();
        if (pocket == null) return;

        int user = UserOf(manager, pocket);

        if (!CanUseSkill(pocket, user, true)) return;

        if (!IsConvertible(pocket, data.ball, user))
        {
            Debug.LogWarning($"CONVERT SKILL: bi số {data.ball.ballNumber} không hợp lệ (không phải bi của P{user}, hoặc là bi 8/bi cái)");
            return;
        }

        Debug.Log($"CONVERT SKILL (chọn tay): P{user} tặng bi số {data.ball.ballNumber} cho đối thủ");
        DoConvert(manager, pocket, data.ball, user);
    }

    // ===== Thực hiện convert: đổi chủ NGAY, hiệu ứng chạy sau =====
    private void DoConvert(GlaszekManager manager, PocketTowPs pocket, BallNo ball, int user)
    {
        int opponent = (user == 1) ? 2 : 1;

        BallOwnership ow = ball.GetComponent<BallOwnership>();
        if (ow == null) return;

        BallOwnership.BallGroup newGroup = ToGroup(pocket.GetPlayerGroup(opponent));
        if (newGroup == BallOwnership.BallGroup.None)
        {
            Debug.LogWarning($"CONVERT SKILL: đối thủ P{opponent} chưa có nhóm bi");
            return;
        }

        BallOwnership.BallGroup oldGroup = ow.currentGroup;

        // 1) LOGIC: đổi chủ + nhóm ngay lập tức (tránh bi lọt lỗ trong lúc đang nhấp nháy)
        ow.currentGroup = newGroup;
        ow.ConvertToPlayer(opponent);

        Debug.Log($"CONVERT SKILL: bi {ball.ballNumber} | P{user} -> P{opponent} | {oldGroup} -> {newGroup}");

        // 2) Cập nhật bi mục tiêu hiển thị cho lượt hiện tại
        pocket.UpdateNextTarget();

        // 3) VISUAL: nhấp nháy rồi chốt ở material mới
        //if (manager != null)
        //    manager.StartCoroutine(FlashVisual(ow, oldGroup, newGroup));
        //else
        //    ow.UpdateVisual();
        if (manager != null)
        {
            manager.StartCoroutine(FlashVisual(ow, oldGroup, newGroup, pocket));
        }
        else
        {
            ow.UpdateVisual();
            pocket.NotifyBallOwnershipChanged();
        }
    }

    private IEnumerator FlashVisual(BallOwnership ow, BallOwnership.BallGroup oldGroup, BallOwnership.BallGroup newGroup, PocketTowPs pocket)
    {
        //if (ow == null) yield break;

        //Renderer rend = ow.targetRenderer;
        //Material oldMat = MatOf(ow, oldGroup);
        //Material newMat = MatOf(ow, newGroup);

        //if (rend == null || oldMat == null || newMat == null)
        //{
        //    Debug.LogWarning("CONVERT SKILL: thiếu renderer/material, bỏ qua nhấp nháy");
        //    ow.UpdateVisual();
        //    yield break;
        //}

        //for (int i = 0; i < flashCount; i++)
        //{
        //    if (rend == null) yield break;
        //    rend.material = newMat;
        //    yield return new WaitForSeconds(flashInterval);

        //    if (rend == null) yield break;
        //    rend.material = oldMat;
        //    yield return new WaitForSeconds(flashInterval);
        //}

        //// Chốt ở material mới (theo currentGroup đã đổi)
        //if (ow != null) ow.UpdateVisual();

        if (ow != null)
        {
            Renderer rend = ow.targetRenderer;
            Material oldMat = MatOf(ow, oldGroup);
            Material newMat = MatOf(ow, newGroup);

            if (rend != null && oldMat != null && newMat != null)
            {
                for (int i = 0; i < flashCount; i++)
                {
                    if (rend == null) break;
                    rend.material = newMat;
                    yield return new WaitForSeconds(flashInterval);

                    if (rend == null) break;
                    rend.material = oldMat;
                    yield return new WaitForSeconds(flashInterval);
                }
            }
            else
            {
                Debug.LogWarning("CONVERT SKILL: thiếu renderer/material, bỏ qua nhấp nháy");
            }

            // Chốt ở material mới (theo currentGroup đã đổi)
            if (ow != null) ow.UpdateVisual();
        }

        // Nhấp nháy xong -> báo HUD chuyển bi sang hàng của đối phương
        if (pocket != null) pocket.NotifyBallOwnershipChanged();
    }

    // ===== Helpers =====

    // Bi hợp lệ để convert: bi của người dùng, KHÔNG phải bi cái / bi 8, còn trên bàn
    private bool IsConvertible(PocketTowPs pocket, BallNo ball, int user)
    {
        if (ball == null) return false;
        if (ball.isCueBall) return false;
        if (ball.ballNumber == 8) return false;
        if (!ball.gameObject.activeInHierarchy) return false;

        if (pocket.GetBallOwner(ball) != user) return false;

        BallOwnership ow = ball.GetComponent<BallOwnership>();
        if (ow == null || ow.targetRenderer == null) return false;

        return true;
    }

    private bool CanUseSkill(PocketTowPs pocket, int user, bool log)
    {
        if (!pocket.groupAssigned)
        {
            if (log) Debug.Log("CONVERT SKILL: bàn chưa chia nhóm bi, không dùng được");
            return false;
        }

        if (requireAtLeastTwoOwnBalls && CountOwnBalls(pocket, user) < 2)
        {
            if (log) Debug.Log("CONVERT SKILL: chỉ còn <= 1 bi của mình, không dùng được");
            return false;
        }

        return true;
    }

    private int CountOwnBalls(PocketTowPs pocket, int user)
    {
        int count = 0;
        BallNo[] allBalls = Object.FindObjectsByType<BallNo>(FindObjectsSortMode.None);

        foreach (BallNo b in allBalls)
        {
            if (b.isCueBall) continue;
            if (!b.gameObject.activeInHierarchy) continue;
            if (pocket.GetBallOwner(b) == user) count++;
        }

        return count;
    }

    private static BallOwnership.BallGroup ToGroup(string group)
    {
        if (group == "SOLID") return BallOwnership.BallGroup.Solid;
        if (group == "STRIPE") return BallOwnership.BallGroup.Stripe;
        return BallOwnership.BallGroup.None;
    }

    private static Material MatOf(BallOwnership ow, BallOwnership.BallGroup group)
    {
        if (group == BallOwnership.BallGroup.Solid) return ow.solidMat;
        if (group == BallOwnership.BallGroup.Stripe) return ow.stripeMat;
        return null;
    }

    private static int UserOf(GlaszekManager manager, PocketTowPs pocket)
    {
        return manager != null ? manager.playerNumber : pocket.currentPlayer;
    }

    public override void OnTurnEnd(GlaszekManager manager) { }
}