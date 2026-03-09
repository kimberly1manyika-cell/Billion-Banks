<%@ Page Title="My Profile - Billion Bank" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="Billion_Banks.Pages.Profile" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="profile-container" style="background-color: #9900CC">
        <div class="row">
            <div class="col-md-12">
                <div class="welcome-header">
                    <h2><i class="glyphicon glyphicon-user"></i> Your Profile</h2>
                    <p class="welcome-text">Manage your personal information and account details</p>
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-md-12">
                <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible">
                    <button type="button" class="close" data-dismiss="alert">&times;</button>
                    <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
                </asp:Panel>
            </div>
        </div>

        <div class="row">
            <div class="col-md-6">
                <div class="info-card">
                    <div class="card-header">
                        <h3 class="card-title"><i class="glyphicon glyphicon-user"></i> Personal Information</h3>
                    </div>
                    <div class="card-body">
                        <div class="form-horizontal">
                            <div class="form-group">
                                <label class="col-sm-4 control-label">Email Address:</label>
                                <div class="col-sm-8">
                                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>

                            <div class="form-group">
                                <label class="col-sm-4 control-label">Full Name:</label>
                                <div class="col-sm-8">
                                    <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" 
                                                placeholder="Enter your full name" MaxLength="255" required="true"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvFullName" runat="server" 
                                        ControlToValidate="txtFullName" ErrorMessage="Full name is required" 
                                        CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                                </div>
                            </div>

                            <div class="form-group">
                                <label class="col-sm-4 control-label">ID Number:</label>
                                <div class="col-sm-8">
                                    <asp:TextBox ID="txtIDNumber" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>

                            <div class="form-group">
                                <label class="col-sm-4 control-label">Contact Details:</label>
                                <div class="col-sm-8">
                                    <asp:TextBox ID="txtContact" runat="server" CssClass="form-control" 
                                                placeholder="Phone number and contact details" 
                                                MaxLength="255" required="true"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvContact" runat="server" 
                                        ControlToValidate="txtContact" ErrorMessage="Contact details are required" 
                                        CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-md-6">
                <div class="info-card">
                    <div class="card-header">
                        <h3 class="card-title"><i class="glyphicon glyphicon-home"></i> Address Information</h3>
                    </div>
                    <div class="card-body">
                        <div class="form-horizontal">
                            <div class="form-group">
                                <label class="col-sm-4 control-label">Physical Address:</label>
                                <div class="col-sm-8">
                                    <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" 
                                                TextMode="MultiLine" Rows="4" 
                                                placeholder="Enter your physical address" 
                                                MaxLength="500" required="true"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvAddress" runat="server" 
                                        ControlToValidate="txtAddress" ErrorMessage="Address is required" 
                                        CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                                </div>
                            </div>

                            <div class="form-group">
                                <label class="col-sm-4 control-label">Member Since:</label>
                                <div class="col-sm-8">
                                    <asp:Label ID="lblMemberSince" runat="server" CssClass="form-control-static" 
                                              Font-Bold="True">Member since</asp:Label>
                                </div>
                            </div>

                            <div class="form-group">
                                <label class="col-sm-4 control-label">Total Accounts:</label>
                                <div class="col-sm-8">
                                    <asp:Label ID="lblTotalAccounts" runat="server" CssClass="form-control-static" 
                                              Font-Bold="true"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-md-12">
                <div class="info-card">
                    <div class="card-header">
                        <h3 class="card-title"><i class="glyphicon glyphicon-lock"></i> Security Information</h3>
                    </div>
                    <div class="card-body">
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-horizontal">
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label">Security Question:</label>
                                        <div class="col-sm-8">
                                            <asp:Label ID="lblSecurityQuestion" runat="server" CssClass="form-control-static" 
                                                      Font-Bold="True">SecurityQuestion</asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-horizontal">
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label">Password:</label>
                                        <div class="col-sm-8">
                                            <asp:Button ID="btnChangePassword" runat="server" Text="Change Password" 
                                                        CssClass="btn btn-warning" OnClick="btnChangePassword_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-md-12">
                <div class="action-area">
                    <asp:Button ID="btnUpdate" runat="server" Text="Update Profile" 
                                CssClass="btn btn-primary btn-lg" OnClick="btnUpdate_Click" />
                    <asp:Button ID="btnCancel" runat="server" Text="Back to Dashboard" 
                                CssClass="btn btn-default btn-lg" OnClick="btnCancel_Click" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh Data" 
                                CssClass="btn btn-info btn-lg" OnClick="btnRefresh_Click" />
                </div>
            </div>
        </div>
    </div>

    <style>
        .profile-container {
            padding: 20px;
        }
        .welcome-header {
            border-bottom: 2px solid #337ab7;
            margin-top: 0;
        }
        .info-card {
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
            margin-bottom: 20px;
            border-radius: 5px;
            border: 1px solid #ddd;
        }
        .card-header {
            font-weight: bold;
            padding: 15px;
            background-color: #f5f5f5;
            border-bottom: 1px solid #ddd;
        }
        .card-body {
            padding: 20px;
        }
        .action-area {
            margin: 30px 0;
            padding: 20px;
            background: #f8f9fa;
            border-radius: 5px;
            text-align: center;
        }
        .action-area .btn {
            margin: 0 10px;
            min-width: 150px;
        }
        .form-control[readonly] {
            background-color: #f8f9fa;
        }
        .alert {
            margin-bottom: 20px;
        }
    </style>
</asp:Content>
