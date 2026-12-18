namespace FunSail.Client.Mobile;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var window = new Window(new MainPage())
		{
			Title = "FunSail"
		};

#if WINDOWS || MACCATALYST
		window.Width = 460;
		window.Height = 840;
		window.MinimumWidth = 380;
		window.MinimumHeight = 680;
#endif

		return window;
	}
}
