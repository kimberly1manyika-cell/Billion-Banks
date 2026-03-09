using Billion_Banks.Data;
using System;

namespace Billion_Banks
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var msg = Request.QueryString["message"];
                if (msg == "Please login first")
                {
                    ShowMessage("Please login to access that page", "danger");
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            var email = txtEmail.Text.Trim();
            var password = txtPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowMessage("Please enter both email and password", "danger");
                return;
            }

            try
            {
                using (var DataHelp = new DatabaseHelp())
                {
                    string sql = "SELECT CustomerID, FullName, Email FROM Customers WHERE Email = @Email AND Password = @Password AND IsActive = 1";

                    var reader = DataHelp.ExecuteReader(sql,
                        new System.Data.SqlClient.SqlParameter("@Email", email),
                        new System.Data.SqlClient.SqlParameter("@Password", password));

                    if (reader.Read())
                    {
                        Session["CustomerID"] = reader["CustomerID"].ToString();
                        Session["FullName"] = reader["FullName"].ToString();
                        Session["Email"] = reader["Email"].ToString();

                        Response.Redirect("~/Pages/Dashboard.aspx");
                    }
                    else
                    {
                        ShowMessage("Invalid email or password", "danger");
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Login failed. Please try again.", "danger");
            }
        }

        private void ShowMessage(string message, string type)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;

            if (type == "success")
                pnlMessage.CssClass = "alert alert-success";
            else
                pnlMessage.CssClass = "alert alert-danger";
        }
    }
}