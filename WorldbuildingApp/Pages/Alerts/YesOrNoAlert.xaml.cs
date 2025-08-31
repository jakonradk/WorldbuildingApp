using CommunityToolkit.Maui.Views;
using System.Diagnostics;

namespace WorldbuildingApp.Pages.Alerts;

public partial class YesOrNoAlert : Popup<bool?> {
	public YesOrNoAlert(string alertContentText, string yesButtonText, string noButtonText, string cancelButtonText) {
		InitializeComponent();

		alertContent.Text = alertContentText;
		yesButton.Text = yesButtonText;
		noButton.Text = noButtonText;
		cancelButton.Text = cancelButtonText;
	}

	async void agreedChosen(object? sender, EventArgs args) {
		await CloseAsync(true);
	}

	async void disagreedChosen(object? sender, EventArgs args) {
		await CloseAsync(false);
	}
	async void canceledChosen(object? sender, EventArgs args) {
		await CloseAsync(null);
	}
}