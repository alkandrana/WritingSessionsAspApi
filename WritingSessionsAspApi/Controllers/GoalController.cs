using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WritingSessionsAspApi.Data;
using WritingSessionsAspApi.Data.Contracts;
using WritingSessionsAspApi.Models;

namespace WritingSessionsAspApi.Controllers;

[ApiController]
[Route("goals")]
[Authorize]
public class GoalController : Controller
{
    private readonly IRecordRepo<Goal> _goalRepo;
    private readonly AppDbContext _ctx;
    private readonly UserManager<AppUser> _userManager;

    public GoalController(
        IRecordRepo<Goal> goalRepo,
        UserManager<AppUser> userManager,
        AppDbContext ctx
    )
    {
        _goalRepo = goalRepo;
        _userManager = userManager;
        _ctx = ctx;
    }

    // GET: /goals
    [HttpGet]
    public async Task<IActionResult> GetAllGoals()
    {
        AppUser? currentUser = await _userManager.GetUserAsync(User);
        Console.WriteLine(currentUser);
        if (currentUser == null)
        {
            return Unauthorized();
        }
        List<Goal> goals = await _goalRepo.GetSelectRecordsAsync(g => g.AuthorId == currentUser.Id);
        return Ok(goals);
    }

    // GET: /goals/:id
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetGoalById(int id)
    {
        Goal? goal = await _goalRepo.GetRecordByIdAsync(id, qu => qu.Include(g => g.Sessions).ThenInclude(ses => ses.Scene));
        if (goal == null)
        {
            return NotFound();
        }
        return Ok(goal);
    }

    [HttpGet]
    [Route("code/{code}")]
    public async Task<IActionResult> GetGoalByCode(string code)
    {
        Goal? goal = await _goalRepo.GetRecordByUniquePropAsync(code, "Code", g => g.Sessions);
        if (goal == null)
        {
            return NotFound();
        }
        return Ok(goal);
    }

    [HttpGet]
    [Route("/goals/name/{title}")]
    public async Task<IActionResult> GetGoalByName(string name)
    {
        List<Goal> goals = await _goalRepo.GetSelectRecordsAsync(p =>
            p.Name.ToLower().Contains(name.ToLower())
        );
        return Ok(goals);
    }

    [HttpPost]
    public async Task<IActionResult> CreateGoal(Goal goal)
    {
        AppUser? currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Unauthorized();
        }
        goal.AuthorId = currentUser.Id;
        if (goal.StartDate == null)
        {
            goal.StartDate = DateOnly.FromDateTime(DateTime.Today);
        }
        Goal? duplicate = await _goalRepo.GetRecordByUniquePropAsync(goal.Code, "Code");
        if (duplicate != null)
        {
            return Conflict(
                new ProblemDetails
                {
                    Title = "Duplicate code",
                    Detail = "A goal with the same code already exists.",
                }
            );
        }

        int rowsAffected = await _goalRepo.CreateRecordAsync(goal);
        if (rowsAffected == 0)
        {
            return Problem("Failed to create goal");
        }
        // Update any sessions that apply to the new Goal
        List<Session> sessions = await _ctx
            .Sessions.Where(s => s.Date >= goal.StartDate && s.Date <= goal.Deadline)
            .ToListAsync();
        if (sessions.Count > 0)
        {
            int rowsUpdated = await _ctx
                .Sessions.Where(s => s.Date >= goal.StartDate && s.Date <= goal.Deadline)
                .ExecuteUpdateAsync(setters => setters.SetProperty(ses => ses.GoalId, goal.Id));
            if (rowsUpdated < sessions.Count)
            {
                return Problem("One or more sessions could not be updated.");
            }
        }
        return Created();
    }

    [HttpPatch("{id:int}")]
    // request format: { "op": "replace", "path": "/title", "value": "The Shadow of Death" }
    // Path refers to the property you're targeting
    // If changing more than one property, send array of objects
    // Even if only changing one property, must be formatted as an array
    public async Task<IActionResult> UpdateGoal(
        [FromRoute] int id,
        [FromBody] JsonPatchDocument<Goal> goalData
    )
    {
        if (goalData == null)
        {
            return BadRequest();
        }
        Goal? goalToUpdate = await _goalRepo.GetRecordByIdAsync(id);
        if (goalToUpdate == null)
        {
            return NotFound();
        }
        goalData.ApplyTo(goalToUpdate, ModelState);
        if (!TryValidateModel(goalToUpdate) || !ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        int rowsAffected = await _goalRepo.UpdateRecordAsync(goalToUpdate);
        if (rowsAffected == 0)
        {
            return Problem("Failed to update goal");
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteGoal(int id)
    {
        Goal? goalToDelete = await _goalRepo.GetRecordByIdAsync(id);
        if (goalToDelete == null)
        {
            return NotFound();
        }
        int rowsAffected = await _goalRepo.DeleteRecordAsync(goalToDelete);
        if (rowsAffected == 0)
        {
            return Problem("Failed to delete goal");
        }
        return NoContent();
    }
}
