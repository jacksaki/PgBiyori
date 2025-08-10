using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PgBiyoriCmd
{
    public static class Extensions
    {
        public static string GetSchemaName(this AppConfig config, string? alias, string? schemaName)
        {
            if (!string.IsNullOrEmpty(alias))
            {
                var db = config.GetDbConfig(alias);
                if (db == null)
                {
                    throw new ArgumentException($"Database configuration for alias '{alias}' not found.");
                }
                return db.Schema;
            }
            else
            {
                return schemaName ?? "public";
            }
        }
        public static string GetConnectionString(this AppConfig config, string? alias, string? connectionString)
        {
            if (string.IsNullOrEmpty(alias) && string.IsNullOrEmpty(connectionString))
            {
                throw new ArgumentException("Either alias or connection string must be provided.");
            }

            if (!string.IsNullOrEmpty(alias))
            {
                var db = config.GetDbConfig(alias);
                if (db == null)
                {
                    throw new ArgumentException($"Database configuration for alias '{alias}' not found.");
                }
                return db.ConnectionString;
            }
            else
            {
                return connectionString!;
            }
        }
    }
}
