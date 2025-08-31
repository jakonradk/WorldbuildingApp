using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorldbuildingApp.Pages.Images {
	public class ImageGalleryItem {
		public string SourcePath { get; set; }
		public int CurrentCount { get; set; }
		public ImageGalleryItem(string sourcePath, int currentCount) {
			this.SourcePath = sourcePath;
			this.CurrentCount = currentCount;
		}

		public override bool Equals(object? obj) {
			ImageGalleryItem? item = obj as ImageGalleryItem;

			if (item == null) {
				return false;
			}

			if (this.SourcePath.Equals(item.SourcePath) && this.CurrentCount.Equals(item.CurrentCount)) {
				return true;
			}
			else {
				return false;
			}

		}

		public override int GetHashCode() {
			return (this.SourcePath + this.CurrentCount.ToString()).GetHashCode();
		}
	}
}
