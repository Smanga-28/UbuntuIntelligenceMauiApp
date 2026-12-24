using Ubuntu_Intelli_Compass.ViewModels;

namespace Ubuntu_Intelli_Compass.Views;

public partial class DashboardPage : ContentPage
{
    private readonly DashboardViewModel _dashboardViewModel;

    public DashboardPage(DashboardViewModel dashboardViewModel)
    {
        InitializeComponent();
        _dashboardViewModel = dashboardViewModel;
        BindingContext = dashboardViewModel;
    }

    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _dashboardViewModel.LoadCommand.ExecuteAsync(null);
    }
}