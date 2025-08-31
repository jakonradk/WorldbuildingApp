using Dapper;
using System.Data.SQLite;

namespace WorldbuildingApp.Pages.TableEditing {
	public static class Template {
		public static void createTemplate(string templateName, List<string> columns) {
			string createString = string.Format("CREATE TABLE \"{0}\" (\"ID\" INTEGER NOT NULL UNIQUE,", templateName);
			createString += string.Format("\"{0}\" TEXT NOT NULL UNIQUE, ", "Title");
			createString += string.Format("\"{0}\" TEXT, ", "Categories");

			foreach (string column in columns) {
				createString += string.Format("\"{0}\" TEXT, ", column);
			}
			createString += "PRIMARY KEY(\"ID\" AUTOINCREMENT));";

			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				connection.ExecuteAsync(createString);

				connection.ExecuteAsync(string.Format("INSERT INTO Templates (\"TemplateName\") VALUES (\"{0}\");", templateName));
			}
		}

		public static void deleteTemplate(string templateName) {
			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				connection.ExecuteAsync(string.Format("DROP TABLE \"{0}\";", templateName));

				connection.ExecuteAsync(string.Format("DELETE FROM Templates WHERE TemplateName='{0}';", templateName));
			}
		}

		public static void renameTemplate(string oldTemplateName, string newTemplateName) {
			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				connection.ExecuteAsync(string.Format("ALTER TABLE \"{0}\" RENAME TO \"{1}\";", oldTemplateName, newTemplateName));

				connection.ExecuteAsync("UPDATE Templates SET TemplateName=@NewTemplateName WHERE TemplateName=@OldTemplateName;", new { OldTemplateName = oldTemplateName, NewTemplateName = newTemplateName });
			}
		}
	}
}
