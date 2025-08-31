using Dapper;
using System.Data.SQLite;
using System.Diagnostics;

namespace WorldbuildingApp {
    public partial class MainPage : ContentPage {
        public MainPage() {
            InitializeComponent();

			Shell.SetNavBarIsVisible(this, false);
		}

        private void StartMain(object? sender, EventArgs e) {
            Pages.MainNavigation.TabBarShell tbs = new Pages.MainNavigation.TabBarShell();
            App.Current!.Windows[0].Page = tbs;
        }
    }
}
