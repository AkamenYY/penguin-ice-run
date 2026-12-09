using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Главное меню и экран победы.
// PLAY → выбор уровня (закрытые уровни — LOCKED, берутся из save.json).
// SETTINGS → громкость и Reset progress с подтверждением.
public class MenuUI : MonoBehaviour
{
    public Text fishText;              // только на экране победы

    [Header("Выбор уровня")]
    public GameObject levelPanel;
    public LevelData[] levels;         // Level_01 … Level_04
    public Button[] levelButtons;      // кнопка на каждый уровень

    [Header("Настройки")]
    public GameObject settingsPanel;
    public Slider musicSlider;         // громкость музыки
    public Slider sfxSlider;           // громкость звуков
    public GameObject confirmPanel;    // «Delete all progress?»
    public Text confirmText;
    public Text languageText;          // кнопка «LANGUAGE: ENGLISH»

    void Start()
    {
        Time.timeScale = 1f;   // если вышли в меню с паузы — время снова идёт

        if (fishText != null)
            fishText.text = string.Format(Localization.T("FISH RESCUED: {0}\nBEST: {1}"), GameManager.totalFish, SaveSystem.Data.bestScore);

        if (musicSlider != null) musicSlider.value = SaveSystem.Data.musicVolume;
        if (sfxSlider != null) sfxSlider.value = SaveSystem.Data.sfxVolume;
        ShowLanguage();
    }

    // ---------- выбор уровня ----------

    public void Play()
    {
        levelPanel.SetActive(true);
        for (int i = 0; i < levels.Length; i++)
        {
            bool open = SaveSystem.Data.unlockedLevels.Contains(levels[i].number);
            levelButtons[i].interactable = open;
            levelButtons[i].GetComponentInChildren<Text>().text = Localization.T(open ? levels[i].title : "LOCKED");
        }
    }

    public void LoadLevel(int index)
    {
        GameManager.totalFish = 0;   // новая игра — счёт с нуля
        SceneManager.LoadScene(levels[index].sceneName);
    }

    public void CloseLevels()
    {
        levelPanel.SetActive(false);
    }

    // ---------- настройки ----------

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void SetMusic(float value)   // слайдер MUSIC
    {
        SaveSystem.Data.musicVolume = value;
        AudioManager.I.ApplyVolumes();
    }

    public void SetSfx(float value)     // слайдер SFX
    {
        SaveSystem.Data.sfxVolume = value;
        AudioManager.I.ApplyVolumes();
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        SaveSystem.Save();   // СОХРАНЕНИЕ, момент 2: настройки изменились
    }

    // ---------- язык и privacy ----------

    public void NextLanguage()   // кнопка LANGUAGE: EN → RU → KK
    {
        Localization.Next();
        ShowLanguage();
    }

    void ShowLanguage()
    {
        if (languageText != null)
            languageText.text = string.Format(Localization.T("LANGUAGE: {0}"), Localization.Names[Localization.Index]);
    }

    public void OpenPrivacy()    // кнопка PRIVACY POLICY — страница в интернете
    {
        Application.OpenURL(Resources.Load<AdsConfig>("Ads_Config").privacyUrl);
    }

    // ---------- сброс прогресса ----------

    public void AskReset()
    {
        SaveData d = SaveSystem.Data;
        confirmText.text = string.Format(Localization.T("Best score {0} and {1} unlocked levels will be deleted."), d.bestScore, d.unlockedLevels.Count);
        confirmPanel.SetActive(true);
    }

    public void CancelReset()
    {
        confirmPanel.SetActive(false);
    }

    public void ConfirmReset()
    {
        SaveSystem.ResetProgress();                                   // файл и память
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);   // меню заново, с чистыми данными
    }

    // ---------- прочее ----------

    public void ToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Quit()
    {
        SaveSystem.Save();
        Application.Quit();   // закрыть игру (в редакторе Unity ничего не делает)
    }

    // СОХРАНЕНИЕ, момент 3: игру свернули
    void OnApplicationPause(bool paused)
    {
        if (paused) SaveSystem.Save();
    }
}
