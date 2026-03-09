<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="BillionBanksPages.Dashboard" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Dashboard - Billion Bank</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f5f5f5; }
        .container { max-width: 1200px; margin: 0 auto; }
        .header { background: #2c3e50; color: white; padding: 20px; border-radius: 5px; margin-bottom: 20px; }
        .welcome { font-size: 24px; font-weight: bold; }
        .section { background: white; padding: 20px; border-radius: 5px; margin-bottom: 20px; box-shadow: 0 2px 5px rgba(0,0,0,0.1); }
        .section h2 { color: #2c3e50; border-bottom: 2px solid #ecf0f1; padding-bottom: 10px; }
        .button-group { margin: 20px 0; text-align: center; }
        .button-group .btn { display: inline-block; margin: 5px; padding: 10px 20px; background: #3498db; color: white; text-decoration: none; border: none; border-radius: 4px; cursor: pointer; }
        .button-group .btn:hover { background: #2980b9; }
        .account-item, .transaction-item { padding: 10px; border-bottom: 1px solid #ecf0f1; }
        .account-item:last-child, .transaction-item:last-child { border-bottom: none; }
        .balance { font-weight: bold; color: #27ae60; }
        .amount-positive { color: #27ae60; }
        .amount-negative { color: #e74c3c; }
        .no-data { text-align: center; color: #7f8c8d; font-style: italic; padding: 20px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="header">
                <div class="welcome" id="lblWelcomeBillionaire">
                    Welcome, <asp:Label ID="lblCustomersName" runat="server" Text="Billionaire"></asp:Label>
                </div>
            </div>

            <div class="button-group">
                <asp:Button ID="btnViewDetails" runat="server" Text="View Account Details" CssClass="btn" OnClick="btnViewDetails_Click" ForeColor="#FF0066" BackColor="#9900CC" />
                <asp:Button ID="btnApplyForAccount" runat="server" Text="Apply for New Account" CssClass="btn" OnClick="btnApplyForAccount_Click" ForeColor="#FF0066" BackColor="#9900CC" />
                <asp:Button ID="btnTransferMoney" runat="server" Text="Transfer Money" CssClass="btn" OnClick="btnTransferMoney_Click" ForeColor="#FF0066" BackColor="#9900CC" />
            </div>

            <div class="section">
                <h2 id="lblYourAcoount" style="font-family: 'Arial Black'">Your Accounts</h2>
                <asp:Repeater ID="rptAccounts" runat="server">
                    <ItemTemplate>
                        <div class="account-item">
                            <strong>Account Number:</strong> <%# Eval("AccountNumber") %><br />
                            <strong>Type:</strong> <%# Eval("AccountType") %><br />
                            <strong>Balance:</strong> <span class="balance">R <%# Eval("CurrentBalance", "{0:F2}") %></span>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Label ID="lblNoAccounts" runat="server" Text="No accounts found." Visible="false" CssClass="no-data"></asp:Label>
            </div>

            <div class="section">
                <h2 id="ibiRecentTransactions">Recent Transactions</h2>
                <asp:Repeater ID="rptRecentTransactions" runat="server" OnItemCommand="rptRecentTransactions_ItemCommand">
                    <ItemTemplate>
                        <div class="transaction-item">
                            <strong>Date:</strong> <%# Eval("TransactionDate", "{0:dd MMM yyyy}") %><br />
                            <strong>Description:</strong> <%# Eval("Description") %><br />
                            <strong>Amount:</strong> 
                            <span class='<%# Convert.ToDecimal(Eval("Amount")) >= 0 ? "amount-positive" : "amount-negative" %>'>
                                R <%# Eval("Amount", "{0:F2}") %>
                            </span>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Label ID="lblNoTransactions" runat="server" Text="No recent transactions." Visible="false" CssClass="no-data"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>