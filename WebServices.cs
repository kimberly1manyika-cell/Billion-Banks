//EDUV9318080 
//KIMBERLY MANYIKA
using System;
using System.Data.SqlClient;
using System.Web.Services;

namespace Billion_Banks
{
    [WebService(Namespace = "http://mybank.com/")]
    public class WebServices : WebService
    {
        [WebMethod]
        public string RegisterCustomer(string email, string password, string fullName, string idNumber, string address, int PhoneNumber, string securityQuestion, string securityAnswer)
        {
            try
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["BillionBankConnection"].ConnectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"INSERT INTO Customers (Email, Password, FullName, IDNumber, Address, PhoneNumber, SecurityQuestion, SecurityAnswer) 
                                  VALUES (@Email, @Password, @FullName, @IDNumber, @Address, @PhoneNumber, @SecurityQuestion, @SecurityAnswer);
                                  SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@Password", password);
                        command.Parameters.AddWithValue("@FullName", fullName);
                        command.Parameters.AddWithValue("@IDNumber", idNumber);
                        command.Parameters.AddWithValue("@Address", address);
                        command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                        command.Parameters.AddWithValue("@SecurityQuestion", securityQuestion);
                        command.Parameters.AddWithValue("@SecurityAnswer", securityAnswer);

                        int customerId = Convert.ToInt32(command.ExecuteScalar());

                        CreateInitialAccount(customerId, connection);

                        return "SUCCESS:" + customerId;
                    }
                }
            }
            catch (Exception ex)
            {
                return "ERROR:" + ex.Message;
            }
        }

        [WebMethod]
        public string TransferMoney(int sourceAccountId, int destinationAccountId, decimal amount, string description)
        {
            try
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["BillionBankConnection"].ConnectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            string checkBalanceSql = "SELECT CurrentBalance FROM Accounts WHERE AccountID = @AccountID";
                            decimal currentBalance;

                            using (SqlCommand checkCommand = new SqlCommand(checkBalanceSql, connection, transaction))
                            {
                                checkCommand.Parameters.AddWithValue("@AccountID", sourceAccountId);
                                currentBalance = Convert.ToDecimal(checkCommand.ExecuteScalar());
                            }

                            if (currentBalance < amount)
                            {
                                transaction.Rollback();
                                return "ERROR:Insufficient funds";
                            }

                            string deductSql = "UPDATE Accounts SET CurrentBalance = CurrentBalance - @Amount WHERE AccountID = @AccountID";
                            using (SqlCommand deductCommand = new SqlCommand(deductSql, connection, transaction))
                            {
                                deductCommand.Parameters.AddWithValue("@Amount", amount);
                                deductCommand.Parameters.AddWithValue("@AccountID", sourceAccountId);
                                deductCommand.ExecuteNonQuery();
                            }

                            string addSql = "UPDATE Accounts SET CurrentBalance = CurrentBalance + @Amount WHERE AccountID = @AccountID";
                            using (SqlCommand addCommand = new SqlCommand(addSql, connection, transaction))
                            {
                                addCommand.Parameters.AddWithValue("@Amount", amount);
                                addCommand.Parameters.AddWithValue("@AccountID", destinationAccountId);
                                addCommand.ExecuteNonQuery();
                            }

                            string recordSql = @"INSERT INTO Transactions (SourceAccountID, DestinationAccountID, TransferAmount, Description) 
                                               VALUES (@SourceAccountID, @DestinationAccountID, @TransferAmount, @Description)";
                            using (SqlCommand recordCommand = new SqlCommand(recordSql, connection, transaction))
                            {
                                recordCommand.Parameters.AddWithValue("@SourceAccountID", sourceAccountId);
                                recordCommand.Parameters.AddWithValue("@DestinationAccountID", destinationAccountId);
                                recordCommand.Parameters.AddWithValue("@TransferAmount", amount);
                                recordCommand.Parameters.AddWithValue("@Description", description);
                                recordCommand.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            WriteToLog($"Money transferred: R{amount} from {sourceAccountId} to {destinationAccountId}");
                            return "SUCCESS:Transfer completed";
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return "ERROR:" + ex.Message;
            }
        }

        [WebMethod]
        public string GetAccountBalance(int accountId)
        {
            try
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["BillionBankConnection"].ConnectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT CurrentBalance FROM Accounts WHERE AccountID = @AccountID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@AccountID", accountId);
                        object result = command.ExecuteScalar();

                        if (result != null)
                        {
                            return "SUCCESS:" + Convert.ToDecimal(result).ToString("F2");
                        }
                        else
                        {
                            return "ERROR:Account not found";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return "ERROR:" + ex.Message;
            }
        }

        [WebMethod]
        public string CustomerLogin(string email, string password)
        {
            try
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["BillionBankConnection"].ConnectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT CustomerID, FullName FROM Customers WHERE Email = @Email AND Password = @Password AND IsActive = 1";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string customerInfo = $"{reader["CustomerID"]}|{reader["FullName"]}";
                                return "SUCCESS:" + customerInfo;
                            }
                            else
                            {
                                return "ERROR:Invalid email or password";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return "ERROR:" + ex.Message;
            }
        }

        [WebMethod]
        public string GetCustomerAccounts(int customerId)
        {
            try
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["BillionBankConnection"].ConnectionString;
                string accountsList = "";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT AccountNumber, AccountType, CurrentBalance FROM Accounts WHERE CustomerID = @CustomerID AND IsActive = 1";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@CustomerID", customerId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string account = $"{reader["AccountNumber"]},{reader["AccountType"]},{reader["CurrentBalance"]}";
                                accountsList += account + ";";
                            }
                        }
                    }
                }

                return "SUCCESS:" + accountsList.TrimEnd(';');
            }
            catch (Exception ex)
            {
                return "ERROR:" + ex.Message;
            }
        }

        private void CreateInitialAccount(int customerId, SqlConnection connection)
        {
            string accountNumber = "BB" + DateTime.Now.ToString("yyyyMMddHHmmss");
            decimal initialBalance = 100.00M;

            string sql = "INSERT INTO Accounts (CustomerID, AccountNumber, CurrentBalance) VALUES (@CustomerID, @AccountNumber, @CurrentBalance)";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@CustomerID", customerId);
                command.Parameters.AddWithValue("@AccountNumber", accountNumber);
                command.Parameters.AddWithValue("@CurrentBalance", initialBalance);
                command.ExecuteNonQuery();
            }
        }

        private void WriteToLog(string message)
        {
            try
            {
                string logPath = @"C:\BillionBankLogs\service_log.txt";
                System.IO.Directory.CreateDirectory(@"C:\BillionBankLogs\");
                string logEntry = $"{DateTime.Now}: {message}\n";
                System.IO.File.AppendAllText(logPath, logEntry);
            }
            catch
            {
            }
        }
    }
}