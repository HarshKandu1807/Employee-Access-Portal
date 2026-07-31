Imports System.Data.SqlClient

Public Class UserDAL

    Public Function GetUserByUsername(username As String) As User

        Dim user As User = Nothing

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim cmd As New SqlCommand()

            cmd.Connection = con

            cmd.CommandText =
                "SELECT * FROM Users WHERE Username=@Username"

            cmd.Parameters.AddWithValue("@Username", username)

            con.Open()

            Dim reader As SqlDataReader =
                cmd.ExecuteReader()

            If reader.Read() Then

                user = New User()

                user.UserID = Convert.ToInt32(reader("UserID"))
                user.Username = reader("Username").ToString()
                user.PasswordHash = reader("PasswordHash").ToString()
                user.PasswordSalt = reader("PasswordSalt").ToString()
                user.CreatedDate =
                    Convert.ToDateTime(reader("CreatedDate"))

            End If

        End Using

        Return user

    End Function

End Class