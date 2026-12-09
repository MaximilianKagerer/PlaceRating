using System;
namespace MobileApp.Services
{
	public interface IUserDialogService
	{
        Task ShowUserMessage(string title, string message);
        Task<bool> AskUserMessage(string title, string message);
    }
}

