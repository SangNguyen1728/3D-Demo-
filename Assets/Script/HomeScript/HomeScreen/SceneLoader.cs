using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{



    //private void Awake()
    //    else

    //public void LoadScene(string sceneName)

    //public void LoadGameMode(GameModeSO mode)


    //public string GetSceneToLoad()






    //private void Awake()
    //    else

    //public void SetSelectedMode(GameModeSO mode)

    //public void LoadScene(string sceneName)

    //public void LoadGameMode(GameModeSO mode)


    //public string GetSceneToLoad()


    public static SceneLoader Instance { get; private set; }

    private string sceneToLoad;

    public GameModeSO CurrentMode { get; private set; }
    public GameModeSO SelectedMode { get; private set; }

    public CharacterSO SelectedCharacter { get; private set; }
    public SkillLoadout SelectedSkillLoadout { get; private set; } = new SkillLoadout();

    public List<BallScaleConfig> SelectedBallLoadout { get; private set; } = new List<BallScaleConfig>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetSelectedMode(GameModeSO mode)
    {
        SelectedMode = mode;
        Debug.Log($"[SceneLoader] Đã ghi nhớ mode: {mode.displayName}");
    }

    public void SetSelectedCharacter(CharacterSO character)
    {
        SelectedCharacter = character;
        SelectedSkillLoadout = new SkillLoadout(); // đổi nhân vật -> reset skill đã chọn
        Debug.Log($"[SceneLoader] Đã chọn nhân vật: {character.displayName}");
    }

    public void SetSkillVariant(int slotIndex, BaseSkills variant)
    {
        switch (slotIndex)
        {
            case 0: SelectedSkillLoadout.skill1Variant = variant; break;
            case 1: SelectedSkillLoadout.skill2Variant = variant; break;
            case 2: SelectedSkillLoadout.skill3Variant = variant; break;
            default:
                Debug.LogError($"[SceneLoader] slotIndex không hợp lệ: {slotIndex}");
                return;
        }
        Debug.Log($"[SceneLoader] Slot {slotIndex} -> {variant.skillName}");
    }

    //public void SetSelectedBall(BallScaleConfig ballConfig)
    public void SetSelectedBallLoadout(List<BallScaleConfig> balls)
    {
        SelectedBallLoadout = new List<BallScaleConfig>(balls);
        Debug.Log($"[SceneLoader] Đã lưu loadout {SelectedBallLoadout.Count} bi");
    }

    public void LoadScene(string sceneName)
    {
        sceneToLoad = sceneName;
        CurrentMode = null;
        Debug.Log($"[SceneLoader] Chuẩn bị load scene: {sceneName}");
        SceneManager.LoadScene("LoadingScene");
    }

    public void LoadGameMode(GameModeSO mode)
    {
        if (mode == null || string.IsNullOrEmpty(mode.sceneName))
        {
            Debug.LogError("[SceneLoader] GameModeSO không hợp lệ hoặc thiếu sceneName!");
            return;
        }

        sceneToLoad = mode.sceneName;
        CurrentMode = mode;
        Debug.Log($"[SceneLoader] Chuẩn bị load chế độ: {mode.displayName} -> scene {mode.sceneName}");
        SceneManager.LoadScene("LoadingScene");
    }

    public string GetSceneToLoad()
    {
        return sceneToLoad;
    }
}
