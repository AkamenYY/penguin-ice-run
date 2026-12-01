using UnityEngine;

// ДАННЫЕ «сока» (ScriptableObject): ассет Resources/Juice_Settings.
// Префабы частиц и все числа эффектов — здесь, их меняют в Inspector.
[CreateAssetMenu(fileName = "JuiceSettings", menuName = "Game/Juice Settings")]
public class JuiceSettings : ScriptableObject
{
    [Header("Частицы (короткие вспышки, сами удаляются)")]
    public GameObject hitFx;       // снежок во что-то попал
    public GameObject hurtFx;      // пингвина ударили
    public GameObject pickupFx;    // рыба / сердце
    public GameObject deathFx;     // враг погиб
    public GameObject dustFx;      // пыль при приземлении
    public GameObject winFx;       // уровень пройден — конфетти

    [Header("Тряска экрана")]
    public float shakeSmall;       // попадание во врага
    public float shakeStrong;      // удар по пингвину, смерть врага
    public float shakeTime;        // сколько длится тряска, сек

    [Header("Стоп-кадр и вспышка")]
    public float hitStop;          // замирание игры при ударе, сек (~0.05)
    public float flashTime;        // сколько враг светится белым после попадания, сек

    [Header("Пыль")]
    public float landingSpeed;     // пыль, только если падали быстрее этого (м/с)
}
