SuitUp Mobile is the native app version of SuitUp, built with .NET MAUI in C#. It comes from the Figma Make prototype I built for the Handshake Learn mission "Turn Your App Idea into a Working Prototype," which I submitted to the Handshake AI Showcase. SuitUp helps students and new graduates tailor their resume to each job posting and apply faster, and the app has the same four screens as the prototype.

Home shows saved job postings with fit scores and a resume readiness summary. Details shows one posting with an AI analysis, the requirements the resume already covers, and the gaps. The tailor screen lets you review AI suggested resume edits, choose the ones you want, and generate a tailored resume, and it will not generate with zero edits selected. Done shows the tailored resume with the improved fit score, a working copy of the resume text, an application draft for autofill, and a Keep exploring button back to Home. All three sample jobs from the prototype are in here with their own details, analysis, and edits, and each accepted edit adds 8 points to the fit score, the same math as the prototype.

## Screens and pages

| Prototype screen | MAUI page | What it does |
| --- | --- | --- |
| Home | `Views/HomePage` | Navy header, readiness ring at 82%, saved jobs with amber fit rings |
| Details | `Views/JobDetailsPage` | Per-job AI analysis, covered requirements, gaps, Tailor my resume |
| Action | `Views/TailorPage` | Before/after edit cards with checkboxes, counter, Generate disabled at 0 selected |
| Done | `Views/DonePage` | Before/after fit rings, tailored file name, Google Docs copy/open, autofill draft, Keep exploring |

The fit ring is a custom control (`Controls/FitRing.cs`) drawn with Microsoft.Maui.Graphics, so the ring renders the same on Android, iOS, and Windows.

## Run it

You need the .NET 9 SDK and the MAUI workload:

```bash
dotnet workload install maui
dotnet restore
```

Android (emulator or device):

```bash
dotnet build -t:Run -f net9.0-android
```

Windows:

```bash
dotnet build -t:Run -f net9.0-windows10.0.19041.0
```

iOS and Mac Catalyst need a Mac with Xcode:

```bash
dotnet build -t:Run -f net9.0-ios
```

## Structure

- `Models/`: `JobPosting` and `ResumeEdit`
- `Services/JobService.cs`: the three sample jobs and the student profile. This is the one file to swap when real job data arrives
- `Services/TailorSession.cs`: the job being tailored, accepted edits, and the improved score
- `Views/`: one page per prototype screen, Shell navigation between them
- `Resources/Styles/`: the prototype palette (deep navy `#0B1B3A`, warm amber `#F5A301`, paper background) as MAUI styles

## Status and next steps

The project follows the standard single-project MAUI layout and targets Android, iOS, Mac Catalyst, and Windows. It has not been compiled in the environment it was written in, so the first local build is the real check. Sample data only for now. Next: wire `JobService` to real postings, bundle the Manrope font (hook points are commented in `MauiProgram.cs`), and connect the Google Docs button to the Docs API instead of the create page.

Prototype: https://sans-stray-64163438.figma.site/
Showcase: https://app.joinhandshake.com/ai-showcase/projects/3980700
Web and backend version: https://github.com/sujaysun101/SuitUp
