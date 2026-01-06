using InboxEngine.Models;
using InboxEngine.Services;
using Xunit;

namespace InboxEngine.Tests;

public class PriorityScoringServiceTests
{
    private readonly IPriorityScoringService _service;

    public PriorityScoringServiceTests()
    {
        _service = new PriorityScoringService();
    }

    [Fact]
    public void VIP_Email_Gets_50_Points()
    {
        var email = new Email
        {
            IsVIP = true,
            ReceivedAt = DateTime.UtcNow
        };

        var score = _service.CalculatePriorityScore(email);

        Assert.Equal(50, score);
    }

    [Fact]
    public void Urgent_Subject_Adds_30_Points()
    {
        var email = new Email
        {
            Subject = "URGENT: Server Down",
            ReceivedAt = DateTime.UtcNow
        };

        var score = _service.CalculatePriorityScore(email);

        Assert.Equal(30, score);
    }

    [Fact]
    public void Spam_Body_Subtracts_20_Points()
    {
        var email = new Email
        {
            Body = "Click here to unsubscribe",
            ReceivedAt = DateTime.UtcNow
        };

        var score = _service.CalculatePriorityScore(email);

        Assert.Equal(0, score); // cannot go negative
    }

    [Fact]
    public void Time_Decay_Adds_One_Point_Per_Hour()
    {
        var email = new Email
        {
            ReceivedAt = DateTime.UtcNow.AddHours(-5)
        };

        var score = _service.CalculatePriorityScore(email);

        Assert.Equal(5, score);
    }

    [Fact]
    public void Score_Is_Clamped_To_100()
    {
        var email = new Email
        {
            IsVIP = true,
            Subject = "URGENT ERROR ASAP",
            ReceivedAt = DateTime.UtcNow.AddDays(-10) // huge time decay
        };

        var score = _service.CalculatePriorityScore(email);

        Assert.Equal(100, score);
    }

    [Fact]
    public void Score_Is_Clamped_To_Zero()
    {
        var email = new Email
        {
            Body = "unsubscribe newsletter",
            ReceivedAt = DateTime.UtcNow
        };

        var score = _service.CalculatePriorityScore(email);

        Assert.Equal(0, score);
    }

    [Fact]
    public void Null_Email_Returns_Zero()
    {
        var score = _service.CalculatePriorityScore(null);

        Assert.Equal(0, score);
    }
}
