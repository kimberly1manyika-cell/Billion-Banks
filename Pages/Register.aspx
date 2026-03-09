<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="Billion_Banks.Register" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Register - Billion Bank</title>
    <style>
        body {
            margin: 0;
            padding: 0;
            font-family: Arial, sans-serif;
            background: linear-gradient(135deg, #6a0dad, #8e24aa);
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px 0;
        }
        .register-container {
            background: white;
            padding: 40px;
            border-radius: 10px;
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);
            width: 100%;
            max-width: 500px;
        }
        .logo {
            text-align: center;
            color: #6a0dad;
            font-size: 28px;
            font-weight: bold;
            margin-bottom: 30px;
        }
        .form-group {
            margin-bottom: 15px;
        }
        .form-group label {
            display: block;
            margin-bottom: 5px;
            color: #333;
            font-weight: bold;
        }
        .form-control {
            width: 100%;
            padding: 10px;
            border: 2px solid #ddd;
            border-radius: 5px;
            font-size: 14px;
            box-sizing: border-box;
        }
        .form-control:focus {
            border-color: #6a0dad;
            outline: none;
        }
        .btn-register {
            width: 100%;
            padding: 12px;
            background: #6a0dad;
            color: white;
            border: none;
            border-radius: 5px;
            font-size: 16px;
            cursor: pointer;
            margin-top: 10px;
        }
        .btn-register:hover {
            background: #5a0c9d;
        }
        .links {
            text-align: center;
            margin-top: 20px;
        }
        .links a {
            color: #6a0dad;
            text-decoration: none;
        }
        .links a:hover {
            text-decoration: underline;
        }
        .alert {
            padding: 10px;
            border-radius: 5px;
            margin-bottom: 20px;
            text-align: center;
        }
        .alert-success {
            background: #e8f5e8;
            color: #2e7d32;
            border: 1px solid #c8e6c9;
        }
        .alert-danger {
            background: #ffebee;
            color: #c62828;
            border: 1px solid #ffcdd2;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="register-container">
            <div class="logo">Create Account</div>
            
            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
                <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
            </asp:Panel>

            <div class="form-group">
                <asp:Label ID="lblFullName" runat="server" Text="Full Name"></asp:Label>
                <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" required="true"></asp:TextBox>
            </div>

            <div class="form-group">
                <asp:Label ID="lblEmail" runat="server" Text="Email Address"></asp:Label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" required="true"></asp:TextBox>
            </div>

            <div class="form-group">
                <asp:Label ID="lblIDNumber" runat="server" Text="ID Number"></asp:Label>
                <asp:TextBox ID="txtIDNumber" runat="server" CssClass="form-control" required="true"></asp:TextBox>
            </div>

            <div class="form-group">
                <asp:Label ID="lblContact" runat="server" Text="Phone Number"></asp:Label>
                <asp:TextBox ID="txtContact" runat="server" CssClass="form-control" required="true"></asp:TextBox>
            </div>

            <div class="form-group">
                <asp:Label ID="lblAddress" runat="server" Text="Physical Address"></asp:Label>
                <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" required="true"></asp:TextBox>
            </div>

            <div class="form-group">
                <asp:Label ID="lblPassword" runat="server" Text="Password"></asp:Label>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" required="true"></asp:TextBox>
            </div>

            <div class="form-group">
                <asp:Label ID="lblSecurityQuestion" runat="server" Text="Security Question"></asp:Label>
                <asp:TextBox ID="txtSecurityQuestion" runat="server" CssClass="form-control" required="true"></asp:TextBox>
            </div>

            <asp:Button ID="btnRegister" runat="server" Text="Create Account" CssClass="btn-register" OnClick="btnRegister_Click" />

            <div class="links">
                <asp:HyperLink ID="lnkLogin" runat="server" NavigateUrl="~/Login.aspx">Already have an account? Sign In</asp:HyperLink>
            </div>
        </div>
    </form>
</body>
</html>