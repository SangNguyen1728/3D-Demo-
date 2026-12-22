using UnityEngine;
using TMPro;

public class PanelToggleUI : MonoBehaviour
{

    //[Tooltip("Panel muốn bật/tắt — kéo BallSelectionPanel vào đây")]
    //public GameObject targetPanel;

    //[Tooltip("Panel có hiện sẵn ngay lúc mới vào trận hay không")]
    //public bool startVisible = false;

    //[Tooltip("Tự đóng Panel ngay sau khi người chơi chọn bi thành công")]
    //public bool closeAfterSelect = true;

    //[Tooltip("(Tuỳ chọn) Text hiện tên bi đang chọn — đặt NGOÀI Panel để vẫn thấy khi Panel đóng. Để trống nếu không cần")]
    //public TMP_Text currentBallLabel;

    //void Start()
    //{
    //    if (targetPanel != null)
    //        targetPanel.SetActive(startVisible);

    //    BallInventoryManager manager = BallInventoryManager.Instance;
    //    if (manager == null) return;

    //    if (closeAfterSelect)
    //        manager.OnUserSelectedBall += ClosePanel;

    //    manager.OnBallSelected += UpdateCurrentBallLabel;
    //    UpdateCurrentBallLabel(manager.CurrentConfig);
    //}

    //void OnDestroy()
    //{
    //    BallInventoryManager manager = BallInventoryManager.Instance;
    //    if (manager == null) return;

    //    manager.OnUserSelectedBall -= ClosePanel;
    //    manager.OnBallSelected -= UpdateCurrentBallLabel;
    //}

    //public void TogglePanel()
    //{
    //    if (targetPanel == null) return;

    //    bool newState = !targetPanel.activeSelf;
    //    targetPanel.SetActive(newState);

    //    Debug.Log($"[PanelToggleUI] Panel chọn bi: {(newState ? "BẬT" : "TẮT")}");
    //}

    //public void ClosePanel()
    //{
    //    if (targetPanel == null) return;

    //    targetPanel.SetActive(false);
    //    Debug.Log("[PanelToggleUI] Panel chọn bi: TẮT (tự đóng sau khi chọn)");
    //}

    //private void UpdateCurrentBallLabel(BallScaleConfig config)
    //{
    //    if (currentBallLabel != null && config != null)
    //        currentBallLabel.text = config.displayName;
    //}

    [Tooltip("Panel muốn bật/tắt — kéo BallSelectionPanel vào đây")]
    public GameObject targetPanel;

    [Tooltip("Nút mở panel chọn bi (nút ChooseCueBall) — sẽ bị ẨN khi đang khoá chọn bi (cú đầu tiên). " +
             "LƯU Ý: KHÔNG gắn script này lên chính nút này, hãy gắn lên 1 object luôn bật (VD: HUD Canvas)")]
    public GameObject toggleButton;

    [Tooltip("Panel có hiện sẵn ngay lúc mới vào trận hay không")]
    public bool startVisible = false;

    [Tooltip("Tự đóng Panel ngay sau khi người chơi chọn bi thành công")]
    public bool closeAfterSelect = true;

    [Tooltip("(Tuỳ chọn) Text hiện tên bi đang chọn — đặt NGOÀI Panel để vẫn thấy khi Panel đóng. Để trống nếu không cần")]
    public TMP_Text currentBallLabel;

    void Start()
    {
        BallInventoryManager manager = BallInventoryManager.Instance;
        bool locked = manager != null && manager.IsSelectionLocked;

        if (targetPanel != null)
            targetPanel.SetActive(startVisible && !locked);

        if (manager == null) return;

        if (closeAfterSelect)
            manager.OnUserSelectedBall += ClosePanel;

        manager.OnBallSelected += UpdateCurrentBallLabel;
        manager.OnSelectionLockChanged += ApplyLockState;

        manager.OnActivePlayerChanged += HandleActivePlayerChanged;

        UpdateCurrentBallLabel(manager.CurrentConfig);
        ApplyLockState(locked);
    }

    void OnDestroy()
    {
        BallInventoryManager manager = BallInventoryManager.Instance;
        if (manager == null) return;

        manager.OnUserSelectedBall -= ClosePanel;
        manager.OnBallSelected -= UpdateCurrentBallLabel;
        manager.OnSelectionLockChanged -= ApplyLockState;
        manager.OnActivePlayerChanged -= HandleActivePlayerChanged;
    }

    public void TogglePanel()
    {
        if (targetPanel == null) return;

        // Chốt chặn thứ 2: dù nút bị bấm nhầm (VD: chưa gán toggleButton) vẫn không mở được khi đang khoá
        BallInventoryManager manager = BallInventoryManager.Instance;
        if (manager != null && manager.IsSelectionLocked)
        {
            Debug.Log("[PanelToggleUI] Bỏ qua TogglePanel: đang khoá chọn bi (cú đầu tiên)");
            return;
        }

        bool newState = !targetPanel.activeSelf;
        targetPanel.SetActive(newState);

        Debug.Log($"[PanelToggleUI] Panel chọn bi: {(newState ? "BẬT" : "TẮT")}");
    }

    public void ClosePanel()
    {
        if (targetPanel == null) return;

        targetPanel.SetActive(false);
        Debug.Log("[PanelToggleUI] Panel chọn bi: TẮT (tự đóng sau khi chọn)");
    }

    private void HandleActivePlayerChanged(int player)
    {
        Debug.Log($"[PanelToggleUI] Đổi lượt sang P{player} -> đóng panel chọn bi");
        ClosePanel();
    }
    private void ApplyLockState(bool locked)
    {
        if (toggleButton == null)
            Debug.LogWarning("[PanelToggleUI] CHƯA gán Toggle Button -> chỉ khoá được bằng chốt chặn trong TogglePanel(), nút vẫn hiện!");
        else
            toggleButton.SetActive(!locked);

        if (locked && targetPanel != null)
            targetPanel.SetActive(false);

        Debug.Log($"[PanelToggleUI] Khoá chọn bi = {locked} -> nút chọn bi {(locked ? "ẨN" : "HIỆN")}");
    }

    private void UpdateCurrentBallLabel(BallScaleConfig config)
    {
        if (currentBallLabel != null && config != null)
            currentBallLabel.text = config.displayName;
    }
}
