using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JWT_lern.Models;
using JWT_lern.data;
using Microsoft.AspNetCore.Authorization;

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

    // GET: api/Note
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Note>>> GetNote()
    {
        return await _context.Note.ToListAsync();
    }

    // GET: api/Note/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Note>> GetNote(System.Guid id)
    {
        var note = await _context.Note.FindAsync(id);

        if (note == null)
        {
            return NotFound();
        }

        return note;
    }

    // PUT: api/Note/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutNote(System.Guid? id, Note note)
    {
        if (id != note.id)
        {
            return BadRequest();
        }

        _context.Entry(note).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!NoteExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Note
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Note>> PostNote(Note note)
    {
        _context.Note.Add(note);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetNote", new { id = note.id }, note);
    }

    // DELETE: api/Note/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNote(System.Guid? id)
    {
        var note = await _context.Note.FindAsync(id);
        if (note == null)
        {
            return NotFound();
        }

        _context.Note.Remove(note);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool NoteExists(System.Guid? id)
    {
        return _context.Note.Any(e => e.id == id);
    }
}
