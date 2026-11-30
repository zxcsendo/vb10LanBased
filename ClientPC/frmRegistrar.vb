Imports System.Data.SqlClient
Imports System.Drawing
Imports System.IO
Imports System.Text
Imports System.Windows.Forms

Public Class frmRegistrar
    Inherits Form

    Private web As WebBrowser
    Private pollTimer As Timer
    Private ready As Boolean = False
    Private loggedIn As Boolean = False
    Private loadingShell As Boolean = False

    Private filterYear As String = ""
    Private filterCourse As String = ""
    Private filterSection As String = ""
    Private filterSearch As String = ""
    Private chartRange As String = "weeks"

    Public Sub New()
        Me.Text = "Datamex College of Saint Adeline · Registrar"
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = True
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(128, 0, 32)
        ApplyLoginWindowSize()

        web = New WebBrowser()
        web.Dock = DockStyle.Fill
        web.ScriptErrorsSuppressed = True
        web.AllowWebBrowserDrop = False
        web.IsWebBrowserContextMenuEnabled = False
        web.WebBrowserShortcutsEnabled = False
        web.ObjectForScripting = New RegistrarPageHost(Me)
        Me.Controls.Add(web)

        pollTimer = New Timer()
        pollTimer.Interval = 1500
        AddHandler pollTimer.Tick, Sub()
                                       If loggedIn Then RefreshData(True)
                                   End Sub

        AddHandler Me.Load, AddressOf OnFormLoad
        AddHandler Me.FormClosed, AddressOf HandleFormClosed
        AddHandler LiveSync.StudentsChanged, AddressOf OnLiveChange
        AddHandler web.DocumentCompleted, AddressOf OnDocReady
    End Sub

    ' TEMP preview: skip login so registrar desk opens immediately. Set False to restore login.
    Private Const SKIP_LOGIN_PREVIEW As Boolean = False

    Private Sub OnFormLoad(sender As Object, e As EventArgs)
        WebUi.EnableModernBrowser("ClientPC.exe")
        If SKIP_LOGIN_PREVIEW Then
            loggedIn = True
            ShowDashboard()
        Else
            ShowLoginPage()
        End If
    End Sub

    Private Sub ApplyLoginWindowSize()
        Dim sz As New Size(520, 640)
        Me.MaximumSize = New Size(0, 0)
        Me.MinimumSize = New Size(0, 0)
        Me.ClientSize = sz
        Me.MaximumSize = Me.Size
        Me.MinimumSize = Me.Size
        Me.CenterToScreen()
    End Sub

    Private Sub ApplyDashboardWindowSize()
        Dim sz As New Size(1280, 780)
        Me.MaximumSize = New Size(0, 0)
        Me.MinimumSize = New Size(0, 0)
        Me.ClientSize = sz
        Me.MaximumSize = Me.Size
        Me.MinimumSize = Me.Size
        Me.CenterToScreen()
    End Sub

    Private Sub ShowLoginPage()
        loggedIn = False
        ready = False
        pollTimer.Stop()
        ApplyLoginWindowSize()
        web.ObjectForScripting = New RegistrarPageHost(Me)
        ' Write to disk so local Geist TTF / logo paths resolve (DocumentText cannot)
        Dim htmlPath As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "login.html")
        File.WriteAllText(htmlPath, WebUi.RegistrarLoginHtml(), Encoding.UTF8)
        web.Navigate(htmlPath)
    End Sub

    Private Sub ShowDashboard()
        loadingShell = True
        ready = False
        ApplyDashboardWindowSize()
        web.ObjectForScripting = New RegistrarPageHost(Me)
        Dim htmlPath As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dashboard.html")
        File.WriteAllText(htmlPath, WebUi.RegistrarShellHtml(), Encoding.UTF8)
        web.Navigate(htmlPath)
    End Sub

    Private Sub OnDocReady(sender As Object, e As WebBrowserDocumentCompletedEventArgs)
        web.ObjectForScripting = New RegistrarPageHost(Me)
        If loadingShell AndAlso loggedIn Then
            ready = True
            loadingShell = False
            RefreshData(False)
            pollTimer.Start()
        End If
    End Sub

    Public Function TryLogin(username As String, password As String) As String
        Dim u As String = If(username Is Nothing, "", username).Trim()
        Dim p As String = If(password Is Nothing, "", password)

        If String.Equals(u, "registrar", StringComparison.OrdinalIgnoreCase) AndAlso p = "admin" Then
            Dim probe As String = Connection.ProbeDatabase()
            If probe.StartsWith("ERR|") Then
                Dim parts As String() = probe.Split("|"c)
                Dim msg As String = If(parts.Length > 1, parts(1), "SQL connection failed")
                Dim target As String = If(parts.Length > 2, parts(2), Connection.GetDisplayTarget())
                Return "Cannot reach SQL (" & target & "): " & msg &
                       " — Fix lan_ip.txt / ping / port 1433. Do NOT use local empty DB."
            End If
            loggedIn = True
            ShowDashboard()
            Return "OK"
        End If

        Return "Invalid username or password."
    End Function

    Public Function GetSqlStatus() As String
        Return Connection.ProbeDatabase()
    End Function

    Public Function GetSqlTarget() As String
        Return Connection.GetDisplayTarget()
    End Function

    Public Sub DoLogout()
        Dim ans As DialogResult = MessageBox.Show(
            "Are you sure you want to logout?",
            "Confirm logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)
        If ans <> DialogResult.Yes Then Return

        pollTimer.Stop()
        ready = False
        loggedIn = False
        ShowLoginPage()
    End Sub

    Private Sub OnLiveChange(sender As Object, e As EventArgs)
        If loggedIn AndAlso Me.IsHandleCreated Then
            Me.BeginInvoke(New MethodInvoker(Sub() RefreshData(True)))
        End If
    End Sub

    Private Sub HandleFormClosed(sender As Object, e As FormClosedEventArgs)
        pollTimer.Stop()
        RemoveHandler LiveSync.StudentsChanged, AddressOf OnLiveChange
    End Sub

    Public Sub SetFilters(year As String, course As String, section As String, search As String)
        filterYear = If(year Is Nothing, "", year).Trim()
        filterCourse = If(course Is Nothing, "", course).Trim()
        filterSection = If(section Is Nothing, "", section).Trim()
        filterSearch = If(search Is Nothing, "", search).Trim()
    End Sub

    Public Sub SetChartRange(rangeName As String)
        Dim r As String = If(rangeName Is Nothing, "weeks", rangeName.Trim().ToLower())
        If r <> "weeks" AndAlso r <> "months" AndAlso r <> "years" Then r = "weeks"
        chartRange = r
        If ready AndAlso web.Document IsNot Nothing Then
            SetHtml("chartArea", BuildChartHtml())
            UpdateChartTitle()
        End If
    End Sub

    Private Sub UpdateChartTitle()
        Dim title As String = "Registrations"
        If chartRange = "weeks" Then
            title = "Registrations · last 8 weeks"
        ElseIf chartRange = "months" Then
            title = "Registrations · last 12 months"
        Else
            title = "Registrations · last 5 years"
        End If
        SetText("chartTitle", title)
    End Sub

    Public Sub RefreshData(Optional silent As Boolean = True)
        If Not loggedIn OrElse Not ready OrElse web.Document Is Nothing Then Return

        Dim total As Integer = 0
        Dim visible As Integer = 0
        Dim courses As Integer = 0
        Dim tableHtml As String = BuildTableHtml(visible, total, courses)

        SetHtml("grid", tableHtml)
        SetHtml("chartArea", BuildChartHtml())
        SetHtml("activity", BuildActivityHtml())
        SetHtml("courseBreak", BuildCourseBreakdownHtml())
        UpdateChartTitle()
        SetText("statTotal", total.ToString())
        SetText("statVisible", visible.ToString())
        SetText("statCourses", courses.ToString())
    End Sub

    Private Function BuildChartHtml() As String
        Try
            Dim labels As New List(Of String)
            Dim display As New List(Of String)
            Dim counts As New Dictionary(Of String, Integer)

            If chartRange = "months" Then
                For i As Integer = 11 To 0 Step -1
                    Dim d As Date = New Date(Date.Today.Year, Date.Today.Month, 1).AddMonths(-i)
                    Dim key As String = d.ToString("yyyy-MM")
                    labels.Add(key)
                    display.Add(d.ToString("MMM yy"))
                    counts(key) = 0
                Next
            ElseIf chartRange = "years" Then
                For i As Integer = 4 To 0 Step -1
                    Dim y As Integer = Date.Today.Year - i
                    Dim key As String = y.ToString()
                    labels.Add(key)
                    display.Add(key)
                    counts(key) = 0
                Next
            Else
                ' weeks: last 8 weeks (week start Monday)
                Dim startOfThisWeek As Date = Date.Today.AddDays(-(CInt(Date.Today.DayOfWeek) + 6) Mod 7)
                For i As Integer = 7 To 0 Step -1
                    Dim ws As Date = startOfThisWeek.AddDays(-7 * i)
                    Dim key As String = ws.ToString("yyyy-MM-dd")
                    labels.Add(key)
                    display.Add(ws.ToString("MMM d"))
                    counts(key) = 0
                Next
            End If

            Using con As SqlConnection = Connection.OpenConnection()
                If chartRange = "months" Then
                    Dim sql As String =
                        "SELECT CONVERT(varchar(7), DateRegistered, 120) AS K, COUNT(*) AS C FROM Students " &
                        "WHERE DateRegistered >= DATEADD(month, -11, DATEADD(month, DATEDIFF(month, 0, GETDATE()), 0)) " &
                        "GROUP BY CONVERT(varchar(7), DateRegistered, 120)"
                    FillChartCounts(con, sql, counts)
                ElseIf chartRange = "years" Then
                    Dim sql As String =
                        "SELECT CAST(YEAR(DateRegistered) AS varchar(4)) AS K, COUNT(*) AS C FROM Students " &
                        "WHERE YEAR(DateRegistered) >= YEAR(GETDATE()) - 4 GROUP BY YEAR(DateRegistered)"
                    FillChartCounts(con, sql, counts)
                Else
                    Dim startOfThisWeek As Date = Date.Today.AddDays(-(CInt(Date.Today.DayOfWeek) + 6) Mod 7)
                    Dim oldest As Date = startOfThisWeek.AddDays(-7 * 7)
                    Using cmd As New SqlCommand("SELECT CONVERT(date, DateRegistered) AS D, COUNT(*) AS C FROM Students WHERE DateRegistered >= @oldest GROUP BY CONVERT(date, DateRegistered)", con)
                        cmd.Parameters.AddWithValue("@oldest", oldest)
                        Using rdr As SqlDataReader = cmd.ExecuteReader()
                            While rdr.Read()
                                Dim day As Date = Convert.ToDateTime(rdr("D"))
                                Dim offset As Integer = (CInt(day.DayOfWeek) + 6) Mod 7
                                Dim weekStart As String = day.AddDays(-offset).ToString("yyyy-MM-dd")
                                If counts.ContainsKey(weekStart) Then
                                    counts(weekStart) = counts(weekStart) + Convert.ToInt32(rdr("C"))
                                End If
                            End While
                        End Using
                    End Using
                End If
            End Using

            Dim maxVal As Integer = 1
            For Each k As String In labels
                If counts(k) > maxVal Then maxVal = counts(k)
            Next

            Dim w As Integer = 680
            Dim h As Integer = 190
            Dim padL As Integer = 34
            Dim padR As Integer = 14
            Dim padT As Integer = 18
            Dim padB As Integer = 34
            Dim plotW As Double = w - padL - padR
            Dim plotH As Double = h - padT - padB
            Dim n As Integer = labels.Count
            Dim gap As Double = 8
            Dim barW As Double = Math.Max(8, (plotW - (gap * (n + 1))) / n)

            Dim sb As New StringBuilder()
            sb.Append("<svg class='chart-svg' viewBox='0 0 ").Append(w).Append(" ").Append(h).Append("' preserveAspectRatio='xMidYMid meet' width='100%' height='190'>")
            sb.Append("<line x1='").Append(padL).Append("' y1='").Append(padT).Append("' x2='").Append(padL).Append("' y2='").Append(padT + plotH).Append("' stroke='#e3d6db' stroke-width='1'/>")
            sb.Append("<line x1='").Append(padL).Append("' y1='").Append(padT + plotH).Append("' x2='").Append(padL + plotW).Append("' y2='").Append(padT + plotH).Append("' stroke='#e3d6db' stroke-width='1'/>")

            For i As Integer = 0 To n - 1
                Dim val As Integer = counts(labels(i))
                Dim barH As Double = (val / CDbl(maxVal)) * plotH
                Dim x As Double = padL + gap + (i * (barW + gap))
                Dim y As Double = padT + plotH - barH
                sb.Append("<rect x='").Append(Math.Round(x, 1)).Append("' y='").Append(Math.Round(y, 1)).Append("' width='").Append(Math.Round(barW, 1)).Append("' height='").Append(Math.Round(Math.Max(barH, 0), 1)).Append("' rx='6' fill='#800020' opacity='0.92'/>")
                If val > 0 Then
                    sb.Append("<text x='").Append(Math.Round(x + barW / 2, 1)).Append("' y='").Append(Math.Round(y - 4, 1)).Append("' text-anchor='middle' font-size='10' fill='#800020' font-weight='bold'>").Append(val.ToString()).Append("</text>")
                End If
                sb.Append("<text x='").Append(Math.Round(x + barW / 2, 1)).Append("' y='").Append(h - 10).Append("' text-anchor='middle' font-size='9' fill='#9CA3AF'>").Append(WebUi.Esc(display(i))).Append("</text>")
            Next

            sb.Append("</svg>")
            Return sb.ToString()
        Catch ex As Exception
            Return "<div class='empty'>Chart unavailable</div>"
        End Try
    End Function

    Private Sub FillChartCounts(con As SqlConnection, sql As String, counts As Dictionary(Of String, Integer))
        Using cmd As New SqlCommand(sql, con)
            Using rdr As SqlDataReader = cmd.ExecuteReader()
                While rdr.Read()
                    Dim key As String = Convert.ToString(rdr("K"))
                    If counts.ContainsKey(key) Then counts(key) = Convert.ToInt32(rdr("C"))
                End While
            End Using
        End Using
    End Sub

    Private Sub SetHtml(id As String, html As String)
        Dim el As HtmlElement = web.Document.GetElementById(id)
        If el IsNot Nothing Then el.InnerHtml = html
    End Sub

    Private Sub SetText(id As String, text As String)
        Dim el As HtmlElement = web.Document.GetElementById(id)
        If el IsNot Nothing Then el.InnerText = text
    End Sub

    Private Function BuildTableHtml(ByRef visible As Integer, ByRef total As Integer, ByRef courseCount As Integer) As String
        Try
            Using con As SqlConnection = Connection.OpenConnection()
                Using cmdTotal As New SqlCommand("SELECT COUNT(*) FROM Students", con)
                    total = Convert.ToInt32(cmdTotal.ExecuteScalar())
                End Using
                Using cmdCourses As New SqlCommand("SELECT COUNT(DISTINCT Course) FROM Students", con)
                    courseCount = Convert.ToInt32(cmdCourses.ExecuteScalar())
                End Using

                Dim sql As String =
                    "SELECT StudentID, StudentNumber, FirstName, LastName, MiddleName, Course, YearLevel, Section, Gender, ContactNumber, Email, Address, DateRegistered " &
                    "FROM Students WHERE 1=1"

                If filterYear <> "" Then sql &= " AND YearLevel = @year"
                If filterCourse <> "" Then sql &= " AND Course = @course"
                If filterSection <> "" Then sql &= " AND Section LIKE @section"
                If filterSearch <> "" Then
                    sql &= " AND (StudentNumber LIKE @q OR FirstName LIKE @q OR LastName LIKE @q OR Email LIKE @q)"
                End If
                sql &= " ORDER BY DateRegistered DESC, StudentID DESC"

                Using cmd As New SqlCommand(sql, con)
                    If filterYear <> "" Then cmd.Parameters.AddWithValue("@year", filterYear)
                    If filterCourse <> "" Then cmd.Parameters.AddWithValue("@course", filterCourse)
                    If filterSection <> "" Then cmd.Parameters.AddWithValue("@section", "%" & filterSection & "%")
                    If filterSearch <> "" Then cmd.Parameters.AddWithValue("@q", "%" & filterSearch & "%")

                    Using rdr As SqlDataReader = cmd.ExecuteReader()
                        Dim sb As New StringBuilder()
                        sb.Append("<table class='data'><thead><tr>")
                        sb.Append("<th>Name</th><th>Status</th><th>ID Number</th><th>Course</th><th>Year</th><th>Actions</th>")
                        sb.Append("</tr></thead><tbody>")

                        Dim any As Boolean = False
                        While rdr.Read()
                            any = True
                            visible += 1
                            Dim id As String = Convert.ToString(rdr("StudentID"))
                            Dim firstName As String = Convert.ToString(rdr("FirstName"))
                            Dim lastName As String = Convert.ToString(rdr("LastName"))
                            Dim fullName As String = (firstName & " " & lastName).Trim()
                            Dim initials As String = ""
                            If firstName.Length > 0 Then initials &= Char.ToUpperInvariant(firstName(0))
                            If lastName.Length > 0 Then initials &= Char.ToUpperInvariant(lastName(0))
                            If initials = "" Then initials = "?"
                            Dim course As String = Convert.ToString(rdr("Course"))
                            Dim studNo As String = Convert.ToString(rdr("StudentNumber"))
                            sb.Append("<tr>")
                            sb.Append("<td><div class='who'><div class='av'><i>").Append(WebUi.Esc(initials)).Append("</i></div><div class='nm'><b>")
                            sb.Append(WebUi.Esc(fullName)).Append("</b><span>").Append(WebUi.Esc(studNo)).Append("</span></div></div></td>")
                            sb.Append("<td><span class='badge'>Active</span></td>")
                            sb.Append("<td>").Append(WebUi.Esc(studNo)).Append("</td>")
                            sb.Append("<td><span class='pill'>").Append(WebUi.Esc(course)).Append("</span></td>")
                            sb.Append("<td>").Append(WebUi.Esc(Convert.ToString(rdr("YearLevel")))).Append("</td>")
                            sb.Append("<td><button class='btn btn-view' onclick='viewStudent(").Append(id).Append(")'>View</button></td>")
                            sb.Append("</tr>")
                        End While

                        If Not any Then
                            sb.Append("<tr><td colspan='6'><div class='empty'>No matching student records.</div></td></tr>")
                        End If

                        sb.Append("</tbody></table>")
                        Return sb.ToString()
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Return "<div class='empty'>Could not load students.<br/>" & WebUi.Esc(ex.Message) & "</div>"
        End Try
    End Function

    Private Function BuildActivityHtml() As String
        Try
            Using con As SqlConnection = Connection.OpenConnection()
                Using cmd As New SqlCommand(
                    "SELECT TOP 5 FirstName, LastName, Course, DateRegistered FROM Students ORDER BY DateRegistered DESC, StudentID DESC", con)
                    Using rdr As SqlDataReader = cmd.ExecuteReader()
                        Dim sb As New StringBuilder()
                        Dim any As Boolean = False
                        While rdr.Read()
                            any = True
                            Dim firstName As String = Convert.ToString(rdr("FirstName"))
                            Dim lastName As String = Convert.ToString(rdr("LastName"))
                            Dim fullName As String = (firstName & " " & lastName).Trim()
                            Dim initials As String = ""
                            If firstName.Length > 0 Then initials &= Char.ToUpperInvariant(firstName(0))
                            If lastName.Length > 0 Then initials &= Char.ToUpperInvariant(lastName(0))
                            If initials = "" Then initials = "?"
                            Dim whenTxt As String = ""
                            If Not IsDBNull(rdr("DateRegistered")) Then
                                whenTxt = Convert.ToDateTime(rdr("DateRegistered")).ToString("MMM d, yyyy")
                            End If
                            sb.Append("<div class='row'><div class='av'><i>").Append(WebUi.Esc(initials)).Append("</i></div><div class='tx'>")
                            sb.Append("Registered <b>").Append(WebUi.Esc(fullName)).Append("</b> · ").Append(WebUi.Esc(Convert.ToString(rdr("Course"))))
                            sb.Append("<span class='when'>").Append(WebUi.Esc(whenTxt)).Append("</span></div></div>")
                        End While
                        If Not any Then Return "<div class='empty'>No recent registrations.</div>"
                        Return sb.ToString()
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Return "<div class='empty'>" & WebUi.Esc(ex.Message) & "</div>"
        End Try
    End Function

    Private Function BuildCourseBreakdownHtml() As String
        Try
            Using con As SqlConnection = Connection.OpenConnection()
                Dim rows As New List(Of KeyValuePair(Of String, Integer))
                Dim total As Integer = 0
                Using cmd As New SqlCommand(
                    "SELECT Course, COUNT(*) AS C FROM Students GROUP BY Course ORDER BY COUNT(*) DESC", con)
                    Using rdr As SqlDataReader = cmd.ExecuteReader()
                        While rdr.Read()
                            Dim c As Integer = Convert.ToInt32(rdr("C"))
                            total += c
                            rows.Add(New KeyValuePair(Of String, Integer)(Convert.ToString(rdr("Course")), c))
                        End While
                    End Using
                End Using

                If rows.Count = 0 OrElse total = 0 Then
                    Return "<div class='empty'>No course data yet.</div>"
                End If

                Dim colors As String() = {"#FFB6E1", "#FFD66B", "#CCE1FF", "#C4B5FD", "#A7F3D0", "#FBCFE8"}
                Dim sb As New StringBuilder()
                ' Simple stacked donut via concentric arcs is hard in IE; use legend + bar strip
                sb.Append("<div style='height:10px;border-radius:999px;overflow:hidden;background:#F3F4F6;'>")
                Dim i As Integer = 0
                For Each pair As KeyValuePair(Of String, Integer) In rows
                    Dim pct As Double = (pair.Value / CDbl(total)) * 100.0
                    Dim col As String = colors(i Mod colors.Length)
                    sb.Append("<div style='display:inline-block;height:10px;width:").Append(Math.Max(2, Math.Round(pct, 1)).ToString()).Append("%;background:")
                    sb.Append(col).Append(";'></div>")
                    i += 1
                Next
                sb.Append("</div><div class='break-leg'>")
                i = 0
                For Each pair As KeyValuePair(Of String, Integer) In rows
                    Dim col As String = colors(i Mod colors.Length)
                    sb.Append("<div class='row'><div class='sw'><i style='background:").Append(col).Append(";'></i></div>")
                    sb.Append("<div class='lb'>").Append(WebUi.Esc(pair.Key)).Append("</div>")
                    sb.Append("<div class='ct'>").Append(pair.Value.ToString()).Append("</div></div>")
                    i += 1
                    If i >= 6 Then Exit For
                Next
                sb.Append("</div>")
                Return sb.ToString()
            End Using
        Catch ex As Exception
            Return "<div class='empty'>" & WebUi.Esc(ex.Message) & "</div>"
        End Try
    End Function

    Public Function BuildDetailHtml(id As String) As String
        Try
            Using con As SqlConnection = Connection.OpenConnection()
                Using cmd As New SqlCommand("SELECT * FROM Students WHERE StudentID = @id", con)
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(id))
                    Using rdr As SqlDataReader = cmd.ExecuteReader()
                        If Not rdr.Read() Then
                            Return "<div class='empty'>Student not found.</div>"
                        End If

                        Dim sb As New StringBuilder()
                        sb.Append("<table class='kv'>")
                        AppendKv(sb, "Student No.", Convert.ToString(rdr("StudentNumber")))
                        AppendKv(sb, "Full Name", (Convert.ToString(rdr("FirstName")) & " " & Convert.ToString(rdr("MiddleName")) & " " & Convert.ToString(rdr("LastName"))).Replace("  ", " ").Trim())
                        AppendKv(sb, "Course", Convert.ToString(rdr("Course")))
                        AppendKv(sb, "Year Level", Convert.ToString(rdr("YearLevel")))
                        AppendKv(sb, "Section", Convert.ToString(rdr("Section")))
                        AppendKv(sb, "Gender", Convert.ToString(rdr("Gender")))
                        AppendKv(sb, "Contact", Convert.ToString(rdr("ContactNumber")))
                        AppendKv(sb, "Email", Convert.ToString(rdr("Email")))
                        AppendKv(sb, "Address", Convert.ToString(rdr("Address")))
                        AppendKv(sb, "Date Registered", Convert.ToDateTime(rdr("DateRegistered")).ToString("MMMM d, yyyy h:mm tt"))
                        sb.Append("</table>")

                        Dim full As String = (Convert.ToString(rdr("FirstName")) & " " & Convert.ToString(rdr("LastName"))).Trim()
                        Dim subText As String = Convert.ToString(rdr("StudentNumber")) & " · " & Convert.ToString(rdr("Course"))
                        Dim titleEl As HtmlElement = web.Document.GetElementById("mTitle")
                        If titleEl IsNot Nothing Then titleEl.InnerText = full
                        Dim subEl As HtmlElement = web.Document.GetElementById("mSub")
                        If subEl IsNot Nothing Then subEl.InnerText = subText

                        Return sb.ToString()
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Return "<div class='empty'>" & WebUi.Esc(ex.Message) & "</div>"
        End Try
    End Function

    Private Sub AppendKv(sb As StringBuilder, label As String, value As String)
        sb.Append("<tr><th>").Append(WebUi.Esc(label)).Append("</th><td>")
        sb.Append(WebUi.Esc(If(String.IsNullOrWhiteSpace(value), "—", value)))
        sb.Append("</td></tr>")
    End Sub

    Private Sub InitializeComponent()
        Me.SuspendLayout()
        Me.Name = "frmRegistrar"
        Me.ResumeLayout(False)
    End Sub
End Class
