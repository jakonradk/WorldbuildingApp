using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace WorldbuildingApp.Pages.Images;

public partial class UploadedImagePicker : ContentPage {
	public string? imgPath { get; set; }
	public UploadedImagePicker() {
		InitializeComponent();

		Shell.SetNavBarIsVisible(this, false);

		Button exit = new Button() {
			Text = "X",
			Margin = 5,
			HorizontalOptions = LayoutOptions.End
		};
		exit.Clicked += goExit;

		MainElement.Children.Insert(0, exit);

		string[] images = Directory.GetFiles(Path.Combine(FileSystem.AppDataDirectory, "Images"));

		foreach (string image in images) {
			Border border = new Border() {
				Stroke = Color.Parse("Black"),
				StrokeThickness = 5,
			};

			Image single = new Image() {
				Source = ImageSource.FromFile(image),
				Aspect = Aspect.Fill,
				WidthRequest = 150,
				HeightRequest = 150
			};

			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			tapGestureRecognizer.Tapped += (sender, args) => {
				string? imagePath = (sender as Image)!.Source.ToString();
				if (imagePath is not null) {
					this.imgPath = imagePath.Substring(6);
				}

				Navigation.PopModalAsync();
			};
			single.GestureRecognizers.Add(tapGestureRecognizer);
			border.Content = single;

			ImageLayout.Children.Add(border);
		}
	}
	async void goExit(object? sender, EventArgs args) {
		await Navigation.PopModalAsync();
	}
}