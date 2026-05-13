using LibraryNHibernateAPI.Data;
using LibraryNHibernateAPI.Domain.DTO;
using LibraryNHibernateAPI.Domain.Model;
using Microsoft.AspNetCore.Mvc;
using NHibernate;

namespace LibraryNHibernateAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    Repository<Book> bookRepo;
    Repository<Author> authorRepo;
    NHibernate.ISession session;

    public BooksController(NHibernate.ISession session, Repository<Author> authorRepo, Repository<Book> bookRepo)
    {
        this.session = session;
        this.authorRepo = authorRepo;
        this.bookRepo = bookRepo;
    }


    // GET api/books
    [HttpGet]
    public async Task<IEnumerable<BookResponse>> GetAll(CancellationToken ct)
    {
        var books = await bookRepo.GetAllAsync(ct);
        return books.Select(ToResponse);
    }

    // GET api/books/5
    [HttpGet("{id}")]
    public async Task<ActionResult<BookResponse>> GetById(int id, CancellationToken ct)
    {
        var book = await bookRepo.GetByIdAsync(id, ct);
        return book is null ? NotFound() : Ok(ToResponse(book));
    }

    // GET api/books/genre/Fiction
    [HttpGet("genre/{genre}")]
    public async Task<IEnumerable<BookResponse>> GetByGenre(string genre, CancellationToken ct)
    {
        var books = await session.QueryOver<Book>()
            .WhereRestrictionOn(b => b.Genre).IsInsensitiveLike(genre)
            .ListAsync<Book>(ct);

        return books.Select(ToResponse);
    }

    // POST api/books
    [HttpPost]
    public async Task<ActionResult<BookResponse>> Create(
        [FromBody] BookRequest dto,
        CancellationToken ct)
    {
        var author = await authorRepo.GetByIdAsync(dto.AuthorId, ct);
        if (author is null)
            return BadRequest($"Author with id {dto.AuthorId} not found.");

        var book = new Book
        {
            Title           = dto.Title,
            Isbn            = dto.Isbn,
            PublishedYear   = dto.PublishedYear,
            Genre           = dto.Genre,
            TotalCopies     = dto.TotalCopies,
            AvailableCopies = dto.TotalCopies,
            Author          = author
        };

        using var tx = session.BeginTransaction();
        var id = await bookRepo.SaveAsync(book, ct);
        await tx.CommitAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id }, ToResponse(book));
    }

    // DELETE api/books/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var book = await bookRepo.GetByIdAsync(id, ct);
        if (book is null) return NotFound();

        using var tx = session.BeginTransaction();
        await bookRepo.DeleteAsync(book, ct);
        await tx.CommitAsync(ct);

        return NoContent();
    }

    private static BookResponse ToResponse(Book b) =>
        new(b.Id, b.Title, b.Isbn, b.PublishedYear, b.Genre,
            b.TotalCopies, b.AvailableCopies, b.Author.FullName);
}
