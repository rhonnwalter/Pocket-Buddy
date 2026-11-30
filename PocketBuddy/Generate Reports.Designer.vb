<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Generate_Reports
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.reportGrid = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.generatebtn = New System.Windows.Forms.Button()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PrintBtn = New System.Windows.Forms.Button()
        Me.cboPeriod = New System.Windows.Forms.ComboBox()
        CType(Me.reportGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'reportGrid
        '
        Me.reportGrid.BackgroundColor = System.Drawing.Color.Silver
        Me.reportGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.reportGrid.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4, Me.Column5, Me.Column6, Me.Column7, Me.Column8})
        Me.reportGrid.Location = New System.Drawing.Point(253, 12)
        Me.reportGrid.Name = "reportGrid"
        Me.reportGrid.RowHeadersWidth = 51
        Me.reportGrid.Size = New System.Drawing.Size(841, 471)
        Me.reportGrid.TabIndex = 0
        '
        'Column1
        '
        Me.Column1.HeaderText = "Item ID"
        Me.Column1.MinimumWidth = 6
        Me.Column1.Name = "Column1"
        Me.Column1.Width = 125
        '
        'Column2
        '
        Me.Column2.HeaderText = "Item name"
        Me.Column2.MinimumWidth = 6
        Me.Column2.Name = "Column2"
        Me.Column2.Width = 125
        '
        'Column3
        '
        Me.Column3.HeaderText = "Category"
        Me.Column3.MinimumWidth = 6
        Me.Column3.Name = "Column3"
        Me.Column3.Width = 125
        '
        'Column4
        '
        Me.Column4.HeaderText = "Movement Type"
        Me.Column4.MinimumWidth = 6
        Me.Column4.Name = "Column4"
        Me.Column4.Width = 125
        '
        'Column5
        '
        Me.Column5.HeaderText = "Quantity"
        Me.Column5.MinimumWidth = 6
        Me.Column5.Name = "Column5"
        Me.Column5.Width = 125
        '
        'Column6
        '
        Me.Column6.HeaderText = "Date"
        Me.Column6.MinimumWidth = 6
        Me.Column6.Name = "Column6"
        Me.Column6.Width = 125
        '
        'Column7
        '
        Me.Column7.HeaderText = "User ID"
        Me.Column7.MinimumWidth = 6
        Me.Column7.Name = "Column7"
        Me.Column7.Width = 125
        '
        'Column8
        '
        Me.Column8.HeaderText = "Remarks"
        Me.Column8.MinimumWidth = 6
        Me.Column8.Name = "Column8"
        Me.Column8.Width = 125
        '
        'generatebtn
        '
        Me.generatebtn.Location = New System.Drawing.Point(1, 3)
        Me.generatebtn.Name = "generatebtn"
        Me.generatebtn.Size = New System.Drawing.Size(221, 123)
        Me.generatebtn.TabIndex = 1
        Me.generatebtn.Text = "Generate Report"
        Me.generatebtn.UseVisualStyleBackColor = True
        '
        'PrintDocument1
        '
        '
        'PrintBtn
        '
        Me.PrintBtn.Location = New System.Drawing.Point(49, 176)
        Me.PrintBtn.Margin = New System.Windows.Forms.Padding(2)
        Me.PrintBtn.Name = "PrintBtn"
        Me.PrintBtn.Size = New System.Drawing.Size(56, 19)
        Me.PrintBtn.TabIndex = 2
        Me.PrintBtn.Text = "Print "
        Me.PrintBtn.UseVisualStyleBackColor = True
        '
        'cboPeriod
        '
        Me.cboPeriod.FormattingEnabled = True
        Me.cboPeriod.Items.AddRange(New Object() {"Daily", "Weekly", "Monthly", "Yearly"})
        Me.cboPeriod.Location = New System.Drawing.Point(33, 238)
        Me.cboPeriod.Margin = New System.Windows.Forms.Padding(2)
        Me.cboPeriod.Name = "cboPeriod"
        Me.cboPeriod.Size = New System.Drawing.Size(92, 21)
        Me.cboPeriod.TabIndex = 3
        '
        'Generate_Reports
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Silver
        Me.ClientSize = New System.Drawing.Size(1096, 483)
        Me.Controls.Add(Me.cboPeriod)
        Me.Controls.Add(Me.PrintBtn)
        Me.Controls.Add(Me.generatebtn)
        Me.Controls.Add(Me.reportGrid)
        Me.Name = "Generate_Reports"
        Me.Text = "Generate_Reports"
        CType(Me.reportGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents reportGrid As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewTextBoxColumn
    Friend WithEvents Column8 As DataGridViewTextBoxColumn
    Friend WithEvents generatebtn As Button
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintBtn As Button
    Friend WithEvents cboPeriod As ComboBox
End Class
