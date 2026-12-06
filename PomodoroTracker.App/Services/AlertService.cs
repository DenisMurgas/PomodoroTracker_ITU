// Autor: xmurgad00

using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using Microsoft.Maui.Controls.Shapes;
using PomodoroTracker.App.Views.Popups;

namespace PomodoroTracker.App.Services;

public class AlertService : IAlertService
{
    public async Task DisplayAsync(string title, string message)
    {
        Page? page = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (page is null)
        {
            return;
        }

        await page.DisplayAlertAsync(title, message, "OK");
    }

    public async Task<bool> ConfirmAsync(string title, string message, string accept, string cancel)
    {
        Page? page = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (page is null)
        {
            return false;
        }

        ConfirmPopup popup = new(title, message, accept, cancel);
        await page.ShowPopupAsync(popup, new PopupOptions
        {
            Shape = new RoundRectangle { CornerRadius = 12, StrokeThickness = 0 },
            Shadow = null,
            PageOverlayColor = Color.FromRgba(27, 31, 36, 90)
        });

        return popup.IsConfirmed;
    }
}
