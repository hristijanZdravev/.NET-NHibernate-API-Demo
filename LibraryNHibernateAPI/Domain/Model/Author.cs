namespace LibraryNHibernateAPI.Domain.Model
{
    public class Author
    {
        public virtual int Id { get; protected set; }
        public virtual string FirstName { get; set; } = string.Empty;
        public virtual string LastName { get; set; } = string.Empty;
        public virtual string? Nationality { get; set; }
        public virtual DateTime DateOfBirth { get; set; }
        public virtual IList<Book> Books { get; set; } = new List<Book>();

        public virtual string FullName => $"{FirstName} {LastName}";
    }

}
