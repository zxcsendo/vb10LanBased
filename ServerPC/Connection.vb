Imports System.Data.SqlClient
Imports System.IO

Module Connection
    ' ============================================================
    ' FILL-UP PC settings
    ' After git pull on the other device:
    '   1) Edit ServerPC\bin\Debug\lan_ip.txt  (ADMIN Ethernet IP only)
    '   2) Or edit ServerPC\lan_ip.txt then rebuild
    '   3) Plug LAN cable, ping that IP, run ServerPC.exe
    ' ============================================================

    Public Const DATABASE_NAME As String = "StudentInformationSystem"
    Public Const USE_SQL_AUTH As Boolean = True
    Public Const SQL_USER As String = "sis_user"
    Public Const SQL_PASS As String = "Sis@12345"
    Public Const DEFAULT_ADMIN_IP As String = "192.168.1.2"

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
                        ' accept "192.168.1.2" or "192.168.1.2\SQLEXPRESS"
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

    Public Function GetServerName() As String
        Dim host As String = GetAdminIp()
        ' Local shorthand when fill-up runs on the same PC as SQL
        If host = "." OrElse host.Equals("localhost", StringComparison.OrdinalIgnoreCase) OrElse host = "127.0.0.1" Then
            Return ".\SQLEXPRESS"
        End If
        Return host & "\SQLEXPRESS"
    End Function

    Public Function GetConnectionString() As String
        Dim server As String = GetServerName()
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
