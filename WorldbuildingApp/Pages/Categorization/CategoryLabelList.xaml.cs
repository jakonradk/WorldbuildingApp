using System.Collections.ObjectModel;
using System.Diagnostics;

namespace WorldbuildingApp.Pages.Categorization;

public partial class CategoryLabelList : ContentView {
	ObservableCollection<string> observableCategories;
	string Title;
	string templateName;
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

	public CategoryLabelList(string title, string template, List<string>? categories) {
		InitializeComponent();

		this.Title = title;
		this.templateName = template;

		if (categories is not null) {
			this.observableCategories = new ObservableCollection<string>(categories);
		}
		else {
			this.observableCategories = new ObservableCollection<string>();
		}
		listAll.BindingContext = this.observableCategories;
		listAll.SetBinding(CollectionView.ItemsSourceProperty, static (ObservableCollection<string> observable) => observable);
	}

	async void addToCategory(object? sender, EventArgs args) {
		CategoryPickerModal categoryPicker = new CategoryPickerModal();

		categoryPicker.Disappearing += (sender, args) => {
			if (categoryPicker.selectedCategory is not null && categoryPicker.hasChosen is true) {
				string categoryName = categoryPicker.selectedCategory;
				if (!this.observableCategories.Contains(categoryName)) {
					TableEditing.Categories.AddToCategory(categoryName, this.templateName, this.Title);

					this.observableCategories.Add(categoryName);
				}
			}
		};

		await Navigation.PushModalAsync(categoryPicker);

	}

	void removeFromCategory(object? sender, EventArgs args) {
		string categoryName = (((sender as Button).Parent as HorizontalStackLayout).Children[0] as CategoryLabelElement).CategoryName;
		TableEditing.Categories.RemoveFromCategory(categoryName, this.templateName, this.Title);

		this.observableCategories.Remove(categoryName);
	}

	public void changeVisibility() {
		this.isVisible = !(this.isVisible);
	}
}