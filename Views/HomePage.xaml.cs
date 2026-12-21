using SuitUpMobile.Models;
using SuitUpMobile.Services;

namespace SuitUpMobile.Views;

public partial class HomePage : ContentPage
{
	private readonly JobService _jobs;

	public HomePage(JobService jobs)
	{
		InitializeComponent();
		_jobs = jobs;

		GreetingLabel.Text = $"Hey, {FirstName(_jobs.StudentName)}.";
		ProgramLabel.Text = _jobs.StudentProgram;
		ReadinessRing.Percent = _jobs.ResumeReadiness;
		ReadinessNote.Text = _jobs.ReadinessNote;

		var saved = _jobs.GetSavedJobs();
		SavedJobsHeader.Text = $"Saved jobs ({saved.Count} jobs)";
		JobsView.ItemsSource = saved;
	}

	private static string FirstName(string fullName) =>
		fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? fullName;

	private async void OnJobSelected(object? sender, SelectionChangedEventArgs e)
	{
		if (e.CurrentSelection.FirstOrDefault() is not JobPosting job)
			return;

		JobsView.SelectedItem = null;
		await Shell.Current.GoToAsync($"{nameof(JobDetailsPage)}?JobId={job.Id}");
	}
}
