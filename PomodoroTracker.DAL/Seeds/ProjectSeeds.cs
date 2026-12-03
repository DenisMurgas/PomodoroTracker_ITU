// Autor: Tým / Spoločné

using PomodoroTracker.DAL.Entities;

namespace PomodoroTracker.DAL.Seeds;

public static class ProjectSeeds
{
    public static readonly ProjectEntity Work = new()
    {
        Id = Guid.Parse("6b1f3c52-8d4e-4a7b-9c21-3e5f7a9b1c01"),
        Name = "Práca",
        Color = "#52622D"
    };

    public static readonly ProjectEntity School = new()
    {
        Id = Guid.Parse("6b1f3c52-8d4e-4a7b-9c21-3e5f7a9b1c02"),
        Name = "Škola",
        Color = "#7C3AED"
    };

    public static readonly ProjectEntity Project = new()
    {
        Id = Guid.Parse("6b1f3c52-8d4e-4a7b-9c21-3e5f7a9b1c03"),
        Name = "Projekt",
        Color = "#2563EB"
    };

    public static IReadOnlyList<ProjectEntity> All => [Work, School, Project];
}
