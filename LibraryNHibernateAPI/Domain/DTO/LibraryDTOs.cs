namespace LibraryNHibernateAPI.Domain.DTO
{
    // ── Author ────────────────────────────────────────────────────────────────────
    public record AuthorRequest(
        string FirstName,
        string LastName,
        string? Nationality,
        DateTime DateOfBirth);

    public record AuthorResponse(
        int Id,
        string FullName,
        string? Nationality,
        DateTime DateOfBirth,
        int BookCount);


    // ── Book ──────────────────────────────────────────────────────────────────────

    public record BookRequest(
        string Title,
        string Isbn,
        int PublishedYear,
        string Genre,
        int TotalCopies,
        int AuthorId);

    public record BookResponse(
        int Id,
        string Title,
        string Isbn,
        int PublishedYear,
        string Genre,
        int TotalCopies,
        int AvailableCopies,
        string AuthorName);


    // ── Member ────────────────────────────────────────────────────────────────────

    public record MemberRequest(
        string FirstName,
        string LastName,
        string Email,
        string Phone);

    public record MemberResponse(
        int Id,
        string FullName,
        string Email,
        string Phone,
        DateTime MemberSince,
        bool IsActive);


    // ── Loan ──────────────────────────────────────────────────────────────────────

    public record LoanRequest(
        int BookId,
        int MemberId,
        int LoanDays = 14);

    public record LoanResponse(
        int Id,
        string BookTitle,
        string MemberName,
        DateTime BorrowedOn,
        DateTime DueDate,
        bool IsReturned,
        bool IsOverdue,
        DateTime? ReturnedOn);
}
