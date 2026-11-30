Public Class PinForm
    Private Const CorrectPin As String = "1234"
    Private attempts As Integer = 0

    ' Only allow digits
    Private Sub txtPin_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPin.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then e.Handled = True
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        If txtPin.Text = CorrectPin Then
            Me.DialogResult = DialogResult.OK          ' correct: close with OK

        ElseIf txtPin.Text = "" Then
            MessageBox.Show("Please enter a PIN.")
            txtPin.Focus()
        Else
            attempts += 1
            If attempts >= 3 Then
                MessageBox.Show("Too many wrong attempts.")
                Me.DialogResult = DialogResult.Cancel  ' 3 fails: close with Cancel
            Else
                lblInfo.Text = "Wrong PIN. " & (3 - attempts) & " attempt(s) left."
                txtPin.Clear()
                txtPin.Focus()
            End If
        End If
    End Sub

    Private Sub PinForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub brandEyebrow_Click(sender As Object, e As EventArgs) Handles brandEyebrow.Click

    End Sub

    Private Sub brandPanel_Paint(sender As Object, e As PaintEventArgs) Handles brandPanel.Paint

    End Sub

    Private Sub brandSubtitle_Click(sender As Object, e As EventArgs) Handles brandSubtitle.Click

    End Sub
End Class