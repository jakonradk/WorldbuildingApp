using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using Dapper;
using System.Data.SQLite;

namespace WorldbuildingApp.Pages.Categorization;

public partial class NameForNewCategoryModal : ContentPage {
	public string? categoryName = null;
	public NameForNewCategoryModal() {
		InitializeComponent();

		Shell.SetNavBarIsVisible(this, false);

		Button exit = new Button() {
			Text = "X",
			Margin = 5,
			HorizontalOptions = LayoutOptions.End
		};
		exit.Clicked += goExit;

		mainElement.Children.Add(exit);

		mainElement.Children.Add(createLabelSection("Nazwa kategorii"));
		mainElement.Children.Add(createEntry(""));

		Button save = new Button() {
			Text = "Dodaj kategoriê",
			Margin = 5
		};
		save.Clicked += saveCategory;

		mainElement.Children.Add(save);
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

	async void saveCategory(object? sender, EventArgs args) {
		int count = 0;

		using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
			count = connection.QuerySingle<int>("SELECT COUNT(*) FROM Categories WHERE CategoryName=@Category", new { Category = (mainElement.Children[2] as Entry).Text });
		}
		if (count > 0) {
			await DisplayInformativePopup("Kategoria o podanej nazwie ju¿ istnieje. Proszê podaæ inn¹ nazwê.");
		}
		else {
			this.categoryName = (mainElement.Children[2] as Entry).Text;
			await Navigation.PopModalAsync();
		}
	}

	public async Task DisplayInformativePopup(string information) {
		var popup = new Alerts.InformativeAlert(information, "OK");

		await this.ShowPopupAsync(popup, PopupOptions.Empty, CancellationToken.None);
	}
}