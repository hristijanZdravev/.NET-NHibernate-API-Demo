using FluentNHibernate;

namespace LibraryNHibernateAPI.Domain.Model
{
    public class Loan
    {
        public virtual int Id { get; protected set; }
        public virtual Book Book { get; set; } = null!;
        public virtual Member Member { get; set; } = null!;
        public virtual DateTime BorrowedOn { get; set; }
        public virtual DateTime DueDate { get; set; }
        public virtual DateTime? ReturnedOn { get; set; }
        public virtual bool IsReturned { get; set; }

        public virtual bool IsOverdue =>
            !IsReturned && DueDate < DateTime.UtcNow;
    }
}
