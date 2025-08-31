namespace WorldbuildingApp.Pages.MainNavigation {
	public class CollectionList : List<CollectionItem> {
		public string Name { get; set; }

		public CollectionList(string name, List<CollectionItem> items) : base(items) {
			this.Name = name;
		}
	}
}
