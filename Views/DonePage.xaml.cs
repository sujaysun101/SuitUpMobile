using SuitUpMobile.Services;

namespace SuitUpMobile.Views;

public partial class DonePage : ContentPage
{
	private readonly TailorSession _session;
	private bool _draftReviewed;

	public DonePage(TailorSession session)
	{
		InitializeComponent();
		_session = session;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		var job = _session.CurrentJob;
		if (job is null) return;

		BeforeRing.Percent = job.FitScore;
		AfterRing.Percent = _session.ImprovedScore;
		EditsAppliedLabel.Text = $"{_session.AcceptedEdits.Count} AI edits applied";
		FileLabel.Text = job.TailoredFileName;
	}

	private async void OnBackTapped(object? sender, EventArgs e) =>
		await Shell.Current.GoToAsync("..");

	private async void OnOpenDocsTapped(object? sender, EventArgs e)
	{
		string resume = _session.BuildTailoredResumeText();
		bool copy = await DisplayAlert("Your tailored resume", resume,
			"Copy resume text", "Open a new Google Doc");

		if (copy)
		{
			await Clipboard.Default.SetTextAsync(resume);
			await DisplayAlert("Copied", "Resume text copied. Paste it wherever you need it.", "OK");
		}
		else
		{
			await Launcher.Default.OpenAsync(new Uri("https://docs.google.com/document/create"));
		}
	}

	private async void OnAutofillTapped(object? sender, EventArgs e)
	{
		var job = _session.CurrentJob;
		if (job is null) return;

		if (!_draftReviewed)
		{
			string draft =
				$"Name: Sujay Sundar{Environment.NewLine}" +
				$"Application: {job.Title}, {job.Company}{Environment.NewLine}" +
				$"Resume: {job.TailoredFileName} (tailored, fit {_session.ImprovedScore}%)";

			bool review = await DisplayAlert("Application draft", draft,
				"Mark draft as reviewed", "Close");
			if (review)
			{
				_draftReviewed = true;
				AutofillButton.Text = "Review application draft";
			}
		}
		else
		{
			await DisplayAlert("Application draft",
				"Reviewed. This draft is ready to paste into the application form.", "OK");
		}
	}

	private async void OnKeepExploringTapped(object? sender, EventArgs e) =>
		await Shell.Current.GoToAsync("//HomePage");
}
