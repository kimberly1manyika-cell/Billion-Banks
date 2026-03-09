//EDUV9318080 
//KIMBERLY MANYIKA
using Billion_Banks.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Billion_Banks
{
    public partial class ForgotPassword : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnResetPassword_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text;
            string newPass = txtNewPassword.Text;
            string confirmPass = txtConfirmPassword.Text;

            if (newPass != confirmPass)
            {
                lblMessage.Text = "Passwords dont match";
                pnlMessage.Visible = true;
                return;
            }

            try
            {
                using (var db = new DatabaseHelp())
                {
                    string sql = "UPDATE Customers SET Password = @Pass WHERE Email = @Email";
                    db.ExecuteNonQuery(sql,
                        new System.Data.SqlClient.SqlParameter("@Pass", newPass),
                        new System.Data.SqlClient.SqlParameter("@Email", email));

                    lblMessage.Text = "Password changed! Go login";
                    pnlMessage.Visible = true;
                }
            }
            catch
            {
                lblMessage.Text = "Error changing password";
                pnlMessage.Visible = true;
            }
        }
    }
}