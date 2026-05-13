using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using LibraryNHibernateAPI.Mappings.Fluent;
using NHibernate;
using NHibernate.Dialect;
using NHibernate.Driver;
using NHibernate.Tool.hbm2ddl;

namespace LibraryNHibernateAPI.Data
{
    public static class NHibernateSessionFactory
    {
        private static ISessionFactory? _factory;
        private static readonly object _lock = new();

        public static ISessionFactory GetFactory(IConfiguration config)
        {
            if (_factory != null)
                return _factory;

            lock (_lock)
            {
                if (_factory == null)
                {
                    _factory = BuildFactory(config);
                }
            }

            return _factory;
        }

        private static ISessionFactory BuildFactory(IConfiguration config)
        {
            var connectionString = config.GetConnectionString("LibraryDb")
                ?? throw new InvalidOperationException(
                    "Connection string 'LibraryDb' not found.");

            return Fluently.Configure()

                // DATABASE
                .Database(
                    PostgreSQLConfiguration.Standard
                        .ConnectionString(connectionString)
                        .Dialect<PostgreSQL83Dialect>()
                        .Driver<NpgsqlDriver>()
                        .ShowSql()
                        .FormatSql()
                )

                // MAPPINGS
                .Mappings(m =>
                {
                    m.FluentMappings
                        .AddFromAssemblyOf<AuthorMap>();

                    // Optional: XML (.hbm.xml) mappings
                    // Uncomment if you want to use XML mappings too.
                    /*
                    m.HbmMappings
                        .AddFromAssemblyOf<Program>();
                    */
                })

                // SCHEMA GENERATION
                .ExposeConfiguration(cfg =>
                {
                    var schemaExport = new SchemaExport(cfg);

                    schemaExport.Drop(
                        useStdOut: false,
                        execute: true);

                    schemaExport.Create(
                        useStdOut: false,
                        execute: true);
                })

                .BuildSessionFactory();
        }
    }
}
