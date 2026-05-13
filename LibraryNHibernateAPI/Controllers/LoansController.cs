using LibraryNHibernateAPI.Data;
using LibraryNHibernateAPI.Domain.DTO;
using LibraryNHibernateAPI.Domain.Model;
using Microsoft.AspNetCore.Mvc;
using NHibernate;

namespace LibraryNHibernateAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    Repository<Loan> loanRepo;
    Repository<Book>   bookRepo;
    Repository<Member> memberRepo;
    NHibernate.ISession session;

    public LoansController(NHibernate.ISession session, Repository<Member> memberRepo, Repository<Book> bookRepo, Repository<Loan> loanRepo)
    {
        this.session = session;
        this.memberRepo = memberRepo;
        this.bookRepo = bookRepo;
        this.loanRepo = loanRepo;
    }

    // GET api/loans
    [HttpGet]
    public async Task<IEnumerable<LoanResponse>> GetAll(CancellationToken ct)
        => (await loanRepo.GetAllAsync(ct)).Select(ToResponse);

    // GET api/loans/5
    [HttpGet("{id}")]
    public async Task<ActionResult<LoanResponse>> GetById(int id, CancellationToken ct)
    {
        var loan = await loanRepo.GetByIdAsync(id, ct);
        return loan is null ? NotFound() : Ok(ToResponse(loan));
    }

    // GET api/loans/overdue
    [HttpGet("overdue")]
    public async Task<IEnumerable<LoanResponse>> GetOverdue(CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var loans = await session.QueryOver<Loan>()
            .Where(l => !l.IsReturned && l.DueDate < now)
            .ListAsync<Loan>(ct);
        return loans.Select(ToResponse);
    }

    // GET api/loans/member/5
    [HttpGet("member/{memberId}")]
    public async Task<IEnumerable<LoanResponse>> GetByMember(int memberId, CancellationToken ct)
    {
        var loans = await session.QueryOver<Loan>()
            .Where(l => l.Member.Id == memberId)
            .ListAsync<Loan>(ct);
        return loans.Select(ToResponse);
    }

    // POST api/loans  — borrow a book
    [HttpPost]
    public async Task<ActionResult<LoanResponse>> Borrow(
        [FromBody] LoanRequest dto,
        CancellationToken ct)
    {
        var book   = await bookRepo.GetByIdAsync(dto.BookId, ct);
        var member = await memberRepo.GetByIdAsync(dto.MemberId, ct);

        if (book is null)   return BadRequest("Book not found.");
        if (member is null) return BadRequest("Member not found.");
        if (!member.IsActive) return BadRequest("Member account is inactive.");
        if (book.AvailableCopies <= 0) return BadRequest("No copies available.");

        var now = DateTime.UtcNow;
        var loan = new Loan
        {
            Book       = book,
            Member     = member,
            BorrowedOn = now,
            DueDate    = now.AddDays(dto.LoanDays),
            IsReturned = false
        };

        book.AvailableCopies--;

        using var tx = session.BeginTransaction();
        await loanRepo.SaveAsync(loan, ct);
        await bookRepo.UpdateAsync(book, ct);
        await tx.CommitAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = loan.Id }, ToResponse(loan));
    }

    // PATCH api/loans/5/return  — return a book
    [HttpPatch("{id}/return")]
    public async Task<IActionResult> Return(int id, CancellationToken ct)
    {
        var loan = await loanRepo.GetByIdAsync(id, ct);
        if (loan is null) return NotFound();
        if (loan.IsReturned) return BadRequest("Book already returned.");

        loan.IsReturned = true;
        loan.ReturnedOn = DateTime.UtcNow;
        loan.Book.AvailableCopies++;

        using var tx = session.BeginTransaction();
        await loanRepo.UpdateAsync(loan, ct);
        await bookRepo.UpdateAsync(loan.Book, ct);
        await tx.CommitAsync(ct);

        return NoContent();
    }

    private static LoanResponse ToResponse(Loan l) =>
        new(l.Id, l.Book.Title, l.Member.FullName,
            l.BorrowedOn, l.DueDate, l.IsReturned, l.IsOverdue, l.ReturnedOn);
}
