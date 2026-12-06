// Autor: Tým / Spoločné

using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;
using PomodoroTracker.App.Messages;
using PomodoroTracker.BL.Facades;
using PomodoroTracker.BL.Models;
using PomodoroTracker.BL.Timer;
using PomodoroTracker.Common.Enums;

namespace PomodoroTracker.App.Services;

public class NotificationService(
    IPomodoroTimerService timerService,
    ISettingsFacade settingsFacade,
    IMessengerService messengerService)
    : INotificationService, IRecipient<PlannedTimeElapsedMessage>
{
    private bool _isStarted;
    private bool _isRegistered;

    public void Start()
    {
        if (_isStarted)
        {
            return;
        }

        _isStarted = true;
        messengerService.Messenger.Register<PlannedTimeElapsedMessage>(this);

        try
        {
            // Handler musí byť pripojený pred Register(), inak klik na notifikáciu spustí novú inštanciu aplikácie.
            AppNotificationManager.Default.NotificationInvoked += OnNotificationInvoked;
            AppNotificationManager.Default.Register();
            _isRegistered = true;
        }
        catch (Exception)
        {
            _isRegistered = false;
        }
    }

    public void Stop()
    {
        if (!_isRegistered)
        {
            return;
        }

        try
        {
            AppNotificationManager.Default.Unregister();
        }
        catch (Exception)
        {
            // Aplikácia sa zatvára, chybu nie je kam hlásiť.
        }

        _isRegistered = false;
    }

    public async void Receive(PlannedTimeElapsedMessage message)
    {
        if (!_isRegistered)
        {
            return;
        }

        try
        {
            SettingsModel settings = await settingsFacade.GetCurrentAsync();
            if (!settings.NotificationsEnabled)
            {
                return;
            }

            (string title, string text) = CreateContent(message.Phase);

            AppNotification notification = new AppNotificationBuilder()
                .AddText(title)
                .AddText(text)
                .BuildNotification();

            AppNotificationManager.Default.Show(notification);
        }
        catch (Exception)
        {
            // Notifikácia je doplnková, jej zlyhanie nesmie zastaviť časovač.
        }
    }

    private (string Title, string Text) CreateContent(SessionType phase)
    {
        TimerProfileModel? profile = timerService.Profile;

        switch (phase)
        {
            case SessionType.Work:
                bool isLongBreak = profile is not null && timerService.CompletedWorkBlocks + 1 >= profile.LongBreakInterval;
                TimeSpan breakDuration = isLongBreak
                    ? profile?.LongBreakDuration ?? TimeSpan.Zero
                    : profile?.ShortBreakDuration ?? TimeSpan.Zero;
                string breakName = isLongBreak ? "dlhú prestávku" : "prestávku";
                return ("Blok dokončený", $"Čas na {breakName} ({(int)breakDuration.TotalMinutes} min).");

            case SessionType.ShortBreak:
                return ("Prestávka skončila", "Vráť sa k práci.");

            default:
                return ("Dlhá prestávka skončila", "Cyklus je dokončený, môžeš začať ďalší blok.");
        }
    }

    private static void OnNotificationInvoked(AppNotificationManager sender, AppNotificationActivatedEventArgs args)
    {
    }
}
