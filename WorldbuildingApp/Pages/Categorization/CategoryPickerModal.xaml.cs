using System.Data.SQLite;
using Dapper;

namespace WorldbuildingApp.Pages.Categorization;

public partial class CategoryPickerModal : ContentPage {
	public string? selectedCategory = null;
	public bool hasChosen = true;
	public CategoryPickerModal() {
		InitializeComponent();

		Shell.SetNavBarIsVisible(this, false);

		Button exit = new Button() {
			Text = "X",
			Margin = 5,
			HorizontalOptions = LayoutOptions.End
		};
		exit.Clicked += goExit;

		mainElement.Children.Add(exit);

		Label pickerLabel = createLabelSection("Wybierz kategoriê");
		mainElement.Children.Add(pickerLabel);

		Picker picker = new Picker() {
			Margin = 5,
		};

		List<string> categories;
		using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
			categories = connection.Query<string>("SELECT \"CategoryName\" FROM \"Categories\"").ToList();
		}
		categories.Remove("Brak Kategorii");

		picker.ItemsSource = categories;
		picker.SelectedIndexChanged += selectedChanged;

		mainElement.Children.Add(picker);

		Button save = new Button() {
			Text = "Wybierz kategoriê",
			Margin = 5
		};
		save.Clicked += saveCategory;

		mainElement.Children.Add(save);

		Button add = new Button() {
			Text = "Dodaj now¹ kategoriê",
			Margin = 5
		};
		add.Clicked += addNewCategory;

		mainElement.Children.Add(add);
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

	public void selectedChanged(object? sender, EventArgs args) {
		this.selectedCategory = (sender as Picker)!.SelectedItem as string;
	}

	async void goExit(object? sender, EventArgs args) {
		this.selectedCategory = null;

		await Navigation.PopModalAsync();
	}

	async void saveCategory(object? sender, EventArgs args) {
		await Navigation.PopModalAsync();
	}

	async void addNewCategory(object? sender, EventArgs args) {
		this.hasChosen = false;
		NameForNewCategoryModal namePicker = new NameForNewCategoryModal();

		namePicker.Disappearing += (sender, args) => {
			if (namePicker.categoryName is not null) {
				string categoryName = namePicker.categoryName;
				TableEditing.Categories.AddCategory(categoryName);
			}

			List<string> categories;
			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				categories = connection.Query<string>("SELECT \"CategoryName\" FROM \"Categories\"").ToList();
			}

			(mainElement.Children[2] as Picker)!.ItemsSource = categories;

			this.hasChosen = true;
		};

		await Navigation.PushModalAsync(namePicker);
	}
}