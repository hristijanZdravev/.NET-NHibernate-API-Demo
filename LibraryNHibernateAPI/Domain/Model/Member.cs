namespace LibraryNHibernateAPI.Domain.Model
{
    public class Member
    {
        public virtual int Id { get; protected set; }
        public virtual string FirstName { get; set; } = string.Empty;
        public virtual string LastName { get; set; } = string.Empty;
        public virtual string Email { get; set; } = string.Empty;
        public virtual string Phone { get; set; } = string.Empty;
        public virtual DateTime MemberSince { get; set; }
        public virtual bool IsActive { get; set; }

        // One member → many loans
        public virtual IList<Loan> Loans { get; set; } = new List<Loan>();

        public virtual string FullName => $"{FirstName} {LastName}";
    }
}
