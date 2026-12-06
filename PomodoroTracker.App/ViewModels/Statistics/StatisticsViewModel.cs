// Autor: xmurgad00

using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using PomodoroTracker.App.Messages;
using PomodoroTracker.App.Models;
using PomodoroTracker.App.Services;
using PomodoroTracker.BL.Calculations;
using PomodoroTracker.BL.Facades;
using PomodoroTracker.BL.Models;
using PomodoroTracker.BL.Models.Statistics;
using PomodoroTracker.Common.Enums;

namespace PomodoroTracker.App.ViewModels;

public partial class StatisticsViewModel(
    IStatisticsFacade statisticsFacade,
    IProjectFacade projectFacade,
    TimeProvider timeProvider,
    IMessengerService messengerService)
    : ViewModelBase(messengerService), IRecipient<SessionFinishedMessage>
{
    private const int DefaultStartHour = 8;
    private const int DefaultEndHour = 17;
    private const int TickCount = 4;
    private const int MonthAxisSteps = 3;

    private static readonly string[] DayLabels = ["Po", "Ut", "St", "Št", "Pi", "So", "Ne"];
    private static readonly string[] MonthNames =
        ["Január", "Február", "Marec", "Apríl", "Máj", "Jún", "Júl", "August", "September", "Október", "November", "December"];

    [ObservableProperty]
    public partial bool IsMonthView { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MonthTitle))]
    [NotifyCanExecuteChangedFor(nameof(NextMonthCommand))]
    public partial DateTime SelectedMonth { get; set; }

    [ObservableProperty]
    public partial DateTime SelectedDay { get; set; }

    [ObservableProperty]
    public partial string SelectedDayText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial StatisticsSummaryModel Summary { get; set; } = new(TimeSpan.Zero, TimeSpan.Zero, TimeSpan.Zero, 0, 0);

    [ObservableProperty]
    public partial IReadOnlyList<TimelineSegmentModel> TimelineSegments { get; set; } = [];

    [ObservableProperty]
    public partial string TimelineStartText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string TimelineFirstThirdText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string TimelineSecondThirdText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string TimelineEndText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<ProjectStatRowModel> Projects { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<WeekDayModel> WeekDays { get; set; } = [];

    [ObservableProperty]
    public partial TimeSpan WeekTotal { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<MonthDayModel> MonthDays { get; set; } = [];

    [ObservableProperty]
    public partial TimeSpan MonthAverage { get; set; }

    [ObservableProperty]
    public partial string MonthAxisTopText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string MonthAxisMiddleText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string MonthAxisBottomText { get; set; } = string.Empty;

    public string MonthTitle => $"{MonthNames[SelectedMonth.Month - 1]} {SelectedMonth.Year}";

    protected override async Task LoadDataAsync()
    {
        await base.LoadDataAsync();

        SelectedDay = timeProvider.GetLocalNow().Date;
        await ReloadAsync();

        ForceDataRefreshOnNextAppearing();
    }

    public async void Receive(SessionFinishedMessage message)
    {
        await ReloadAsync();
    }

    [RelayCommand]
    private async Task SelectDayAsync(WeekDayModel day)
    {
        DateTime date = day.Day.ToDateTime(TimeOnly.MinValue);
        if (date > timeProvider.GetLocalNow().Date)
        {
            return;
        }

        SelectedDay = date;
        await ReloadAsync();
    }

    [RelayCommand]
    private Task ShowDayWeekAsync()
    {
        IsMonthView = false;
        return ReloadAsync();
    }

    [RelayCommand]
    private Task ShowMonthAsync()
    {
        IsMonthView = true;
        SelectedMonth = CurrentMonth();
        return ReloadAsync();
    }

    [RelayCommand]
    private Task PreviousMonthAsync()
    {
        SelectedMonth = SelectedMonth.AddMonths(-1);
        return ReloadAsync();
    }

    [RelayCommand(CanExecute = nameof(CanShowNextMonth))]
    private Task NextMonthAsync()
    {
        SelectedMonth = SelectedMonth.AddMonths(1);
        return ReloadAsync();
    }

    private bool CanShowNextMonth() => SelectedMonth < CurrentMonth();

    private DateTime CurrentMonth()
        => StatisticsCalculator.GetRange(StatisticsPeriod.Month, timeProvider.GetLocalNow().DateTime).From;

    private Task ReloadAsync()
        => IsMonthView ? ReloadMonthAsync() : ReloadDayAndWeekAsync();

    private async Task ReloadMonthAsync()
    {
        (DateTime from, DateTime to) = StatisticsCalculator.GetRange(StatisticsPeriod.Month, SelectedMonth);
        IReadOnlyList<DayTotalModel> totals = await statisticsFacade.GetDailyTotalsAsync(from, to);

        Summary = await statisticsFacade.GetSummaryAsync(from, to);
        MonthAverage = StatisticsCalculator.DailyAverage(totals, DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime));
        BuildMonth(totals);
    }

    private async Task ReloadDayAndWeekAsync()
    {
        DateTime now = timeProvider.GetLocalNow().DateTime;
        (DateTime dayFrom, DateTime dayTo) = StatisticsCalculator.GetRange(StatisticsPeriod.Day, SelectedDay);
        (DateTime weekFrom, DateTime weekTo) = StatisticsCalculator.GetRange(StatisticsPeriod.Week, now);

        SelectedDayText = SelectedDay == now.Date
            ? "dnes"
            : $"{DayLabels[((int)SelectedDay.DayOfWeek + 6) % 7]} {SelectedDay.Day}. {SelectedDay.Month}.";
        Summary = await statisticsFacade.GetSummaryAsync(dayFrom, dayTo);
        BuildTimeline(dayFrom, await statisticsFacade.GetTimelineAsync(dayFrom));
        BuildProjects(await statisticsFacade.GetTimeByProjectAsync(dayFrom, dayTo), await projectFacade.GetAsync());
        BuildWeek(await statisticsFacade.GetDailyTotalsAsync(weekFrom, weekTo), DateOnly.FromDateTime(SelectedDay));
    }

    private void BuildTimeline(DateTime day, IReadOnlyList<TimelineItemModel> items)
    {
        int startHour = DefaultStartHour;
        int endHour = DefaultEndHour;

        if (items.Count > 0)
        {
            DateTime lastEnd = items.Max(i => i.EndedAt);
            int lastHour = (int)Math.Ceiling((lastEnd - day).TotalHours);

            startHour = Math.Min(startHour, items.Min(i => i.StartedAt.Hour));
            endHour = Math.Max(endHour, Math.Min(lastHour, 24));
        }

        int step = (int)Math.Ceiling((endHour - startHour) / (double)(TickCount - 1));
        endHour = startHour + step * (TickCount - 1);
        if (endHour > 24)
        {
            startHour = Math.Max(0, startHour - (endHour - 24));
            endHour = startHour + step * (TickCount - 1);
        }

        DateTime rangeStart = day.AddHours(startHour);
        double rangeHours = endHour - startHour;

        double ToFraction(DateTime time) => Math.Clamp((time - rangeStart).TotalHours / rangeHours, 0, 1);

        List<TimelineSegmentModel> segments = [];
        foreach (TimelineItemModel item in items)
        {
            if (item.Type == SessionType.Work)
            {
                segments.Add(new TimelineSegmentModel(ToFraction(item.StartedAt), ToFraction(item.EndedAt), TimelineSegmentKind.Work));
                continue;
            }

            DateTime breakEnd = item.EndedAt - item.Overrun;
            segments.Add(new TimelineSegmentModel(ToFraction(item.StartedAt), ToFraction(breakEnd), TimelineSegmentKind.Break));

            if (item.Overrun > TimeSpan.Zero)
            {
                segments.Add(new TimelineSegmentModel(ToFraction(breakEnd), ToFraction(item.EndedAt), TimelineSegmentKind.Overrun));
            }
        }

        TimelineSegments = segments;
        TimelineStartText = $"{startHour}:00";
        TimelineFirstThirdText = $"{startHour + step}:00";
        TimelineSecondThirdText = $"{startHour + 2 * step}:00";
        TimelineEndText = $"{endHour}:00";
    }

    private void BuildProjects(IReadOnlyList<ProjectTimeModel> times, IEnumerable<ProjectListModel> projects)
    {
        List<ProjectTimeModel> rows = times.ToList();
        rows.AddRange(projects
            .Where(p => rows.All(r => r.ProjectId != p.Id))
            .Select(p => new ProjectTimeModel(p.Id, p.Name, p.Color, TimeSpan.Zero)));

        TimeSpan max = rows.Count == 0 ? TimeSpan.Zero : rows.Max(r => r.WorkTime);

        Projects = rows
            .OrderByDescending(r => r.WorkTime)
            .ThenBy(r => r.Name)
            .Select(r => new ProjectStatRowModel(r.Name, r.Color, r.WorkTime, max > TimeSpan.Zero ? r.WorkTime / max : 0))
            .ToList();
    }

    private void BuildWeek(IReadOnlyList<DayTotalModel> totals, DateOnly selectedDay)
    {
        TimeSpan max = totals.Count == 0 ? TimeSpan.Zero : totals.Max(t => t.WorkTime);

        WeekTotal = totals.Aggregate(TimeSpan.Zero, (sum, t) => sum + t.WorkTime);
        WeekDays = totals
            .Select((t, index) => new WeekDayModel(
                index,
                t.Day,
                DayLabels[index % DayLabels.Length],
                max > TimeSpan.Zero ? t.WorkTime / max : 0,
                t.Day == selectedDay,
                t.Day == selectedDay ? FormatDayHours(t.WorkTime) : string.Empty))
            .ToList();
    }

    private void BuildMonth(IReadOnlyList<DayTotalModel> totals)
    {
        double maxHours = totals.Count == 0 ? 0 : totals.Max(t => t.WorkTime.TotalHours);
        int step = Math.Max(1, (int)Math.Ceiling(maxHours / MonthAxisSteps));
        double axisHours = step * MonthAxisSteps;

        MonthAxisTopText = $"{step * MonthAxisSteps} h";
        MonthAxisMiddleText = $"{step * (MonthAxisSteps - 1)} h";
        MonthAxisBottomText = $"{step} h";
        MonthDays = totals
            .Select(t => new MonthDayModel(
                t.Day.Day.ToString(CultureInfo.InvariantCulture),
                t.WorkTime.TotalHours / axisHours,
                FormatDayHours(t.WorkTime)))
            .ToList();
    }

    private static string FormatDayHours(TimeSpan workTime)
        => workTime.TotalMinutes < 1
            ? string.Empty
            : $"{(int)workTime.TotalHours}:{workTime.Minutes:00}";
}
