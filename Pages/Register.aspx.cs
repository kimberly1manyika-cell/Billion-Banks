//EDUV9318080 
//KIMBERLY MANYIKA
using Billion_Banks.Data;
using Billion_Banks.Models;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.EnterpriseServices;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Billion_Banks
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            var fullName = txtFullName.Text.Trim();
            var email = txtEmail.Text.Trim();
            var idNumber = txtIDNumber.Text.Trim();
            var contact = txtContact.Text.Trim();
            var address = txtAddress.Text.Trim();
            var password = txtPassword.Text;
            var securityQuestion = txtSecurityQuestion.Text.Trim();

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowMessage("Please fill in all required fields", "danger");
                return;
            }

            try
            {
                using (var DataHelp = new DatabaseHelp())
                {
                    string checkSql = "SELECT COUNT(*) FROM Customers WHERE Email = @Email";
                    var existingCount = (int)DataHelp.ExecuteScalar(checkSql,
                        new System.Data.SqlClient.SqlParameter("@Email", email));

                    if (existingCount > 0)
                    {
                        ShowMessage("Email already exists. Please use a different email.", "danger");
                        return;
                    }

                    string insertSql = @"INSERT INTO Customers (FullName, Email, IDNumber, ContactDetails, PhysicalAddress, Password, SecurityQuestion, CreatedDate, IsActive) 
                                       VALUES (@FullName, @Email, @IDNumber, @ContactDetails, @PhysicalAddress, @Password, @SecurityQuestion, GETDATE(), 1)";

                    DataHelp.ExecuteNonQuery(insertSql,
                        new System.Data.SqlClient.SqlParameter("@FullName", fullName),
                        new System.Data.SqlClient.SqlParameter("@Email", email),
                        new System.Data.SqlClient.SqlParameter("@IDNumber", idNumber),
                        new System.Data.SqlClient.SqlParameter("@ContactDetails", contact),
                        new System.Data.SqlClient.SqlParameter("@PhysicalAddress", address),
                        new System.Data.SqlClient.SqlParameter("@Password", password),
                        new System.Data.SqlClient.SqlParameter("@SecurityQuestion", securityQuestion));

                    ShowMessage("Account created successfully! You can now login.", "success");

                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Registration failed. Please try again.", "danger");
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

        private void ClearForm()
        {
            txtFullName.Text = "";
            txtEmail.Text = "";
            txtIDNumber.Text = "";
            txtContact.Text = "";
            txtAddress.Text = "";
            txtPassword.Text = "";
            txtSecurityQuestion.Text = "";
        }
    }
}