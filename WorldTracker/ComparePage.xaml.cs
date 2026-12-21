using WorldTracker.Models;
using WorldTracker.Services;

namespace WorldTracker;

	public partial class ComparePage : ContentPage
	{
		public ComparePage()
		{
        InitializeComponent();
    }

    protected override void OnAppearing()
	{ 
		base.OnAppearing();

		Country? a = CompareState.First;
		Country? b = CompareState.Second;

		if(a == null || b == null)
		{
			ResultLabel.Text = "Pick two countries to compare.";
			return;
		}

		string biggerPopulation = a.Population >= b.Population ? a.Name.Common : b.Name.Common;
		string biggerArea = a.Area >= b.Area ? a.Name.Common : b.Name.Common;

        ResultLabel.Text = $"{biggerPopulation} has the larger population. {biggerArea} has the larger area.";
    }

    //Start fresh next time
    protected override void OnDisappearing()
    {
		base.OnDisappearing();
		CompareState.Clear();
    }
}
