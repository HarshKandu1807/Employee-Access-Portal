<%@ Page Language="VB"
    AutoEventWireup="false"
    CodeBehind="Login.aspx.vb"
    Inherits="Employee_Access_Portal.Pages.Login" %>

<!DOCTYPE html>

<html>
<head runat="server">
    <title>Employee Portal - Login</title>

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
        rel="stylesheet" />

    <style>
        body {
            background: #f5f7fb;
            height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
        }

        .login-card {
            width: 400px;
            border: none;
            border-radius: 12px;
            box-shadow: 0 8px 25px rgba(0,0,0,.12);
        }

        .card-header {
            background: #0d6efd;
            color: white;
            text-align: center;
            font-size: 24px;
            font-weight: 600;
            padding: 20px;
        }

        .text-danger {
            font-size: 13px;
        }
    </style>

</head>

<body>

    <form id="form1" runat="server">

        <div class="card login-card">

            <div class="card-header">
                Employee Portal

            </div>

            <div class="card-body p-4">

                <h4 class="text-center mb-4">Login
                </h4>

                <div class="mb-3">

                    <label class="form-label">
                        Username
                    </label>

                    <asp:TextBox
                        ID="txtUsername"
                        runat="server"
                        CssClass="form-control"
                        MaxLength="50">
                    </asp:TextBox>

                    <small id="errUsername"
                        class="text-danger d-none"></small>

                </div>

                <div class="mb-3">

                    <label class="form-label">
                        Password
                    </label>

                    <asp:TextBox
                        ID="txtPassword"
                        runat="server"
                        TextMode="Password"
                        CssClass="form-control"
                        MaxLength="50">
                    </asp:TextBox>

                    <small id="errPassword"
                        class="text-danger d-none"></small>

                </div>

                <div class="d-grid position-relative">

                    <asp:Button
                        ID="btnLogin"
                        runat="server"
                        Text="Login"
                        CssClass="btn btn-primary w-100"
                        OnClick="btnLogin_Click"
                        OnClientClick="return startLogin();" />

                    <span id="loginSpinner"
                        class="spinner-border spinner-border-sm text-light position-absolute top-50 end-0 translate-middle-y me-3 d-none"
                        role="status"></span>

                </div>

                <div class="mt-3 text-center">

                    <asp:Label
                        ID="lblMessage"
                        runat="server"
                        CssClass="text-danger fw-bold">
                    </asp:Label>

                </div>

            </div>

        </div>

    </form>

    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>

    <script>

        function validateLogin() {

            var isValid = true;

            $("#errUsername").text("").addClass("d-none");
            $("#errPassword").text("").addClass("d-none");

            var username = $("#<%= txtUsername.ClientID %>").val().trim();
            var password = $("#<%= txtPassword.ClientID %>").val().trim();

            if (username === "") {

                $("#errUsername")
                    .text("Username is required.")
                    .removeClass("d-none");

                isValid = false;
            }

            if (password === "") {

                $("#errPassword")
                    .text("Password is required.")
                    .removeClass("d-none");

                isValid = false;
            }

            return isValid;
        }

        function startLogin() {

            if (!validateLogin()) {
                return false;
            }

            document.getElementById("loginSpinner").classList.remove("d-none");

            document.getElementById("<%= btnLogin.ClientID %>").value = "Logging in...";

            return true;
        }

    </script>

</body>

</html>
