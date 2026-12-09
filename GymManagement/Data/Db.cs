using System.Data;
using Microsoft.Data.SqlClient;

namespace GymManagement.Data;

public static class Db
{
    private const string ConnStr =
        "Data Source=localhost;Initial Catalog=GymManagement;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

    public static SqlConnection Create() => new SqlConnection(ConnStr);

    public static SqlCommand Proc(string procName, SqlConnection conn) =>
        new SqlCommand(procName, conn) { CommandType = CommandType.StoredProcedure };
}
