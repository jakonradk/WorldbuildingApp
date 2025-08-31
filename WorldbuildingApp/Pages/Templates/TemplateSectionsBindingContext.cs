using System.Data.SQLite;
using Dapper;

namespace WorldbuildingApp.Pages.Templates {
	public class TemplateSectionsBindingContext {
		public string templateName;
		string columnName;
		public string? Value { get; set; }

		public TemplateSectionsBindingContext(string template, string column) {
			this.templateName = template;
			this.columnName = column;
		}

		public void Update() {
			if (this.Value is not null) {
				int columnExistenceCheck = 0;

				using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
					columnExistenceCheck = connection.QuerySingle<int>("SELECT COUNT(*) FROM pragma_table_info(@Template) WHERE name=@Column;", new { Template = templateName, Column = columnName });
				}
				
				if (columnExistenceCheck == 1 && this.columnName != this.Value) {
					TableEditing.Table.UpdateTableColumn(this.templateName, this.columnName, this.Value);
				}
				else if (columnExistenceCheck == 0 && this.columnName == this.Value) {
					TableEditing.Table.AddTableColumn(this.templateName, this.columnName);
				}
				else if (columnExistenceCheck == 0 && this.columnName != this.Value) {
					TableEditing.Table.AddTableColumn(this.templateName, this.Value);
				}

				this.columnName = this.Value;
			}
		}

		public void Delete() {
			int columnExistenceCheck = 0;

			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				columnExistenceCheck = connection.QuerySingle<int>("SELECT COUNT(*) FROM pragma_table_info(@Template) WHERE name=@Column;", new { Template = templateName, Column = columnName });
			}

			if (columnExistenceCheck == 1) {
				TableEditing.Table.RemoveTableColumn(this.templateName, this.columnName);
			}
		}
	}
}
