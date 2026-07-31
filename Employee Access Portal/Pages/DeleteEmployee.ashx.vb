Imports System.Web

Namespace Pages

    Public Class DeleteEmployee
        Implements IHttpHandler

        Public Sub ProcessRequest(context As HttpContext) Implements IHttpHandler.ProcessRequest

            Try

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

                context.Response.StatusCode = 500
                context.Response.Write(ex.Message)

            End Try

        End Sub

        Public ReadOnly Property IsReusable As Boolean Implements IHttpHandler.IsReusable
            Get
                Return False
            End Get
        End Property

    End Class

End Namespace