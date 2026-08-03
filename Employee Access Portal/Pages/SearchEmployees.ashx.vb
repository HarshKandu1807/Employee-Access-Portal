Imports System.Web
Imports System.Web.SessionState
Imports System.Web.Script.Serialization
Imports NLog

Namespace Pages

    Public Class SearchEmployees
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
                Dim keyword As String = context.Request("keyword")

                If keyword Is Nothing Then
                    keyword = ""
                End If

                Dim page As Integer = 1
                Integer.TryParse(context.Request("page"), page)

                If page <= 0 Then
                    page = 1
                End If

                Dim pageSize As Integer = 10
                Integer.TryParse(context.Request("pageSize"), pageSize)

                If pageSize <= 0 Then
                    pageSize = 10
                End If

                Dim sortColumn As String = context.Request("sortColumn")

                If String.IsNullOrWhiteSpace(sortColumn) Then
                    sortColumn = "EmployeeID"
                End If

                Dim sortDirection As String = context.Request("sortDirection")

                If String.IsNullOrWhiteSpace(sortDirection) Then
                    sortDirection = "DESC"
                End If

                Dim dal As New EmployeeDAL()

                Dim result As PagedEmployeeResult =
                    dal.SearchEmployees(
                        keyword.Trim(),
                        page,
                        pageSize,
                        sortColumn,
                        sortDirection)

                Dim serializer As New JavaScriptSerializer()

                context.Response.ContentType = "application/json"

                context.Response.Write(serializer.Serialize(result))

            Catch ex As Exception
                logger.Error(ex)
                context.Response.StatusCode = 500
                context.Response.ContentType = "text/plain"
                context.Response.Write("Something Went Wrong")

            End Try

        End Sub

        Public ReadOnly Property IsReusable As Boolean _
            Implements IHttpHandler.IsReusable
            Get
                Return False
            End Get
        End Property

    End Class

End Namespace