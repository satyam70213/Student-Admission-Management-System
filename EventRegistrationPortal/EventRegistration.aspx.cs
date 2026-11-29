
using System;

namespace EventRegistrationPortal
{
    public partial class EventRegistration : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void cvTerms_ServerValidate(
            object source,
            System.Web.UI.WebControls.ServerValidateEventArgs args)
        {
            args.IsValid = chkTerms.Checked;
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                lblMessage.Text =
                    "Registration Successful! Welcome, "
                    + txtName.Text + ". Your event is "
                    + ddlEvent.SelectedValue + ".";
            }
        }
    }
}
