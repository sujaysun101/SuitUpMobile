using SuitUpMobile.Models;

namespace SuitUpMobile.Services;

/// <summary>
/// Holds the job currently being tailored and the edits the user accepted,
/// so the Done screen can show the same numbers the prototype showed:
/// every accepted edit adds PointsPerEdit to the job's fit score.
/// </summary>
public class TailorSession
{
	public JobPosting? CurrentJob { get; private set; }
	public List<ResumeEdit> AcceptedEdits { get; private set; } = new();

	public void Start(JobPosting job)
	{
		CurrentJob = job;
		AcceptedEdits = new List<ResumeEdit>();
	}

	public void Complete(IEnumerable<ResumeEdit> accepted)
	{
		AcceptedEdits = accepted?.Where(e => e is not null).ToList() ?? new List<ResumeEdit>();
	}

	public int ImprovedScore =>
		CurrentJob is null
			? 0
			: Math.Min(100, CurrentJob.FitScore + AcceptedEdits.Count * CurrentJob.PointsPerEdit);

	/// <summary>The tailored resume body used by the Google Docs and autofill actions.</summary>
	public string BuildTailoredResumeText()
	{
		if (CurrentJob is null) return string.Empty;

		var lines = new List<string>
		{
			"Sujay Sundar",
			"B.S. Electrical Engineering, NYU Tandon, Class of 2027",
			"",
			$"Tailored for: {CurrentJob.Title}, {CurrentJob.Company}",
			""
		};

		foreach (var edit in AcceptedEdits)
			lines.Add($"• {edit.After}");

		foreach (var skill in CurrentJob.CoveredRequirements)
			lines.Add($"• {skill}");

		return string.Join(Environment.NewLine, lines);
	}
}
