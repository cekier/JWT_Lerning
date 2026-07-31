using JWT_lern.data;
using JWT_lern.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[Route("api/[controller]")]
[Authorize]
[ApiController]
public class NotesController : ControllerBase
{
    private readonly JwtLernDbContext _context;
    public NotesController(JwtLernDbContext context)
    {
        _context = context;
    }

    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier);

   
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Note>>> GetNote()
    {
        return await _context.Note
            .Where(n => n.UserId == CurrentUserId)
            .ToListAsync();
    }

   
    [HttpGet("{id}")]
    public async Task<ActionResult<Note>> GetNote(Guid id)
    {
        var note = await _context.Note.FindAsync(id);

        if (note == null || note.UserId != CurrentUserId)
            return NotFound();

        return note;
    }

   
    [HttpPut("{id}")]
    public async Task<IActionResult> PutNote(Guid id, Note note)
    {
        if (id != note.id)
            return BadRequest();

        var existing = await _context.Note.FindAsync(id);
        if (existing == null || existing.UserId != CurrentUserId)
            return NotFound();

        existing.title = note.title;
        existing.content = note.content;
      

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!NoteExists(id))
                return NotFound();
            throw;
        }

        return NoContent();
    }

  
    [HttpPost]
    public async Task<ActionResult<Note>> PostNote(Note note)
    {
        note.UserId = CurrentUserId;
        note.id = Guid.NewGuid();

        _context.Note.Add(note);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetNote", new { id = note.id }, note);
    }

  
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNote(Guid id)
    {
        var note = await _context.Note.FindAsync(id);
        if (note == null || note.UserId != CurrentUserId)
            return NotFound();

        _context.Note.Remove(note);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool NoteExists(Guid id)
    {
        return _context.Note.Any(e => e.id == id);
    }
}