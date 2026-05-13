using FluentNHibernate.Mapping;
using LibraryNHibernateAPI.Domain.Model;

namespace LibraryNHibernateAPI.Mappings.Fluent
{
    public class LoanMap : ClassMap<Loan>
    {
        public LoanMap()
        {
            Table("loans");

            Id(x => x.Id)
                .Column("id")
                .GeneratedBy.Sequence("loans_id_seq");

            References(x => x.Book)
                .Column("book_id")
                .Not.Nullable()
                .Cascade.None();

            References(x => x.Member)
                .Column("member_id")
                .Not.Nullable()
                .Cascade.None();

            Map(x => x.BorrowedOn)
                .Column("borrowed_on")
                .Not.Nullable();

            Map(x => x.DueDate)
                .Column("due_date")
                .Not.Nullable();

            Map(x => x.ReturnedOn)
                .Column("returned_on")
                .Nullable();

            Map(x => x.IsReturned)
                .Column("is_returned")
                .Not.Nullable();
        }
    }
}
