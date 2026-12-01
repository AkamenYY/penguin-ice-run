using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Счётчик кадров в секунду на экране (для проверки 30+ FPS на телефоне). Обновляется 2 раза в секунду.
// Тап по счётчику — выключить / включить эффекты (сравнение «до / после» прямо на телефоне).
public class FpsCounter : MonoBehaviour, IPointerClickHandler
{
    public Text label;

    int frames;
    float timer;

    void Update()
    {
        frames++;
        timer += Time.unscaledDeltaTime;   // unscaled — считает и на паузе, и во время стоп-кадра
        if (timer >= 0.5f)
        {
            label.text = "FPS " + Mathf.RoundToInt(frames / timer);
            frames = 0;
            timer = 0f;
        }
    }

    public void OnPointerClick(PointerEventData e)
    {
        GameManager.I.ToggleEffects();
    }
}
