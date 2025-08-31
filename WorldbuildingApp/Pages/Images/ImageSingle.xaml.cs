namespace WorldbuildingApp.Pages.Images;

public partial class ImageSingle : ContentView {
	public string? Path;
	public ImageSingle(string? photoPath) {
		InitializeComponent();

		if (photoPath is not null) {
			this.Path = photoPath;

			Image image = new Image() {
				ClassId = "image",
				Source = ImageSource.FromFile(photoPath),
				Aspect = Aspect.AspectFit,
				MaximumHeightRequest = 700,
				MaximumWidthRequest = 700
			};

			mainElement.Add(image);
		}
		else {
			Image image = new Image() {
				ClassId = "image",
				Aspect = Aspect.AspectFit,
				MaximumHeightRequest = 700,
				MaximumWidthRequest = 700
			};

			mainElement.Add(image);
		}
	}
}