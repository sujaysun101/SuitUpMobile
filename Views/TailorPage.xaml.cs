using SuitUpMobile.Models;
using SuitUpMobile.Services;

namespace SuitUpMobile.Views;

public partial class TailorPage : ContentPage
{
	private readonly TailorSession _session;
	private JobPosting? _job;

	public TailorPage(TailorSession session)
	{
		InitializeComponent();
		_session = session;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		_job = _session.CurrentJob;
		if (_job is null) return;

		SubLabel.Text = $"Review AI suggestions for the {_job.Company} application.";
		EditsList.Children.Clear();
		foreach (var edit in _job.SuggestedEdits)
			EditsList.Children.Add(BuildEditCard(edit));
		RefreshState();
	}

	private Border BuildEditCard(ResumeEdit edit)
	{
		var check = new CheckBox { IsChecked = edit.IsSelected, VerticalOptions = LayoutOptions.Start };
		check.CheckedChanged += (_, e) =>
		{
			edit.IsSelected = e.Value;
			RefreshState();
		};

		var content = new VerticalStackLayout
		{
			Spacing = 6,
			Children =
			{
				new Label { Text = edit.Title, FontAttributes = FontAttributes.Bold, FontSize = 15 },
				new Label { Text = "Before", FontSize = 11, TextColor = (Color)Application.Current!.Resources["InkSoft"] },
				new Label { Text = edit.Before, FontSize = 13, TextColor = (Color)Application.Current!.Resources["InkSoft"] },
				new Label { Text = "After", FontSize = 11, TextColor = (Color)Application.Current!.Resources["InkSoft"] },
				new Label { Text = edit.After, FontSize = 13 }
			}
		};

		return new Border
		{
			Style = (Style)Application.Current!.Resources["Card"],
			Content = new Grid
			{
				ColumnDefinitions = new ColumnDefinitionCollection
				{
					new ColumnDefinition(GridLength.Auto),
					new ColumnDefinition(GridLength.Star)
				},
				ColumnSpacing = 8,
				Children = { check, WithColumn(content, 1) }
			}
		};
	}

	private static T WithColumn<T>(T view, int column) where T : View
	{
		Grid.SetColumn(view, column);
		return view;
	}

	private void RefreshState()
	{
		if (_job is null) return;
		int selected = _job.SuggestedEdits.Count(e => e.IsSelected);
		CounterLabel.Text = $"{selected} of {_job.SuggestedEdits.Count} selected";
		GenerateButton.IsEnabled = selected > 0;
		GenerateButton.Opacity = selected > 0 ? 1.0 : 0.45;
		HintLabel.IsVisible = selected == 0;
	}

	private async void OnBackTapped(object? sender, EventArgs e) =>
		await Shell.Current.GoToAsync("..");

	private async void OnGenerateTapped(object? sender, EventArgs e)
	{
		if (_job is null) return;
		_session.Complete(_job.SuggestedEdits.Where(ed => ed.IsSelected));
		await Shell.Current.GoToAsync(nameof(DonePage));
	}
}
