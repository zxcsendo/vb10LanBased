Imports System.Data.SqlClient

Module Connection
    ' ============================================================
    ' FILL-UP PC (this project / ServerPC.exe):
    '  Point SERVER_NAME to the ADMIN / REGISTRAR PC IP, e.g.
    '    "192.168.1.1\SQLEXPRESS"
    '  Use SQL Auth for crossover / LAN.
    ' ============================================================

    ' ADMIN PC Ethernet IP on this LAN (update if IP changes)
    Public Const SERVER_NAME As String = "192.168.1.2\SQLEXPRESS"
    Public Const DATABASE_NAME As String = "StudentInformationSystem"

    Public Const USE_SQL_AUTH As Boolean = True
    Public Const SQL_USER As String = "sis_user"
    Public Const SQL_PASS As String = "Sis@12345"

    Public Function GetConnectionString() As String
        If USE_SQL_AUTH Then
            Return "Data Source=" & SERVER_NAME &
                   ";Initial Catalog=" & DATABASE_NAME &
                   ";User ID=" & SQL_USER &
                   ";Password=" & SQL_PASS &
                   ";Connect Timeout=8;"
        End If

        Return "Data Source=" & SERVER_NAME &
               ";Initial Catalog=" & DATABASE_NAME &
               ";Integrated Security=True;Connect Timeout=8;"
    End Function

    Public Function OpenConnection() As SqlConnection
        Dim con As New SqlConnection(GetConnectionString())
        con.Open()
        Return con
    End Function
End Module
