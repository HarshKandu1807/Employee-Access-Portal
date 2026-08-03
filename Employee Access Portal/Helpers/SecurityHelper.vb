Imports System.Web

Public Class SecurityHelper

    Public Shared Sub ValidateCSRF(context As HttpContext)

        Dim sessionToken As String =
            Convert.ToString(context.Session("CSRFToken"))

        Dim requestToken As String =
            context.Request("csrfToken")

        If String.IsNullOrEmpty(sessionToken) OrElse
           sessionToken <> requestToken Then

            Throw New Exception("Invalid CSRF Token")

        End If

    End Sub

End Class