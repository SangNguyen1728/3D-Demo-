using TMPro;
using UnityEngine;

public class SkillController : MonoBehaviour
{
    //[Header("Text hiển thị tên skill — kéo Text (TMP) con của từng nút vào đây")]


    //void Start()

    //private void UpdateSkillLabels()





    //    if (CanUseSkill())
    //    else

    //    if (CanUseSkill())
    //    else

    //    if (CanUseSkill())
    //    else

    //private bool CanUseSkill()

    [Header("Text hiển thị tên skill — kéo Text (TMP) con của từng nút vào đây")]
    public TMP_Text skill1Label;
    public TMP_Text skill2Label;
    public TMP_Text skill3Label;

    private CueStickController cueStick;
    private PocketTowPs pocket;

    void Start()
    {
        cueStick = GameServices.CueStickController;
        pocket = GameServices.PocketTowPs;
        UpdateSkillLabels();
    }

    private void UpdateSkillLabels()
    {
        // gọi lại hàm này mỗi khi currentPlayer đổi.
        GlaszekManager gm = PlayerManagerRegistry.Get(1) ?? PlayerManagerRegistry.Get(2);
        PlayerSkillController controller = gm != null ? gm.GetComponent<PlayerSkillController>() : null;
        if (controller == null || controller.loadout == null)
        {
            Debug.LogWarning("[SkillController] Không tìm thấy loadout để cập nhật tên skill!");
            return;
        }

        if (skill1Label != null)
            skill1Label.text = controller.loadout.slot1 != null ? controller.loadout.slot1.skillName : "—";

        if (skill2Label != null)
            skill2Label.text = controller.loadout.slot2 != null ? controller.loadout.slot2.skillName : "—";

        if (skill3Label != null)
            skill3Label.text = controller.loadout.slot3 != null ? controller.loadout.slot3.skillName : "—";
    }

    public void UI_ActivateSkill1()
    {
        Debug.Log("CLICK SKILL 1");
        GlaszekManager manager = PlayerManagerRegistry.Get(pocket.currentPlayer);
        if (manager != null && CanUseSkill())
            manager.UseSkill1();
        else
            Debug.LogWarning("Không thể dùng skill!");
    }

    public void UI_ActivateSkill2()
    {
        Debug.Log("CLICK SKILL 2");
        GlaszekManager manager = PlayerManagerRegistry.Get(pocket.currentPlayer);
        if (manager != null && CanUseSkill())
            manager.UseSkill2();
        else
            Debug.LogWarning("Không thể dùng skill!");
    }

    public void UI_ActivateSkill3()
    {
        Debug.Log("CLICK SKILL 3");
        GlaszekManager manager = PlayerManagerRegistry.Get(pocket.currentPlayer);
        if (manager != null && CanUseSkill())
            manager.UseSkill3();
        else
            Debug.LogWarning("Không thể dùng skill!");
    }

    private bool CanUseSkill()
    {
        return true;
    }
}
