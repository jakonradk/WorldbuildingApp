using Dapper;
using System.Data.SQLite;

namespace WorldbuildingApp.Pages.Templates;

public partial class TemplateEditView : ContentView {
	string templateName;
	List<string> fields = new List<string>();

	public TemplateEditView(string templateName) {
		InitializeComponent();

		this.templateName = templateName;

		using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
			this.fields = connection.Query<string>("SELECT name FROM pragma_table_info(@Template);", new { Template = templateName }).ToList();
			this.fields.Remove("ID");
			this.fields.Remove("Title");
			this.fields.Remove("Categories");

			mainElement.Add(nameEntryCreator(this.templateName));

			foreach (string field in fields) {
				HorizontalStackLayout layout = new HorizontalStackLayout() {
					ClassId = "entry"
				};

				Entry entry = createEntry(field);

				Button but = new Button() {
					Text = "X",
					Margin = 5,
					HorizontalOptions = LayoutOptions.End
				};
				but.Clicked += removeSection;

				layout.Children.Add(entry);
				layout.Children.Add(but);

				mainElement.Children.Add(layout);
			}

			HorizontalStackLayout buttons = new HorizontalStackLayout() {
				ClassId = "buttonLayout"
			};

			Button add = new Button() {
				ClassId = "addButton",
				Text = "Dodaj sekcjê",
				Margin = 5,
				HorizontalOptions = LayoutOptions.Start
			};
			add.Clicked += addSection;

			buttons.Add(add);

			Button save = new Button() {
				ClassId = "saveButton",
				Text = "Zapisz zmiany",
				Margin = 5,
				HorizontalOptions = LayoutOptions.Start
			};
			save.Clicked += saveChanges;

			buttons.Add(save);

			Button returnToList = new Button() {
				Text = "Wróæ do listy szablonów",
				Margin = 5,
				HorizontalOptions = LayoutOptions.Start
			};
			returnToList.Clicked += returnToTemplateList;

			buttons.Add(returnToList);

			mainElement.Children.Add(buttons);
		}
	}

	Entry nameEntryCreator(string name) {
		Entry entry = new Entry() {
			Margin = 5,
			Text = name,
			Placeholder = "Nazwa szablonu",
			PlaceholderColor = Color.FromArgb("#cccccc"),
			ClassId = "name"
		};

		return entry;
	}

	Entry createEntry(string column) {
		Entry entry = new Entry() {
			Margin = 5,
			Placeholder = "Nazwa sekcji",
			PlaceholderColor = Color.FromArgb("#cccccc")
		};
		entry.BindingContext = new TemplateSectionsBindingContext(this.templateName, column);
		entry.SetBinding(Entry.TextProperty, "Value");
		entry.Text = column;

		return entry;
	}

	async void saveChanges(object? sender, EventArgs args) {
		List<string> sectionNames = new List<string>();
		foreach (Element element in mainElement.Children) {
			if (element.ClassId == "entry") {
				if ((element as HorizontalStackLayout)!.IsVisible) {
					if (sectionNames.Contains((((element as HorizontalStackLayout)!.Children[0] as Entry).BindingContext as TemplateSectionsBindingContext).Value)) {
						await (Shell.Current.CurrentPage as MainNavigation.DefaultTabPage)!.DisplayInformativePopup("W szablonie nie mog¹ znajdowaæ siê dwie sekcje o takiej samej nazwie. Proszê podaæ inne nazwy.");
						return;
					}
					else {
						sectionNames.Add((((element as HorizontalStackLayout)!.Children[0] as Entry).BindingContext as TemplateSectionsBindingContext).Value);
					}
				}
			}
		}
		foreach (Element element in mainElement.Children) {
			if (element.ClassId != "entry") {
				if (element.ClassId == "name") {
					if ((element as Entry)!.Text != this.templateName) {
						int count = 0;

						using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
							count = connection.QuerySingle<int>("SELECT COUNT(*) FROM Templates WHERE TemplateName=@Template", new { Template = (element as Entry)!.Text });
						}
						if (count > 0) {
							await (Shell.Current.CurrentPage as MainNavigation.DefaultTabPage)!.DisplayInformativePopup("Szablon o podanej nazwie ju¿ istnieje. Proszê podaæ inn¹ nazwê.");
							return;
						}
						else {
							TableEditing.Categories.changeTemplateName(this.templateName, (element as Entry)!.Text);
							TableEditing.Template.renameTemplate(this.templateName, (element as Entry)!.Text);

							this.templateName = (element as Entry)!.Text;
						}
					}
				}
			}
			else {
				if ((element as HorizontalStackLayout)!.IsVisible) {
					(((element as HorizontalStackLayout)!.Children[0] as Entry).BindingContext as TemplateSectionsBindingContext).templateName = this.templateName;
					(((element as HorizontalStackLayout)!.Children[0] as Entry).BindingContext as TemplateSectionsBindingContext).Update();
				}
				else {
					((((sender as Button)!.Parent as HorizontalStackLayout).Children[0] as Entry).BindingContext as TemplateSectionsBindingContext).templateName = this.templateName;
					((((sender as Button)!.Parent as HorizontalStackLayout).Children[0] as Entry).BindingContext as TemplateSectionsBindingContext).Delete();

					mainElement.Children.Remove((sender as Button)!.Parent as HorizontalStackLayout);
				}
			}
		}
	}

	void addSection(object? sender, EventArgs args) {
		HorizontalStackLayout layout = new HorizontalStackLayout() {
			ClassId = "entry"
		};

		Entry entry = createEntry("");

		Button but = new Button() {
			Text = "X",
			Margin = 5,
			HorizontalOptions = LayoutOptions.End
		};
		but.Clicked += removeSection;

		layout.Children.Add(entry);
		layout.Children.Add(but);

		mainElement.Children.Insert(mainElement.Children.Count - 1, layout);
	}

	void removeSection(object? sender, EventArgs args) {
		if ((sender as Button)!.Parent is not null) {
			((sender as Button)!.Parent as HorizontalStackLayout)!.IsVisible = false;
			((((sender as Button)!.Parent as HorizontalStackLayout).Children[0] as Entry).BindingContext as TemplateSectionsBindingContext).Delete();

			mainElement.Children.Remove((sender as Button)!.Parent as HorizontalStackLayout);
		}
	}

	void returnToTemplateList(object? sender, EventArgs args) {
		if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
			(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as MainNavigation.TabBarShell)!.changeTabTemplateList();
		}
	}
}