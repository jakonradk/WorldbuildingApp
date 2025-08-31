using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.ConstrainedExecution;

namespace WorldbuildingApp.Pages.Images;

public partial class ImageGallery : ContentView {
	int currentCount = 0;
	ObservableCollection<ImageGalleryItem> sources = new ObservableCollection<ImageGalleryItem>();
	public List<string>? sourcesForBrowser;
	public ImageGallery(List<string>? images) {
		InitializeComponent();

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
}