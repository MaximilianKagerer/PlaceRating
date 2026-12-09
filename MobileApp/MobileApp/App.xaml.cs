namespace MobileApp;
using MobileApp.Views;

public partial class App : Application
{
	public App(LoginPage loginPage)
	{
		InitializeComponent();
		MainPage = new NavigationPage(loginPage);
	}
}

