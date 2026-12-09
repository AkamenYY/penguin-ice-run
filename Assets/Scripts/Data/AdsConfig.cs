using UnityEngine;

// ДАННЫЕ рекламы (ScriptableObject): ассет Resources/Ads_Config.
// Только ТЕСТОВЫЕ ID от Google — настоящие ID для тестов запрещены (за клики по своей рекламе блокируют аккаунт).
[CreateAssetMenu(fileName = "AdsConfig", menuName = "Game/Ads Config")]
public class AdsConfig : ScriptableObject
{
    public string bannerId;            // баннер — только в меню
    public string interstitialId;      // межстраничная — только между уровнями
    public string rewardedId;          // за награду — +время в паузе
    public float interstitialCooldown; // не чаще, чем раз в N секунд (180 = 3 минуты)
    public float rewardSeconds;        // сколько секунд даёт награда
    public string privacyUrl;          // страница Privacy Policy
}
