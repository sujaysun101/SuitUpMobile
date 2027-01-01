using SuitUpMobile.Models;
using SuitUpMobile.Services;

static void AssertEq<T>(T expected, T actual, string label)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new Exception($"{label}: expected={expected} actual={actual}");
    }
}

var job = new JobPosting
{
    Id = "job-1",
    Title = "Embedded Engineer",
    Company = "Acme / Robotics: Co",
    FitScore = 88,
    PointsPerEdit = 8,
    CoveredRequirements = new() { "C++", "PCB" },
    Gaps = new() { "RTOS" }
};

AssertEq(3, job.TotalRequirements, "total requirements");
AssertEq("Sujay_Sundar_Resume_Acme___Robotics__Co.pdf", job.TailoredFileName, "sanitized file name");

var session = new TailorSession();
AssertEq(0, session.ImprovedScore, "no job score");
AssertEq(string.Empty, session.BuildTailoredResumeText(), "no job resume text");

session.Start(job);
session.Complete(new ResumeEdit[]
{
    new() { Title = "Edit 1", After = "Built STM32 firmware" },
    new() { Title = "Edit 2", After = "Validated CAN bus timing" },
});
AssertEq(100, session.ImprovedScore, "score capped at 100");
var text = session.BuildTailoredResumeText();
if (!text.Contains("Built STM32 firmware") || !text.Contains("Embedded Engineer"))
{
    throw new Exception("tailored resume text missing expected content");
}

var blankJob = new JobPosting { Company = "   " };
AssertEq("Sujay_Sundar_Resume_Company.pdf", blankJob.TailoredFileName, "blank company fallback");

Console.WriteLine("SuitUpMobile.CoreTests: ALL PASSED");
