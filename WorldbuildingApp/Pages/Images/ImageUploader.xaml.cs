using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using System.Data.SQLite;

namespace WorldbuildingApp.Pages.Images;

public partial class ImageUploader : ContentPage {
	FileResult? photo;
	public ImageUploader(FileResult photo) {
		InitializeComponent();

		Shell.SetNavBarIsVisible(this, false);

		this.photo = photo;

		Button exit = new Button() {
			Text = "X",
			Margin = 5,
			HorizontalOptions = LayoutOptions.End
		};
		exit.Clicked += goExit;

		MainElement.Children.Add(exit);

		MainElement.Children.Add(createLabelSection("Nazwa pliku"));
		MainElement.Children.Add(createEntry(Path.GetFileNameWithoutExtension(photo.FileName)));

		Button save = new Button() {
			Text = "Dodaj obraz",
			Margin = 5
		};
		save.Clicked += SaveImage;

		MainElement.Children.Add(save);
	}

	async void SaveImage(object? sender, EventArgs args) {
		if (this.photo != null) {
			string localFilePath = Path.Combine(FileSystem.AppDataDirectory, "Images", (MainElement.Children[2] as Entry).Text + Path.GetExtension(this.photo.FileName));

			if (File.Exists(localFilePath)) {
				await DisplayInformativePopup("Obraz o podanej nazwie ju¿ istnieje. Proszê podaæ inn¹ nazwê.");
				return;
			}
			else {
				using Stream sourceStream = await this.photo.OpenReadAsync();
				using FileStream localFileStream = File.OpenWrite(localFilePath);

				await sourceStream.CopyToAsync(localFileStream);
			}
		}

		await Navigation.PopModalAsync();
	}

	Entry createEntry(string property) {
		Entry entry = new Entry() {
			ClassId = "entry",
			Margin = 5
		};
		entry.Text = property;

		return entry;
	}

	Label createLabelSection(string content) {
		Label labelSection = new Label() {
			ClassId = "labelSection",
			Text = content,
			Margin = 5,
			FontSize = 20,
			FontAttributes = FontAttributes.Bold
		};

		return labelSection;
	}

	async void goExit(object? sender, EventArgs args) {
		await Navigation.PopModalAsync();
	}

	public async Task DisplayInformativePopup(string information) {
		var popup = new Alerts.InformativeAlert(information, "OK");

		await this.ShowPopupAsync(popup, PopupOptions.Empty, CancellationToken.None);
	}
}