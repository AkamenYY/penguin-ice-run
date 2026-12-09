using System;
using GoogleMobileAds.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

// РЕКЛАМА (AdMob, тестовые ID). Один объект на всю игру — создаётся сам при запуске.
// Баннер — только в главном меню. Межстраничная — только между уровнями, не чаще раза в 3 минуты.
// Rewarded — бонус даётся ТОЛЬКО в колбэке награды (досмотрел до конца), а не при закрытии рекламы.
public class AdsManager : MonoBehaviour
{
    public static AdsManager I;

    AdsConfig config;
    BannerView banner;
    InterstitialAd interstitial;
    RewardedAd rewarded;
    float lastInterstitial = -9999f;   // когда последний раз показали межстраничную (реальные секунды)
    Action afterInterstitial;          // что сделать после закрытия межстраничной (загрузить уровень)

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        GameObject go = new GameObject("AdsManager");
        DontDestroyOnLoad(go);
        I = go.AddComponent<AdsManager>();
    }

    void Start()
    {
        config = Resources.Load<AdsConfig>("Ads_Config");
        MobileAds.RaiseAdEventsOnUnityMainThread = true;   // колбэки рекламы — в главном потоке Unity
        MobileAds.Initialize(status =>
        {
            LoadInterstitial();
            LoadRewarded();
            OnScene(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        });
        SceneManager.sceneLoaded += OnScene;
    }

    // ---------- баннер: только в меню ----------
    void OnScene(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu") ShowBanner();
        else HideBanner();
    }

    void ShowBanner()
    {
        if (banner != null) return;
        banner = new BannerView(config.bannerId, AdSize.Banner, AdPosition.Bottom);
        banner.LoadAd(new AdRequest());
    }

    void HideBanner()
    {
        if (banner == null) return;
        banner.Destroy();
        banner = null;
    }

    // ---------- межстраничная: между уровнями ----------
    void LoadInterstitial()
    {
        InterstitialAd.Load(config.interstitialId, new AdRequest(), (ad, error) =>
        {
            if (error != null) { Debug.Log("Interstitial not loaded: " + error); return; }
            interstitial = ad;
            interstitial.OnAdFullScreenContentClosed += () =>
            {
                afterInterstitial?.Invoke();   // реклама закрыта — теперь следующий уровень
                afterInterstitial = null;
                LoadInterstitial();            // и грузим следующую рекламу
            };
        });
    }

    // GameManager зовёт это при переходе на следующий уровень. then — загрузить уровень:
    // сразу, если рекламу показывать нельзя, или после того, как её закрыли
    public void ShowInterstitialBetweenLevels(Action then)
    {
        bool cooldownOver = Time.realtimeSinceStartup - lastInterstitial >= config.interstitialCooldown;
        if (!cooldownOver || interstitial == null || !interstitial.CanShowAd())
        {
            then();
            return;
        }
        lastInterstitial = Time.realtimeSinceStartup;
        afterInterstitial = then;
        interstitial.Show();
    }

    // ---------- за награду ----------
    void LoadRewarded()
    {
        RewardedAd.Load(config.rewardedId, new AdRequest(), (ad, error) =>
        {
            if (error != null) { Debug.Log("Rewarded not loaded: " + error); return; }
            rewarded = ad;
            rewarded.OnAdFullScreenContentClosed += LoadRewarded;
        });
    }

    // true — реклама показана. onReward вызовется, только если игрок досмотрел (колбэк награды)
    public bool ShowRewarded(Action onReward)
    {
        if (rewarded == null || !rewarded.CanShowAd()) return false;
        rewarded.Show(reward => onReward());
        return true;
    }

    public float RewardSeconds => config.rewardSeconds;
    public string PrivacyUrl => config.privacyUrl;
}
