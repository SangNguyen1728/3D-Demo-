using UnityEngine;

public enum BallScaleMode
{
    None,        // Bi bình thường — không đổi scale
    AlwaysGrow,  // Luôn phóng to khi lăn
    AlwaysShrink // Luôn thu nhỏ khi lăn
}
public enum ForceFieldMode
{
    Attract, // HÚT các bi mục tiêu về phía bi cái
    Repel    // ĐẨY các bi mục tiêu ra xa bi cái
}
[CreateAssetMenu(fileName = "BallScaleConfig", menuName = "Billiards/Ball Scale Config")]
public class BallScaleConfig : EquipmentConfig
{
    //[Header("Chế độ")]
    //public BallScaleMode mode = BallScaleMode.None;

    //[Header("Thông số")]
    //[Tooltip("Mức thay đổi scale so với gốc, vd 0.5 = ±50%")]
    //public float scaleChangeAmount = 0.5f;

    //[Tooltip("Tốc độ chuyển scale mượt (càng cao càng nhanh)")]
    //public float scaleLerpSpeed = 6f;

    //[Tooltip("Ngưỡng vận tốc để coi là 'đang lăn'")]
    //public float rollingSpeedThreshold = 0.05f;

    //// 🆕 XUYÊN BI
    //[Header("Xuyên Bi")]
    //[Tooltip("Bật để bi cái xuyên qua các bi khác trong 1 khoảng thời gian sau khi đánh")]
    //public bool enablePhaseThrough = false;

    //[Tooltip("Thời gian xuyên bi tính bằng giây")]
    //public float phaseThroughDuration = 3f;

    //// 🆕 HỒI VỊ
    //[Header("Hồi Vị Sau Cú Đánh")]
    //[Tooltip("Bật để bi cái tự quay về vị trí đánh trước đó sau khi cú đánh kết thúc")]
    //public bool enableReturnToShotPosition = false;

    //[Tooltip("Khoảng cách an toàn tối thiểu — nếu có bi mục tiêu nằm gần hơn khoảng này thì HỦY hồi vị")]
    //public float minSafeDistanceFromOtherBalls = 0.15f;

    //// 🆕 TỪ TRƯỜNG HÚT / ĐẨY
    //[Header("Từ Trường (Hút / Đẩy)")]
    //[Tooltip("Bật để bi cái tạo vùng hút/đẩy các bi mục tiêu khi người chơi chạm màn hình lúc bi đang lăn")]
    //public bool enableForceField = false;

    //[Tooltip("Hút (Attract) hay Đẩy (Repel)")]
    //public ForceFieldMode forceFieldMode = ForceFieldMode.Attract;

    //[Tooltip("Đường kính vùng ảnh hưởng = bội số của ĐƯỜNG KÍNH HIỆN TẠI của bi cái (2 = 200%)")]
    //public float forceFieldDiameterMultiplier = 2f;

    //[Tooltip("Thời gian từ trường hoạt động (giây), tính từ lúc chạm màn hình")]
    //public float forceFieldDuration = 1f;

    //[Tooltip("Gia tốc hút/đẩy (không phụ thuộc khối lượng bi). Thấy bi nhúc nhích ít thì tăng lên")]
    //public float forceFieldStrength = 20f;

    //[Tooltip("Màu vòng hiển thị vùng từ trường (VD: xanh cho Hút, đỏ cho Đẩy)")]
    //public Color forceFieldColor = new Color(0.2f, 0.7f, 1f, 1f);

    [Header("Chế độ")]
    public BallScaleMode mode = BallScaleMode.None;

    [Header("Thông số")]
    [Tooltip("Mức thay đổi scale so với gốc, vd 0.5 = ±50%")]
    public float scaleChangeAmount = 0.5f;

    [Tooltip("Tốc độ chuyển scale mượt (càng cao càng nhanh)")]
    public float scaleLerpSpeed = 6f;

    [Tooltip("Ngưỡng vận tốc để coi là 'đang lăn'")]
    public float rollingSpeedThreshold = 0.05f;

