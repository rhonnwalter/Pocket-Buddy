Imports System.Windows.Forms.DataVisualization.Charting
Public Class Dashboard
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub


    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub usermanagementBTN_Click_1(sender As Object, e As EventArgs) Handles usermanagementBTN.Click
        Display.Controls.Clear()
        Form1.TopLevel = False
        Form1.FormBorderStyle = FormBorderStyle.None
        Form1.Dock = DockStyle.Fill
        Display.Controls.Add(Form1)
        Form1.Show()
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    End Sub

    Private Sub recordStocksBTN_Click(sender As Object, e As EventArgs) Handles recordStocksBTN.Click

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

    End Sub



    Private Sub Role_Click(sender As Object, e As EventArgs) Handles Role.Click

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        datetodayLbl.Text = DateTime.Now.ToString("MM/dd/yyyy")
        timeLbl.Text = DateTime.Now.ToString("hh:mm:ss tt")

    End Sub

    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()


    End Sub



    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click

    End Sub

    Private Sub nameLBL_Click(sender As Object, e As EventArgs) Handles nameLBL.Click

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs)

    End Sub


End Class