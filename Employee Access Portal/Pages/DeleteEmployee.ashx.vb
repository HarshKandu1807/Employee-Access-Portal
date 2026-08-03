Imports NLog

Namespace Pages

    Public Class DeleteEmployee
        Implements IHttpHandler
        Implements IRequiresSessionState
        Private Shared ReadOnly logger As Logger = LogManager.GetCurrentClassLogger()

        Public Sub ProcessRequest(context As HttpContext) Implements IHttpHandler.ProcessRequest

            If context.Session("UserID") Is Nothing Then

                context.Response.StatusCode = 401
                context.Response.Write("Unauthorized")
                Return

            End If

            Try
                SecurityHelper.ValidateCSRF(context)
                Dim id As Integer

                If Not Integer.TryParse(context.Request("id"), id) Then

                    context.Response.StatusCode = 400
                    context.Response.Write("Invalid Employee ID")
                    Return

                End If

                Dim dal As New EmployeeDAL()

                dal.DeleteEmployee(id)

                context.Response.ContentType = "text/plain"
                context.Response.Write("Success")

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