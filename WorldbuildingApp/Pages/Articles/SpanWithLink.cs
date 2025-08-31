using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorldbuildingApp.Pages.Articles {
	public class SpanWithLink : Span {
		public string? Title { get; set; }
		public string? Template { get; set; }
		public SpanWithLink(string? title, string? template) : base() {
			this.Title = title;
			this.Template = template;
		}
	}
}
