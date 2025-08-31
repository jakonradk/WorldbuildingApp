using Dapper;
using System.Collections.ObjectModel;
using System.Data.SQLite;
using System.Diagnostics;
using WorldbuildingApp.Pages.Articles;

namespace WorldbuildingApp.Pages.MainNavigation;

public partial class AllArticlesTabView : ContentView {
	List<CollectionList> fullList = new List<CollectionList>();
	Boolean inSearchBar = false;
	Boolean inSearchList = false;

	private Boolean _isVisible = false;
	public Boolean isVisible {
		get {
			return _isVisible;
		}
		set {
			_isVisible = value;
			OnPropertyChanged();
		}
	}
	public AllArticlesTabView() {
		InitializeComponent();

		Button templateListButton = new Button() {
			Text = "Lista szablonów",
			Margin = 5,
			HorizontalOptions = LayoutOptions.End
		};
		templateListButton.Clicked += openTemplateList;

		Button categoryListButton = new Button() {
			Text = "Lista kategorii",
			Margin = 5,
			HorizontalOptions = LayoutOptions.End
		};
		categoryListButton.Clicked += openCategoryList;

		HorizontalStackLayout buttons = new HorizontalStackLayout() { };

		buttons.Children.Add(templateListButton);
		buttons.Children.Add(categoryListButton);

		mainElement.Children.Add(buttons);

		using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
			List<string> categories = connection.Query<string>(string.Format("SELECT CategoryName FROM Categories;")).ToList();

			foreach (string category in categories) {
				List<CollectionItem> items = new List<CollectionItem>();
				string fields = connection.QuerySingle<string>("SELECT CategoryItems FROM Categories WHERE CategoryName=@categoryName;", new { categoryName = category });

				if (fields is not null && fields != string.Empty) {
					string[] fieldsSplit = fields.Split(',');
					foreach (string field in fieldsSplit) {
						string[] typeAndTitle = field.Split('|');

						items.Add(new CollectionItem() { Title = typeAndTitle[1], Template = typeAndTitle[0] });
					}

					this.fullList.Add(new CollectionList(category, items));
				}
			}
		}

		listAll.ItemsSource = fullList;
	}

	private void openTemplateList(object? sender, EventArgs args) {
		if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
			(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as TabBarShell)!.changeTabTemplateList();
		}
	}

	private void openCategoryList(object? sender, EventArgs args) {
		if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
			(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as TabBarShell)!.changeTabCategoryList();
		}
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
				(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as TabBarShell)!.changeTabArticle(title, template);
			}
		}
	}

	public async void addArticle(object? sender, EventArgs args) {
		NameForNewArticleModal mna = new NameForNewArticleModal();
		mna.Disappearing += (sender, args) => {
			if ((sender as NameForNewArticleModal)!.selectedTemplate is not null && (sender as NameForNewArticleModal)!.articleName is not null) {
				string templateName = (sender as NameForNewArticleModal)!.selectedTemplate!;
				string articleName = (sender as NameForNewArticleModal)!.articleName!;

				using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
					connection.ExecuteAsync(String.Format("INSERT INTO \"{0}\" (\"Title\") VALUES (@Article)", templateName), new { Article = articleName });
					TableEditing.Categories.AddToCategory("Brak Kategorii", templateName, articleName);
				}

				if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
					(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as TabBarShell)!.changeTabArticle(articleName, templateName);
				}
			}
		};

		await Navigation.PushModalAsync(mna);
	}

	private void changeSearchList(object? sender, EventArgs args) {
		string? searchQuery = (sender as SearchBar)!.Text;
		List<CollectionItem> searchListContentPrimitive = new List<CollectionItem>();
		this.fullList.ForEach(key => key.ForEach(item => searchListContentPrimitive.Add(new CollectionItem() { Title = item.Title, Template = item.Template })));

		if (searchQuery is not null) {
			searchListContentPrimitive = searchListContentPrimitive.Where(item => item.Title.ToLower().Contains(searchQuery.ToLower())).ToList();
		}
		searchListContentPrimitive = searchListContentPrimitive.Distinct().ToList();
		if (searchListContentPrimitive.Count > 10) {
			searchListContentPrimitive.RemoveRange(10, searchListContentPrimitive.Count - 1);
		}

		searchList.ItemsSource = new ObservableCollection<CollectionItem>(searchListContentPrimitive);
		this.isVisible = true;
	}

	private void moveToSearchView(object? sender, EventArgs args) {
		string searchQuery = (sender as SearchBar)!.Text;

		if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
			(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as TabBarShell)!.openNewTabSearch(searchQuery);
		}
	}

	private void showSearchList(object? sender, EventArgs args) {
		this.isVisible = true;
	}

	private void enteredSearch(object? sender, EventArgs args) {
		this.inSearchBar = true;
	}

	private async void exitedSearch(object? sender, EventArgs args) {
		this.inSearchBar = false;

		await Task.Delay(1000);
		if (!this.inSearchList && !this.inSearchBar) {
			this.isVisible = false;
		}
	}

	private void enteredSearchList(object? sender, EventArgs args) {
		this.inSearchList = true;
	}

	private async void exitedSearchList(object? sender, EventArgs args) {
		this.inSearchList = false;

		await Task.Delay(1000);
		if (!this.inSearchBar && !this.inSearchList) {
			this.isVisible = false;
		}
	}

	private void clickedAtLabel(object? sender, EventArgs args) {
		if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
			(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as TabBarShell)!.openNewTabArticle((sender as TextCell)!.Text, (sender as TextCell)!.Detail);
		}
	}
}