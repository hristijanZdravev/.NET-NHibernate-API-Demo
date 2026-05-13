using NHibernate;

namespace LibraryNHibernateAPI.Data
{
    public class Repository<T>(NHibernate.ISession session) where T : class
    {
        protected readonly NHibernate.ISession Session = session;

        public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
            => await Session.GetAsync<T>(id, ct);

        public async Task<IList<T>> GetAllAsync(CancellationToken ct = default)
            => await Session.QueryOver<T>().ListAsync(ct);

        public async Task<int> SaveAsync(T entity, CancellationToken ct = default)
            => (int)await Session.SaveAsync(entity, ct);

        public async Task UpdateAsync(T entity, CancellationToken ct = default)
            => await Session.UpdateAsync(entity, ct);

        public async Task DeleteAsync(T entity, CancellationToken ct = default)
            => await Session.DeleteAsync(entity, ct);
    }
}
