
using System;
using System.Data.Common;
using System.Data.SqlClient;

namespace PlacementDashboard
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();
                    Response.Write("Database Connected Successfully!");
                }
            }
        }
    }
}
