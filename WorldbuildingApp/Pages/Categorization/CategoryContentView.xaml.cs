using System.Collections.ObjectModel;
using System.Data.SQLite;
using Dapper;

namespace WorldbuildingApp.Pages.Categorization;

public partial class CategoryContentView : ContentView {
	string Category;
	ObservableCollection<MainNavigation.CollectionItem> observableKeys;
	public CategoryContentView(string category) {
		InitializeComponent();

		this.Category = category;

		using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
			string keys = connection.QuerySingle<string>("SELECT CategoryItems FROM Categories WHERE CategoryName=@Category;", new { Category });

			List<MainNavigation.CollectionItem> collectionItems = new List<MainNavigation.CollectionItem>();
			if (keys is not null && keys != string.Empty) {
				keys.Split(",").ToList().ForEach(key => {
					string[] keySplit = key.Split('|');
					collectionItems.Add(new MainNavigation.CollectionItem() { Template = keySplit[0], Title = keySplit[1] });
				});
			}
			this.observableKeys = new ObservableCollection<MainNavigation.CollectionItem>(collectionItems);
			listAll.BindingContext = this.observableKeys;
			listAll.SetBinding(CollectionView.ItemsSourceProperty, static (ObservableCollection<MainNavigation.CollectionItem> observable) => observable);
		}
	}

	void returnToCategoryList(object? sender, EventArgs args) {
		if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
			(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as MainNavigation.TabBarShell)!.changeTabCategoryList();
		}
	}

	private void editArticle(object? sender, EventArgs args) {
		string articleName = (((sender as Button).Parent.Parent as VerticalStackLayout).Children[0] as Label).Text;
		string templateName = (((sender as Button).Parent.Parent as VerticalStackLayout).Children[1] as Label).Text;
		if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
			(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as MainNavigation.TabBarShell)!.changeTabArticle(articleName, templateName);
		}
	}

	private void deleteArticleFromCategory(object? sender, EventArgs args) {
		string articleName = (((sender as Button).Parent.Parent as VerticalStackLayout).Children[0] as Label).Text;
		string templateName = (((sender as Button).Parent.Parent as VerticalStackLayout).Children[1] as Label).Text;
		TableEditing.Categories.RemoveFromCategory(this.Category, templateName, articleName);

		MainNavigation.CollectionItem item = this.observableKeys.Where(key => key.Template == templateName && key.Title == articleName).First();
		this.observableKeys.Remove(item);
	}
}