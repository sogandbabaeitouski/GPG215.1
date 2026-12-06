using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Analytics;
using UnityEngine.UnityConsent;
using System;

public class GameAnalyticsManager : MonoBehaviour
{
    public static GameAnalyticsManager Instance { get; private set; }

    private bool servicesInitialized;
    private bool hasAnalyticsConsent;
    public bool IsReadyToRecord => servicesInitialized && hasAnalyticsConsent;

    [Header("Consent UI")]
    [SerializeField] private GameObject consentPanel; //consent panel which appears at the time of launch

    void Awake()
    {
        if (consentPanel != null)
        {
            consentPanel.SetActive(true);
        }

        // Prevent duplicate managers.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    async void Start()
    {
        try
        {
            // Initialize Unity Gaming Services.
            await UnityServices.InitializeAsync();

            servicesInitialized = true;

            // Check whether consent was already granted.
            ConsentState consent = EndUserConsent.GetConsentState();
            hasAnalyticsConsent = consent.AnalyticsIntent == ConsentStatus.Granted;

            Debug.Log("Unity Services initialized successfully!");
        }
        catch (Exception exception)
        {
            Debug.LogError("Unity Services initialization failed.");
            Debug.LogException(exception);
        }
    }

    public void GrantAnalyticsConsent()
    {
        if (!servicesInitialized)
        {
            Debug.LogWarning("Unity Services are not initialized yet.");
            return;
        }

        ConsentState consent = EndUserConsent.GetConsentState();

        consent.AnalyticsIntent = ConsentStatus.Granted;

        EndUserConsent.SetConsentState(consent);

        hasAnalyticsConsent = true;

        if (consentPanel != null)
        {
            consentPanel.SetActive(false);
        }

        Debug.Log("Analytics consent granted!");
    }

    // Check whether Analytics is ready before recording events.
    private bool CanRecordEvents()
    {
        if (!servicesInitialized)
        {
            Debug.LogWarning("Analytics services are not initialized.");
            return false;
        }

        if (!hasAnalyticsConsent)
        {
            Debug.LogWarning("Analytics consent has not been granted.");
            return false;
        }

        return true;
    }

    // 1. Record when a level starts.
    public void RecordLevelStarted(string levelName)
    {
        if (!CanRecordEvents()) return;

        CustomEvent analyticsEvent = new CustomEvent("level_started")
        {
            { "level_name", levelName }
        };

        AnalyticsService.Instance.RecordEvent(analyticsEvent);

        Debug.Log("Analytics: Level started - " + levelName);
    }

    // 2. Record when the player dies.
    public void RecordPlayerDied(string levelName)
    {
        if (!CanRecordEvents()) return;

        CustomEvent analyticsEvent = new CustomEvent("player_died")
        {
            { "level_name", levelName }
        };

        AnalyticsService.Instance.RecordEvent(analyticsEvent);

        Debug.Log("Analytics: Player died - " + levelName);
    }

    // 3. Record when the goal button is activated.
    public void RecordGoalButtonActivated(string levelName)
    {
        if (!CanRecordEvents()) return;

        CustomEvent analyticsEvent = new CustomEvent("goal_button_activated")
        {
            { "level_name", levelName }
        };

        AnalyticsService.Instance.RecordEvent(analyticsEvent);

        Debug.Log("Analytics: Goal button activated - " + levelName);
    }

    // 4. Record when the player completes a level.
    public void RecordLevelCompleted(string levelName, float completionTime)
    {
        if (!CanRecordEvents()) return;

        CustomEvent analyticsEvent = new CustomEvent("level_completed")
        {
            { "level_name", levelName },
            { "completion_time_seconds", completionTime }
        };

        AnalyticsService.Instance.RecordEvent(analyticsEvent);

        Debug.Log("Analytics: Level completed - " + levelName);
    }
}
