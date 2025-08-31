using System.Data.SQLite;
using System.Diagnostics;
using Dapper;

namespace WorldbuildingApp.Pages.Articles {
	public class ArticleContentBindingContext {
		public string Title;
		string Template;
		public string Column;

		public string? Value {  get; set; }
		public string? Type { get; set; }

		public ArticleContentBindingContext(string title, string template, string column) {
			this.Title = title;
			this.Template = template;
			this.Column = column;
		}

		public void Update() {
			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				string? content = null;
				if (this.Column == "Title") {
					content = this.Value;
				}
				else {
					content = this.Type + "|" + this.Value;
				}
				
				connection.ExecuteAsync(string.Format("UPDATE '{0}' SET '{1}'=@Value WHERE Title=@Title;", this.Template, this.Column), new { Value = content, Title });
			}
		}
	}
}
