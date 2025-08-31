using System.Collections.ObjectModel;
using System.Data.SQLite;
using Dapper;

namespace WorldbuildingApp.Pages.Articles;

public partial class ArticleSearchListView : ContentView {
	List<MainNavigation.CollectionItem> fullList = new List<MainNavigation.CollectionItem>();
	public ArticleSearchListView(string searchQuery) {
		InitializeComponent();

		mainLabel.Text = "Wyszukiwanie po frazie: " + searchQuery;

		using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
			List<string> categories = connection.Query<string>(string.Format("SELECT CategoryName FROM Categories;")).ToList();

			foreach (string category in categories) {
				string? fields = connection.QuerySingle<string>("SELECT CategoryItems FROM Categories WHERE CategoryName=@categoryName;", new { categoryName = category });

				if (fields is not null && fields != string.Empty) {
					string[] fieldsSplit = fields.Split(',');
					foreach (string field in fieldsSplit) {
						string[] typeAndTitle = field.Split('|');

						this.fullList.Add(new MainNavigation.CollectionItem() { Title = typeAndTitle[1], Template = typeAndTitle[0] });
					}
				}
			}
		}

		this.fullList = this.fullList.Where(item => item.Title.ToLower().Contains(searchQuery.ToLower())).ToList();
		this.fullList = this.fullList.Distinct().ToList();

		listAll.ItemsSource = new ObservableCollection<MainNavigation.CollectionItem>(this.fullList);
	}

	private void articleChosen(object? sender, EventArgs args) {
		string? title = null;
		string? template = null;

		if (sender is not null) {
			if ((sender as Border)!.Content is not null) {
				title = ((sender as Border)!.Content as Label)!.Text;
			}

			if ((sender as Border)!.Parent as VerticalStackLayout is not null) {
				if (((sender as Border)!.Parent as VerticalStackLayout)!.Children[1] as Label is not null) {
					template = (((sender as Border)!.Parent as VerticalStackLayout)!.Children[1] as Label)!.Text;
				}
			}
		}

		if (title is not null && template is not null) {
			if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
				(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as MainNavigation.TabBarShell)!.changeTabArticle(title, template);
			}
		}
	}

	void returnToArticleList(object? sender, EventArgs args) {
		if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
			(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as MainNavigation.TabBarShell)!.changeTabArticleList();
		}
	}
}