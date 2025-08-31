using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Extensions;
using System.Diagnostics;

namespace WorldbuildingApp.Pages.MainNavigation;

public partial class DefaultTabPage : ContentPage {
	public DefaultTabPage() {
		InitializeComponent();

		Shell.SetNavBarIsVisible(this, false);

		Button exitAppButton = new Button() {
			Text = "WyjdŸ z aplikacji",
			Margin = 5,
			HorizontalOptions = LayoutOptions.End
		};
		exitAppButton.Clicked += exitApp;

		Button addButton = new Button() {
			Text = "Otwórz now¹ kartê",
			Margin = 5,
			HorizontalOptions = LayoutOptions.Start
		};
		addButton.Clicked += addTab;

		Button closeButton = new Button() {
			Text = "Zamknij tê kartê",
			Margin = 5,
			HorizontalOptions = LayoutOptions.End
		};
		closeButton.Clicked += closeTab;

		HorizontalStackLayout buttons = new HorizontalStackLayout() { 
			Margin = 5
		};

		buttons.Children.Add(exitAppButton);
		buttons.Children.Add(addButton);
		buttons.Children.Add(closeButton);

		baseElement.Children.Insert(0, buttons);

		insideContent.Content = new AllArticlesTabView();
	}

	private void addTab(object? sender, EventArgs args) {
		if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
			(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as TabBarShell)!.addTab();
		}
	}

	private void closeTab(object? sender, EventArgs args) {
		if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
			(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as TabBarShell)!.closeTab();
		}
	}

	private void exitApp(object? sender, EventArgs args) {
		Application.Current.Quit();
	}

	public async Task<bool?> DisplayToLookupPopup() {
		var popup = new Alerts.YesOrNoAlert("W sekcjach mog¹ znajdowaæ siê niezapisane zmiany. Czy chcesz je zapisaæ?", "Tak", "Nie", "Anuluj");

		IPopupResult<bool?> popupResult = await this.ShowPopupAsync<bool?>(popup, PopupOptions.Empty, CancellationToken.None);

		if (popupResult.WasDismissedByTappingOutsideOfPopup) {
			return null;
		}
		else {
			return popupResult.Result;
		}
	}

	public async Task DisplayInformativePopup(string information) {
		var popup = new Alerts.InformativeAlert(information, "OK");

		await this.ShowPopupAsync<bool?>(popup, PopupOptions.Empty, CancellationToken.None);
	}
}