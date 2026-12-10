using System.Data;
using Microsoft.Data.SqlClient;

namespace GymManagement.Data;

public static class Db
{
    private const string ConnStr = "Data Source=.;Initial Catalog=GymManagement;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0;";

    public static SqlConnection Create() => new SqlConnection(ConnStr);

    public static SqlCommand Proc(string procName, SqlConnection conn) =>
        new SqlCommand(procName, conn) { CommandType = CommandType.StoredProcedure };
}
