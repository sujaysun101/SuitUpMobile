using SuitUpMobile.Views;

namespace SuitUpMobile;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(JobDetailsPage), typeof(JobDetailsPage));
		Routing.RegisterRoute(nameof(TailorPage), typeof(TailorPage));
		Routing.RegisterRoute(nameof(DonePage), typeof(DonePage));
	}
}
