

using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using Dapper;
using System.Data.SQLite;

namespace WorldbuildingApp.Pages.Templates;

public partial class NameForNewTemplateModal : ContentPage {
	public string? templateName { get; set; }
	public NameForNewTemplateModal() {
		InitializeComponent();

		Shell.SetNavBarIsVisible(this, false);

		Button exit = new Button() {
			Text = "X",
			Margin = 5,
			HorizontalOptions = LayoutOptions.End
		};
		exit.Clicked += goExit;

		mainElement.Children.Add(exit);

		mainElement.Children.Add(createLabelSection("Nazwa szablonu"));
		mainElement.Children.Add(createEntry(""));

		Button save = new Button() {
			Text = "Dodaj szablon",
			Margin = 5
		};
		save.Clicked += saveTemplate;

		mainElement.Children.Add(save);
	}

	Entry createEntry(string property) {
		Entry entry = new Entry() {
			Margin = 5
		};
		entry.Text = property;

		return entry;
	}

	Label createLabelSection(string content) {
		Label labelSection = new Label() {
			Text = content,
			Margin = 5,
			FontSize = 20,
			FontAttributes = FontAttributes.Bold
		};

		return labelSection;
	}

	async void goExit(object? sender, EventArgs args) {
		await Navigation.PopModalAsync();
	}

	async void saveTemplate(object? sender, EventArgs args) {
		int count = 0;

		using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
			count = connection.QuerySingle<int>("SELECT COUNT(*) FROM Templates WHERE TemplateName=@Template", new { Template = (mainElement.Children[2] as Entry).Text });
		}
		if (count > 0) {
			await DisplayInformativePopup("Szablon o podanej nazwie ju¿ istnieje. Proszê podaæ inn¹ nazwê.");
		}
		else {
			this.templateName = (mainElement.Children[2] as Entry).Text;
			await Navigation.PopModalAsync();
		}
	}

	public async Task DisplayInformativePopup(string information) {
		var popup = new Alerts.InformativeAlert(information, "OK");

		await this.ShowPopupAsync(popup, PopupOptions.Empty, CancellationToken.None);
	}
}