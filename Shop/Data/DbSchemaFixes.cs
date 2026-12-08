using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Shop.Data
{
    public static class DbSchemaFixes
    {
        /// <summary>
        /// EnsureCreated does not alter existing tables — add missing columns safely.
        /// </summary>
        public static async Task EnsureOrderDetailQuantityAsync(AppDBContent db)
        {
            if (db.Database.IsSqlite())
            {
                await using var conn = db.Database.GetDbConnection();
                if (conn.State != ConnectionState.Open)
                    await conn.OpenAsync();

                var names = new HashSet<string>();
                await using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "PRAGMA table_info('OrderDetail');";
                    await using var reader = await cmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                        names.Add(reader.GetString(1));
                }

                if (!names.Contains("quantity"))
                {
                    await db.Database.ExecuteSqlRawAsync(
                        "ALTER TABLE OrderDetail ADD COLUMN quantity INTEGER NOT NULL DEFAULT 1;");
                }

                return;
            }

            if (db.Database.IsSqlServer())
            {
                await db.Database.ExecuteSqlRawAsync(@"
IF COL_LENGTH('OrderDetail', 'quantity') IS NULL
    ALTER TABLE OrderDetail ADD quantity INT NOT NULL CONSTRAINT DF_OrderDetail_quantity DEFAULT(1);");
            }
        }
    }
}
