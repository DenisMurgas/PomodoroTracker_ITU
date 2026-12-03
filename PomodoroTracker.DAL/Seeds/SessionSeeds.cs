// Autor: Tým / Spoločné

using PomodoroTracker.Common.Enums;
using PomodoroTracker.DAL.Entities;

namespace PomodoroTracker.DAL.Seeds;

public static class SessionSeeds
{
    private static readonly DateTime Today = DateTime.Today;
    private static readonly DateTime Yesterday = Today.AddDays(-1);

    public static IReadOnlyList<SessionEntity> All =>
    [
        Work("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e01", Yesterday, 8, 30, 50, TaskSeeds.DatabaseDesign),
        Break("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e02", Yesterday, 9, 20, 10),
        Work("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e03", Yesterday, 9, 30, 50, TaskSeeds.DatabaseDesign),
        Break("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e04", Yesterday, 10, 20, 10),
        Work("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e05", Yesterday, 10, 30, 50, TaskSeeds.ItuReport),
        Break("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e06", Yesterday, 11, 20, 10),
        Work("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e07", Yesterday, 13, 0, 50, TaskSeeds.ItuReport),
        Break("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e08", Yesterday, 13, 50, 10),
        Work("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e09", Yesterday, 14, 0, 50, TaskSeeds.StatisticsScreen),

        Work("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e10", Today, 8, 0, 50, TaskSeeds.LoginFix),
        Break("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e11", Today, 8, 50, 10),
        Work("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e12", Today, 9, 0, 50, TaskSeeds.LoginFix),
        Break("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e13", Today, 9, 50, 22),
        Work("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e14", Today, 10, 12, 50, TaskSeeds.CodeReview),
        Break("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e15", Today, 11, 2, 10),
        Work("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e16", Today, 11, 12, 50, TaskSeeds.ItuDefense),
        Work("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e17", Today, 12, 20, 50, TaskSeeds.StatisticsScreen),
        Break("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e18", Today, 13, 10, 10),
        Work("8d3b5e74-af60-4c9d-9e43-5a7b9c1d3e19", Today, 13, 20, 40, TaskSeeds.CodeReview)
    ];

    private static SessionEntity Work(string id, DateTime day, int hour, int minute, int minutes, TaskEntity task)
    {
        DateTime start = day.AddHours(hour).AddMinutes(minute);

        return new SessionEntity
        {
            Id = Guid.Parse(id),
            Type = SessionType.Work,
            StartedAt = start,
            EndedAt = start.AddMinutes(minutes),
            PlannedDuration = TimeSpan.FromMinutes(50),
            TaskId = task.Id
        };
    }

    private static SessionEntity Break(string id, DateTime day, int hour, int minute, int minutes)
    {
        DateTime start = day.AddHours(hour).AddMinutes(minute);

        return new SessionEntity
        {
            Id = Guid.Parse(id),
            Type = SessionType.ShortBreak,
            StartedAt = start,
            EndedAt = start.AddMinutes(minutes),
            PlannedDuration = TimeSpan.FromMinutes(10)
        };
    }
}
