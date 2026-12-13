using Microsoft.EntityFrameworkCore;
using WritingSessionsAspApi.Data.Contracts;
using WritingSessionsAspApi.Models;

[Index(nameof(Code), nameof(AuthorId), IsUnique = true)]
public class Goal : Model
{
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public int Target { get; set; }
    public DateOnly Deadline { get; set; }
    public DateOnly? StartDate { get; set; }
    public string? Type { get; set; }
    public string? Project { get; set; }
    public string AuthorId { get; set; } = "";
    public AppUser? Author { get; set; }
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
