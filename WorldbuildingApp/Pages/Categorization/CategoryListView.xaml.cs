using System.Collections.ObjectModel;
using System.Data.SQLite;
using Dapper;

namespace WorldbuildingApp.Pages.Categorization;

public partial class CategoryListView : ContentView {
	ObservableCollection<CategoryItem> observableKeys;
	public CategoryListView() {
		InitializeComponent();

		using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
			List<string> keys = connection.Query<string>("SELECT CategoryName FROM Categories;").ToList();

			List<CategoryItem> collectionItems = new List<CategoryItem>();
			if (keys is not null) {
				keys.ForEach(key => {
					if (key == "Brak Kategorii") {
						collectionItems.Add(new CategoryItem() { Name = key, Enabled = false });
					}
					else {
						collectionItems.Add(new CategoryItem() { Name = key, Enabled = true });
					}
				});
			}
			this.observableKeys = new ObservableCollection<CategoryItem>(collectionItems);
			listAll.BindingContext = this.observableKeys;
			listAll.SetBinding(CollectionView.ItemsSourceProperty, static (ObservableCollection<CategoryItem> observable) => observable);
		}
	}

	void returnToArticleList(object? sender, EventArgs args) {
		if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
			(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as MainNavigation.TabBarShell)!.changeTabArticleList();
		}
	}

	private async void addNew(object? sender, EventArgs args) {
		NameForNewCategoryModal namePicker = new NameForNewCategoryModal();

		namePicker.Disappearing += (sender, args) => {
			string? categoryName = namePicker.categoryName;

			if (categoryName is not null) {
				TableEditing.Categories.AddCategory(categoryName);

				this.observableKeys.Add(new CategoryItem() { Name = categoryName, Enabled = true });
			}
		};

		await Navigation.PushModalAsync(namePicker);
	}

	private void checkCategory(object? sender, EventArgs args) {
		string categoryName = (((sender as Button).Parent.Parent as VerticalStackLayout).Children[0] as Label).Text;
		if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
			(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as MainNavigation.TabBarShell)!.changeTabCheckCategory(categoryName);
		}
	}

	private void deleteCategory(object? sender, EventArgs args) {
		string categoryName = (((sender as Button).Parent.Parent as VerticalStackLayout).Children[0] as Label).Text;
		TableEditing.Categories.RemoveCategory(categoryName);

		this.observableKeys.Remove(new CategoryItem() { Name = categoryName, Enabled = true });
	}
}