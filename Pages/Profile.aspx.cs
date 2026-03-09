//EDUV9318080 
//KIMBERLY MANYIKA
using Billion_Banks.Data;
using System;

namespace Billion_Banks.Pages
{
    public partial class Profile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["CustomerID"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadProfileData();
            }
        }

        private void LoadProfileData()
        {
            int customerId = Convert.ToInt32(Session["CustomerID"]);

            using (var DataHelp = new DatabaseHelp())
            {
                string sql = @"SELECT Email, FullName, IDNumber, ContactDetails, PhysicalAddress, 
                                      SecurityQuestion, CreatedDate, 
                                      (SELECT COUNT(*) FROM Accounts WHERE CustomerID = @CustomerID) as AccountCount
                               FROM Customers 
                               WHERE CustomerID = @CustomerID";

                var reader = DataHelp.ExecuteReader(sql, new System.Data.SqlClient.SqlParameter("@CustomerID", customerId));

                if (reader.Read())
                {
                    txtEmail.Text = reader["Email"].ToString();
                    txtFullName.Text = reader["FullName"].ToString();
                    txtIDNumber.Text = reader["IDNumber"].ToString();
                    txtContact.Text = reader["ContactDetails"].ToString();
                    txtAddress.Text = reader["PhysicalAddress"].ToString();
                    lblSecurityQuestion.Text = reader["SecurityQuestion"].ToString();
                    lblMemberSince.Text = Convert.ToDateTime(reader["CreatedDate"]).ToString("MMMM dd, yyyy");
                    lblTotalAccounts.Text = reader["AccountCount"].ToString();
                }
                reader.Close();
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int customerId = Convert.ToInt32(Session["CustomerID"]);

            using (var DataHelp = new DatabaseHelp())
            {
                string sql = @"UPDATE Customers 
                               SET FullName = @FullName, ContactDetails = @ContactDetails, 
                                   PhysicalAddress = @PhysicalAddress 
                               WHERE CustomerID = @CustomerID";

                DataHelp.ExecuteNonQuery(sql,
                    new System.Data.SqlClient.SqlParameter("@FullName", txtFullName.Text),
                    new System.Data.SqlClient.SqlParameter("@ContactDetails", txtContact.Text),
                    new System.Data.SqlClient.SqlParameter("@PhysicalAddress", txtAddress.Text),
                    new System.Data.SqlClient.SqlParameter("@CustomerID", customerId));

                ShowMessage("Profile updated successfully", "success");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Dashboard.aspx");
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProfileData();
            ShowMessage("Data refreshed", "info");
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            Response.Redirect("ChangePassword.aspx");
        }

        private void ShowMessage(string message, string type)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;

            if (type == "success")
                pnlMessage.CssClass = "alert alert-success alert-dismissible";
            else if (type == "info")
                pnlMessage.CssClass = "alert alert-info alert-dismissible";
            else
                pnlMessage.CssClass = "alert alert-danger alert-dismissible";
        }
    }
}