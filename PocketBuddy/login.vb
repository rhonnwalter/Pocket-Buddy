Imports System.IO
Public Class login
    Public matcheddata As Boolean = False
    Dim isAdmin As Boolean = False
    Dim attempt As Integer = 0


    Private Sub login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        connect()
        passwordBox.PasswordChar = "*"
    End Sub

    Private Sub showpasschckbox_CheckedChanged(sender As Object, e As EventArgs) Handles showpasschckbox.CheckedChanged


        If showpasschckbox.Checked = True Then
            passwordBox.PasswordChar = ""
        Else
            passwordBox.PasswordChar = "*"
        End If
    End Sub

    Private Sub loginBTN_Click(sender As Object, e As EventArgs) Handles loginBTN.Click
        Dim img() As Byte
        If usernameBox.Text = "" Then
            MsgBox("Username must be filled", MsgBoxStyle.Critical)

        ElseIf passwordBox.Text = "" Then
            MsgBox("Password must be filled", MsgBoxStyle.Critical)
        Else
            query = "select * from USER_INFORMATION where Username Collate Latin1_General_CS_AS = '" & usernameBox.Text & "' And Password Collate Latin1_General_CS_AS = '" & passwordBox.Text & "'"
            cmd = New SqlClient.SqlCommand(query, sqlconn)
            dr = cmd.ExecuteReader
            While dr.Read
                Dashboard.nameLBL.Text = dr("FirstName") + " " + dr("LastName")
                Dashboard.Role.Text = dr("Role")
                UserSession.UserID = dr("UserID").ToString()
                UserSession.FullName = dr("FirstName").ToString() + " " + dr("LastName").ToString()
                UserSession.Role = dr("Role").ToString()

                If IsDBNull(dr("Userimage")) Then
                    Dashboard.userProfilepicbox.Image = Nothing
                Else
                    img = dr("Userimage")
                    Dim ms As New MemoryStream(img)
                    Dashboard.userProfilepicbox.Image = Image.FromStream(ms)
                End If
            End While

        End If
        If dr.HasRows Then
            matcheddata = True
        End If
        dr.Close()
        cmd.Dispose()

        If matcheddata Then
            MsgBox("Welcome you are logged in", MsgBoxStyle.Information)
            Me.Hide()
            isAdmin = UserSession.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
            Dashboard.GenerateReportBTN.Visible = isAdmin
            Dashboard.usermanagementBTN.Visible = isAdmin
            Dashboard.Show()

            Session.loginTime = DateTime.Now
            Session.CurrentUser = UserSession.FullName

        Else
            MsgBox("Incorrect Credential", MsgBoxStyle.Critical)
            usernameBox.Clear()
            passwordBox.Clear()
            attempt += 1
        End If

        If attempt >= 2 Then
            Me.Enabled = False
            MsgBox("Maximum Attempts reach system is now disabled", MsgBoxStyle.Critical)
            warningLabel.Visible = True
            timeLabel.Visible = True
            Timer1.Start()
            timeLabel.Text = "20"
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Dim time As Integer = Convert.ToInt32(timeLabel.Text)
        If time > 0 Then
            time -= 1
            timeLabel.Text = time.ToString

        Else
            Me.Enabled = True
            warningLabel.Visible = False
            timeLabel.Visible = False
            Timer1.Stop()
            attempt = 0
        End If
    End Sub


End Class
