
using System.Data.SqlClient;
using System.Configuration;

namespace PlacementDashboard
{
    public class DBConnection
    {
        public static SqlConnection GetConnection()
        {
            string cs = ConfigurationManager
                .ConnectionStrings["PlacementDB"]
                .ConnectionString;

            return new SqlConnection(cs);
        }
    }
}
