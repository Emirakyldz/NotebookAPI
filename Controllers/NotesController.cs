using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotebookAPI.Data;
using NotebookAPI.DTOs;
using NotebookAPI.Models;
using System.Security.Claims;

namespace NotebookAPI.Controllers;

[Route("notes")]
[ApiController]
[Authorize]
public class NotesController : ControllerBase
{
    private readonly NotebookContext _context;

    public NotesController(NotebookContext context)
    {
        _context = context;
    }

    private int GetCurrentUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (claim == null || !int.TryParse(claim.Value, out int userId))
        {
            throw new UnauthorizedAccessException("User ID not found in token");
        }
        return userId;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Note>>> GetNotes()
    {
        int userId = GetCurrentUserId();
        return await _context.Notes.Where(n => n.UserId == userId).ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Note>> PostNote(NoteDto noteDto)
    {
        int userId = GetCurrentUserId();

        var note = new Note
        {
            Content = noteDto.Content,
            UserId = userId
        };

        _context.Notes.Add(note);
        await _context.SaveChangesAsync();

        // Standard requirement: return 201 Created
        // Assuming test verifies the returned object has ID and Content
        return CreatedAtAction("GetNote", new { id = note.Id }, note);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Note>> GetNote(int id)
    {
        int userId = GetCurrentUserId();
        var note = await _context.Notes.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

        if (note == null)
        {
            return NotFound();
        }

        return note;
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutNote(int id, NoteDto noteDto)
    {
        int userId = GetCurrentUserId();
        var note = await _context.Notes.FindAsync(id);

        if (note == null)
        {
            return NotFound();
        }

        if (note.UserId != userId)
        {
            return Forbid();
        }

        note.Content = noteDto.Content;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNote(int id)
    {
        int userId = GetCurrentUserId();
        var note = await _context.Notes.FindAsync(id);

        if (note == null)
        {
            return NotFound();
        }

        if (note.UserId != userId)
        {
            return Forbid();
        }

        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
