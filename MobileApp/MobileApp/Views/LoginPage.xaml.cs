using MobileApp.ViewModels;

namespace MobileApp.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage(LoginViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();

		if(BindingContext is LoginViewModel vm)
		{
			vm.ClearFields();
		}
    }
}
