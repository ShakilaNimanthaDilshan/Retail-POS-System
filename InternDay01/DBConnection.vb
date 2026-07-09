Imports System.Data.SqlClient

Module DBConnection
    Public con As New SqlConnection("Data Source=localhost\SQLEXPRESS;Initial Catalog=InternDay01DB;User ID=sa;Password=kaddyjimmy;TrustServerCertificate=True")

    Public LoggedInUser As String = ""   ' stores the Name of whoever logged in
    Public LoggedInPIN As String = ""    ' stores their PIN for shift-close verification

End Module
