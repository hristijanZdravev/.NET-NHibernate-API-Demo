using LibraryNHibernateAPI.Data;
using LibraryNHibernateAPI.Domain.DTO;
using LibraryNHibernateAPI.Domain.Model;
using Microsoft.AspNetCore.Mvc;
using NHibernate;

namespace LibraryNHibernateAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    Repository<Author> repo;
    NHibernate.ISession session;

    public AuthorsController(Repository<Author> repo, NHibernate.ISession session)
    {
        this.repo = repo;
        this.session = session;
    }

    // GET api/authors
    [HttpGet]
    public async Task<IEnumerable<AuthorResponse>> GetAll(CancellationToken ct)
    {
        var authors = await repo.GetAllAsync(ct);
        return authors.Select(ToResponse);
    }

    // GET api/authors/5
    [HttpGet("{id}")]
    public async Task<ActionResult<AuthorResponse>> GetById(int id, CancellationToken ct)
    {
        var author = await repo.GetByIdAsync(id, ct);
        return author is null ? NotFound() : Ok(ToResponse(author));
    }

    // POST api/authors
    [HttpPost]
    public async Task<ActionResult<AuthorResponse>> Create(
        [FromBody] AuthorRequest dto,
        CancellationToken ct)
    {
        var author = new Author
        {
            FirstName   = dto.FirstName,
            LastName    = dto.LastName,
            Nationality = dto.Nationality,
            DateOfBirth = dto.DateOfBirth
        };

        using var tx = session.BeginTransaction();
        var id = await repo.SaveAsync(author, ct);
        await tx.CommitAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id }, ToResponse(author));
    }

    // PUT api/authors/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] AuthorRequest dto, CancellationToken ct)
    {
        var author = await repo.GetByIdAsync(id, ct);
        if (author is null) return NotFound();

        author.FirstName   = dto.FirstName;
        author.LastName    = dto.LastName;
        author.Nationality = dto.Nationality;
        author.DateOfBirth = dto.DateOfBirth;

        using var tx = session.BeginTransaction();
        await repo.UpdateAsync(author, ct);
        await tx.CommitAsync(ct);

        return NoContent();
    }

    // DELETE api/authors/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var author = await repo.GetByIdAsync(id, ct);
        if (author is null) return NotFound();

        using var tx = session.BeginTransaction();
        await repo.DeleteAsync(author, ct);
        await tx.CommitAsync(ct);

        return NoContent();
    }

    private static AuthorResponse ToResponse(Author a) =>
        new(a.Id, a.FullName, a.Nationality, a.DateOfBirth, a.Books.Count);
}
