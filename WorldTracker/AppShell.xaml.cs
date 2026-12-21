namespace WorldTracker
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("detail", typeof(CountryDetailPage));
            Routing.RegisterRoute("compare", typeof(ComparePage));
        }
    }
}
