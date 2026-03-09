using System;
using System.Data.SqlClient;

namespace BillionBanksPages
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["CustomerID"] == null)
            {
                Response.Redirect("~/Login.aspx?message=Please Login First");
                return;
            }
            if (!IsPostBack)
            {
                LoadCustomersData();
                LoadAccounts();
                LoadRecentTransactions();

            }

        }
        private void LoadCustomersData()
        {
            if (Session["FullName"] != null)
            {
                lblCustomersName.Text = Session["FullName"].ToString();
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
                        rptAccounts.DataSource = reader;
                        rptAccounts.DataBind();

                    }
                }
            }
        }


        private void LoadRecentTransactions()
        {
            int customersID = Convert.ToInt32(Session["CustomersID"]);
            using (SqlConnection connection = new SqlConnection("Server=localhost;Database=BillionBank;Integrated Security=True;Connect Timeout=30;"))
           
            {
                connection.Open();

                string sql = "SELECT TOP 5 TransactionDate, Description, Amount FROM Transactions WHERE CustomerID = @CustomerID ORDER BY TransactionDate DESC";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@CustomersID", customersID);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {

                        rptRecentTransactions.DataSource = reader;
                        rptRecentTransactions.DataBind();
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

        protected void btnTransferMoney_Click(object sender, EventArgs e)
        {
            {
                Response.Redirect("Transfer.aspx");
            }
        }

        protected void rptRecentTransactions_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {

        }
    }
}