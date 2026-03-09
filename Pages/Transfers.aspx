<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Transfers.aspx.cs" Inherits="BillionBanksPages.Transfers" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Transfer Money - Billion Bank</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f5f5f5; }
        .container { max-width: 600px; margin: 0 auto; background: white; padding: 30px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }
        .header { background: #2c3e50; color: white; padding: 15px; border-radius: 5px; margin-bottom: 20px; }
        .form-group { margin-bottom: 15px; }
        label { display: block; margin-bottom: 5px; font-weight: bold; color: #2c3e50; }
        input[type="text"], input[type="number"], select { width: 100%; padding: 8px; border: 1px solid #ddd; border-radius: 4px; box-sizing: border-box; }
        .btn { background: #3498db; color: white; padding: 10px 20px; border: none; border-radius: 4px; cursor: pointer; margin: 5px; }
        .btn:hover { background: #2980b9; }
        .btn-secondary { background: #95a5a6; }
        .btn-secondary:hover { background: #7f8c8d; }
        .message { padding: 10px; border-radius: 4px; margin: 10px 0; }
        .button-group { text-align: center; margin-top: 20px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <!-- Header -->
            <div class="header" style="background-color: #FF00FF">
                <h1>Transfer Money</h1>
                <asp:Label ID="lblCustomerName" runat="server" Text="billionaire"></asp:Label>
            </div>

            <!-- Message Display -->
            <asp:Label ID="lblMessage" runat="server" Text="Make a transfer " CssClass="message"></asp:Label>

            <!-- Transfer Form -->
            <div class="form-group">
                <label for="ddlFromAccount">From Account:</label>
                <asp:DropDownList ID="ddlFromAccount" runat="server" CssClass="form-control">
                    <asp:ListItem>main account</asp:ListItem>
                    <asp:ListItem>savings account</asp:ListItem>
                    <asp:ListItem>easy account</asp:ListItem>
                    <asp:ListItem>eBucks</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="form-group">
                <label for="txtToAccount">To Account Number:</label>
                <asp:TextBox ID="txtToAccount" runat="server" placeholder="Enter recipient account number"></asp:TextBox>
            </div>

            <div class="form-group">
                <label for="txtAmount">Amount (R):</label>
                <asp:TextBox ID="txtAmount" runat="server" TextMode="Number" step="0.01" placeholder="0.00"></asp:TextBox>
            </div>

            <!-- Transfer Button -->
            <div class="form-group">
                <asp:Button ID="btnTransfer" runat="server" Text="Transfer Money" CssClass="btn" OnClick="btnTransfer_Click" />
            </div>

            <!-- Navigation Buttons -->
            <div class="button-group">
                <asp:Button ID="btnViewDetails" runat="server" Text="View Account Details" CssClass="btn btn-secondary" OnClick="btnViewDetails_Click" BackColor="#9900FF" />
                <asp:Button ID="btnApplyForAccount" runat="server" Text="Apply for New Account" CssClass="btn btn-secondary" OnClick="btnApplyForAccount_Click" BackColor="#9900CC" />
                <asp:Button ID="btnBackToDashboard" runat="server" Text="Back to Dashboard" CssClass="btn btn-secondary" OnClick="btnBackToDashboard_Click" BackColor="#9900CC" />
            </div>
        </div>
    </form>
</body>
</html>