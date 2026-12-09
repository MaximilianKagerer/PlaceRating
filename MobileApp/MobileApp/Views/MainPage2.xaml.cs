using MobileApp.ViewModels;

namespace MobileApp.Views;

public partial class MainPage2 : ContentPage
{
    public MainPage2(MainPage2ViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if(BindingContext is MainPage2ViewModel vm)
        {
            vm.ClearFields();
        }
    }
}


