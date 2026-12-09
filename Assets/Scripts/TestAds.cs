using System;
using GoogleMobileAds.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

internal static class TestAds
{
    private const string Publisher = "ca-app-pub-3940256099942544/";
    private static BannerView banner;
    private static InterstitialAd interstitial;
    private static RewardedAd rewarded;
    private static bool initialized;
    private static float lastInterstitial = -180f;

    internal static bool RewardAvailable => rewarded != null && rewarded.CanShowAd();

#if UNITY_ANDROID && !UNITY_EDITOR
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        SceneManager.sceneLoaded += (_, _) => RefreshBanner();
        MobileAds.Initialize(_ =>
        {
            initialized = true;
            RefreshBanner();
            LoadInterstitial();
            LoadRewarded();
        });
    }
#endif

    private static void RefreshBanner()
    {
        banner?.Destroy();
        banner = null;
        if (!initialized || SceneManager.GetActiveScene().name != "MainMenu")
            return;

        banner = new BannerView(Publisher + "6300978111", AdSize.Banner, AdPosition.BottomRight);
        banner.LoadAd(new AdRequest());
    }

    private static void LoadInterstitial()
    {
        InterstitialAd.Load(Publisher + "1033173712", new AdRequest(), (ad, error) =>
        {
            if (error == null)
                interstitial = ad;
        });
    }

    private static void LoadRewarded()
    {
        RewardedAd.Load(Publisher + "5224354917", new AdRequest(), (ad, error) =>
        {
            if (error == null)
                rewarded = ad;
        });
    }

    internal static void LoadNextLevel(string sceneName)
    {
        if (Time.realtimeSinceStartup - lastInterstitial < 180f ||
            interstitial == null || !interstitial.CanShowAd())
        {
            SceneManager.LoadScene(sceneName);
            return;
        }

        InterstitialAd ad = interstitial;
        interstitial = null;
        bool finished = false;
        void Continue()
        {
            if (finished)
                return;
            finished = true;
            ad.Destroy();
            LoadInterstitial();
            SceneManager.LoadScene(sceneName);
        }

        ad.OnAdFullScreenContentClosed += Continue;
        ad.OnAdFullScreenContentFailed += _ => Continue();
        lastInterstitial = Time.realtimeSinceStartup;
        ad.Show();
    }

    internal static void ShowReward(Action grantReward)
    {
        if (!RewardAvailable)
            return;

        RewardedAd ad = rewarded;
        rewarded = null;
        bool granted = false;
        ad.OnAdFullScreenContentClosed += () =>
        {
            ad.Destroy();
            LoadRewarded();
        };
        ad.OnAdFullScreenContentFailed += _ =>
        {
            ad.Destroy();
            LoadRewarded();
        };
        ad.Show(_ =>
        {
            if (granted)
                return;
            granted = true;
            grantReward();
        });
    }
}
