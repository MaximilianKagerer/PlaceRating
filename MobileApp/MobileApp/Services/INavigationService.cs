using System;
namespace MobileApp.Services
{
	public interface INavigationService
	{
        Task NavigateToPageAsync(string page);
        Task GoBackAsync();
    }
}

