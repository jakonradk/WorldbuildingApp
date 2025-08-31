using WorldbuildingApp.Pages.TableEditing;

namespace WorldbuildingApp
{
    public partial class App : Application
    {
        public App() {
            FirstCreate.createTableTemplates();
            FirstCreate.createTableCategories();
            FirstCreate.createImageFolder();

            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState) {
            return new Window(new AppShell());
        }
    }
}