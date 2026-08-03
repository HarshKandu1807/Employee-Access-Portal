Imports System.Web
Imports NLog

Namespace Pages

    Public Class CheckEmail
        Implements IHttpHandler
        Private Shared ReadOnly logger As Logger = LogManager.GetCurrentClassLogger()

        Public Sub ProcessRequest(context As HttpContext) Implements IHttpHandler.ProcessRequest

            Try

                Dim email As String = context.Request("email")

                Dim employeeId As Integer = 0

                Integer.TryParse(context.Request("employeeId"), employeeId)

                Dim dal As New EmployeeDAL()

                Dim exists As Boolean = dal.IsEmailExists(email, employeeId)

                context.Response.ContentType = "application/json"
                context.Response.Write("{""exists"":" & exists.ToString().ToLower() & "}")

            Catch ex As Exception
                logger.Error(ex)
                context.Response.StatusCode = 500
                context.Response.Write("Something Went Wrong")

            End Try

        End Sub

        Public ReadOnly Property IsReusable As Boolean Implements IHttpHandler.IsReusable
            Get
                Return False
            End Get
        End Property

    End Class

End Namespace