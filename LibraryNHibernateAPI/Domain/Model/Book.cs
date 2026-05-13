namespace LibraryNHibernateAPI.Domain.Model
{
    public class Book
    {
        public virtual int Id { get; protected set; }
        public virtual string Title { get; set; } = string.Empty;
        public virtual string Isbn { get; set; } = string.Empty;
        public virtual int PublishedYear { get; set; }
        public virtual string Genre { get; set; } = string.Empty;
        public virtual int TotalCopies { get; set; }
        public virtual int AvailableCopies { get; set; }

        // Many books → one author
        public virtual Author Author { get; set; } = null!;

        // One book → many loans
        public virtual IList<Loan> Loans { get; set; } = new List<Loan>();
    }
}
