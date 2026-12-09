using Ahorro.ViewModels;

namespace Ahorro
{
	public partial class MainPage : ContentPage
	{
		public MainPage()
		{
			InitializeComponent();
			BindingContext = new AhorroViewModel();
		}
	}
}