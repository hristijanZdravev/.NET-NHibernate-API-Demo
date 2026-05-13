using FluentNHibernate.Mapping;
using LibraryNHibernateAPI.Domain.Model;

namespace LibraryNHibernateAPI.Mappings.Fluent
{
    public class MemberMap : ClassMap<Member>
    {
        public MemberMap()
        {
            Table("members");

            Id(x => x.Id)
                .Column("id")
                .GeneratedBy.Sequence("members_id_seq");

            Map(x => x.FirstName)
                .Column("first_name")
                .Not.Nullable()
                .Length(100);

            Map(x => x.LastName)
                .Column("last_name")
                .Not.Nullable()
                .Length(100);

            Map(x => x.Email)
                .Column("email")
                .Not.Nullable()
                .Length(200)
                .Unique();

            Map(x => x.Phone)
                .Column("phone")
                .Not.Nullable()
                .Length(30);

            Map(x => x.MemberSince)
                .Column("member_since")
                .Not.Nullable();

            Map(x => x.IsActive)
                .Column("is_active")
                .Not.Nullable();

            HasMany(x => x.Loans)
                .KeyColumn("member_id")
                .Inverse()
                .Cascade.AllDeleteOrphan();
        }
    }
}
