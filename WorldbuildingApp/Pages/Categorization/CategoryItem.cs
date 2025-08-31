using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorldbuildingApp.Pages.Categorization {
	public class CategoryItem {
		public required string Name { get; set; }
		public required Boolean Enabled { get; set; }

		public override bool Equals(object? obj) {
			CategoryItem? item = obj as CategoryItem;

			if (item == null) {
				return false;
			}

			if (this.Name.Equals(item.Name) && this.Enabled.Equals(item.Enabled)) {
				return true;
			}
			else {
				return false;
			}

		}

		public override int GetHashCode() {
			return (this.Name + this.Enabled.ToString()).GetHashCode();
		}
	}

}
