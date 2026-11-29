
using System;

namespace OnlineEventRegistration
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void valTerms_ServerValidate(
            object source,
            System.Web.UI.WebControls.ServerValidateEventArgs args)
        {
            args.IsValid = chkTerms.Checked;
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            Page.Validate();

            if (Page.IsValid)
            {
                lblMessage.Text =
                    "Registration Successful! Welcome, "
                    + Server.HtmlEncode(txtName.Text)
                    + ". Your event is "
                    + Server.HtmlEncode(ddlEvent.SelectedValue)
                    + ".";

                lblMessage.ForeColor =
                    System.Drawing.Color.Green;
            }
            else
            {
                lblMessage.Text = "";
            }
        }
    }
}
// loved it
