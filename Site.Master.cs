using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Billion_Banks
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CheckUserLogin();
        }

        private void CheckUserLogin()
        {
            var customerId = Session["CustomerID"];

            if (customerId != null)
            {
                pnlAuthenticated.Visible = true;
                pnlAnonymous.Visible = false;
            }
            else
            {
                pnlAuthenticated.Visible = false;
                pnlAnonymous.Visible = true;
            }
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Remove("CustomerID");
            Session.Remove("FullName");
            Session.RemoveAll();

            try
            {
                System.Web.Security.FormsAuthentication.SignOut();
            }
            catch
            {
            }

            Response.Redirect("Login.aspx?msg=loggedout");
        }

        protected void btnHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }

        protected void lnkLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        protected void lnkRegister_Click(object sender, EventArgs e)
        {
            Response.Redirect("Register.aspx");
        }
    }
}