Public Class Dashboard
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub usermanagementBTN_Click(sender As Object, e As EventArgs) Handles usermanagementBTN.Click
        Display.Controls.Clear()
        Form1.TopLevel = False
        Form1.FormBorderStyle = FormBorderStyle.None
        Form1.Dock = DockStyle.Fill
        Display.Controls.Add(Form1)
        Form1.Show()

    End Sub
End Class