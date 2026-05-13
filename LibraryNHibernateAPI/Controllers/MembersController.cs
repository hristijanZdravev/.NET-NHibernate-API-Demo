using LibraryNHibernateAPI.Data;
using LibraryNHibernateAPI.Domain.DTO;
using LibraryNHibernateAPI.Domain.Model;
using Microsoft.AspNetCore.Mvc;

namespace LibraryNHibernateAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    Repository<Member> repo;
    NHibernate.ISession session;

    public MembersController(NHibernate.ISession session, Repository<Member> repo)
    {
        this.session = session;
        this.repo = repo;
    }

    // GET api/members
    [HttpGet]
    public async Task<IEnumerable<MemberResponse>> GetAll(CancellationToken ct)
        => (await repo.GetAllAsync(ct)).Select(ToResponse);

    // GET api/members/5
    [HttpGet("{id}")]
    public async Task<ActionResult<MemberResponse>> GetById(int id, CancellationToken ct)
    {
        var member = await repo.GetByIdAsync(id, ct);
        return member is null ? NotFound() : Ok(ToResponse(member));
    }

    // GET api/members/active
    [HttpGet("active")]
    public async Task<IEnumerable<MemberResponse>> GetActive(CancellationToken ct)
    {
        var members = await session.QueryOver<Member>()
            .Where(m => m.IsActive)
            .ListAsync<Member>(ct);
        return members.Select(ToResponse);
    }

    // POST api/members
    [HttpPost]
    public async Task<ActionResult<MemberResponse>> Create(
        [FromBody] MemberRequest dto,
        CancellationToken ct)
    {
        var member = new Member
        {
            FirstName   = dto.FirstName,
            LastName    = dto.LastName,
            Email       = dto.Email,
            Phone       = dto.Phone,
            MemberSince = DateTime.UtcNow,
            IsActive    = true
        };

        using var tx = session.BeginTransaction();
        var id = await repo.SaveAsync(member, ct);
        await tx.CommitAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id }, ToResponse(member));
    }

    // PATCH api/members/5/deactivate
    [HttpPatch("{id}/deactivate")]
    public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
    {
        var member = await repo.GetByIdAsync(id, ct);
        if (member is null) return NotFound();

        member.IsActive = false;

        using var tx = session.BeginTransaction();
        await repo.UpdateAsync(member, ct);
        await tx.CommitAsync(ct);

        return NoContent();
    }

    // DELETE api/members/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var member = await repo.GetByIdAsync(id, ct);
        if (member is null) return NotFound();

        using var tx = session.BeginTransaction();
        await repo.DeleteAsync(member, ct);
        await tx.CommitAsync(ct);

        return NoContent();
    }

    private static MemberResponse ToResponse(Member m) =>
        new(m.Id, m.FullName, m.Email, m.Phone, m.MemberSince, m.IsActive);
}
