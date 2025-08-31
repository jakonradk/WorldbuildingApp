using System.Data.SQLite;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Dapper;

namespace WorldbuildingApp.Pages.TableEditing {
    public static class Categories {
		public static void AddToCategory(string categoryName, string templateName, string title) {
			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				connection.Open();

				using (var transaction = connection.BeginTransaction()) {
					string? currentCategoryItemsPrimitive = connection.QuerySingleOrDefault<string>("SELECT CategoryItems FROM Categories WHERE CategoryName=@CategoryName;", new { CategoryName = categoryName });
					List<string> currentCategoryItems;
					if (currentCategoryItemsPrimitive is not null && currentCategoryItemsPrimitive != string.Empty) {
						currentCategoryItems = currentCategoryItemsPrimitive.Split(",").ToList();
						currentCategoryItems.Remove("Brak Kategorii");
					}
					else {
						currentCategoryItems = new List<string>();
					}
					if (!currentCategoryItems.Exists(key => key == templateName + "|" + title)) {
						currentCategoryItems.Add(templateName + "|" + title);
						string newCategoryItems = string.Join(",", currentCategoryItems);

						string? currentNoCategoryItemsPrimitive = connection.QuerySingleOrDefault<string>("SELECT CategoryItems FROM Categories WHERE CategoryName=\"Brak Kategorii\";", new { CategoryName = categoryName });
						List<string> currentNoCategoryItems;
						if (currentNoCategoryItemsPrimitive is not null && currentNoCategoryItemsPrimitive != string.Empty) {
							currentNoCategoryItems = currentNoCategoryItemsPrimitive.Split(",").ToList();
							if (currentNoCategoryItems.Exists(key => key == templateName + "|" + title)) {
								currentNoCategoryItems.Remove(templateName + "|" + title);
								string newNoCategoryItems = string.Join(",", currentNoCategoryItems);
								connection.ExecuteAsync("UPDATE Categories SET CategoryItems = @CategoryItems WHERE CategoryName=\"Brak Kategorii\";", new { CategoryItems = newNoCategoryItems });

							}
						}

						string? currentCategoriesOfArticlePrimitive = connection.QuerySingleOrDefault<string>(string.Format("SELECT Categories FROM \"{0}\" WHERE Title=@Title;", templateName), new { Title = title });
						List<string> currentCategoriesOfArticle;
						if (currentCategoriesOfArticlePrimitive is not null && currentCategoriesOfArticlePrimitive != string.Empty) {
							currentCategoriesOfArticle = currentCategoriesOfArticlePrimitive.Split(",").ToList();
							currentCategoriesOfArticle.Remove("Brak Kategorii");
						}
						else {
							currentCategoriesOfArticle = new List<string>();
						}
						currentCategoriesOfArticle.Add(categoryName);
						string newCategoriesOfArticle = string.Join(",", currentCategoriesOfArticle);

						connection.ExecuteAsync("UPDATE Categories SET CategoryItems = @CategoryItems WHERE CategoryName=@CategoryName;", new { CategoryItems = newCategoryItems, CategoryName = categoryName });
						connection.ExecuteAsync(string.Format("UPDATE \"{0}\" SET Categories = @Categories WHERE Title=@Title;", templateName), new { Categories = newCategoriesOfArticle, Title = title });
					}

					transaction.Commit();
				}
			}
		}

