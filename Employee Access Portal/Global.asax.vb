Imports System.Web.Optimization
Imports NLog

Public Class Global_asax
    Inherits HttpApplication

    Sub Application_Start(sender As Object, e As EventArgs)
        ' Fires when the application is started
        RouteConfig.RegisterRoutes(RouteTable.Routes)
        BundleConfig.RegisterBundles(BundleTable.Bundles)
    End Sub

    Private Shared ReadOnly Logger As Logger = LogManager.GetCurrentClassLogger()

    Protected Sub Application_Error(sender As Object, e As EventArgs)

        Dim ex As Exception = Server.GetLastError()

        Logger.Error(ex)

    End Sub
End Class