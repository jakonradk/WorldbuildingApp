using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Core;
using Dapper;
using System.Data.SQLite;
using System.Diagnostics;
using System.Text.RegularExpressions;
using WorldbuildingApp.Pages.MainNavigation;

namespace WorldbuildingApp.Pages.Articles;

public partial class ArticleContentView : ContentView {
	string Title;
	string Template;
	List<string> Fields = new List<string>();

	Boolean editMode = false;
	List<string> dataTypes = new List<string>() {
		"TEKST",
		"OBRAZ",
		"GALERIA"
	};
	public ArticleContentView(string title, string template) {
		InitializeComponent();

		this.Title = title;
		this.Template = template;

		Label templateLabel = new Label() {
			Text = "Artyku³ u¿ywa szablonu: " + this.Template,
			Margin = 5,
			FontAttributes = FontAttributes.Italic
		};
		mainElement.Children.Add(templateLabel);

		using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
			this.Fields = connection.Query<string>("SELECT name FROM pragma_table_info(@Template);", new { this.Template }).ToList();
			this.Fields.Remove("ID");
			this.Fields.Remove("Categories");

			foreach (string column in this.Fields) {
				string content = connection.QuerySingle<string>(string.Format("SELECT \"{0}\" FROM \"{1}\" WHERE Title=@Title;", column, this.Template), new { this.Title });

				if (column == "Title") {
					mainElement.Children.Add(titleLabelCreator(content));
				}
				else {
					mainElement.Children.Add(sectionLabelCreator(column));

					if (content is not null) {
						string[] contentsplit = content.Split("|", 2);
						mainElement.Children.Add(showContentCreator(contentsplit[0], contentsplit[1]));
					}
					else {
						mainElement.Children.Add(showContentCreator("TEKST", null));
					}
				}
			}

			List<string>? categoriesList = null;
			string categories = connection.QuerySingle<string>(string.Format("SELECT \"Categories\" FROM \"{0}\" WHERE Title = @Title;", this.Template), new { Title });
			if (categories != null) {
				categoriesList = categories.Split(",").ToList();
				categoriesList.Remove("Brak Kategorii");
			}

			Categorization.CategoryLabelList categoryLabelList = new Categorization.CategoryLabelList(this.Title, this.Template, categoriesList);
			categoryLabelList.ClassId = "Categories";

			mainElement.Children.Add(categoryLabelList);

			HorizontalStackLayout buttons = new HorizontalStackLayout() {
				ClassId = "buttonLayout"
			};

			Button editModeButton = new Button() {
				Text = "Tryb edycji",
				Margin = 5,
				HorizontalOptions = LayoutOptions.End
			};
			editModeButton.Clicked += toggleEditMode;

			buttons.Add(editModeButton);

			Button saveButton = new Button() {
				Text = "Zapisz zmiany",
				IsVisible = false,
				Margin = 5,
				HorizontalOptions = LayoutOptions.Start
			};
			saveButton.Clicked += saveChanges;

			buttons.Add(saveButton);

			Button delete = new Button() {
				Text = "Usuñ artyku³",
				Margin = 5,
				HorizontalOptions = LayoutOptions.Center
			};
			delete.Clicked += deleteArticle;

			buttons.Add(delete);

			Button returnToList = new Button() {
				Text = "Wróæ do listy artyku³ów",
				Margin = 5,
				HorizontalOptions = LayoutOptions.Center
			};
			returnToList.Clicked += returnToArticleList;

			buttons.Add(returnToList);

			mainElement.Children.Add(buttons);
		}
	}

	void returnToArticleList(object? sender, EventArgs args) {
		if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
			(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as MainNavigation.TabBarShell)!.changeTabArticleList();
		}
	}

	async void saveChanges(object? sender, EventArgs args) {
		foreach (Element element in mainElement.Children) {
			if (element.ClassId != "TEKST" && element.ClassId != "OBRAZ" && element.ClassId != "GALERIA") {
				if (element.ClassId == "Title") {
					if (this.Title != (element as Editor)!.Text) {
						int count = 0;
						using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
							count = connection.QuerySingle<int>(string.Format("SELECT COUNT(*) FROM \"{0}\" WHERE Title=@Title", this.Template), new { Title = (element as Editor)!.Text });
						}
						if (count > 0) {
							await (Shell.Current.CurrentPage as DefaultTabPage)!.DisplayInformativePopup("Artyku³ o podanym tytule ju¿ istnieje w szablonie. Proszê podaæ inny tytu³.");
						}
						else {
							TableEditing.Categories.changeArticleName(this.Template, this.Title, (element as Editor)!.Text);
							this.Title = (element as Editor)!.Text;
							((element as Editor)!.BindingContext as ArticleContentBindingContext)!.Update();
						}
					}
				}
				continue;
			}
			else {
				if ((element as VerticalStackLayout)!.Children[1] is not null) {
					if (((element as VerticalStackLayout)!.Children[1] as Element)!.BindingContext is not null) {
						(((element as VerticalStackLayout)!.Children[1] as Element)!.BindingContext as ArticleContentBindingContext)!.Title = this.Title;
						(((element as VerticalStackLayout)!.Children[1] as Element)!.BindingContext as ArticleContentBindingContext)!.Update();
					}
				}
			}
		}
	}

	void deleteArticle(object? sender, EventArgs args) {
		using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
			TableEditing.Categories.RemoveFromAllCategories(this.Template, this.Title);
			connection.ExecuteAsync(String.Format("DELETE FROM \"{0}\" WHERE Title=@Title", this.Template), new { Title });
		}

		if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
			(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as MainNavigation.TabBarShell)!.changeTabArticleList();
		}
	}

	async void toggleEditMode(object? sender, EventArgs args) {
		if (this.editMode) {
			bool? returnResult = await (Shell.Current.CurrentPage as DefaultTabPage)!.DisplayToLookupPopup();
			if (returnResult is null) {
				return;
			}
			else {
				if (returnResult.Value) {
					toLookupMode();
					(sender as Button)!.Text = "Tryb edycji";
					this.editMode = false;
				}
				else {
					if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
						(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as MainNavigation.TabBarShell)!.changeTabArticle(this.Title, this.Template);
					}
				}
			}
		}
		else {
			toEditMode();
			(sender as Button)!.Text = "Tryb przegl¹du";
			this.editMode = true;
		}
	}

	Label titleLabelCreator(string content) {
		Label titleLabel = new Label() {
			Text = content,
			Margin = 5,
			FontSize = 40,
			FontAttributes = FontAttributes.Bold,
			ClassId = "Title"
		};

		return titleLabel;
	}

	Label sectionLabelCreator(string content) {
		Label sectionLabel = new Label() {
			Text = content,
			Margin = 5,
			FontSize = 20,
			FontAttributes = FontAttributes.Bold
		};

		return sectionLabel;
	}

	Label contentLabelCreator(string content) {
		List<string> matches = Regex.Split(content, @"(?<=[{][^|]+[|][^|]+[|][^|]+[}])").ToList();
		matches.RemoveAll(match => match.Length == 0);
		List<string> spans = new List<string>();
		matches.ForEach(match => {
			List<string> combine = Regex.Split(match, @"(?=[{][^|]+[|][^|]+[|][^|]+[}])").ToList();
			spans = spans.Concat(combine).ToList();
		});

		FormattedString allContent = new FormattedString() { };

		foreach (string line in spans) {
			Match match = Regex.Match(line, @"[{][^|]+[|][^|]+[|][^|]+[}]");
			SpanWithLink span = new SpanWithLink(null, null);
			if (match.Success) {
				string lineCopy;
				lineCopy = line.Remove(0, 1);
				lineCopy = lineCopy.Remove(lineCopy.Length - 1, 1);

				string[] splitted = lineCopy.Split('|');

				span.Template = splitted[0];
				span.Title = splitted[1];
				span.Text = splitted[2];
				span.TextDecorations = TextDecorations.Underline;

				int countTemplateOccurences = 0;
				int countArticleOccurences = 0;
				using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
					countTemplateOccurences = connection.QuerySingle<int>("SELECT COUNT(*) FROM Templates WHERE TemplateName=@Template;", new { Template = splitted[0] });
					if (countTemplateOccurences > 0) {
						countArticleOccurences = connection.QuerySingle<int>(string.Format("SELECT COUNT(*) FROM \"{0}\" WHERE Title=@Title;", splitted[0]), new { Title = splitted[1] });
					}
				}
				if (countArticleOccurences > 0) {
					span.TextColor = Color.Parse("Blue");

					TapGestureRecognizer clickRecognizer = new TapGestureRecognizer() { };
					clickRecognizer.Tapped += ((s, e) => {
						if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
							(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as MainNavigation.TabBarShell)!.openNewTabArticle(splitted[1], splitted[0]);
						}
					});
					span.GestureRecognizers.Add(clickRecognizer);
				}
				else {
					span.TextColor = Color.Parse("Red");
				}
			}
			else {
				span.Text = line;
			}

			allContent.Spans.Add(span);
		}

		Label contentLabel = new Label() {
			LineBreakMode = LineBreakMode.WordWrap,
			Margin = 5
		};

		contentLabel.FormattedText = allContent;

		return contentLabel;
	}

	Editor editorCreator(string content, string column) {
		Editor editor = new Editor() {
			AutoSize = EditorAutoSizeOption.TextChanges,
			Margin = 5
		};
		editor.BindingContext = new ArticleContentBindingContext(this.Title, this.Template, column);
		(editor.BindingContext as ArticleContentBindingContext)!.Type = "TEKST";
		editor.SetBinding(Editor.TextProperty, "Value");
		editor.Text = content;

		return editor;
	}

	VerticalStackLayout showContentCreator(string type, string? content) {
		VerticalStackLayout showContentLayout = new VerticalStackLayout() {
			Margin = 5,
			ClassId = type
		};

		Element element;
		switch (type) {
			case "TEKST":
				if (content is not null) {
					element = contentLabelCreator(content);
				}
				else {
					element = contentLabelCreator("");
				}
				showContentLayout.Children.Add(element as Label);
				break;
			case "OBRAZ":
				if (content is not null) {
					element = new Images.ImageSingle(content);
				}
				else {
					element = new Images.ImageSingle(null);
				}
				showContentLayout.Children.Add(element as Images.ImageSingle);
				break;
			case "GALERIA":
				if (content is not null && content != string.Empty) {
					string[] contentsplit = content.Split(",");
					List<string> sources = contentsplit.ToList();
					element = new Images.ImageGallery(sources);
					showContentLayout.Children.Add(element as Images.ImageGallery);
				}
				else {
					element = new Images.ImageGallery(null);
					showContentLayout.Children.Add(element as Images.ImageGallery);
				}
				break;
			default: break;
		}

		return showContentLayout;
	}

	VerticalStackLayout editContentCreator(string type, string? content, string column) {
		VerticalStackLayout editContentLayout = new VerticalStackLayout() {
			Margin = 5,
			ClassId = type
		};

		Picker picker = new Picker() {
			Margin = 5,
		};
		picker.ItemsSource = this.dataTypes;
		picker.SelectedItem = type;
		picker.SelectedIndexChanged += typeChanged;

		editContentLayout.Children.Add(picker);

		Element element;
		switch (type) {
			case "TEKST":
				if (content is not null) {
					element = editorCreator(content, column);
				}
				else {
					element = editorCreator("", column);
				}
				editContentLayout.Children.Add(element as Editor);
				break;
			case "OBRAZ":
				if (content is not null) {
					element = new Images.ImageSingleWithUploading(content);
				}
				else {
					element = new Images.ImageSingleWithUploading(null);
				}
				element.BindingContext = new ArticleContentBindingContext(this.Title, this.Template, column);
				(element.BindingContext as ArticleContentBindingContext)!.Type = "OBRAZ";
				(element.BindingContext as ArticleContentBindingContext)!.Value = content;
				editContentLayout.Children.Add(element as Images.ImageSingleWithUploading);
				break;
			case "GALERIA":
				if (content is not null && content != string.Empty) {
					string[] contentsplit = content.Split(",");
					List<string> sources = contentsplit.ToList();
					element = new Images.ImageGalleryWithUploading(sources);
				}
				else {
					element = new Images.ImageGalleryWithUploading(null);
				}
				element.BindingContext = new ArticleContentBindingContext(this.Title, this.Template, column);
				(element.BindingContext as ArticleContentBindingContext)!.Type = "GALERIA";
				if (content is not null && content != string.Empty) {
					(element.BindingContext as ArticleContentBindingContext)!.Value = content;
				}
				else {
					(element.BindingContext as ArticleContentBindingContext)!.Value = null;
				}
				editContentLayout.Children.Add(element as Images.ImageGalleryWithUploading);
				break;
			default: break;
		}

		return editContentLayout;
	}

	void typeChanged(object? sender, EventArgs args) {
		ArticleContentBindingContext? pickerBindingContext = null;

		if (sender is not null) {
			if ((sender as Picker)!.Parent is not null) {
				if (((sender as Picker)!.Parent as VerticalStackLayout)!.Children[1] is not null) {
					if ((((sender as Picker)!.Parent as VerticalStackLayout)!.Children[1] as Element)!.BindingContext is not null) {
						pickerBindingContext = ((((sender as Picker)!.Parent as VerticalStackLayout)!.Children[1] as Element)!.BindingContext as ArticleContentBindingContext)!;
					}
				}
			}
		}

		if (pickerBindingContext is not null) {
			string column = pickerBindingContext.Column;

			if ((sender as Picker)!.SelectedItem is not null) {
				using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
					string content = connection.QuerySingle<string>(String.Format("SELECT {0} FROM {1} WHERE Title=@Title", column, this.Template), new { Title });
					if (content is not null) {
						string[] contentsplit = content.Split("|");

						if (contentsplit[0] != (sender as Picker)!.SelectedItem as string) {
							((sender as Picker)!.Parent as VerticalStackLayout)!.Children[1] = editContentCreator(((sender as Picker)!.SelectedItem as string)!, null, column).Children[1];
						}
						else {
							((sender as Picker)!.Parent as VerticalStackLayout)!.Children[1] = editContentCreator(((sender as Picker)!.SelectedItem as string)!, contentsplit[1], column).Children[1];
						}
					}
					else {
						((sender as Picker)!.Parent as VerticalStackLayout)!.Children[1] = editContentCreator(((sender as Picker)!.SelectedItem as string)!, null, column).Children[1];

					}
				}
				((((sender as Picker)!.Parent as VerticalStackLayout)!.Children[1] as Element)!.BindingContext as ArticleContentBindingContext)!.Type = (sender as Picker)!.SelectedItem as string;
				((sender as Picker)!.Parent as VerticalStackLayout).ClassId = (sender as Picker)!.SelectedItem as string;
			}
		}
	}

	void toEditMode() {
		int elementsCount = mainElement.Count;

		for (int i = 0; i < elementsCount; i++) {
			if ((mainElement.Children[i] as Element)!.ClassId != "TEKST" && (mainElement.Children[i] as Element)!.ClassId != "OBRAZ" && (mainElement.Children[i] as Element)!.ClassId != "GALERIA") {
				if ((mainElement.Children[i] as Element)!.ClassId == "buttonLayout") {
					((mainElement.Children[i] as HorizontalStackLayout)!.Children[1] as Button)!.IsVisible = true;
				}
				else if ((mainElement.Children[i] as Element)!.ClassId == "Title") {
					string elementContent = (mainElement.Children[i] as Label)!.Text;
					Editor editor = editorCreator(elementContent, "Title");
					editor.ClassId = "Title";
					mainElement.Children.RemoveAt(i);
					mainElement.Children.Insert(i, editor);
				}
				else if ((mainElement.Children[i] as Element)!.ClassId == "Categories") {
					(mainElement.Children[i] as Categorization.CategoryLabelList)!.changeVisibility();
				}
				continue;
			}
			else {
				string? elementContent = null;
				string? elementColumn = null;

				if (mainElement.Children[i - 1] is not null) {
					elementColumn = (mainElement.Children[i - 1] as Label)!.Text;
				}

				if ((mainElement.Children[i] as VerticalStackLayout)!.Children[0] is not null) {
					switch ((mainElement.Children[i] as Element)!.ClassId) {
						case "TEKST":
							elementContent = "";
							FormattedString labelFormattedString = ((mainElement.Children[i] as VerticalStackLayout)!.Children[0] as Label)!.FormattedText;
							foreach (SpanWithLink span in labelFormattedString.Spans) {
								if (span.Title is not null) {
									elementContent += ("{" + span.Template + "|" + span.Title + "|" + span.Text + "}");
								}
								else {
									elementContent += span.Text;
								}
							}
							break;
						case "OBRAZ":
							elementContent = ((mainElement.Children[i] as VerticalStackLayout)!.Children[0] as Images.ImageSingle)!.Path;
							break;
						case "GALERIA":
							if (((mainElement.Children[i] as VerticalStackLayout)!.Children[0] as Images.ImageGallery)!.sourcesForBrowser is not null) {
								elementContent = string.Join(",", ((mainElement.Children[i] as VerticalStackLayout)!.Children[0] as Images.ImageGallery)!.sourcesForBrowser);
							}
							else {
								elementContent = string.Empty;
							}
							break;
						default: break;
					}
				}

				if (elementContent is not null && elementColumn is not null) {
					string elementType = (mainElement.Children[i] as Element)!.ClassId;
					mainElement.Children.RemoveAt(i);
					mainElement.Children.Insert(i, editContentCreator(elementType, elementContent, elementColumn));
				}
			}
		}
	}

	async void toLookupMode() {
		int elementsCount = mainElement.Count;

		for (int i = 0; i < elementsCount; i++) {
			if ((mainElement.Children[i] as Element)!.ClassId != "TEKST" && (mainElement.Children[i] as Element)!.ClassId != "OBRAZ" && (mainElement.Children[i] as Element)!.ClassId != "GALERIA") {
				if ((mainElement.Children[i] as Element)!.ClassId == "buttonLayout") {
					((mainElement.Children[i] as HorizontalStackLayout)!.Children[1] as Button)!.IsVisible = false;
				}
				else if ((mainElement.Children[i] as Element)!.ClassId == "Title") {
					if (this.Title != (mainElement.Children[i] as Editor)!.Text) {
						int count = 0;
						using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
							count = connection.QuerySingle<int>(string.Format("SELECT COUNT(*) FROM \"{0}\" WHERE Title=@Title", this.Template), new { Title = (mainElement.Children[i] as Editor)!.Text });
						}
						if (count > 0) {
							await (Shell.Current.CurrentPage as DefaultTabPage).DisplayInformativePopup("Artyku³ o podanym tytule ju¿ istnieje w szablonie. Proszê podaæ inny tytu³.");
							return;
						}
						else {
							TableEditing.Categories.changeArticleName(this.Template, this.Title, (mainElement.Children[i] as Editor)!.Text);
							((mainElement.Children[i] as Editor)!.BindingContext as ArticleContentBindingContext)!.Update();
							this.Title = (mainElement.Children[i] as Editor)!.Text;
						}
					}
					string elementContent = (mainElement.Children[i] as Editor)!.Text;
					mainElement.Children.RemoveAt(i);
					mainElement.Children.Insert(i, titleLabelCreator(elementContent));
				}
				else if ((mainElement.Children[i] as Element)!.ClassId == "Categories") {
					(mainElement.Children[i] as Categorization.CategoryLabelList)!.changeVisibility();
				}
				continue;
			}
			else {
				string? elementContent = null;

				if ((mainElement.Children[i] as VerticalStackLayout)!.Children[1] is not null) {
					if (((mainElement.Children[i] as VerticalStackLayout)!.Children[1] as Element)!.BindingContext is not null) {
						switch ((mainElement.Children[i] as Element)!.ClassId) {
							case "TEKST":
								(((mainElement.Children[i] as VerticalStackLayout)!.Children[1] as Editor)!.BindingContext as ArticleContentBindingContext)!.Title = this.Title;
								(((mainElement.Children[i] as VerticalStackLayout)!.Children[1] as Editor)!.BindingContext as ArticleContentBindingContext)!.Update();
								if (((mainElement.Children[i] as VerticalStackLayout)!.Children[1] as Editor)!.Text is not null) {
									elementContent = ((mainElement.Children[i] as VerticalStackLayout)!.Children[1] as Editor)!.Text;
								}
								else {
									elementContent = "";
								}
								break;
							case "OBRAZ":
								if (((mainElement.Children[i] as VerticalStackLayout)!.Children[1] as Images.ImageSingleWithUploading) is not null) {
									(((mainElement.Children[i] as VerticalStackLayout)!.Children[1] as Images.ImageSingleWithUploading)!.BindingContext as ArticleContentBindingContext)!.Title = this.Title;
									(((mainElement.Children[i] as VerticalStackLayout)!.Children[1] as Images.ImageSingleWithUploading)!.BindingContext as ArticleContentBindingContext)!.Update();
									elementContent = (((mainElement.Children[i] as VerticalStackLayout)!.Children[1] as Images.ImageSingleWithUploading)!.BindingContext as ArticleContentBindingContext)!.Value;
								}
								break;
							case "GALERIA":
								if (((mainElement.Children[i] as VerticalStackLayout)!.Children[1] as Images.ImageGalleryWithUploading) is not null) {
									(((mainElement.Children[i] as VerticalStackLayout)!.Children[1] as Images.ImageGalleryWithUploading)!.BindingContext as ArticleContentBindingContext)!.Title = this.Title;
									(((mainElement.Children[i] as VerticalStackLayout)!.Children[1] as Images.ImageGalleryWithUploading)!.BindingContext as ArticleContentBindingContext)!.Update();
									elementContent = (((mainElement.Children[i] as VerticalStackLayout)!.Children[1] as Images.ImageGalleryWithUploading)!.BindingContext as ArticleContentBindingContext)!.Value;
								}
								break;
							default: break;
						}
					}
				}

				if (elementContent is not null) {
					string elementType = (mainElement.Children[i] as Element)!.ClassId;
					mainElement.Children.RemoveAt(i);
					mainElement.Children.Insert(i, showContentCreator(elementType, elementContent));
				}
				else {
					string elementType = (mainElement.Children[i] as Element)!.ClassId;
					mainElement.Children.RemoveAt(i);
					mainElement.Children.Insert(i, showContentCreator(elementType, null));
				}
			}
		}
	}
}