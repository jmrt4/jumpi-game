using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using System;

public class GoogleGamesAchievement : MonoBehaviour
{
    public static GoogleGamesAchievement instance;

    private static bool active = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        PlayGamesClientConfiguration configuration = new PlayGamesClientConfiguration.Builder().Build();
        PlayGamesPlatform.InitializeInstance(configuration);
        PlayGamesPlatform.Activate();

        Social.localUser.Authenticate((bool success) => { });
    }

    public void UnlockAchievement(string achievementId)
    {
        Social.ReportProgress(achievementId, 100.0f, success => {
            Debug.Log(success ? "Logro desbloqueado" : "Error desbloqueando logro");
        });
    }

    public void ShowAchievementsUI()
    {
        Social.ShowAchievementsUI();
    }
}
