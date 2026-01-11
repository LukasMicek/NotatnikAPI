namespace NotatnikAPI.DTOs;
public record CreateNoteRequest(string Content);
public record UpdateNoteRequest(int Id, string Content);
public record NoteDTO(int Id, string Content);
