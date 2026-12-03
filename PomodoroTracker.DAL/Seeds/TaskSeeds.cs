// Autor: Tým / Spoločné

using PomodoroTracker.DAL.Entities;

namespace PomodoroTracker.DAL.Seeds;

public static class TaskSeeds
{
    private static readonly DateTime Today = DateTime.Today;
    private static readonly DateTime Yesterday = Today.AddDays(-1);

    public static readonly TaskEntity CodeReview = new()
    {
        Id = Guid.Parse("7c2a4d63-9e5f-4b8c-8d32-4f6a8b0c2d01"),
        Name = "Code review #42",
        CreatedAt = Yesterday,
        ProjectId = ProjectSeeds.Work.Id
    };

    public static readonly TaskEntity LoginFix = new()
    {
        Id = Guid.Parse("7c2a4d63-9e5f-4b8c-8d32-4f6a8b0c2d02"),
        Name = "Oprava prihlasovania",
        CreatedAt = Yesterday,
        IsCompleted = true,
        CompletedAt = Today.AddHours(9).AddMinutes(50),
        ProjectId = ProjectSeeds.Work.Id
    };

    public static readonly TaskEntity MeetingNotes = new()
    {
        Id = Guid.Parse("7c2a4d63-9e5f-4b8c-8d32-4f6a8b0c2d03"),
        Name = "Podklady na poradu",
        CreatedAt = Today,
        ProjectId = ProjectSeeds.Work.Id
    };

    public static readonly TaskEntity ItuReport = new()
    {
        Id = Guid.Parse("7c2a4d63-9e5f-4b8c-8d32-4f6a8b0c2d04"),
        Name = "Report 1. fázy ITU",
        CreatedAt = Today.AddDays(-7),
        IsCompleted = true,
        CompletedAt = Yesterday.AddHours(13).AddMinutes(50),
        ProjectId = ProjectSeeds.School.Id
    };

    public static readonly TaskEntity ItuDefense = new()
    {
        Id = Guid.Parse("7c2a4d63-9e5f-4b8c-8d32-4f6a8b0c2d05"),
        Name = "Príprava na obhajobu ITU",
        CreatedAt = Yesterday,
        ProjectId = ProjectSeeds.School.Id
    };

    public static readonly TaskEntity IzuHomework = new()
    {
        Id = Guid.Parse("7c2a4d63-9e5f-4b8c-8d32-4f6a8b0c2d06"),
        Name = "Domáca úloha IZU",
        CreatedAt = Today,
        ProjectId = ProjectSeeds.School.Id
    };

    public static readonly TaskEntity DatabaseDesign = new()
    {
        Id = Guid.Parse("7c2a4d63-9e5f-4b8c-8d32-4f6a8b0c2d07"),
        Name = "Návrh databázy",
        CreatedAt = Today.AddDays(-3),
        IsCompleted = true,
        CompletedAt = Yesterday.AddHours(10).AddMinutes(20),
        ProjectId = ProjectSeeds.Project.Id
    };

    public static readonly TaskEntity StatisticsScreen = new()
    {
        Id = Guid.Parse("7c2a4d63-9e5f-4b8c-8d32-4f6a8b0c2d08"),
        Name = "Obrazovka štatistík",
        CreatedAt = Today.AddDays(-3),
        ProjectId = ProjectSeeds.Project.Id
    };

    public static IReadOnlyList<TaskEntity> All =>
        [CodeReview, LoginFix, MeetingNotes, ItuReport, ItuDefense, IzuHomework, DatabaseDesign, StatisticsScreen];
}
