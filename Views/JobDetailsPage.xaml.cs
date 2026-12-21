using SuitUpMobile.Models;
using SuitUpMobile.Services;

namespace SuitUpMobile.Views;

[QueryProperty(nameof(JobId), "JobId")]
public partial class JobDetailsPage : ContentPage
{
	private readonly JobService _jobs;
	private readonly TailorSession _session;
	private JobPosting? _job;

	public string JobId
	{
		set => LoadJob(value);
	}

	public JobDetailsPage(JobService jobs, TailorSession session)
	{
		InitializeComponent();
		_jobs = jobs;
		_session = session;
	}

	private void LoadJob(string id)
	{
		_job = _jobs.GetJob(id);
		if (_job is null) return;

		TitleLabel.Text = _job.Title;
		CompanyLabel.Text = _job.Company;
		MetaLabel.Text = string.Join(" · ",
			new[] { _job.Location, _job.Pay, _job.WorkMode }.Where(s => !string.IsNullOrWhiteSpace(s)));
		FitRingControl.Percent = _job.FitScore;
		AiSummaryLabel.Text = _job.AiSummary;
		CoverageLabel.Text = $"Covers {_job.CoveredRequirements.Count} of {_job.TotalRequirements} requirements";

		CoveredList.Children.Clear();
		foreach (var item in _job.CoveredRequirements)
			CoveredList.Children.Add(Row("✓", item, "GoodGreen"));

		GapList.Children.Clear();
		foreach (var item in _job.Gaps)
			GapList.Children.Add(Row("✕", item, "GapRed"));
	}

	private static HorizontalStackLayout Row(string mark, string text, string colorKey) => new()
	{
		Spacing = 8,
		Children =
		{
			new Label { Text = mark, FontAttributes = FontAttributes.Bold,
			            TextColor = (Color)Application.Current!.Resources[colorKey] },
			new Label { Text = text, FontSize = 14 }
		}
	};

	private async void OnBackTapped(object? sender, EventArgs e) =>
		await Shell.Current.GoToAsync("..");

	private async void OnTailorTapped(object? sender, EventArgs e)
	{
		if (_job is null) return;
		_session.Start(_job);
		await Shell.Current.GoToAsync(nameof(TailorPage));
	}
}
