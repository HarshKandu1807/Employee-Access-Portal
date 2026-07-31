Imports System.Security.Cryptography

Public Class PasswordHelper

    Public Shared Function GenerateSalt() As String

        Dim saltBytes(15) As Byte

        Using rng As New RNGCryptoServiceProvider()
            rng.GetBytes(saltBytes)
        End Using

        Return Convert.ToBase64String(saltBytes)

    End Function

    Public Shared Function HashPassword(password As String, salt As String) As String

        Dim pbkdf2 As New Rfc2898DeriveBytes(
            password,
            Convert.FromBase64String(salt),
            10000)

        Return Convert.ToBase64String(pbkdf2.GetBytes(32))

    End Function

End Class