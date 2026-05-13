-- This file runs once on first container startup.
-- NHibernate SchemaExport will create the actual tables,
-- but we set up the schema and any extensions here.

CREATE SCHEMA IF NOT EXISTS library;

-- Enable UUID generation (optional, NHibernate uses sequences/serial)
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
