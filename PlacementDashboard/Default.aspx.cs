
using System;
using System.Web.UI;

namespace PlacementDashboard
{
    public partial class Dashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Code runs when the page loads first time
            }
        }
    }
}
