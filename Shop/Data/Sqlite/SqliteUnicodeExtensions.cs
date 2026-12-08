using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace Shop.Data.Sqlite
{
    /// <summary>
    /// Registers SQLite function lower_u() that uses .NET culture-aware ToLowerInvariant
    /// so Cyrillic search can run in SQL instead of loading all rows into memory.
    /// </summary>
    public static class SqliteFunctions
    {
        public static string LowerU(string value) =>
            throw new InvalidOperationException("lower_u is translated by EF Core / SQLite.");
    }

    public sealed class SqliteUnicodeConnectionInterceptor : DbConnectionInterceptor
    {
        public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
        {
            Register(connection);
            base.ConnectionOpened(connection, eventData);
        }

        public override Task ConnectionOpenedAsync(
            DbConnection connection,
            ConnectionEndEventData eventData,
            CancellationToken cancellationToken = default)
        {
            Register(connection);
            return base.ConnectionOpenedAsync(connection, eventData, cancellationToken);
        }

        private static void Register(DbConnection connection)
        {
            if (connection is SqliteConnection sqlite)
            {
                sqlite.CreateFunction("lower_u", (string value) =>
                    string.IsNullOrEmpty(value) ? value : value.ToLowerInvariant());
            }
        }
    }
}
