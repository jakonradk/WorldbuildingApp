using static System.Net.Mime.MediaTypeNames;

namespace WorldbuildingApp.Pages.Categorization;

public partial class CategoryLabelElement : ContentView {
	public static readonly BindableProperty CategoryNameProperty = BindableProperty.Create(nameof(CategoryName), typeof(string), typeof(CategoryLabelElement), string.Empty);

	public string CategoryName {
		get => (string)GetValue(CategoryNameProperty);
		set => SetValue(CategoryNameProperty, value);
	}
	public CategoryLabelElement() {
		InitializeComponent();

		TapGestureRecognizer clickRecognizer = new TapGestureRecognizer() { };
		clickRecognizer.Tapped += moveToCategoryPage;

		Span properLink = new Span() {
			TextColor = Color.Parse("Blue"),
			TextDecorations = TextDecorations.Underline
		};
		properLink.GestureRecognizers.Add(clickRecognizer);

		properLink.BindingContext = this;
		properLink.SetBinding(Span.TextProperty, new Binding(nameof(CategoryName), source: this));

		FormattedString categoryLink = new FormattedString() { };
		categoryLink.Spans.Add(properLink);

		categoryText.FormattedText = categoryLink;
	}

	void moveToCategoryPage(object? sender, TappedEventArgs args) {
		if (Shell.Current.CurrentPage.Parent.Parent.Parent.Parent is not null) {
			(Shell.Current.CurrentPage.Parent.Parent.Parent.Parent as MainNavigation.TabBarShell)!.openNewTabCategoryList(this.CategoryName);
		}
	}
}