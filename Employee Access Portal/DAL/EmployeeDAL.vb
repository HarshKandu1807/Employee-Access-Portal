Imports System.Data.SqlClient

Public Class EmployeeDAL

    Public Function GetAllEmployees() As List(Of Employee)

        Dim employees As New List(Of Employee)

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim cmd As New SqlCommand()

            cmd.Connection = con

            cmd.CommandText = "SELECT * FROM Employees ORDER BY EmployeeID DESC"

            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader()

            While reader.Read()

                Dim emp As New Employee()

                emp.EmployeeID = Convert.ToInt32(reader("EmployeeID"))
                emp.FullName = reader("FullName").ToString()
                emp.Email = reader("Email").ToString()
                emp.Department = reader("Department").ToString()
                emp.JobTitle = reader("JobTitle").ToString()
                emp.DateJoined = Convert.ToDateTime(reader("DateJoined"))
                emp.CreatedDate = Convert.ToDateTime(reader("CreatedDate"))

                employees.Add(emp)

            End While

        End Using

        Return employees

    End Function

    Public Function AddEmployee(emp As Employee) As Boolean

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim cmd As New SqlCommand()

            cmd.Connection = con

            cmd.CommandText =
            "INSERT INTO Employees
            (FullName,Email,Department,JobTitle,DateJoined)
            VALUES
            (@FullName,@Email,@Department,@JobTitle,@DateJoined)"

            cmd.Parameters.AddWithValue("@FullName", emp.FullName)
            cmd.Parameters.AddWithValue("@Email", emp.Email)
            cmd.Parameters.AddWithValue("@Department", emp.Department)
            cmd.Parameters.AddWithValue("@JobTitle", emp.JobTitle)
            cmd.Parameters.AddWithValue("@DateJoined", emp.DateJoined)

            con.Open()

            Return cmd.ExecuteNonQuery() > 0

        End Using

    End Function

    Public Function GetEmployeeById(employeeId As Integer) As Employee

        Dim emp As Employee = Nothing

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim cmd As New SqlCommand()

            cmd.Connection = con

            cmd.CommandText = "SELECT * FROM Employees WHERE EmployeeID=@EmployeeID"

            cmd.Parameters.AddWithValue("@EmployeeID", employeeId)

            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then

                emp = New Employee()

                emp.EmployeeID = Convert.ToInt32(reader("EmployeeID"))
                emp.FullName = reader("FullName").ToString()
                emp.Email = reader("Email").ToString()
                emp.Department = reader("Department").ToString()
                emp.JobTitle = reader("JobTitle").ToString()
                emp.DateJoined = Convert.ToDateTime(reader("DateJoined"))

            End If

        End Using

        Return emp

    End Function

    Public Function UpdateEmployee(emp As Employee) As Boolean

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim cmd As New SqlCommand()

            cmd.Connection = con

            cmd.CommandText =
            "UPDATE Employees
             SET FullName=@FullName,
                 Email=@Email,
                 Department=@Department,
                 JobTitle=@JobTitle,
                 DateJoined=@DateJoined
             WHERE EmployeeID=@EmployeeID"

            cmd.Parameters.AddWithValue("@EmployeeID", emp.EmployeeID)
            cmd.Parameters.AddWithValue("@FullName", emp.FullName)
            cmd.Parameters.AddWithValue("@Email", emp.Email)
            cmd.Parameters.AddWithValue("@Department", emp.Department)
            cmd.Parameters.AddWithValue("@JobTitle", emp.JobTitle)
            cmd.Parameters.AddWithValue("@DateJoined", emp.DateJoined)

            con.Open()

            Return cmd.ExecuteNonQuery() > 0

        End Using

    End Function

    Public Function DeleteEmployee(employeeId As Integer) As Boolean

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim cmd As New SqlCommand()

            cmd.Connection = con

            cmd.CommandText = "DELETE FROM Employees WHERE EmployeeID=@EmployeeID"

            cmd.Parameters.AddWithValue("@EmployeeID", employeeId)

            con.Open()

            Return cmd.ExecuteNonQuery() > 0

        End Using

    End Function

    Public Function EmailExists(email As String, Optional employeeId As Integer = 0) As Boolean

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim cmd As New SqlCommand()

            cmd.Connection = con

            cmd.CommandText =
            "SELECT COUNT(*) FROM Employees
             WHERE Email=@Email
             AND EmployeeID<>@EmployeeID"

            cmd.Parameters.AddWithValue("@Email", email)
            cmd.Parameters.AddWithValue("@EmployeeID", employeeId)

            con.Open()

            Return Convert.ToInt32(cmd.ExecuteScalar()) > 0

        End Using

    End Function

    Public Function SearchEmployees(
    keyword As String,
    page As Integer,
    pageSize As Integer,
    sortColumn As String,
    sortDirection As String) As PagedEmployeeResult

        Dim result As New PagedEmployeeResult()

        result.Employees = New List(Of Employee)()

        If String.IsNullOrEmpty(sortColumn) Then
            sortColumn = "EmployeeID"
        End If

        If String.IsNullOrEmpty(sortDirection) Then
            sortDirection = "DESC"
        End If

        Dim allowedColumns As New List(Of String) From {
        "EmployeeID",
        "FullName",
        "Email",
        "Department",
        "JobTitle",
        "DateJoined"
    }

        If Not allowedColumns.Contains(sortColumn) Then
            sortColumn = "EmployeeID"
        End If

        If sortDirection.ToUpper() <> "ASC" Then
            sortDirection = "DESC"
        End If

        Dim offset As Integer = (page - 1) * pageSize

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            con.Open()

            ' Total Records
            Dim countCmd As New SqlCommand()

            countCmd.Connection = con

            countCmd.CommandText =
        "SELECT COUNT(*)
         FROM Employees
         WHERE FullName LIKE @Keyword
            OR Email LIKE @Keyword
            OR Department LIKE @Keyword
            OR JobTitle LIKE @Keyword"

            countCmd.Parameters.AddWithValue("@Keyword", "%" & keyword & "%")

            result.TotalRecords =
            Convert.ToInt32(countCmd.ExecuteScalar())

            ' Employee List
            Dim cmd As New SqlCommand()

            cmd.Connection = con

            cmd.CommandText =
        "SELECT EmployeeID,
                FullName,
                Email,
                Department,
                JobTitle,
                DateJoined
         FROM Employees
         WHERE FullName LIKE @Keyword
            OR Email LIKE @Keyword
            OR Department LIKE @Keyword
            OR JobTitle LIKE @Keyword
         ORDER BY " & sortColumn & " " & sortDirection & "
         OFFSET @Offset ROWS
         FETCH NEXT @PageSize ROWS ONLY"

            cmd.Parameters.AddWithValue("@Keyword", "%" & keyword & "%")
            cmd.Parameters.AddWithValue("@Offset", offset)
            cmd.Parameters.AddWithValue("@PageSize", pageSize)

            Dim reader As SqlDataReader = cmd.ExecuteReader()

            While reader.Read()

                Dim emp As New Employee()

                emp.EmployeeID = Convert.ToInt32(reader("EmployeeID"))
                emp.FullName = reader("FullName").ToString()
                emp.Email = reader("Email").ToString()
                emp.Department = reader("Department").ToString()
                emp.JobTitle = reader("JobTitle").ToString()
                emp.DateJoined = Convert.ToDateTime(reader("DateJoined"))

                result.Employees.Add(emp)

            End While

        End Using

        Return result

    End Function

    Public Function IsEmailExists(email As String, employeeId As Integer) As Boolean

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim cmd As New SqlCommand()

            cmd.Connection = con

            cmd.CommandText =
                "SELECT COUNT(*) FROM Employees
             WHERE Email = @Email
             AND EmployeeID <> @EmployeeID"

            cmd.Parameters.AddWithValue("@Email", email)
            cmd.Parameters.AddWithValue("@EmployeeID", employeeId)

            con.Open()

            Return Convert.ToInt32(cmd.ExecuteScalar()) > 0

        End Using

    End Function

End Class