Imports System.Web.Script.Serialization

Namespace Pages

    Public Class GetEmployee
        Implements IHttpHandler
        Implements IRequiresSessionState
        Public Sub ProcessRequest(context As HttpContext) Implements IHttpHandler.ProcessRequest

            If context.Session("UserID") Is Nothing Then

                context.Response.StatusCode = 401
                context.Response.Write("Unauthorized")
                Return

            End If

            Dim id As Integer

            If Not Integer.TryParse(context.Request("id"), id) Then

                context.Response.StatusCode = 400
                context.Response.Write("Invalid Employee Id")
                Return

            End If

            Dim dal As New EmployeeDAL()

            Dim emp As Employee = dal.GetEmployeeById(id)

            Dim serializer As New JavaScriptSerializer()

            context.Response.ContentType = "application/json"

            context.Response.Write(serializer.Serialize(emp))

        End Sub

        Public ReadOnly Property IsReusable As Boolean Implements IHttpHandler.IsReusable
            Get
                Return False
            End Get
        End Property

    End Class

End Namespace