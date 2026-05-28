namespace Cupid.Server.Options;

public sealed class CupidOptions
{
    public const string SectionName = "Cupid";

    public int IntervalSeconds { get; set; } = 60;
}
