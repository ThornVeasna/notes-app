using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotesApi.DTOs;
using NotesApi.Models;
using NotesApi.Repositories;

namespace NotesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotesController : ControllerBase
{
    private readonly INoteRepository _noteRepository;

    public NotesController(INoteRepository noteRepository)
    {
        _noteRepository = noteRepository;
    }

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new InvalidOperationException("User id claim missing."));

    [HttpGet]
    public async Task<ActionResult<IEnumerable<NoteSummaryResponse>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] string sortBy = "UpdatedAt",
        [FromQuery] bool descending = true)
    {
        var options = new NoteQueryOptions { Search = search, SortBy = sortBy, Descending = descending };
        var notes = await _noteRepository.GetAllForUserAsync(CurrentUserId, options);

        var result = notes.Select(n => new NoteSummaryResponse
        {
            Id = n.Id,
            Title = n.Title,
            CreatedAt = n.CreatedAt,
            UpdatedAt = n.UpdatedAt
        });

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<NoteResponse>> GetById(int id)
    {
        var note = await _noteRepository.GetByIdAsync(id, CurrentUserId);
        if (note is null) return NotFound();

        return Ok(ToResponse(note));
    }

    [HttpPost]
    public async Task<ActionResult<NoteResponse>> Create(CreateNoteRequest request)
    {
        var now = DateTime.UtcNow;
        var note = new Note
        {
            UserId = CurrentUserId,
            Title = request.Title,
            Content = request.Content,
            CreatedAt = now,
            UpdatedAt = now
        };

        note.Id = await _noteRepository.CreateAsync(note);

        return CreatedAtAction(nameof(GetById), new { id = note.Id }, ToResponse(note));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<NoteResponse>> Update(int id, UpdateNoteRequest request)
    {
        var existing = await _noteRepository.GetByIdAsync(id, CurrentUserId);
        if (existing is null) return NotFound();

        existing.Title = request.Title;
        existing.Content = request.Content;
        existing.UpdatedAt = DateTime.UtcNow;

        await _noteRepository.UpdateAsync(existing);

        return Ok(ToResponse(existing));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _noteRepository.DeleteAsync(id, CurrentUserId);
        if (!deleted) return NotFound();

        return NoContent();
    }

    private static NoteResponse ToResponse(Note note) => new()
    {
        Id = note.Id,
        Title = note.Title,
        Content = note.Content,
        CreatedAt = note.CreatedAt,
        UpdatedAt = note.UpdatedAt
    };
}
