using CommunityToolkit.Maui.Views;

namespace WorldbuildingApp.Pages.Alerts;

public partial class InformativeAlert : Popup {
	public InformativeAlert(string alertContentText, string okButtonText) {
		InitializeComponent();

		alertContent.Text = alertContentText;
		okButton.Text = okButtonText;
	}

	async void okChosen(object? sender, EventArgs args) {
		await CloseAsync();
	}
}