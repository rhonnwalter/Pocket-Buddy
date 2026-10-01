Imports System.Data.SqlClient
Imports System.Diagnostics.Eventing.Reader
Imports System.IO
Imports System.Drawing
Imports System.Windows.Forms.DataVisualization.Charting
Public Class Form1


    Private Sub UserMangement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UpdateToolStripMenuItem.Visible = False
        AddToolStripMenuItem.Visible = True
        CancelToolStripMenuItem.Visible = False


        connect()
        readdata()
        loadchart()
        Roles()
        filterRoles()
        rowheight()
        AutoNumber()
    End Sub

    Sub rowheight()
        For i = 0 To usermanagementGrid.Rows.Count - 1
            usermanagementGrid.Rows(i).Height = 100
        Next
    End Sub

    Sub loadchart()

        chtUsers.Series.Clear()
        chtUsers.Titles.Clear()
        chtUsers.Legends.Clear()
        chtUsers.Titles.Add("Users per role")

        With chtUsers.ChartAreas(0)
            .AxisX.MajorGrid.Enabled = False
        End With

        Dim s As New Series("Users")
        s.ChartType = SeriesChartType.Column
        s.IsValueShownAsLabel = True

        query = "Select Role, COUNT(*) as Total from USER_INFORMATION GROUP BY Role"
        cmd = New SqlClient.SqlCommand(query, sqlconn)
        dr = cmd.ExecuteReader
        While dr.Read
            s.Points.AddXY(dr("Role").ToString(), CInt(dr("Total")))
        End While
        dr.Close()
        cmd.Dispose()

        chtUsers.Series.Add(s)
    End Sub

    Sub filterRoles()
        filterRolesCBX.Items.Clear()
        With filterRolesCBX.Items
            .Add("Staff")
            .Add("Admin")
            .Add("All")
        End With
        filterRolesCBX.SelectedIndex = 0
    End Sub



    Sub AutoNumber()
        Try
            If sqlconn.State <> ConnectionState.Open Then sqlconn.Open()

            Dim result As Object = GetMaxNumber()

            If result Is Nothing OrElse IsDBNull(result) OrElse result.ToString() = "" Then
                CreateNewAutoNumber()
                result = GetMaxNumber()
            End If

            useridBox.Text = Convert.ToString(result)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Function GetMaxNumber() As Object
        Using cmd As New SqlCommand("SELECT MAX(NewNumber) FROM AutoNumber WHERE pfx = @pfx", sqlconn)
            cmd.Parameters.AddWithValue("@pfx", "EMP")
            Return cmd.ExecuteScalar()
        End Using
    End Function

    Sub CreateNewAutoNumber()
        Try
            If sqlconn.State <> ConnectionState.Open Then sqlconn.Open()
            Using cmd As New SqlCommand("SP_AutoNumber", sqlconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@pfx", "EMP")
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


    Sub viewimage()
        Dim img() As Byte
        query = "Select * from User_Information where UserID ='" & useridBox.Text & "'"
        cmd = New SqlClient.SqlCommand(query, sqlconn)
        dr = cmd.ExecuteReader

        While dr.Read
            If IsDBNull(dr("Userimage")) Then
                userPictureBox1.Image = Nothing
            Else
                img = dr("Userimage")
                Dim ms As New MemoryStream(img)
                userPictureBox1.Image = Image.FromStream(ms)
            End If
        End While
        dr.Close()
        cmd.Dispose()
    End Sub



    Sub adddata()
        Dim ms As New MemoryStream

        If userPictureBox1.Image IsNot Nothing Then
            userPictureBox1.Image.Save(ms, userPictureBox1.Image.RawFormat)
        End If


        query = "Insert into USER_INFORMATION (UserID,FirstName,MiddleName,LastName,Age,Role,Username,Password,Userimage)
            values (@UserID,@FirstName,@MiddleName,@LastName,@Age,@Role,@Username,@Password,@Userimage)"
        cmd = New SqlClient.SqlCommand(query, sqlconn)
        With cmd.Parameters
            .AddWithValue("@UserID", useridBox.Text)
            .AddWithValue("FirstName", firstnameBox.Text)
            .AddWithValue("@MiddleName", middlenameBox.Text)
            .AddWithValue("@LastName", lastnameBox.Text)
            .AddWithValue("@Age", ageBox.Text)
            .AddWithValue("@Role", roleComboBox.Text)
            .AddWithValue("@Username", usernameBox.Text)
            .AddWithValue("@Password", passwordBox.Text)

            If userPictureBox1.Image Is Nothing Then
                .Add("@Userimage", SqlDbType.Image).Value = DBNull.Value
            Else
                .Add("@Userimage", SqlDbType.Image).Value = ms.ToArray()
            End If



        End With
        cmd.ExecuteNonQuery()
        cmd.Dispose()


    End Sub

    Sub updatedata()
        Dim ms As New MemoryStream
        userPictureBox1.Image.Save(ms, userPictureBox1.Image.RawFormat)
        query = "Update USER_INFORMATION Set FirstName = @FirstName, MiddleName = @MiddleName, LastName = @Lastname, Age = @Age, Role = @Role,
                  Username = @Username, Password = @Password, Userimage = @Userimage Where UserID = '" & useridBox.Text & "' "
        cmd = New SqlClient.SqlCommand(query, sqlconn)
        With cmd.Parameters
            .AddWithValue("FirstName", firstnameBox.Text)
            .AddWithValue("@MiddleName", middlenameBox.Text)
            .AddWithValue("@LastName", lastnameBox.Text)
            .AddWithValue("@Age", ageBox.Text)
            .AddWithValue("@Role", roleComboBox.Text)
            .AddWithValue("@Username", usernameBox.Text)
            .AddWithValue("@Password", passwordBox.Text)
            .AddWithValue("@Userimage", ms.ToArray())
        End With
        cmd.ExecuteNonQuery()
        cmd.Dispose()
        AutoNumber()

    End Sub

    Sub deletedata(ByVal uid As String)
        query = "Delete from USER_INFORMATION Where UserID = @UserID"
        cmd = New SqlClient.SqlCommand(query, sqlconn)
        With cmd.Parameters
            .AddWithValue("UserID", uid.ToString)
        End With
        cmd.ExecuteNonQuery()
        cmd.Dispose()
    End Sub

    Sub readdata()
        usermanagementGrid.Rows.Clear()

        query = "Select * from USER_INFORMATION " &
            "WHERE (FirstName LIKE @s OR MiddleName LIKE @s OR LastName LIKE @s OR Username LIKE @s)"

        If filterRolesCBX.Text <> "" AndAlso filterRolesCBX.Text <> "All" Then
            query &= " AND Role = @role"
        End If

        query &= " ORDER BY UserID ASC"

        cmd = New SqlClient.SqlCommand(query, sqlconn)
        cmd.Parameters.AddWithValue("@s", "%" & txtSearch.Text.Trim() & "%")
        If filterRolesCBX.Text <> "" AndAlso filterRolesCBX.Text <> "All" Then
            cmd.Parameters.AddWithValue("@role", filterRolesCBX.Text)
        End If

        dr = cmd.ExecuteReader
        While dr.Read
            usermanagementGrid.Rows.Add(dr("UserId"), dr("FirstName"), dr("MiddleName"), dr("LastName"), dr("Age"), dr("Role"), dr("Username"), dr("Password"), dr("Userimage"), "EDIT", "DELETE")
        End While
        cmd.Dispose()
        dr.Close()

        loadchart()

    End Sub

    Sub Roles()
        roleComboBox.Items.Clear()
        With roleComboBox.Items
            .Add("Staff")
            .Add("Admin")
        End With
    End Sub

    Sub clear()
        userPictureBox1.Image = Nothing
        firstnameBox.Clear()
        middlenameBox.Clear()
        lastnameBox.Clear()
        ageBox.Clear()
        roleComboBox.Text = ""
        usernameBox.Clear()
        passwordBox.Clear()
        confirmpassBox.Clear()



    End Sub


    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles usermanagementGrid.CellContentClick
        If e.ColumnIndex = 9 Then
            Dim i As Integer = usermanagementGrid.CurrentRow.Index

            useridBox.Text = usermanagementGrid.Item(0, i).Value
            firstnameBox.Text = usermanagementGrid.Item(1, i).Value
            middlenameBox.Text = usermanagementGrid.Item(2, i).Value
            lastnameBox.Text = usermanagementGrid.Item(3, i).Value
            ageBox.Text = usermanagementGrid.Item(4, i).Value
            roleComboBox.Text = usermanagementGrid.Item(5, i).Value
            usernameBox.Text = usermanagementGrid.Item(6, i).Value
            viewImage()

            UpdateToolStripMenuItem.Visible = True
            AddToolStripMenuItem.Visible = False
            CancelToolStripMenuItem.Visible = True

        ElseIf e.ColumnIndex = 10 Then
            Dim confirm = MsgBox("Do you want to delete this good shi?", MsgBoxStyle.YesNo)
            If confirm = MsgBoxResult.Yes Then
                Dim i As Integer = usermanagementGrid.CurrentRow.Index
                deletedata(usermanagementGrid.Item(0, i).Value)
                readdata()
            End If

        End If
        rowheight()
    End Sub

    Private Sub AddToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddToolStripMenuItem.Click
        Dim existingname As Boolean = False
        Dim existingUsername As Boolean = False

        Dim hasCapital As Boolean = (passwordBox.Text <> passwordBox.Text.ToLower())
        Dim hasNumber As Boolean = False
        Dim HasSpecial As Boolean = False


        For Each Character As Char In passwordBox.Text
            If Not Char.IsLetterOrDigit(Character) Then
                HasSpecial = True

            End If
        Next
        For i As Integer = 1 To passwordBox.Text.Length
            If IsNumeric(Mid(passwordBox.Text, i, 1)) Then
                hasNumber = True
            End If
        Next

        query = "Select * from USER_INFORMATION"
        cmd = New SqlCommand(query, sqlconn)
        dr = cmd.ExecuteReader

        While dr.Read
            If dr("FirstName").ToString.Equals(firstnameBox.Text) And dr("MiddleName").ToString.Equals(middlenameBox.Text) And dr("LastName").ToString.Equals(lastnameBox.Text) Then
                existingname = True
            ElseIf dr("Username").ToString.Equals(usernameBox.Text) Then
                existingUsername = True

            End If
        End While
        dr.Close()
        cmd.Dispose()

        If existingname Then
            MsgBox("Name is already existing ! ! ! ")

        ElseIf existingUsername Then
            MsgBox("Username is already existing ! ! ! ")

        ElseIf firstnameBox.Text = "" Then
            MsgBox("First name cannot be Blank", MsgBoxStyle.Critical)
        ElseIf middlenameBox.Text = "" Then
            MsgBox("Middle name cannot be Blank", MsgBoxStyle.Critical)
        ElseIf lastnameBox.Text = "" Then
            MsgBox("last name cannot be Blank", MsgBoxStyle.Critical)
        ElseIf ageBox.Text = "" Then
            MsgBox("age cannot be Blank", MsgBoxStyle.Critical)
        ElseIf roleComboBox.Text = "" Then
            MsgBox("Role cannot be Blank", MsgBoxStyle.Critical)
        ElseIf usernameBox.Text = "" Then
            MsgBox("Please enter a username", MsgBoxStyle.Critical)
        ElseIf usernameBox.Text.Length < 6 Then
            MsgBox("Username should be atleast 6 Characters", MsgBoxStyle.Critical)

        ElseIf passwordBox.Text = "" Then
            MsgBox("Please enter a password", MsgBoxStyle.Critical)
        ElseIf passwordBox.Text.Length < 6 Then
            MsgBox("Password should be at least 6 Characters", MsgBoxStyle.Critical)
        ElseIf hasCapital = False Then
            MsgBox("Password must have at least one capital letter", MsgBoxStyle.Critical)
        ElseIf hasNumber = False Then
            MsgBox("Password must have at least one number", MsgBoxStyle.Critical)
        ElseIf HasSpecial = False Then
            MsgBox("Password must have at least one Special Character", MsgBoxStyle.Critical)



        ElseIf confirmpassBox.Text = "" Then
            MsgBox("Please enter a confirm password", MsgBoxStyle.Critical)
        ElseIf confirmpassBox.Text <> passwordBox.Text Then
            MsgBox("Password Does not Match", MsgBoxStyle.Critical)



        Else
            adddata()
            MsgBox("Data Added")
            readdata()
            clear()
            AutoNumber()
            CreateNewAutoNumber()


        End If

        UpdateToolStripMenuItem.Visible = False
        AddToolStripMenuItem.Visible = True

    End Sub
  
    Private Sub UpdateToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UpdateToolStripMenuItem.Click


        If useridBox.Text = "" Then
            MsgBox("Student ID cannot be Blank", MsgBoxStyle.Critical)
        ElseIf firstnameBox.Text = "" Then
            MsgBox("Student name cannot be Blank", MsgBoxStyle.Critical)
        ElseIf middlenameBox.Text = "" Then
            MsgBox("Student name cannot be Blank", MsgBoxStyle.Critical)
        ElseIf lastnameBox.Text = "" Then
            MsgBox("Student name cannot be Blank", MsgBoxStyle.Critical)
        ElseIf ageBox.Text = "" Then
            MsgBox("Student name cannot be Blank", MsgBoxStyle.Critical)
        ElseIf roleComboBox.Text = "" Then
            MsgBox("Student name cannot be Blank", MsgBoxStyle.Critical)
        ElseIf passwordBox.Text = "" Then
            MsgBox("Password cannot be Blank", MsgBoxStyle.Critical)
        ElseIf confirmpassBox.Text <> passwordBox.Text Then
            MsgBox("Password NOT MATCH ! ! !)", MsgBoxStyle.Critical)
        ElseIf usernameBox.Text.Length < 6 Then
            MsgBox("Username should be atleast 6 Characters", MsgBoxStyle.Critical)
        ElseIf passwordBox.Text.Length < 6 Then
            MsgBox("Password should be atleast 6 Characters", MsgBoxStyle.Critical)

        Else
            updatedata()
            MsgBox("Data UP DIT ")
            readdata()
            clear()
            AutoNumber()

        End If

        UpdateToolStripMenuItem.Visible = False
        AddToolStripMenuItem.Visible = True
    End Sub

    Private Sub ClearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearToolStripMenuItem.Click
        clear()
    End Sub


    Private Sub ageBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles ageBox.KeyPress
        If Asc(e.KeyChar) <> 8 Then
            If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
                e.Handled = True
            End If
        End If
    End Sub


    Private Sub firstnameBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles firstnameBox.KeyPress
        If Not Char.IsControl(e.KeyChar) And Not Char.IsLetter(e.KeyChar) And e.KeyChar <> " "c Then
            e.Handled = True
        End If
    End Sub

    Private Sub middlenameBox_TextChanged(sender As Object, e As EventArgs) Handles middlenameBox.TextChanged

    End Sub

    Private Sub middlenameBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles middlenameBox.KeyPress
        If Not Char.IsControl(e.KeyChar) And Not Char.IsLetter(e.KeyChar) And e.KeyChar <> " "c Then
            e.Handled = True
        End If
    End Sub


    Private Sub lastnameBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles lastnameBox.KeyPress
        If Not Char.IsControl(e.KeyChar) And Not Char.IsLetter(e.KeyChar) And e.KeyChar <> " "c Then
            e.Handled = True
        End If
    End Sub

    Private Sub passwordBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles passwordBox.KeyPress
    End Sub

    Private Sub passwordBox_TextChanged(sender As Object, e As EventArgs) Handles passwordBox.TextChanged

    End Sub

    Private Sub firstnameBox_TextChanged(sender As Object, e As EventArgs) Handles firstnameBox.TextChanged

    End Sub

    Private Sub confirmpassBox_TextChanged(sender As Object, e As EventArgs) Handles confirmpassBox.TextChanged

    End Sub


    Private Sub date_timelbl_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub userPictureBox1_Click(sender As Object, e As EventArgs) Handles userPictureBox1.Click

        OpenFileDialog1.FileName = ""
        OpenFileDialog1.Filter = "Image Files (*.jpg,*.png)|*.jpg;*.png"

        If OpenFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            userPictureBox1.Image = Image.FromFile(OpenFileDialog1.FileName)
        End If

    End Sub

    Private Sub CancelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CancelToolStripMenuItem.Click
        firstnameBox.Clear()
        middlenameBox.Clear()
        lastnameBox.Clear()
        ageBox.Clear()
        roleComboBox.SelectedIndex = -1
        usernameBox.Clear()
        passwordBox.Clear()
        confirmpassBox.Clear()
        userPictureBox1.Image = Nothing

        useridBox.ReadOnly = False
        useridBox.Clear()
        AutoNumber()
        useridBox.ReadOnly = True
        MsgBox("UserID after AutoNumber: " & useridBox.Text)
        useridBox.ReadOnly = True

        AddToolStripMenuItem.Visible = True
        UpdateToolStripMenuItem.Visible = False
        CancelToolStripMenuItem.Visible = False
    End Sub


    Private Sub chtUsers_Click(sender As Object, e As EventArgs) Handles chtUsers.Click

    End Sub

    Private Sub cboFilterRole_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub filterRolesCBX_SelectedIndexChanged(sender As Object, e As EventArgs) Handles filterRolesCBX.SelectedIndexChanged
        readdata()
    End Sub




End Class