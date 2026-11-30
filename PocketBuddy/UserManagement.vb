Imports System.Data.SqlClient
Imports System.Diagnostics.Eventing.Reader
Imports System.IO
Imports System.Drawing
Imports System.Windows.Forms.DataVisualization.Charting
Public Class Form1

    Dim showarchive As Boolean = False


    Private Sub UserMangement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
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
        Status()

        chtUsers.Visible = False
        chtUsers.Size = New Size(175, 150)
        chtUsers.Location = New Point(11, 740)
    End Sub


    Sub Status()
        StatusCBX.Items.Clear()
        With StatusCBX.Items
            .Add("Active")
            .Add("Inactive")
        End With
        StatusCBX.SelectedIndex = 0
    End Sub


    Sub deactivatedata(ByVal id As String)
        query = "UPDATE USER_INFORMATION SET Status = 0 WHERE UserID = @UserID"
        cmd = New SqlClient.SqlCommand(query, sqlconn)

        With cmd.Parameters
            .AddWithValue("@UserID", id)
        End With

        cmd.ExecuteNonQuery()
        cmd.Dispose()
    End Sub

    Sub activatedata(ByVal id As String)
        query = "UPDATE USER_INFORMATION SET Status = 1 WHERE UserID = @UserID"
        cmd = New SqlClient.SqlCommand(query, sqlconn)
        With cmd.Parameters
            .AddWithValue("@UserID", id)
        End With
        cmd.ExecuteNonQuery()
        cmd.Dispose()
    End Sub


    Sub StyleForm()


        'AI LANG TO PRE 

        Dim dark As Color = Color.FromArgb(31, 41, 55)

        ' Top bar
        MenuStrip1.BackColor = dark
        For Each item As ToolStripMenuItem In MenuStrip1.Items
            item.ForeColor = Color.White
        Next

        ' Left panel
        Panel1.Width = 260
        Panel1.BackColor = Color.White
        userPictureBox1.Size = New Size(130, 130)
        userPictureBox1.Location = New Point(65, 40)
        userPictureBox1.SizeMode = PictureBoxSizeMode.Zoom

        Dim labels() As Label = {Label1, Label2, Label3, Label4, Label5, Label6, Label7, Label8, confirmpasswordtxt}
        Dim boxes() As Control = {useridBox, firstnameBox, middlenameBox, lastnameBox, ageBox, roleComboBox, usernameBox, passwordBox, confirmpassBox}
        For i As Integer = 0 To 8
            labels(i).Location = New Point(20, 182 + i * 55)
            boxes(i).Location = New Point(20, 203 + i * 55)
            boxes(i).Width = 220
        Next

        ' Chart
        chtUsers.Location = New Point(10, 685)
        chtUsers.Size = New Size(240, 200)

        ' Grid
        With usermanagementGrid
            .BackgroundColor = Color.White
            .BorderStyle = BorderStyle.None
            .RowHeadersVisible = False
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.BackColor = dark
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            CType(.Columns("Column10"), DataGridViewImageColumn).ImageLayout = DataGridViewImageCellLayout.Zoom
        End With


        StyleButton("Column9", Color.FromArgb(37, 99, 235))   ' Edit
        StyleButton("Delete", Color.FromArgb(220, 38, 38))    ' Delete
    End Sub


    'AI LANG DIN 
    Sub StyleButton(colName As String, c As Color)
        With CType(usermanagementGrid.Columns(colName), DataGridViewButtonColumn)
            .FlatStyle = FlatStyle.Flat
            .DefaultCellStyle.BackColor = c
            .DefaultCellStyle.ForeColor = Color.White
            .DefaultCellStyle.SelectionBackColor = c
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With
    End Sub

    Sub rowheight()
        For i = 0 To usermanagementGrid.Rows.Count - 1
            usermanagementGrid.Rows(i).Height = 64
        Next
    End Sub

    Sub loadchart()

        'AI may binago lang sa baba para idugtong sa style

        chtUsers.Series.Clear()
        chtUsers.Titles.Clear()
        chtUsers.Legends.Clear()
        chtUsers.Titles.Add("Users per role")

        Dim s As New Series("Users")
        Dim maxCount As Integer = 1
        s.ChartType = SeriesChartType.Column
        s.IsValueShownAsLabel = True
        s.Color = Theme.ChartTeal
        s("PointWidth") = "0.5"

        query = "Select Role, COUNT(*) as Total from USER_INFORMATION GROUP BY Role"
        cmd = New SqlClient.SqlCommand(query, sqlconn)
        dr = cmd.ExecuteReader
        While dr.Read
            s.Points.AddXY(dr("Role").ToString(), CInt(dr("Total")))
            If CInt(dr("Total")) > maxCount Then maxCount = CInt(dr("Total"))
        End While
        dr.Close()
        cmd.Dispose()

        chtUsers.Series.Add(s)

        With chtUsers.ChartAreas(0)
            .AxisY.MajorGrid.Enabled = False
            .AxisX.MajorGrid.Enabled = False
            .AxisY.Minimum = 0
            .AxisY.Maximum = maxCount + 1
            .AxisY.Interval = 1
        End With

        With chtUsers.Series(0)
            .LabelForeColor = Color.Black
            .Font = New Font("Segoe UI", 9, FontStyle.Bold)
            .SmartLabelStyle.Enabled = True
        End With

    End Sub

    Sub filterRoles()
        filterRolesCBX.Items.Clear()
        With filterRolesCBX.Items
            .Add("All")
            .Add("Staff")
            .Add("Admin")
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


        query = "Insert into USER_INFORMATION (UserID,FirstName,MiddleName,LastName,Age,Role,Username,Password,STATUS,Userimage)
            values (@UserID,@FirstName,@MiddleName,@LastName,@Age,@Role,@Username,@Password,@Status,@Userimage)"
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

            If StatusCBX.Text = "Active" Then
                .AddWithValue("@Status", 1)
            Else
                .AddWithValue("@Status", 0)
            End If

        End With

        cmd.ExecuteNonQuery()
        cmd.Dispose()

        readdata()
    End Sub
    Sub updatedata()

        Dim ms As New MemoryStream

        If userPictureBox1.Image IsNot Nothing Then
            userPictureBox1.Image.Save(ms, userPictureBox1.Image.RawFormat)
        End If

        query = "UPDATE USER_INFORMATION SET " & "FirstName = @FirstName, " & "MiddleName = @MiddleName," & "LastName = @LastName," & "Age = @Age, " & "Role = @Role," & "Username = @Username," & "Password = @Password," & "STATUS = @Status," & "Userimage = @Userimage " & "WHERE UserID = @UserID"

        cmd = New SqlClient.SqlCommand(query, sqlconn)

        With cmd.Parameters
            .AddWithValue("@UserID", useridBox.Text)
            .AddWithValue("@FirstName", firstnameBox.Text)
            .AddWithValue("@MiddleName", middlenameBox.Text)
            .AddWithValue("@LastName", lastnameBox.Text)
            .AddWithValue("@Age", ageBox.Text)
            .AddWithValue("@Role", roleComboBox.Text)
            .AddWithValue("@Username", usernameBox.Text)
            .AddWithValue("@Password", passwordBox.Text)

            If StatusCBX.Text = "Active" Then
                .AddWithValue("@Status", True)
            Else
                .AddWithValue("@Status", False)
            End If

            If userPictureBox1.Image Is Nothing Then
                .Add("@Userimage", SqlDbType.Image).Value = DBNull.Value
            Else
                .Add("@Userimage", SqlDbType.Image).Value = ms.ToArray()
            End If
        End With
        cmd.ExecuteNonQuery()
        cmd.Dispose()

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


        query = "Select * from USER_INFORMATION " & "WHERE (FirstName LIKE @s OR MiddleName LIKE @s OR LastName LIKE @s OR Username LIKE @s)"
        query &= " AND ISNULL(STATUS, 1) = " & If(showarchive, 0, 1) 'archive to pre

        If filterRolesCBX.Text <> "" AndAlso filterRolesCBX.Text <> "All" Then
            query &= " AND Role = @role"
        End If
        query &= " ORDER BY UserID ASC"

        cmd = New SqlClient.SqlCommand(query, sqlconn)

        If filterRolesCBX.Text <> "" AndAlso filterRolesCBX.Text <> "All" Then
            cmd.Parameters.AddWithValue("@role", filterRolesCBX.Text)
        End If


        cmd.Parameters.AddWithValue("@s", "%" & txtSearch.Text.Trim() & "%")
        dr = cmd.ExecuteReader
        While dr.Read
            usermanagementGrid.Rows.Add(dr("UserId"), dr("FirstName"), dr("MiddleName"), dr("LastName"), dr("Age"), dr("Role"), dr("Username"), dr("Password"), If(IsDBNull(dr("STATUS")), "Active", If(Convert.ToBoolean(dr("STATUS")), "Active", "DeActive")), dr("Userimage"), "EDIT", If(showarchive, "RESTORE", "ARCHIVE"))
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
        If e.ColumnIndex = 10 Then
            Dim i As Integer = usermanagementGrid.CurrentRow.Index

            useridBox.Text = usermanagementGrid.Item(0, i).Value
            firstnameBox.Text = usermanagementGrid.Item(1, i).Value
            middlenameBox.Text = usermanagementGrid.Item(2, i).Value
            lastnameBox.Text = usermanagementGrid.Item(3, i).Value
            ageBox.Text = usermanagementGrid.Item(4, i).Value
            roleComboBox.Text = usermanagementGrid.Item(5, i).Value
            usernameBox.Text = usermanagementGrid.Item(6, i).Value
            StatusCBX.Text = usermanagementGrid.Item(8, i).Value


            readdata()

            viewimage()

            UpdateToolStripMenuItem.Visible = True
            AddToolStripMenuItem.Visible = False
            CancelToolStripMenuItem.Visible = True

        ElseIf e.ColumnIndex = 11 Then
            Dim i As Integer = usermanagementGrid.CurrentRow.Index
            If showArchive Then
                If MsgBox("Do you want to restore this user?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    activatedata(usermanagementGrid.Item(0, i).Value)
                    readdata()
                End If
            Else
                If MsgBox("Do you want to archive this user?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    deactivatedata(usermanagementGrid.Item(0, i).Value)
                    readdata()
                End If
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
            CreateNewAutoNumber()
            AutoNumber()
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


    Private Sub chtUsers_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub cboFilterRole_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub filterRolesCBX_SelectedIndexChanged(sender As Object, e As EventArgs) Handles filterRolesCBX.SelectedIndexChanged
        readdata()
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub MenuStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles MenuStrip1.ItemClicked

    End Sub

    Private Sub archiveBTN_Click(sender As Object, e As EventArgs) Handles archiveBTN.Click
        showarchive = Not showarchive
        archiveBTN.Text = If(showarchive, "View Active Users", "View Archive Users")
        readdata()
        rowheight()
    End Sub

    Private Sub searchBtn_Click(sender As Object, e As EventArgs) Handles searchBtn.Click
        readdata()
    End Sub
End Class