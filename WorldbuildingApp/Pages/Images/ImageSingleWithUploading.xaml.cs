using Microsoft.Maui;

namespace WorldbuildingApp.Pages.Images;

public partial class ImageSingleWithUploading : ContentView {
	public ImageSingleWithUploading(string? photoPath) {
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

		mainElement.Add(uploadImage);
		mainElement.Add(pickImage);

		mainElement.Add(new ImageSingle(photoPath));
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
			if (mainElement.Children[2] is not null && mainElement.BindingContext is not null && (sender as UploadedImagePicker)!.imgPath is not null) {
				((mainElement.Children[2] as ImageSingle)!.mainElement.Children[0] as Image)!.Source = ImageSource.FromFile((sender as UploadedImagePicker)!.imgPath);

				(mainElement.BindingContext as Articles.ArticleContentBindingContext)!.Value = (sender as UploadedImagePicker)!.imgPath;
			}
		};

		await Navigation.PushModalAsync(uip);
	}
}