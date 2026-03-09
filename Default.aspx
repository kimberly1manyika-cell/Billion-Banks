<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Billion_Banks.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Billion Bank - Premium Banking</title>
    <style>
        body {
            margin: 0;
            padding: 0;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(135deg, #6a0dad 0%, #8a2be2 100%);
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
        }
        
        .bank-container {
            background: white;
            border-radius: 15px;
            box-shadow: 0 10px 30px rgba(106, 13, 173, 0.3);
            padding: 50px;
            text-align: center;
            max-width: 500px;
            width: 90%;
        }
        
        .bank-logo {
            font-size: 42px;
            font-weight: bold;
            color: #6a0dad;
            margin-bottom: 20px;
            letter-spacing: 1px;
        }
        
        .bank-tagline {
            font-size: 18px;
            color: #7f8c8d;
            margin-bottom: 30px;
            line-height: 1.5;
        }
        
        .welcome-section {
            margin-bottom: 40px;
        }
        
        .welcome-title {
            font-size: 32px;
            color: #2c3e50;
            margin-bottom: 15px;
            font-weight: 300;
        }
        
        .welcome-subtitle {
            font-size: 16px;
            color: #7f8c8d;
            margin-bottom: 30px;
        }
        
        .login-button {
            background: #6a0dad;
            color: white;
            padding: 15px 40px;
            border: none;
            border-radius: 25px;
            font-size: 16px;
            font-weight: 600;
            cursor: pointer;
            text-decoration: none;
            display: inline-block;
            transition: all 0.3s ease;
            box-shadow: 0 4px 15px rgba(106, 13, 173, 0.3);
        }
        
        .login-button:hover {
            background: #5a0c9d;
            transform: translateY(-2px);
            box-shadow: 0 6px 20px rgba(106, 13, 173, 0.4);
        }
        
        .features {
            display: flex;
            justify-content: space-around;
            margin-top: 40px;
            padding-top: 30px;
            border-top: 1px solid #ecf0f1;
        }
        
        .feature-item {
            text-align: center;
        }
        
        .feature-icon {
            font-size: 24px;
            color: #6a0dad;
            margin-bottom: 10px;
        }
        
        .feature-text {
            font-size: 12px;
            color: #7f8c8d;
            font-weight: 500;
        }
        
        .security-badge {
            margin-top: 30px;
            font-size: 12px;
            color: #95a5a6;
        }
    </style>
</head>
<body>
    <form id="form2" runat="server">
        <div class="bank-container">
            <div class="bank-logo">
                BILLION BANK
            </div>
            
            <div class="welcome-section">
                <div class="welcome-title">
                    Welcome to Billion Bank
                </div>
                <div class="welcome-subtitle">
                    feel like a billion bucks</div>
                
                <asp:HyperLink ID="lnkLogin" runat="server" NavigateUrl="~/Login.aspx" CssClass="login-button">
                    Secure Login
                </asp:HyperLink>
            </div>
            
            <div class="features">
                <div class="feature-item">
                    <div class="feature-icon" itemscope="itemscope"></div>
                    <div class="feature-text">Secure</div>
                </div>
                <div class="feature-item">
                    <div class="feature-icon"></div>
                    <div class="feature-text">efficent</div>
                </div>
                <div class="feature-item">
                    <div class="feature-icon"></div>
                    <div class="feature-text">Global banking</div>
                </div>
            </div>
            
            <div class="security-badge">
                Well encrypted</div>
        </div>
    </form>
</body>
</html>