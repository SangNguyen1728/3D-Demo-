using UnityEngine;
using UnityEngine.UI; 
using TMPro;

public class SkillButtonController : MonoBehaviour
{
    public enum SkillType { SlowMotion, ResetPosition }

    [Header("Skill Settings")]
    public SkillSlowMotion skillManager;
    public SkillType skillType; // Chọn loại skill cho nút này

    // Các tham chiếu cho hiệu ứng Highlight (Chỉ dùng cho Slow Motion)
    [Header("UI Highlight Settings (For SlowMotion)")]
    public Image buttonBackground;
    public Color readyColor = Color.yellow;
    public Color usedColor = Color.gray;

    private Button skillButton;

    void Start()
    {
        skillButton = GetComponent<Button>();

        if (skillManager == null)
        {
            Debug.LogError("SKILL_BUTTON: Thiếu Skill Manager! Vô hiệu hóa nút " + gameObject.name);
            if (skillButton != null) skillButton.interactable = false;
            return;
        }

        if (skillButton != null)
        {
            skillButton.onClick.AddListener(OnSkillButtonClicked);
        }

        // Thiết lập tham chiếu ngược trong SkillManager (chỉ cần cho nút SlowMotion)
        if (skillType == SkillType.SlowMotion)
        {
            skillManager.slowMoButtonController = this;
            UpdateButtonState(false); // Đảm bảo nút mờ khi game bắt đầu
        }
    }

    // Hàm được gọi khi người chơi nhấn nút
    public void OnSkillButtonClicked()
    {
        if (skillManager == null) return;

        switch (skillType)
        {
            case SkillType.SlowMotion:
                HandleSlowMotionClick();
                break;
            case SkillType.ResetPosition:
                HandleResetPositionClick();
                break;
        }
    }

    private void HandleSlowMotionClick()
    {
        if (skillManager.IsSkillUsedPermanently)
        {
            Debug.Log("<color=red>SKILL BUTTON (SlowMo): Đã sử dụng vĩnh viễn, không thể dùng lại.</color>");
            return;
        }

        // 2. Kích hoạt
        if (skillManager.isSkillReadyToFire)
        {
            skillManager.TriggerSkill();
            Debug.Log("<color=green>SKILL BUTTON (SlowMo): Kích hoạt Slow Motion!</color>");

            // Vô hiệu hóa và mất highlight ngay lập tức
            UpdateButtonState(false);
        }
        else
        {
            Debug.Log("<color=orange>SKILL BUTTON (SlowMo): Chưa đủ điều kiện (Chưa sẵn sàng).</color>");
        }
    }

    private void HandleResetPositionClick()
    {
        // Kiểm tra xem các bi có đang di chuyển không
        if (skillManager.cueStickController.AreAllBallsStopped())
        {
            skillManager.ResetCueBallPosition();
        }
        else
        {
            Debug.Log("<color=orange>SKILL BUTTON (Reset): Không thể Reset khi bi đang di chuyển.</color>");
        }
    }

    public void UpdateButtonState(bool isReady)
    {
        if (skillType != SkillType.SlowMotion) return;

        if (skillButton == null || buttonBackground == null || skillManager == null) return;

        // Nếu đã được dùng vĩnh viễn, vô hiệu hóa hoàn toàn
        if (skillManager.IsSkillUsedPermanently)
        {
            skillButton.interactable = false;
            buttonBackground.color = usedColor;
            return;
        }

        // Cập nhật trạng thái và màu highlight
        skillButton.interactable = isReady;
        buttonBackground.color = isReady ? readyColor : usedColor;
    }


    //void Start()



    //public void OnSkillButtonClicked()




    //    else

    //public void UpdateButtonState(bool isReady)
}
