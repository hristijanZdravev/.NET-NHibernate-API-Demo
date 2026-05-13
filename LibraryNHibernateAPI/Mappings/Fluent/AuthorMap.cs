using FluentNHibernate.Mapping;
using LibraryNHibernateAPI.Domain.Model;

namespace LibraryNHibernateAPI.Mappings.Fluent
{
    public class AuthorMap : ClassMap<Author>
    {
        public AuthorMap()
        {
            Table("authors");

            Id(x => x.Id)
                .Column("id")
                .GeneratedBy.Sequence("authors_id_seq");

            Map(x => x.FirstName)
                .Column("first_name")
                .Not.Nullable()
                .Length(100);

            Map(x => x.LastName)
                .Column("last_name")
                .Not.Nullable()
                .Length(100);

            Map(x => x.Nationality)
                .Column("nationality")
                .Nullable()
                .Length(100);

            Map(x => x.DateOfBirth)
                .Column("date_of_birth")
                .Not.Nullable();

            HasMany(x => x.Books)
                .KeyColumn("author_id")
                .Inverse()
                .Cascade.AllDeleteOrphan();
        }
    }
}
