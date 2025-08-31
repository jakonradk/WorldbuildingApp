using System.Data.SQLite;
using Dapper;

namespace WorldbuildingApp.Pages.TableEditing {
	public static class Table {
		public static void AddTableColumn(string table, string columnName) {
			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				connection.ExecuteAsync(string.Format("ALTER TABLE {0} ADD \"{1}\" {2};", table, columnName, "TEXT"));
			}
		}

		public static void RemoveTableColumn(string table, string columnName) {
			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				connection.ExecuteAsync(string.Format("ALTER TABLE {0} DROP COLUMN \"{1}\";", table, columnName));
			}
		}

		public static void UpdateTableColumn(string table, string oldColumnName, string newColumnName) {
			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				connection.ExecuteAsync(string.Format("ALTER TABLE {0} RENAME COLUMN \"{1}\" TO \"{2}\";", table, oldColumnName, newColumnName));
			}
		}
	}
}