		public static void RemoveFromCategory(string categoryName, string templateName, string title) {
			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				connection.Open();

				using (var transaction = connection.BeginTransaction()) {
					List<string> currentCategoryItems = connection.QuerySingle<string>("SELECT CategoryItems FROM Categories WHERE CategoryName=@CategoryName;", new { CategoryName = categoryName }).Split(",").ToList();
					currentCategoryItems.Remove(templateName + "|" + title);
					string newCategoryItems = string.Join(",", currentCategoryItems);

					string currentCategoriesOfArticlePrimitive = connection.QuerySingle<string>(string.Format("SELECT Categories FROM \"{0}\" WHERE Title=@Title;", templateName), new { Title = title });
					List<string> currentCategoriesOfArticle;
					if (currentCategoriesOfArticlePrimitive is not null && currentCategoriesOfArticlePrimitive != string.Empty) {
						currentCategoriesOfArticle = currentCategoriesOfArticlePrimitive.Split(",").ToList();
					}
					else {
						currentCategoriesOfArticle = new List<string>();
					}
					currentCategoriesOfArticle.Remove(categoryName);
					if (currentCategoriesOfArticle.Count == 0) {
						currentCategoriesOfArticle.Add("Brak Kategorii");

						string currentNoCategoryItemsPrimitive = connection.QuerySingle<string>("SELECT CategoryItems FROM Categories WHERE CategoryName=\"Brak Kategorii\";", new { CategoryName = categoryName });
						List<string> currentNoCategoryItems;
						if (currentNoCategoryItemsPrimitive is not null && currentNoCategoryItemsPrimitive != string.Empty) {
							currentNoCategoryItems = currentNoCategoryItemsPrimitive.Split(",").ToList();
						}
						else {
							currentNoCategoryItems = new List<string>();
						}
						currentNoCategoryItems.Add(templateName + "|" + title);
						string newNoCategoryItems = string.Join(",", currentNoCategoryItems);

						connection.ExecuteAsync("UPDATE Categories SET CategoryItems = @CategoryItems WHERE CategoryName=\"Brak Kategorii\";", new { CategoryItems = newNoCategoryItems });
					}
					string newCategoriesOfArticle = string.Join(",", currentCategoriesOfArticle);

					connection.ExecuteAsync("UPDATE Categories SET CategoryItems = @CategoryItems WHERE CategoryName=@CategoryName;", new { CategoryItems = newCategoryItems, CategoryName = categoryName });
					connection.ExecuteAsync(string.Format("UPDATE \"{0}\" SET Categories = @Categories WHERE Title=@Title;", templateName), new { Categories = newCategoriesOfArticle, Title = title });

					transaction.Commit();
				}
			}
		}

		public static void RemoveFromAllCategories(string templateName, string title) {
			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				connection.Open();

				using (var transaction = connection.BeginTransaction()) {
					List<string> currentCategoriesOfArticle = connection.QuerySingle<string>(string.Format("SELECT Categories FROM \"{0}\" WHERE Title=@Title;", templateName), new { Title = title }).Split(",").ToList();
					if (currentCategoriesOfArticle.Count > 0) {
						foreach (string category in currentCategoriesOfArticle) {
							List<string> currentCategoryItems = connection.QuerySingle<string>("SELECT CategoryItems FROM Categories WHERE CategoryName=@CategoryName;", new { CategoryName = category }).Split(",").ToList();
							currentCategoryItems.Remove(templateName + "|" + title);
							string newCategoryItems = string.Join(",", currentCategoryItems);
							connection.ExecuteAsync("UPDATE Categories SET CategoryItems = @CategoryItems WHERE CategoryName=@CategoryName;", new { CategoryItems = newCategoryItems, CategoryName = category });
						}
					}

					transaction.Commit();
				}
			}
		}
		public static void AddCategory(string categoryName) {
			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				connection.ExecuteAsync("INSERT INTO Categories (CategoryName) VALUES (@CategoryName);", new { CategoryName = categoryName });
			}
		}

		public static void RemoveCategory(string categoryName) {
			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				string? currentCategoryItemsPrimitive = connection.QuerySingleOrDefault<string>("SELECT CategoryItems FROM Categories WHERE CategoryName=@CategoryName;", new { CategoryName = categoryName });
				List<string> currentCategoryItems;
				if (currentCategoryItemsPrimitive is not null && currentCategoryItemsPrimitive != string.Empty) {
					currentCategoryItems = currentCategoryItemsPrimitive.Split(",").ToList();
				}
				else {
					currentCategoryItems = new List<string>();
				}
				foreach (string item in currentCategoryItems) {
					string[] itemsplit = item.Split("|");
					Categories.RemoveFromCategory(categoryName, itemsplit[0], itemsplit[1]);
				}
				connection.ExecuteAsync("DELETE FROM Categories WHERE CategoryName=@CategoryName;", new { CategoryName = categoryName });
			}
		}

		public static void changeArticleName(string templateName, string articleName, string newArticleName) {
			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				connection.Open();

				using (var transaction = connection.BeginTransaction()) {
					List<string> categories = connection.Query<string>("SELECT CategoryName FROM Categories").ToList();

					foreach (string category in categories) {
						string? currentCategoryItemsPrimitive = connection.QuerySingleOrDefault<string>("SELECT CategoryItems FROM Categories WHERE CategoryName=@CategoryName;", new { CategoryName = category });
						List<string> currentCategoryItems;
						if (currentCategoryItemsPrimitive is not null && currentCategoryItemsPrimitive != string.Empty) {
							currentCategoryItems = currentCategoryItemsPrimitive.Split(",").ToList();
						}
						else {
							currentCategoryItems = new List<string>();
						}
						for (int i = 0; i < currentCategoryItems.Count; i++) {
							if (currentCategoryItems[i] == templateName + '|' + articleName) {
								currentCategoryItems[i] = templateName + '|' + newArticleName;
							}
						}
						string newCategoryItems = string.Join(",", currentCategoryItems);
						connection.ExecuteAsync("UPDATE Categories SET CategoryItems = @CategoryItems WHERE CategoryName=@CategoryName;", new { CategoryItems = newCategoryItems, CategoryName = category });
					}

					transaction.Commit();
				}
			}
		}

		public static void changeTemplateName(string templateName, string newTemplateName) {
			using (SQLiteConnection connection = new SQLiteConnection(DatabaseMetadata.connectionString)) {
				connection.Open();

				using (var transaction = connection.BeginTransaction()) {
					List<string> categories = connection.Query<string>("SELECT CategoryName FROM Categories").ToList();

					foreach (string category in categories) {
						string? currentCategoryItemsPrimitive = connection.QuerySingleOrDefault<string>("SELECT CategoryItems FROM Categories WHERE CategoryName=@CategoryName;", new { CategoryName = category });
						List<string> currentCategoryItems;
						if (currentCategoryItemsPrimitive is not null && currentCategoryItemsPrimitive != string.Empty) {
							currentCategoryItems = currentCategoryItemsPrimitive.Split(",").ToList();
						}
						else {
							currentCategoryItems = new List<string>();
						}
						for (int i = 0; i < currentCategoryItems.Count; i++) {
							string[] itemsplit = currentCategoryItems[i].Split("|");
							if (itemsplit[0] == templateName) {
								currentCategoryItems[i] = newTemplateName + '|' + itemsplit[1];
							}
						}
						string newCategoryItems = string.Join(",", currentCategoryItems);
						connection.ExecuteAsync("UPDATE Categories SET CategoryItems = @CategoryItems WHERE CategoryName=@CategoryName;", new { CategoryItems = newCategoryItems, CategoryName = category });
					}

					transaction.Commit();
				}
			}
		}
	}
}
