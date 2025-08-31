namespace WorldbuildingApp.Pages.Images;

public partial class ImageGalleryBrowser : ContentPage {
	int currentPosition;
	int imageCount;
	List<string> images;
	ImageSingle? currentImage = null;
	public ImageGalleryBrowser(List<string> images, int initialPosition) {
		InitializeComponent();

		this.images = images;
		this.currentPosition = initialPosition;
		this.imageCount = images.Count;

		Button exit = new Button() {
			Text = "X",
			Margin = 5,
			HorizontalOptions = LayoutOptions.End
		};
		exit.Clicked += goExit;

		MainElement.Children.Add(exit);

		HorizontalStackLayout browser = new HorizontalStackLayout() {
			Margin = 20
		};

		Button back = new Button() {
			Text = "<",
			Margin = 5
		};
		back.Clicked += goBack;

		Button forward = new Button() {
			Text = ">",
			Margin = 5
		};
		forward.Clicked += goForward;

		this.currentImage = new ImageSingle(images[initialPosition]);

		MainElement.Children.Add(back);
		MainElement.Children.Add(this.currentImage);
		MainElement.Children.Add(forward);
	}

	async void goExit(object? sender, EventArgs args) {
		await Navigation.PopModalAsync();
	}

	void goBack(object? sender, EventArgs args) {
		if (this.currentPosition > 0) {
			this.currentImage = new ImageSingle(this.images[this.currentPosition - 1]);
			MainElement.Children[2] = this.currentImage;
			this.currentPosition -= 1;
		}
	}

	void goForward(object? sender, EventArgs args) {
		if (this.currentPosition < this.imageCount - 1) {
			this.currentImage = new ImageSingle(this.images[this.currentPosition + 1]);
			MainElement.Children[2] = this.currentImage;
			this.currentPosition += 1;
		}
	}
}