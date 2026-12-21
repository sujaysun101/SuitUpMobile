using SuitUpMobile.Models;

namespace SuitUpMobile.Services;

/// <summary>
/// Sample data matching the SuitUp prototype from the Handshake Figma
/// challenge. Swap these methods for real job-board and resume data later;
/// the pages only depend on this service.
/// </summary>
public class JobService
{
	public string StudentName => "Sujay Sundar";
	public string StudentProgram => "B.S. Electrical Engineering · NYU Tandon · 2027";
	public int ResumeReadiness => 82;
	public string ReadinessNote => "Your resume covers the basics. Tailor it for each role to stand out.";

	private readonly List<JobPosting> _jobs = new()
	{
		new JobPosting
		{
			Id = "honeywell-ee-intern",
			Title = "Electrical Engineering Intern",
			Company = "Honeywell",
			Location = "Phoenix, AZ",
			Pay = "$28/hr",
			WorkMode = "On-site",
			FitScore = 78,
			AiSummary = "Strong match — your embedded systems and Python experience align well with this role.",
			CoveredRequirements = new() { "Embedded systems (C/C++)", "Python", "Signals and systems" },
			Gaps = new() { "PCB design", "RF testing" },
			SuggestedEdits = new()
			{
				new ResumeEdit
				{
					Title = "Show hardware prototyping experience",
					Before = "Built an embedded temperature monitor.",
					After = "Prototyped an STM32 temperature monitor on a breadboard and verified I2C sensor communication."
				},
				new ResumeEdit
				{
					Title = "Quantify your Python testing",
					Before = "Used Python to test a sensor.",
					After = "Wrote a Python script to log and plot 240 sensor readings during a bench test."
				}
			}
		},
		new JobPosting
		{
			Id = "notion-ux-intern",
			Title = "UX Design Intern",
			Company = "Notion",
			Location = "New York, NY",
			Pay = "",
			WorkMode = "Hybrid",
			FitScore = 72,
			AiSummary = "Good match — your project write-ups show the product thinking this role asks for, with gaps in formal design process.",
			CoveredRequirements = new() { "User research basics", "Wireframing", "Prototyping" },
			Gaps = new() { "Design rationale", "Documentation" },
			SuggestedEdits = new()
			{
				new ResumeEdit
				{
					Title = "Quantify your design flows",
					Before = "Designed screens for a class project.",
					After = "Designed a 4-screen mobile flow and tested it with 6 classmates, cutting task time by a third."
				},
				new ResumeEdit
				{
					Title = "Show research synthesis",
					Before = "Talked to users about the design.",
					After = "Interviewed 8 target users and turned the findings into three design changes."
				}
			}
		},
		new JobPosting
		{
			Id = "figma-jr-designer",
			Title = "Junior Product Designer",
			Company = "Figma",
			Location = "San Francisco, CA",
			Pay = "",
			WorkMode = "Hybrid",
			FitScore = 64,
			AiSummary = "Partial match — your prototyping work is relevant, but this role leans on design systems experience you have not shown yet.",
			CoveredRequirements = new() { "Interaction design", "Prototyping" },
			Gaps = new() { "Design systems", "Design leadership" },
			SuggestedEdits = new()
			{
				new ResumeEdit
				{
					Title = "Show accessibility work",
					Before = "Made the screens easy to read.",
					After = "Raised contrast and tap targets across the flow to meet WCAG AA guidance."
				},
				new ResumeEdit
				{
					Title = "Show feedback cycles",
					Before = "Got feedback and fixed the design.",
					After = "Ran two critique rounds and shipped fixes for navigation and labeling."
				}
			}
		}
	};

	public IReadOnlyList<JobPosting> GetSavedJobs() => _jobs;

	public JobPosting? GetJob(string id) => _jobs.FirstOrDefault(j => j.Id == id);
}
