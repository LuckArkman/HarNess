namespace HarNess.Models;

public class HarnessResult
{
    public bool IsSafe { get; set; }
    public string? Reason { get; set; }
    public string[]? DetectedThreats { get; set; }

    public static HarnessResult Safe() => new HarnessResult { IsSafe = true };

    public static HarnessResult Unsafe(string reason, string[] threats) => new HarnessResult
    {
        IsSafe = false,
        Reason = reason,
        DetectedThreats = threats
    };
}
