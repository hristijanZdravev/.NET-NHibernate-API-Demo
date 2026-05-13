using FluentNHibernate.Mapping;
using LibraryNHibernateAPI.Domain.Model;

namespace LibraryNHibernateAPI.Mappings.Fluent
{
    public class BookMap : ClassMap<Book>
    {
        public BookMap()
        {
            Table("books");

            Id(x => x.Id)
                .Column("id")
                .GeneratedBy.Sequence("books_id_seq");

            Map(x => x.Title)
                .Column("title")
                .Not.Nullable()
                .Length(300);

            Map(x => x.Isbn)
                .Column("isbn")
                .Not.Nullable()
                .Length(20)
                .Unique();

            Map(x => x.PublishedYear)
                .Column("published_year")
                .Not.Nullable();

            Map(x => x.Genre)
                .Column("genre")
                .Not.Nullable()
                .Length(100);

            Map(x => x.TotalCopies)
                .Column("total_copies")
                .Not.Nullable();

            Map(x => x.AvailableCopies)
                .Column("available_copies")
                .Not.Nullable();

            References(x => x.Author)
                .Column("author_id")
                .Not.Nullable()
                .Cascade.None();

            HasMany(x => x.Loans)
                .KeyColumn("book_id")
                .Inverse()
                .Cascade.AllDeleteOrphan();
        }
    }
}
