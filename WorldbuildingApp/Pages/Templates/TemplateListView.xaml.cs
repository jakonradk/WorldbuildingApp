using System.Collections.ObjectModel;
using System.Data.SQLite;
using System.Diagnostics.Metrics;
using Dapper;

namespace WorldbuildingApp.Pages.Templates;

public partial class TemplateListView : ContentView {
	ObservableCollection<string> observableKeys;
	public TemplateListView() {
		InitializeComponent();

		using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
			List<string> keys = connection.Query<string>("SELECT TemplateName FROM Templates;").ToList();

			this.observableKeys = new ObservableCollection<string>(keys);
			listAll.BindingContext = this.observableKeys;
			listAll.SetBinding(CollectionView.ItemsSourceProperty, static (ObservableCollection<string> observable) => observable);
		}
	}

	void returnToArticleList(object? sender, EventArgs args) {
		if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
			(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as MainNavigation.TabBarShell)!.changeTabArticleList();
		}
	}

	private async void addNew(object? sender, EventArgs args) {
		NameForNewTemplateModal namePicker = new NameForNewTemplateModal();

		namePicker.Disappearing += (sender, args) => {
			string? templateName = namePicker.templateName;

			if (templateName is not null) {
				TableEditing.Template.createTemplate(templateName, new List<string>());

				if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
					(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as MainNavigation.TabBarShell)!.changeTabTemplateEdit(templateName);
				}
			}
		};

		await Navigation.PushModalAsync(namePicker);
	}

	private void editTemplate(object? sender, EventArgs args) {
		string templateName = (((sender as Button).Parent.Parent as VerticalStackLayout).Children[0] as Label).Text;
		if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
			(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as MainNavigation.TabBarShell)!.changeTabTemplateEdit(templateName);
		}
	}

	private void deleteTemplate(object? sender, EventArgs args) {
		string templateName = (((sender as Button).Parent.Parent as VerticalStackLayout).Children[0] as Label).Text;
		using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
			List<string> keys = connection.Query<string>(string.Format("SELECT Title FROM \"{0}\";", templateName)).ToList();

			foreach(string key in keys) {
				TableEditing.Categories.RemoveFromAllCategories(templateName, key);
			}
		}
		TableEditing.Template.deleteTemplate(templateName);

		this.observableKeys.Remove(templateName);
	}
}