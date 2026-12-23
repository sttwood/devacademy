namespace DevAcademy.Domain;

public static class ThemePreference
{
    public const string Default = "system";
    public static bool IsValid(string? value) => value is "light" or "dark" or Default;
}
