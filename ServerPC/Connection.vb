Imports System.Data.SqlClient
Imports System.IO

Module Connection
    ' ============================================================
    ' FILL-UP form (run on the OTHER device)
    ' Edit ServerPC\bin\Debug\lan_ip.txt = Wi-Fi IP of REGISTRAR/SQL PC
    ' Example wireless: 192.168.100.171
    ' Uses host,1433 (TCP) — reliable over Wi-Fi.
    ' ============================================================

    Public Const DATABASE_NAME As String = "StudentInformationSystem"
    Public Const USE_SQL_AUTH As Boolean = True
    Public Const SQL_USER As String = "sis_user"
    Public Const SQL_PASS As String = "Sis@12345"
    Public Const DEFAULT_ADMIN_IP As String = "192.168.100.171"
    Public Const SQL_TCP_PORT As String = "1433"

    Public Function GetAdminIp() As String
        Try
            Dim exeDir As String = AppDomain.CurrentDomain.BaseDirectory
            Dim candidates As String() = {
                Path.Combine(exeDir, "lan_ip.txt"),
                Path.Combine(exeDir, "..\..\lan_ip.txt"),
                Path.Combine(exeDir, "..\..\..\ServerPC\lan_ip.txt")
            }
            For Each candidate As String In candidates
                If File.Exists(candidate) Then
                    Dim line As String = File.ReadAllText(candidate).Trim()
                    If line.Length = 0 Then Continue For
                    Dim parts As String() = line.Split(New Char() {ControlChars.Cr, ControlChars.Lf}, StringSplitOptions.RemoveEmptyEntries)
                    If parts.Length = 0 Then Continue For
                    Dim first As String = parts(0).Trim()
                    If first.StartsWith("#") Then Continue For
                    If first.Length > 0 Then
                        If first.Contains(",") Then
                            Return first.Split(","c)(0).Trim()
                        End If
                        If first.Contains("\") Then
                            Return first.Split("\"c)(0).Trim()
                        End If
                        Return first
                    End If
                End If
            Next
        Catch
        End Try
        Return DEFAULT_ADMIN_IP
    End Function

    Public Function IsLocalHost(host As String) As Boolean
        If String.IsNullOrEmpty(host) Then Return True
        Return host = "." OrElse
               host.Equals("localhost", StringComparison.OrdinalIgnoreCase) OrElse
               host = "127.0.0.1" OrElse
               host = "(local)"
    End Function

    Public Function GetDataSource() As String
        Dim host As String = GetAdminIp()
        If IsLocalHost(host) Then
            Return ".\SQLEXPRESS"
        End If
        Return host & "," & SQL_TCP_PORT
    End Function

    Public Function GetServerName() As String
        Return GetDataSource()
    End Function

    Public Function GetConnectionString() As String
        Dim server As String = GetDataSource()
        If USE_SQL_AUTH Then
            Return "Data Source=" & server &
                   ";Initial Catalog=" & DATABASE_NAME &
                   ";User ID=" & SQL_USER &
                   ";Password=" & SQL_PASS &
                   ";Connect Timeout=8;"
        End If

        Return "Data Source=" & server &
               ";Initial Catalog=" & DATABASE_NAME &
               ";Integrated Security=True;Connect Timeout=8;"
    End Function

    Public Function OpenConnection() As SqlConnection
        Dim con As New SqlConnection(GetConnectionString())
        con.Open()
        Return con
    End Function
End Module
