using InboxEngine.Models;

namespace InboxEngine.Services;

/// <summary>
/// TODO: Implement the priority scoring logic according to the requirements:
/// - VIP Status: +50 points if IsVIP is true
/// - Urgency Keywords: +30 points if Subject contains "Urgent", "ASAP", or "Error" (case-insensitive)
/// - Time Decay: +1 point for every hour passed since ReceivedAt
/// - Spam Filter: -20 points if Body contains "Unsubscribe" or "Newsletter"
/// - Clamping: Final score must be between 0 and 100 (inclusive)
/// </summary>
public class PriorityScoringService : IPriorityScoringService
{
    public int CalculatePriorityScore(Email? email)
    {
        if (email is null)
        return 0;

        int score = 0;

        // VIP Status: +50
        if (email.IsVIP)
            score += 50;

        // Urgency Keywords: +30 if Subject contains "Urgent", "ASAP", or "Error" (case-insensitive)
        var subject = email.Subject ?? string.Empty;
        if (subject.Contains("urgent", StringComparison.OrdinalIgnoreCase) ||
            subject.Contains("asap", StringComparison.OrdinalIgnoreCase) ||
            subject.Contains("error", StringComparison.OrdinalIgnoreCase))
        {
            score += 30;
        }

        // Time Decay: +1 per hour since ReceivedAt (older messages become more urgent)
        // Defensive: if ReceivedAt is in the future, do not subtract points
        var nowUtc = DateTime.UtcNow;

        DateTime receivedUtc = email.ReceivedAt.Kind == DateTimeKind.Utc
            ? email.ReceivedAt
            : email.ReceivedAt.ToUniversalTime();

        var hoursPassed = (int)Math.Floor((nowUtc - receivedUtc).TotalHours);
        if (hoursPassed > 0)
            score += hoursPassed;

        // Spam Filter: -20 if Body contains "Unsubscribe" or "Newsletter"
        var body = email.Body ?? string.Empty;
        if (body.Contains("unsubscribe", StringComparison.OrdinalIgnoreCase) ||
            body.Contains("newsletter", StringComparison.OrdinalIgnoreCase))
        {
            score -= 20;
        }

        // Clamping: 0..100
        if (score < 0) score = 0;
        if (score > 100) score = 100;

        return score;
    }
}
