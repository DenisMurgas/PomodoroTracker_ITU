// Autor: xmurgad00

using CommunityToolkit.Maui.Views;

namespace PomodoroTracker.App.Views.Popups;

public partial class ConfirmPopup : Popup
{
    public ConfirmPopup(string title, string message, string accept, string cancel)
    {
        InitializeComponent();

        TitleLabel.Text = title;
        MessageLabel.Text = message;
        AcceptButton.Text = accept;
        CancelButton.Text = cancel;
    }

    public bool IsConfirmed { get; private set; }

    private async void OnAcceptClicked(object? sender, EventArgs e)
    {
        IsConfirmed = true;
        await CloseAsync();
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
        => await CloseAsync();
}
