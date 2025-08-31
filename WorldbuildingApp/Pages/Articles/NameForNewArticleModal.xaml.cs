using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using Dapper;
using System.Data.SQLite;

namespace WorldbuildingApp.Pages.Articles;

public partial class NameForNewArticleModal : ContentPage {
	public string? articleName = null;
	public string? selectedTemplate = null;
	public NameForNewArticleModal() {
		InitializeComponent();

		Shell.SetNavBarIsVisible(this, false);

		Button exit = new Button() {
			Text = "X",
			Margin = 5,
			HorizontalOptions = LayoutOptions.End
		};
		exit.Clicked += goExit;

		mainElement.Children.Add(exit);

		mainElement.Children.Add(createLabelSection("Nazwa artyku³u"));
		mainElement.Children.Add(createEntry(""));

		mainElement.Children.Add(createLabelSection("Szablon"));

		Picker picker = new Picker() {
			Margin = 5,
		};

		List<string> templates;
		using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
			templates = connection.Query<string>("SELECT \"TemplateName\" FROM \"Templates\"").ToList();
		}

		picker.ItemsSource = templates;
		picker.SelectedIndexChanged += selectedChanged;

		mainElement.Children.Add(picker);

		Button save = new Button() {
			Text = "Dodaj artyku³",
			Margin = 5
		};
		save.Clicked += saveArticle;

		mainElement.Children.Add(save);
	}

	public void selectedChanged(object? sender, EventArgs args) {
		this.selectedTemplate = (sender as Picker).SelectedItem as string;
	}

	Entry createEntry(string property) {
		Entry entry = new Entry() {
			ClassId = "entry",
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

	async void saveArticle(object? sender, EventArgs args) {
		int count = 0;

		using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
			count = connection.QuerySingle<int>(string.Format("SELECT COUNT(*) FROM \"{0}\" WHERE Title=@Title", this.selectedTemplate), new { Title = (mainElement.Children[2] as Entry).Text });
		}
		if (count > 0) {
			await DisplayInformativePopup("Artyku³ o podanym tytule ju¿ istnieje w szablonie. Proszê podaæ inny tytu³.");
		}
		else {
			this.articleName = (mainElement.Children[2] as Entry).Text;
			await Navigation.PopModalAsync();
		}
	}

	public async Task DisplayInformativePopup(string information) {
		var popup = new Alerts.InformativeAlert(information, "OK");

		await this.ShowPopupAsync(popup, PopupOptions.Empty, CancellationToken.None);
	}
}