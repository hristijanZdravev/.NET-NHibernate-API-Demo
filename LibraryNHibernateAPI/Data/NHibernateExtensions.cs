using NHibernate;

namespace LibraryNHibernateAPI.Data
{
    /// <summary>
    /// Registers NHibernate ISessionFactory (singleton) and ISession (scoped per HTTP request).
    /// </summary>
    public static class NHibernateExtensions
    {
        public static IServiceCollection AddNHibernate(
        this IServiceCollection services,
        IConfiguration configuration)
        {
            // Session factory is expensive to build — keep it as a singleton.
            services.AddSingleton<ISessionFactory>(_ =>
                NHibernateSessionFactory.GetFactory(configuration));

            // Open a new session per HTTP request and close it when done.
            services.AddScoped<NHibernate.ISession>(sp =>
            {
                var factory = sp.GetRequiredService<ISessionFactory>();
                return factory.OpenSession();
            });

            // Register the generic repository as scoped.
            services.AddScoped(typeof(Repository<>));

            return services;
        }
    }
}
