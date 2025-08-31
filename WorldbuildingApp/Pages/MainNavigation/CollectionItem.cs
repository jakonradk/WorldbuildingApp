namespace WorldbuildingApp.Pages.MainNavigation {
	public class CollectionItem {
		public required string Title { get; set; }
		public required string Template { get; set; }

		public override bool Equals(object? obj) {
			CollectionItem? item = obj as CollectionItem;

			if (item == null) {
				return false;
			}

			return (this.Title.Equals(item.Title) && this.Template.Equals(item.Template));
		}

		public override int GetHashCode() {
			return (this.Title + this.Template).GetHashCode();
		}

	}
}
