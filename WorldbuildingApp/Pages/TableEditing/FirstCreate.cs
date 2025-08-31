using System.Data.SQLite;
using Dapper;

namespace WorldbuildingApp.Pages.TableEditing {
	public static class FirstCreate {
		public static void createTableTemplates() {
			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				connection.ExecuteAsync("CREATE TABLE IF NOT EXISTS \"Templates\" (\"ID\" INTEGER NOT NULL UNIQUE, \"TemplateName\" TEXT NOT NULL UNIQUE, PRIMARY KEY(\"ID\" AUTOINCREMENT));");
			}
		}

		public static void createTableCategories() {
			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				connection.Open();

				using (var transaction = connection.BeginTransaction()) {
					connection.ExecuteAsync("CREATE TABLE IF NOT EXISTS \"Categories\" (\"ID\" INTEGER NOT NULL UNIQUE, \"CategoryName\" TEXT NOT NULL UNIQUE, \"CategoryItems\" TEXT, PRIMARY KEY(\"ID\" AUTOINCREMENT));");
					connection.ExecuteAsync("INSERT OR IGNORE INTO Categories (CategoryName) VALUES(\"Brak Kategorii\");");

					transaction.Commit();
				}
			}
		}

		public static void createImageFolder() {
			Directory.CreateDirectory(Path.Combine(FileSystem.AppDataDirectory, "Images"));
		}
	}
}
