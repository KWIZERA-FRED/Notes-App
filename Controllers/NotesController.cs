using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApi.Data;
using NotesApi.DTOs;
using NotesApi.Models;

namespace NotesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // every endpoint in this controller requires a valid JWT

    public class NotesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NotesController(AppDbContext context)
        {
            _context = context;
        }

        //Simple helper function to retrieve a user id from the claims.
        private int GetUserId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.Parse(idClaim!);
        }

        //Get: api/Notes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NoteResponseDto>>> GetNotes()
        {
            var userId = GetUserId();
            var notes = await _context.Notes.
               Where(n =>n.UserId == userId)
               .OrderByDescending(n => n.CreatedAt)
               .Select( n => new NoteResponseDto
               {
                   Id = n.Id,
                   Title = n.Title,
                   Content = n.Content,
                   CreatedAt = n.CreatedAt,
                   UpdatedAt = n.UpdatedAt
               })
               .ToListAsync();

               return Ok(notes);
        }


        // GET: api/notes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<NoteResponseDto>> GetNote(int id)
        {
            var userId = GetUserId();

            var note = await _context.Notes
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

            if (note == null)
                return NotFound();

            return Ok(new NoteResponseDto
            {
                Id = note.Id,
                Title = note.Title,
                Content = note.Content,
                CreatedAt = note.CreatedAt,
                UpdatedAt = note.UpdatedAt
            });
        }

         // POST: api/notes
        [HttpPost]
        public async Task<ActionResult<NoteResponseDto>> CreateNote(CreateNoteDto dto)
        {
            var userId = GetUserId();
            var note = new Note
            {
             Title = dto.Title,
             Content = dto.Content,
             UserId = userId,
             CreatedAt = DateTime.UtcNow   
            };

            _context.Notes.Add(note);
            await _context.SaveChangesAsync();

            var response = new NoteResponseDto
            {
                Id = note.Id,
                Title = note.Title,
                Content = note.Content,
                CreatedAt = note.CreatedAt,
                UpdatedAt = note.UpdatedAt
            };

            return CreatedAtAction(nameof(GetNote), new {id = note.Id}, response);
        }   

    }
}