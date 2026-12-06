// Autor: xmurgad00

namespace PomodoroTracker.App.Models;

public record WeekDayModel(int Index, DateOnly Day, string Label, double Ratio, bool IsSelected, string ValueText);
