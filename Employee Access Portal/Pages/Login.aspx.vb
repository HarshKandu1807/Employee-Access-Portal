Imports System

Namespace Pages

    Partial Public Class Login
        Inherits System.Web.UI.Page

        Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

            If Session("UserID") IsNot Nothing Then
                Response.Redirect("~/Pages/EmployeeList.aspx")
            End If

        End Sub

        Protected Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

            lblMessage.Text = ""

            If String.IsNullOrWhiteSpace(txtUsername.Text) Then
                lblMessage.Text = "Please enter username."
                Exit Sub
            End If

            If String.IsNullOrWhiteSpace(txtPassword.Text) Then
                lblMessage.Text = "Please enter password."
                Exit Sub
            End If

            Dim userDal As New UserDAL()

            Dim user As User = userDal.GetUserByUsername(txtUsername.Text.Trim())

            If user Is Nothing Then
                lblMessage.Text = "Invalid username or password."
                Exit Sub
            End If

            Dim enteredHash As String = PasswordHelper.HashPassword(
                txtPassword.Text,
                user.PasswordSalt)

            If enteredHash <> user.PasswordHash Then
                lblMessage.Text = "Invalid username or password."
                Exit Sub
            End If

            Session("UserID") = user.UserID
            Session("Username") = user.Username
            Session("CSRFToken") = Guid.NewGuid().ToString()

            Response.Redirect("~/Pages/EmployeeList.aspx")

        End Sub

    End Class

End Namespace