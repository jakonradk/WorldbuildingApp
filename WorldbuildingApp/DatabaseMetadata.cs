using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorldbuildingApp {
	public static class DatabaseMetadata {
		public static string databaseName = "worldbuilding_data.sqlite";
		public static string databasePath = Path.Combine(FileSystem.AppDataDirectory, databaseName);

		public static string connectionString = String.Format("Data Source={0};Version=3;", databasePath);
	}
}
