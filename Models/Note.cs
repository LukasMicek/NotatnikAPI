namespace NotesApi.Models;

public class Note
{
    public int Id { get; set; }
    public string Content { get; set; } = "";

    public int UserId { get; set; }
    public AppUser User { get; set; } = null!;
}
