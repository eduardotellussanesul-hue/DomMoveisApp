using DomMoveisApp.Presentation.ViewModels;

namespace DomMoveisApp.Presentation.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage(LoginViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

}