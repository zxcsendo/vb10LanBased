Imports System.Data.SqlClient
Imports System.Runtime.InteropServices
Imports System.Text
Imports Microsoft.Win32

Module WebUi
    Public Const SCHOOL_NAME As String = "Datamex College of Saint Adeline"

    Public Sub EnableModernBrowser(exeName As String)
        Try
            Dim keyPath As String = "Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_BROWSER_EMULATION"
            Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(keyPath)
                key.SetValue(exeName, 11001, RegistryValueKind.DWord)
            End Using
        Catch
        End Try
    End Sub

    Public Function Esc(value As String) As String
        If value Is Nothing Then Return ""
        Return value.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("""", "&quot;")
    End Function

    Public Function SharedCss() As String
        Dim css As New StringBuilder()
        css.Append("*{box-sizing:border-box;margin:0;padding:0;}")
        css.Append("html,body{height:100%;}")
        css.Append("body{font-family:'Segoe UI','Trebuchet MS',sans-serif;background:#f4eef1;color:#1c1c1e;overflow:hidden;}")
        css.Append("button,input,select,textarea{font-family:inherit;}")
        css.Append("input::-ms-clear,input::-ms-reveal{display:none;width:0;height:0;}")
        css.Append(".bg{position:fixed;inset:0;z-index:0;")
        css.Append("background:radial-gradient(ellipse at 20% 0%,rgba(128,0,32,0.16),transparent 45%),")
        css.Append("radial-gradient(ellipse at 90% 10%,rgba(128,0,32,0.10),transparent 40%),")
        css.Append("linear-gradient(180deg,#fff 0%,#f7f1f3 55%,#f0e6ea 100%);}")
        css.Append(".stage{position:relative;z-index:1;height:100%;}")
        css.Append(".brand-top{position:absolute;top:22px;left:22px;z-index:41;}")
        css.Append(".brand-top .name{font-family:Georgia,'Times New Roman',serif;font-size:15px;color:#800020;}")
        css.Append(".btn{border:none;cursor:pointer;border-radius:999px;height:34px;padding:0 14px;font-size:12px;font-weight:bold;}")
        css.Append(".btn-primary{background:#800020;color:#fff;height:44px;padding:0 22px;font-size:13px;")
        css.Append("box-shadow:0 10px 22px rgba(128,0,32,0.28);}")
        css.Append(".btn-primary:hover{background:#5c0017;}")
        css.Append(".btn-ghost{background:rgba(255,255,255,0.85);color:#800020;border:1px solid rgba(128,0,32,0.22);")
        css.Append("height:44px;padding:0 18px;margin-left:8px;}")
        css.Append(".field-err{border-color:#800020;box-shadow:0 0 0 3px rgba(128,0,32,0.12);}")
        css.Append(".hint-err{min-height:16px;font-size:11px;color:#800020;margin-top:4px;line-height:1.3;}")
        css.Append(".page-student{height:100%;overflow:auto;}")
        css.Append(".wrap{max-width:860px;margin:0 auto;padding:22px 18px 30px;}")
        css.Append(".hero h1{font-family:Georgia,serif;font-size:30px;font-weight:normal;color:#800020;}")
        css.Append(".card{background:rgba(255,255,255,0.94);border:1px solid #eadfe3;border-radius:16px;padding:22px;")
        css.Append("margin-top:16px;box-shadow:0 16px 36px rgba(70,10,25,0.08);}")
        css.Append(".section{font-size:12px;font-weight:bold;color:#800020;text-transform:uppercase;letter-spacing:1px;margin:6px 0 12px;}")
        css.Append(".grid{width:100%;border-collapse:separate;border-spacing:12px 0;margin-left:-12px;}")
        css.Append(".grid td{vertical-align:top;width:50%;padding-bottom:12px;}")
        css.Append("label.f{display:block;font-size:11px;color:#6e6e76;margin-bottom:5px;}")
        css.Append("input.f,select.f,textarea.f{width:100%;height:40px;border:1px solid #e3d6db;border-radius:999px;padding:0 12px;font-size:13px;background:#fff;outline:none;}")
        css.Append("textarea.f{height:78px;padding-top:9px;resize:none;border-radius:14px;}")
        css.Append("input.f:focus,select.f:focus,textarea.f:focus{border-color:#800020;box-shadow:0 0 0 3px rgba(128,0,32,0.12);}")
        css.Append(".msg{display:inline-block;margin-left:12px;font-size:12px;color:#6e6e76;}")
        css.Append(".msg.ok{color:#167846;}.msg.err{color:#800020;}")
        Return css.ToString()
    End Function

    Public Function StudentPageHtml() As String
        Dim sb As New StringBuilder()
        sb.Append("<!DOCTYPE html><html><head><meta http-equiv='X-UA-Compatible' content='IE=edge'/>")
        sb.Append("<meta charset='utf-8'/><style>").Append(SharedCss()).Append("</style></head><body>")
        sb.Append("<div class='bg'></div><div class='stage page-student'>")
        sb.Append("<div class='brand-top'><div class='name'>").Append(Esc(SCHOOL_NAME)).Append("</div></div>")
        sb.Append("<div class='wrap' style='padding-top:70px;'><div class='hero'><h1>Student registration</h1></div>")
        sb.Append("<div class='card'><form onsubmit='return saveStudent();' novalidate='novalidate'>")

        sb.Append("<div class='section'>Student identity</div><table class='grid'><tr>")
        sb.Append("<td><label class='f'>Student Number *</label><input class='f' id='num' maxlength='30' placeholder='e.g. 2026-0001'/>")
        sb.Append("<div class='hint-err' id='err-num'></div></td>")
        sb.Append("<td><label class='f'>First Name *</label><input class='f' id='fn' maxlength='50' placeholder='Enter first name'/>")
        sb.Append("<div class='hint-err' id='err-fn'></div></td></tr><tr>")
        sb.Append("<td><label class='f'>Last Name *</label><input class='f' id='ln' maxlength='50' placeholder='Enter last name'/>")
        sb.Append("<div class='hint-err' id='err-ln'></div></td>")
        sb.Append("<td><label class='f'>Middle Name</label><input class='f' id='mn' maxlength='50' placeholder='Optional'/>")
        sb.Append("<div class='hint-err' id='err-mn'></div></td></tr></table>")

        sb.Append("<div class='section'>Academic details</div><table class='grid'><tr>")
        sb.Append("<td><label class='f'>Course *</label><select class='f' id='course'>")
        sb.Append("<option value=''>Select course</option><option>BSIT</option><option>BSCS</option><option>BSIS</option><option>BSBA</option>")
        sb.Append("<option>BSED</option><option>BEED</option><option>BSCrim</option><option>BSHM</option></select>")
        sb.Append("<div class='hint-err' id='err-course'></div></td>")
        sb.Append("<td><label class='f'>Year Level *</label><select class='f' id='year'>")
        sb.Append("<option value=''>Select year</option><option>1st Year</option><option>2nd Year</option><option>3rd Year</option><option>4th Year</option></select>")
        sb.Append("<div class='hint-err' id='err-year'></div></td></tr><tr>")
        sb.Append("<td><label class='f'>Section *</label><input class='f' id='sec' maxlength='20' placeholder='e.g. A'/>")
        sb.Append("<div class='hint-err' id='err-sec'></div></td>")
        sb.Append("<td><label class='f'>Gender *</label><select class='f' id='gender'><option value=''>Select gender</option><option>Male</option><option>Female</option>")
        sb.Append("<option>Prefer not to say</option></select>")
        sb.Append("<div class='hint-err' id='err-gender'></div></td></tr></table>")

        sb.Append("<div class='section'>Contact</div><table class='grid'><tr>")
        sb.Append("<td><label class='f'>Contact Number *</label><input class='f' id='contact' maxlength='11' placeholder='09XXXXXXXXX'/>")
        sb.Append("<div class='hint-err' id='err-contact'></div></td>")
        sb.Append("<td><label class='f'>Email *</label><input class='f' id='email' maxlength='100' placeholder='name@email.com'/>")
        sb.Append("<div class='hint-err' id='err-email'></div></td></tr><tr>")
        sb.Append("<td colspan='2'><label class='f'>Address *</label><textarea class='f' id='addr' maxlength='255' placeholder='House no., street, barangay, city'></textarea>")
        sb.Append("<div class='hint-err' id='err-addr'></div></td></tr></table>")

        sb.Append("<div style='margin-top:8px;'>")
        sb.Append("<button type='submit' class='btn btn-primary'>Submit registration</button>")
        sb.Append("<button type='button' class='btn btn-ghost' onclick='clearForm()'>Clear</button>")
        sb.Append("<span id='status' class='msg'></span></div></form></div></div></div>")

        sb.Append("<script>")
        sb.Append("function val(id){return document.getElementById(id).value.replace(/^\s+|\s+$/g,'');}")
        sb.Append("function setErr(id,msg){var el=document.getElementById(id);var er=document.getElementById('err-'+id);")
        sb.Append("el.className=el.className.replace(' field-err','');if(msg){el.className+=' field-err';er.innerText=msg;}else{er.innerText='';}}")
        sb.Append("function setStatus(m,ok){var s=document.getElementById('status');s.className='msg '+(ok?'ok':'err');s.innerText=m;}")
        sb.Append("function clearForm(){['num','fn','ln','mn','sec','contact','email','addr'].forEach(function(i){document.getElementById(i).value='';setErr(i,'');});")
        sb.Append("['course','year','gender'].forEach(function(i){document.getElementById(i).selectedIndex=0;setErr(i,'');});setStatus('',true);}")
        sb.Append("document.getElementById('contact').onkeypress=function(e){var k=e.keyCode||e.which;if(k<48||k>57){e.returnValue=false;return false;}};")
        sb.Append("document.getElementById('contact').onkeyup=function(){this.value=this.value.replace(/[^0-9]/g,'').substring(0,11);};")
        sb.Append("function validate(){var ok=true;")
        sb.Append("function req(id,label){if(!val(id)){setErr(id,label+' is required.');ok=false;}else{setErr(id,'');}}")
        sb.Append("req('num','Student number');req('fn','First name');req('ln','Last name');")
        sb.Append("req('course','Course');req('year','Year level');req('sec','Section');req('gender','Gender');")
        sb.Append("req('contact','Contact number');req('email','Email');req('addr','Address');")
        sb.Append("var nm=val('num');if(nm && nm.length<3){setErr('num','Student number must be at least 3 characters.');ok=false;}")
        sb.Append("var ct=val('contact');if(ct){if(!/^[0-9]+$/.test(ct)){setErr('contact','Digits only (0-9).');ok=false;}")
        sb.Append("else if(ct.length!==11){setErr('contact','Contact must be exactly 11 digits.');ok=false;}")
        sb.Append("else if(ct.charAt(0)!=='0'){setErr('contact','Contact must start with 0.');ok=false;}}")
        sb.Append("var em=val('email');if(em && (em.indexOf('@')<1 || em.indexOf('.')<3)){setErr('email','Enter a valid email address.');ok=false;}")
        sb.Append("if(!ok)setStatus('Please fix the highlighted fields.',false);else setStatus('',true);return ok;}")
        sb.Append("function saveStudent(){if(!validate())return false;try{var r=window.external.SaveStudent(val('num'),val('fn'),val('ln'),val('mn'),val('course'),val('year'),val('sec'),val('gender'),val('contact'),val('email'),val('addr'));")
        sb.Append("if(r==='OK'){clearForm();setStatus('Registration saved.',true);}else{setStatus(r,false);}}catch(e){setStatus(e.message,false);}return false;}")
        sb.Append("</script></body></html>")
        Return sb.ToString()
    End Function
End Module

<ComVisible(True)>
Public Class StudentPageHost
    Public Function SaveStudent(num As String, fn As String, ln As String, mn As String,
                                course As String, year As String, sec As String, gender As String,
                                contact As String, email As String, addr As String) As String
        If String.IsNullOrWhiteSpace(num) OrElse String.IsNullOrWhiteSpace(fn) OrElse
           String.IsNullOrWhiteSpace(ln) OrElse String.IsNullOrWhiteSpace(sec) OrElse
           String.IsNullOrWhiteSpace(course) OrElse String.IsNullOrWhiteSpace(year) OrElse
           String.IsNullOrWhiteSpace(gender) OrElse String.IsNullOrWhiteSpace(contact) OrElse
           String.IsNullOrWhiteSpace(email) OrElse String.IsNullOrWhiteSpace(addr) Then
            Return "Please complete all required fields."
        End If
        If num.Trim().Length < 3 Then Return "Student number is too short."
        If email.IndexOf("@"c) < 1 OrElse email.IndexOf("."c) < 3 Then Return "Enter a valid email address."
        Dim digits As String = ""
        For Each ch As Char In contact
            If Char.IsDigit(ch) Then digits &= ch
        Next
        If digits.Length <> 11 OrElse Not digits.StartsWith("0") Then
            Return "Contact must be exactly 11 digits and start with 0."
        End If
        contact = digits

        Try
            Using con As SqlConnection = Connection.OpenConnection()
                Dim sql As String =
                    "INSERT INTO Students " &
                    "(StudentNumber, FirstName, LastName, MiddleName, Course, YearLevel, Section, Gender, ContactNumber, Email, Address) " &
                    "VALUES (@num, @fn, @ln, @mn, @course, @year, @sec, @gender, @contact, @email, @addr)"
                Using cmd As New SqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@num", num.Trim())
                    cmd.Parameters.AddWithValue("@fn", fn.Trim())
                    cmd.Parameters.AddWithValue("@ln", ln.Trim())
                    cmd.Parameters.AddWithValue("@mn", If(String.IsNullOrWhiteSpace(mn), CType(DBNull.Value, Object), mn.Trim()))
                    cmd.Parameters.AddWithValue("@course", course)
                    cmd.Parameters.AddWithValue("@year", year)
                    cmd.Parameters.AddWithValue("@sec", sec.Trim())
                    cmd.Parameters.AddWithValue("@gender", gender)
                    cmd.Parameters.AddWithValue("@contact", If(String.IsNullOrWhiteSpace(contact), CType(DBNull.Value, Object), contact.Trim()))
                    cmd.Parameters.AddWithValue("@email", If(String.IsNullOrWhiteSpace(email), CType(DBNull.Value, Object), email.Trim()))
                    cmd.Parameters.AddWithValue("@addr", If(String.IsNullOrWhiteSpace(addr), CType(DBNull.Value, Object), addr.Trim()))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            Return "OK"
        Catch ex As Exception
            Return "Database error: " & ex.Message
        End Try
    End Function
End Class
