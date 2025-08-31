using System.Collections.ObjectModel;

namespace WorldbuildingApp.Pages.Images;

public partial class ImageGalleryWithUploading : ContentView {
	int currentCount = 0;
	ObservableCollection<ImageGalleryItem> sources = new ObservableCollection<ImageGalleryItem>();
	List<string>? sourcesForBrowser;

	public ImageGalleryWithUploading(List<string>? images) {
		InitializeComponent();

		Button uploadImage = new Button() {
			ClassId = "Button",
			Text = "Przeœlij nowy obraz",
			Margin = 5,
		};
		uploadImage.Clicked += imageUploader;

		Button pickImage = new Button() {
			ClassId = "Button",
			Text = "Wybierz spoœród przes³anych obrazów",
			Margin = 5,
		};
		pickImage.Clicked += imagePicker;

		mainElement.Insert(0, uploadImage);
		mainElement.Insert(1, pickImage);

		if (images is not null) {
			this.sourcesForBrowser = images;
			foreach (string image in images) {
				int cur = this.currentCount;
				this.sources.Add(new ImageGalleryItem(image, cur));
				this.currentCount++;
			}
		}

		gallery.ItemsSource = this.sources;
	}

	void pictureChosen(object? sender, EventArgs args) {
		int cur = Int32.Parse((((sender as Border)!.Parent as VerticalStackLayout)!.Children[1] as Label)!.Text);

		if (this.sourcesForBrowser is not null) {
			Navigation.PushModalAsync(new ImageGalleryBrowser(this.sourcesForBrowser, cur));
		}
	}

	async void imageUploader(object? sender, EventArgs args) {
		FileResult? photo = await MediaPicker.Default.PickPhotoAsync();

		if (photo is not null) {
			await Navigation.PushModalAsync(new ImageUploader(photo));
		}
	}

	async void imagePicker(object? sender, EventArgs args) {
		UploadedImagePicker uip = new UploadedImagePicker();
		uip.Disappearing += (sender, args) => {
			if (mainElement.BindingContext is not null && (sender as UploadedImagePicker)!.imgPath is not null) {
				this.sources.Add(new ImageGalleryItem((sender as UploadedImagePicker)!.imgPath, this.currentCount));

				List<string> currentValue = new List<string>();
				if ((mainElement.BindingContext as Articles.ArticleContentBindingContext)!.Value is not null) {
					currentValue = (mainElement.BindingContext as Articles.ArticleContentBindingContext)!.Value.Split(",").ToList();
				}
				currentValue.Add((sender as UploadedImagePicker)!.imgPath);

				(mainElement.BindingContext as Articles.ArticleContentBindingContext)!.Value = string.Join(",", currentValue);
			}
		};

		await Navigation.PushModalAsync(uip);
	}

	void deleteImage(object? sender, EventArgs args) {
		string sourcePathImg = (((sender as Button).Parent as AbsoluteLayout).Children[0] as Image).Source.ToString().Substring(6);
		int currentCountImg = Int32.Parse((((((sender as Button).Parent as AbsoluteLayout).Parent as Border).Parent as VerticalStackLayout).Children[1] as Label).Text);

		this.sources.Remove(new ImageGalleryItem(sourcePathImg, currentCountImg));

		this.currentCount = 0;
		this.sourcesForBrowser.Clear();
		foreach (ImageGalleryItem item in this.sources) {
			this.sourcesForBrowser.Add(item.SourcePath);
		}

		this.sources.Clear();
		foreach (string item in this.sourcesForBrowser) {
			int cur = this.currentCount;
			this.sources.Add(new ImageGalleryItem(item, cur));
			this.currentCount++;
		}

		(mainElement.BindingContext as Articles.ArticleContentBindingContext)!.Value = string.Join(",", this.sourcesForBrowser);
	}
}