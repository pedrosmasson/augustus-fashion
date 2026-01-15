using System.Data;
using System.Data.SqlClient;

namespace Augustus_Fashion.DAO
{
    class conexao
    {
        const string connString =
        @"Data Source=yourPc;Initial Catalog=yourDb;User ID=yourId; pwd=yourPwd";

        public static SqlConnection conn = null;

        public IDbConnection Connection() =>
            new SqlConnection(connString);
    }
}