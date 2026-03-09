//EDUV9318080 
//KIMBERLY MANYIKA 
using System;
using System.Data.SqlClient;

namespace BillionBanksPages
{
    public partial class Transfers : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["CustomerID"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;

            }
            if (!IsPostBack)

                LoadCustomersData();
                LoadRecentTransactions();
                LoadAccounts();
        }

        private void LoadCustomersData()
        {
            if (Session["FullName"] != null)
            {
                lblCustomerName.Text = "Welcome, " + Session["FullName"].ToString();
            }
        }

        private void LoadAccounts()
        {
            int customersID = Convert.ToInt32(Session["CustomersID"]);
            using (SqlConnection connection = new SqlConnection("Server=localhost;Database=BillionBank;Integrated Security=True;Connect Timeout=30;"))
            {
                connection.Open();
                string sql = "SELECT AccountID, AccountNumber, AccountType, CurrentBalance FROM Accounts WHERE CustomerID = @CustomerID";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@CustomersID", customersID);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        ddlFromAccount.DataSource = reader;
                        ddlFromAccount.DataTextField = "AccountNumber";
                        ddlFromAccount.DataValueField = "AccountID";
                        ddlFromAccount.DataBind();
                    }
                }
            }
        }
        private void LoadRecentTransactions()
        {
            int customersID = Convert.ToInt32(Session["customerID"]);
            using (SqlConnection connection = new SqlConnection("Server=localhost;Database=BillionBank;Integrated Security=True;Connect Timeout=30;"))
            {
                connection.Open();
                string sql = "SELECT TOP 5 TransactionDate, Description, Amount FROM Transactions WHERE CustomerID = @CustomerID ORDER BY TransactionDate DESC";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@CustomersID", customersID);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        ddlFromAccount.DataSource = reader; // Using the existing dropdown
                        ddlFromAccount.DataTextField = "AccountNumber";
                        ddlFromAccount.DataValueField = "AccountID";
                        ddlFromAccount.DataBind();


                    }
                }
            }
        }

     protected void btnViewDetails_Click(object sender, EventArgs e)
        {
            Response.Redirect("AccountDetails.aspx");
        }

        protected void btnApplyForAccount_Click(object sender, EventArgs e)
        {
            Response.Redirect("ApplyForAccount.aspx");
        }

        protected void btnTransfer_Click(object sender, EventArgs e)
        {
            try
            {
                string fromAccount = ddlFromAccount.Text;
                string toAccount = txtToAccount.Text;
                decimal amount = decimal.Parse(txtAmount.Text);
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
            }


        protected void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            Response.Redirect("Dashboard.aspx");
        }//jbkvhkfydtsff
    }
}
