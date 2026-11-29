
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="EventRegistration.aspx.cs"
    Inherits="EventRegistrationPortal.EventRegistration" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Online Event Registration</title>
    <style>
        body {
            font-family: Arial;
            background-color: #f2f5f9;
        }

        .container {
            width: 450px;
            margin: 40px auto;
            padding: 25px;
            background: white;
            border-radius: 10px;
        }

        .field {
            margin-bottom: 15px;
        }

        .input {
            width: 100%;
            padding: 9px;
            box-sizing: border-box;
        }

        .error {
            color: red;
        }

        .btn {
            background: #007bff;
            color: white;
            padding: 10px 20px;
            border: none;
            cursor: pointer;
        }
    </style>
</head>

<body>
<form id="form1" runat="server">

<div class="container">

    <h2>Online Event Registration</h2>

    <div class="field">
        Student Name:
        <asp:TextBox ID="txtName" runat="server"
            CssClass="input"></asp:TextBox>

        <asp:RequiredFieldValidator
            ID="rfvName" runat="server"
            ControlToValidate="txtName"
            ErrorMessage="Name is required"
            CssClass="error" />
    </div>

    <div class="field">
        Email:
        <asp:TextBox ID="txtEmail" runat="server"
            CssClass="input"></asp:TextBox>

        <asp:RequiredFieldValidator
            ID="rfvEmail" runat="server"
            ControlToValidate="txtEmail"
            ErrorMessage="Email is required"
            CssClass="error" />

        <asp:RegularExpressionValidator
            ID="revEmail" runat="server"
            ControlToValidate="txtEmail"
            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
            ErrorMessage="Enter a valid email"
            CssClass="error" />
    </div>

    <div class="field">
        Mobile Number:
        <asp:TextBox ID="txtMobile" runat="server"
            CssClass="input"></asp:TextBox>

        <asp:RequiredFieldValidator
            ID="rfvMobile" runat="server"
            ControlToValidate="txtMobile"
            ErrorMessage="Mobile number is required"
            CssClass="error" />

        <asp:RegularExpressionValidator
            ID="revMobile" runat="server"
            ControlToValidate="txtMobile"
            ValidationExpression="^[0-9]{10}$"
            ErrorMessage="Enter 10 digit mobile number"
            CssClass="error" />
    </div>

    <div class="field">
        Select Event:
        <asp:DropDownList ID="ddlEvent" runat="server"
            CssClass="input">
            <asp:ListItem Text="-- Select Event --" Value="" />
            <asp:ListItem Text="Technical Fest" Value="Technical Fest" />
            <asp:ListItem Text="Coding Competition" Value="Coding Competition" />
            <asp:ListItem Text="Workshop" Value="Workshop" />
            <asp:ListItem Text="Cultural Fest" Value="Cultural Fest" />
        </asp:DropDownList>

        <asp:RequiredFieldValidator
            ID="rfvEvent" runat="server"
            ControlToValidate="ddlEvent"
            InitialValue=""
            ErrorMessage="Please select an event"
            CssClass="error" />
    </div>

    <div class="field">
        Gender:
        <asp:RadioButtonList ID="rblGender"
            runat="server" RepeatDirection="Horizontal">
            <asp:ListItem>Male</asp:ListItem>
            <asp:ListItem>Female</asp:ListItem>
            <asp:ListItem>Other</asp:ListItem>
        </asp:RadioButtonList>

        <asp:RequiredFieldValidator
            ID="rfvGender" runat="server"
            ControlToValidate="rblGender"
            ErrorMessage="Please select gender"
            CssClass="error" />
    </div>

    <div class="field">
        <asp:CheckBox ID="chkTerms" runat="server"
            Text="I accept Terms and Conditions" />

        <asp:CustomValidator
            ID="cvTerms" runat="server"
            ErrorMessage="Please accept terms and conditions"
            OnServerValidate="cvTerms_ServerValidate"
            CssClass="error" />
    </div>

    <asp:ValidationSummary ID="vsSummary"
        runat="server" CssClass="error" />

    <asp:Button ID="btnRegister" runat="server"
        Text="Register"
        CssClass="btn"
        OnClick="btnRegister_Click" />

    <br /><br />

    <asp:Label ID="lblMessage" runat="server"
        ForeColor="Green"></asp:Label>

</div>
</form>
</body>
</html>
