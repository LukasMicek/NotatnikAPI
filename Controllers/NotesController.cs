using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotatnikAPI.DTOs;
using NotesApi.Data;
using NotesApi.DTOs;
using NotesApi.Models;
using System.Security.Claims;

namespace NotesApi.Controllers;

[ApiController]
[Authorize]
[Route("notes")]
public class NotesController : ControllerBase
{
    private readonly AppDbContext _db;

    public NotesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<NoteDTO>>> GetMine()
    {
        var userId = GetUserId();

        var notes = await _db.Notes
            .Where(n => n.UserId == userId)
            .OrderBy(n => n.Id)
            .Select(n => new NoteDTO(n.Id, n.Content))
            .ToListAsync();

        return Ok(notes);
    }

    [HttpPost]
    public async Task<ActionResult<NoteDTO>> Create([FromBody] CreateNoteRequest req)
    {
        var userId = GetUserId();

        var note = new Note
        {
            Content = req.Content ?? "",
            UserId = userId
        };

        _db.Notes.Add(note);
        await _db.SaveChangesAsync();

        return StatusCode(201, new NoteDTO(note.Id, note.Content));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateNoteRequest req)
    {
        var userId = GetUserId();

        var note = await _db.Notes.FirstOrDefaultAsync(n => n.Id == id);
        if (note is null) return NotFound();

        if (note.UserId != userId) return Forbid();

        note.Content = req.Content ?? "";
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();

        var note = await _db.Notes.FirstOrDefaultAsync(n => n.Id == id);
        if (note is null) return NotFound();

        if (note.UserId != userId) return Forbid();

        _db.Notes.Remove(note);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    private int GetUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(raw, out var id))
            throw new UnauthorizedAccessException();
        return id;
    }
}

