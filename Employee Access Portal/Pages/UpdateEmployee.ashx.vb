Imports NLog
Imports System.Web.SessionState

Namespace Pages

    Public Class UpdateEmployee
        Implements IHttpHandler
        Implements IRequiresSessionState
        Dim config = NLog.LogManager.Configuration
        Private Shared ReadOnly logger As Logger = LogManager.GetCurrentClassLogger()

        Public Sub ProcessRequest(context As HttpContext) Implements IHttpHandler.ProcessRequest

            If context.Session("UserID") Is Nothing Then

                context.Response.StatusCode = 401
                context.Response.Write("Unauthorized")
                Return

            End If

            Try
                SecurityHelper.ValidateCSRF(context)
                Dim emp As New Employee()

                emp.EmployeeID = Convert.ToInt32(context.Request("EmployeeID"))
                emp.FullName = context.Request("FullName")
                emp.Email = context.Request("Email")
                emp.Department = context.Request("Department")
                emp.JobTitle = context.Request("JobTitle")
                emp.DateJoined = Convert.ToDateTime(context.Request("DateJoined"))

                If emp.DateJoined.Date > DateTime.Today Then

                    context.Response.StatusCode = 400
                    context.Response.Write("Date Joined cannot be a future date.")
                    Return

                End If

                Dim dal As New EmployeeDAL()

                dal.UpdateEmployee(emp)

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