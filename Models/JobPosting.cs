namespace SuitUpMobile.Models;

public class JobPosting
{
	public string Id { get; set; } = string.Empty;
	public string Title { get; set; } = string.Empty;
	public string Company { get; set; } = string.Empty;
	public string Location { get; set; } = string.Empty;
	public string Pay { get; set; } = string.Empty;
	public string WorkMode { get; set; } = string.Empty;
	public int FitScore { get; set; }

	/// <summary>Points each accepted resume edit adds to the fit score.</summary>
	public int PointsPerEdit { get; set; } = 8;

	public string AiSummary { get; set; } = string.Empty;
	public List<string> CoveredRequirements { get; set; } = new();
	public List<string> Gaps { get; set; } = new();
	public List<ResumeEdit> SuggestedEdits { get; set; } = new();

	public int TotalRequirements => CoveredRequirements.Count + Gaps.Count;

	public string TailoredFileName => $"Sujay_Sundar_Resume_{SanitizeFileNamePart(Company)}.pdf";

	private static string SanitizeFileNamePart(string value)
	{
		if (string.IsNullOrWhiteSpace(value)) return "Company";
		var invalid = Path.GetInvalidFileNameChars();
		var chars = value.Trim()
			.Select(c => invalid.Contains(c) || char.IsWhiteSpace(c) ? '_' : c)
			.ToArray();
		var cleaned = new string(chars).Trim('_');
		return string.IsNullOrEmpty(cleaned) ? "Company" : cleaned;
	}
}

public class ResumeEdit
{
	public string Title { get; set; } = string.Empty;
	public string Before { get; set; } = string.Empty;
	public string After { get; set; } = string.Empty;
	public bool IsSelected { get; set; } = true;
}
