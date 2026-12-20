using System.Data.Common;

namespace Microsoft.Data.Sqlite
{
    internal class SqliteDataAdapter : DbDataAdapter
    {
        private string sql;
        private SqliteConnection con;

        public SqliteDataAdapter(string sql, SqliteConnection con)
        {
            this.sql = sql;
            this.con = con;
        }
    }
}