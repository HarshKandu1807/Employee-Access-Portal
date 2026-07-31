Public Class SessionHelper

    Public Shared Function IsLoggedIn(session As HttpSessionState) As Boolean

        Return session("UserID") IsNot Nothing

    End Function

End Class