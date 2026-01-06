using Microsoft.AspNetCore.Mvc;
using InboxEngine.Models;
using InboxEngine.Services;

namespace InboxEngine.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InboxController : ControllerBase
{
    private readonly IPriorityScoringService _scoringService;
    private readonly ILogger<InboxController> _logger;

    public InboxController(IPriorityScoringService scoringService, ILogger<InboxController> logger)
    {
        _scoringService = scoringService;
        _logger = logger;
    }

    [HttpPost("sort")]
    public ActionResult<List<Email>> SortEmails([FromBody] List<Email>? emails)
    {
        // 1) Validate input
        if (emails is null)
            return BadRequest("Request body must be a JSON array of email objects.");

        if (emails.Count == 0)
            return Ok(emails); // empty input => empty output

        // 2) Calculate scores (service does business logic)
        foreach (var email in emails)
        {
            // Defensive: handle null items in the array (rare, but possible)
            if (email is null) continue;

            email.PriorityScore = _scoringService.CalculatePriorityScore(email);
        }

        // 3) Sort by PriorityScore (highest first)
        var sorted = emails
            .Where(e => e is not null)
            .OrderByDescending(e => e.PriorityScore)
            .ToList();

        // 4) Return
        return Ok(sorted);
    }
    
    



}
