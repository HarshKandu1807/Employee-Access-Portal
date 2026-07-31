Public Class Logout
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        Session.Clear()

        Session.Abandon()

        Response.Redirect("~/Pages/Login.aspx")

    End Sub

End Class