using UnityEngine;
using UnityEngine.SceneManagement;

// Пауза: кнопка «II» в HUD открывает панель, время останавливается (Time.timeScale = 0).
// На панели: Resume (продолжить), Restart (уровень заново), Menu (в главное меню).
public class PauseMenu : MonoBehaviour
{
    public static bool Paused;   // стоп-кадр смотрит сюда, чтобы не снять паузу

    public GameObject panel;   // тёмная панель паузы с кнопками

    void Start()
    {
        panel.SetActive(false);
        Paused = false;
        Time.timeScale = 1f;   // на всякий случай: уровень всегда начинается не на паузе
    }

    // кнопка «II» в HUD
    public void Pause()
    {
        panel.SetActive(true);
        GameManager.I.messageText.text = "";   // убрать подсказку, чтобы не налезала на PAUSED
        Paused = true;
        Time.timeScale = 0f;   // время стоит: физика, корутины с WaitForSeconds, анимации
        AudioManager.I.SetPaused(true);   // музыка тише и глуше (снапшот Paused)
    }

    // кнопка RESUME
    public void Resume()
    {
        panel.SetActive(false);
        Paused = false;
        Time.timeScale = 1f;   // время идёт снова
        AudioManager.I.SetPaused(false);
    }

    // кнопка «+30 SEC (AD)»: rewarded-реклама. Время добавляется ТОЛЬКО в колбэке награды (досмотрел до конца)
    public void WatchAdForTime()
    {
        bool shown = AdsManager.I != null && AdsManager.I.ShowRewarded(() => GameManager.I.AddTime(AdsManager.I.RewardSeconds));
        if (!shown) GameManager.I.ShowMessage(Localization.T("AD IS NOT READY"), 1.5f);
    }

    // кнопка RESTART
    public void Restart()
    {
        Paused = false;
        Time.timeScale = 1f;   // сначала вернуть время, иначе новая сцена тоже будет «замороженной»
        AudioManager.I.SetPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // кнопка MENU
    public void ToMenu()
    {
        Paused = false;
        Time.timeScale = 1f;
        AudioManager.I.SetPaused(false);
        SceneManager.LoadScene("MainMenu");
    }
}
