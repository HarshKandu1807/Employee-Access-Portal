Namespace Pages

    Partial Public Class EmployeeList
        Inherits System.Web.UI.Page

        Protected Sub Page_Load(sender As Object,
                                e As EventArgs) Handles Me.Load

            If Not SessionHelper.IsLoggedIn(Session) Then

                Response.Redirect("~/Pages/Login.aspx")

            End If

        End Sub

    End Class

End Namespace