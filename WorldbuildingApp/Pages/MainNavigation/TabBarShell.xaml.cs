using System.Diagnostics;

namespace WorldbuildingApp.Pages.MainNavigation;

public partial class TabBarShell : Shell {
	public TabBarShell() {
		InitializeComponent();

		tabBar.Items.Add(shellContentCreator("Nowa karta"));
	}

	public void closeTab() {
		if (tabBar.Items.Count > 1) {
			tabBar.Items.Remove(Shell.Current.CurrentPage.Parent.Parent as ShellSection);
		}
	}

	public void addTab() {
		tabBar.Items.Add(shellContentCreator("Nowa karta"));
	}

	public void changeTabArticleList() {
		(Shell.Current.CurrentPage as DefaultTabPage)!.insideContent.Content = new AllArticlesTabView();
		(Shell.Current.CurrentPage.Parent as ShellContent)!.Title = "Lista artykułów";
	}

	public void changeTabTemplateList() {
		(Shell.Current.CurrentPage as DefaultTabPage)!.insideContent.Content = new Templates.TemplateListView();
		(Shell.Current.CurrentPage.Parent as ShellContent)!.Title = "Lista szablonów";
	}

	public void changeTabCategoryList() {
		(Shell.Current.CurrentPage as DefaultTabPage)!.insideContent.Content = new Categorization.CategoryListView();
		(Shell.Current.CurrentPage.Parent as ShellContent)!.Title = "Lista kategorii";
	}

	public void changeTabArticle(string title, string template) {
		(Shell.Current.CurrentPage as DefaultTabPage)!.insideContent.Content = new Articles.ArticleContentView(title, template);
		(Shell.Current.CurrentPage.Parent as ShellContent)!.Title = title;
	}

	public void changeTabTemplateEdit(string template) {
		(Shell.Current.CurrentPage as DefaultTabPage)!.insideContent.Content = new Templates.TemplateEditView(template);
		(Shell.Current.CurrentPage.Parent as ShellContent)!.Title = "Szablon: " + template;
	}

	public void changeTabCheckCategory(string category) {
		(Shell.Current.CurrentPage as DefaultTabPage)!.insideContent.Content = new Categorization.CategoryContentView(category);
		(Shell.Current.CurrentPage.Parent as ShellContent)!.Title = "Kategoria" + category;
	}

	public void openNewTabArticle(string title, string template) {
		ShellContent newTabArticle = shellContentCreator(title);
		DefaultTabPage articleTabPage = new DefaultTabPage();

		articleTabPage.insideContent.Content = new Articles.ArticleContentView(title, template);
		newTabArticle.ContentTemplate = new DataTemplate(() => articleTabPage);
		tabBar.Items.Add(newTabArticle);

		Shell.Current.CurrentItem = newTabArticle;
	}

	public void openNewTabCategoryList(string category) {
		ShellContent newTabCategoryList = shellContentCreator("Kategoria: " + category);
		DefaultTabPage categoryTabPage = new DefaultTabPage();

		categoryTabPage.insideContent.Content = new Categorization.CategoryContentView(category);
		newTabCategoryList.ContentTemplate = new DataTemplate(() => categoryTabPage);
		tabBar.Items.Add(newTabCategoryList);

		Shell.Current.CurrentItem = newTabCategoryList;
	}

	public void openNewTabSearch(string searchQuery) {
		ShellContent newTabSearch = shellContentCreator("Wyszukiwanie: " + searchQuery);
		DefaultTabPage searchTabPage = new DefaultTabPage();

		searchTabPage.insideContent.Content = new Articles.ArticleSearchListView(searchQuery);
		newTabSearch.ContentTemplate = new DataTemplate(() => searchTabPage);
		tabBar.Items.Add(newTabSearch);

		Shell.Current.CurrentItem = newTabSearch;
	}

	private ShellContent shellContentCreator(string cardTitle) {
		ShellContent shellContent = new ShellContent() {
			Title = cardTitle,
		};
		shellContent.ContentTemplate = new DataTemplate(() => new DefaultTabPage());

		return shellContent;
	}
}