    // 🆕 XUYÊN BI
    [Header("Xuyên Bi")]
    [Tooltip("Bật để bi cái xuyên qua các bi khác trong 1 khoảng thời gian sau khi đánh")]
    public bool enablePhaseThrough = false;

    [Tooltip("Thời gian xuyên bi tính bằng giây")]
    public float phaseThroughDuration = 3f;

    // 🆕 HỒI VỊ
    [Header("Hồi Vị Sau Cú Đánh")]
    [Tooltip("Bật để bi cái tự quay về vị trí đánh trước đó sau khi cú đánh kết thúc")]
    public bool enableReturnToShotPosition = false;

    [Tooltip("Khoảng cách an toàn tối thiểu — nếu có bi mục tiêu nằm gần hơn khoảng này thì HỦY hồi vị")]
    public float minSafeDistanceFromOtherBalls = 0.15f;

    // 🆕 TỪ TRƯỜNG HÚT / ĐẨY
    [Header("Từ Trường (Hút / Đẩy)")]
    [Tooltip("Bật để bi cái tạo vùng hút/đẩy các bi mục tiêu khi người chơi chạm màn hình lúc bi đang lăn")]
    public bool enableForceField = false;

    [Tooltip("Hút (Attract) hay Đẩy (Repel)")]
    public ForceFieldMode forceFieldMode = ForceFieldMode.Attract;

    [Tooltip("Đường kính vùng ảnh hưởng = bội số của ĐƯỜNG KÍNH HIỆN TẠI của bi cái (2 = 200%)")]
    public float forceFieldDiameterMultiplier = 2f;

    [Tooltip("Thời gian từ trường hoạt động (giây), tính từ lúc chạm màn hình")]
    public float forceFieldDuration = 1f;

    [Tooltip("Gia tốc hút/đẩy (không phụ thuộc khối lượng bi). Thấy bi nhúc nhích ít thì tăng lên")]
    public float forceFieldStrength = 20f;

    [Tooltip("Màu vòng hiển thị vùng từ trường (VD: xanh cho Hút, đỏ cho Đẩy)")]
    public Color forceFieldColor = new Color(0.2f, 0.7f, 1f, 1f);

    [Header("Hút: Va Chạm Rồi Bật Ra (chỉ áp dụng khi Mode = Attract)")]
    [Tooltip("Bật: mỗi bi mục tiêu chỉ bị hút 1 lần — hút tới khi VA CHẠM với bi trắng thì bị bật ra và không bị hút lại. Tắt: hút và giữ như cũ")]
    public bool attractBounceOnContact = true;

    [Tooltip("Tốc độ TỐI THIỂU (tương đối so với bi trắng) mà bi mục tiêu rời khỏi bi trắng sau va chạm. Giá trị vật lý tự nhiên lớn hơn thì giữ nguyên. Gợi ý 2–5")]
    public float attractBounceSpeed = 3f;

    [Tooltip("Bật: sau va chạm với bi bị hút, bi trắng GIỮ NGUYÊN vận tốc trước va chạm (đường đi không bị lệch/cong). Tắt: va chạm vật lý thật, bi trắng có thể bị lệch")]
    public bool attractKeepCuePath = true;

    // 🆕 BI ĐỨNG YÊN
    [Header("Bi Đứng Yên (Dead Stop)")]
    [Tooltip("Bật: sau khi bi cái va chạm bi mục tiêu ĐẦU TIÊN, bi cái đứng yên tại chỗ đến hết cú đánh — kể cả khi bị bi mục tiêu khác đâm vào")]
    public bool enableStopOnHit = false;

    [Tooltip("Tắt (mặc định): tự động đứng yên ở lần va chạm bi mục tiêu đầu tiên.\nBật: phải chạm màn hình khi bi đang lăn để 'nạp' trước, rồi mới đứng yên ở lần va chạm kế tiếp")]
    public bool stopRequiresTap = false;
}
