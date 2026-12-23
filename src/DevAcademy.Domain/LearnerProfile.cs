namespace DevAcademy.Domain;

public sealed class LearnerProfile
{
    public Guid Id { get; set; }
}

public sealed class UserSetting
{
    public Guid LearnerProfileId { get; set; }
    public string Key { get; set; } = "theme";
    public string Value { get; set; } = ThemePreference.Default;
}
