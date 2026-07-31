Imports System.Web

Namespace Pages

    Public Class UpdateEmployee
        Implements IHttpHandler

        Public Sub ProcessRequest(context As HttpContext) Implements IHttpHandler.ProcessRequest

            Try

                Dim emp As New Employee()

                emp.EmployeeID = Convert.ToInt32(context.Request("EmployeeID"))
                emp.FullName = context.Request("FullName")
                emp.Email = context.Request("Email")
                emp.Department = context.Request("Department")
                emp.JobTitle = context.Request("JobTitle")
                emp.DateJoined = Convert.ToDateTime(context.Request("DateJoined"))

                Dim dal As New EmployeeDAL()

                dal.UpdateEmployee(emp)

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