<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Role = New System.Windows.Forms.Label()
        Me.nameLBL = New System.Windows.Forms.Label()
        Me.Display = New System.Windows.Forms.Panel()
        Me.usermanagementBTN = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(21, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(50, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Name: "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(21, 52)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(42, 16)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Role: "
        '
        'Role
        '
        Me.Role.AutoSize = True
        Me.Role.Location = New System.Drawing.Point(100, 52)
        Me.Role.Name = "Role"
        Me.Role.Size = New System.Drawing.Size(45, 16)
        Me.Role.TabIndex = 2
        Me.Role.Text = "Admin"
        '
        'nameLBL
        '
        Me.nameLBL.AutoSize = True
        Me.nameLBL.Location = New System.Drawing.Point(100, 9)
        Me.nameLBL.Name = "nameLBL"
        Me.nameLBL.Size = New System.Drawing.Size(53, 16)
        Me.nameLBL.TabIndex = 3
        Me.nameLBL.Text = "Charles"
        '
        'Display
        '
        Me.Display.BackColor = System.Drawing.SystemColors.AppWorkspace
        Me.Display.Dock = System.Windows.Forms.DockStyle.Right
        Me.Display.Location = New System.Drawing.Point(424, 0)
        Me.Display.Name = "Display"
        Me.Display.Size = New System.Drawing.Size(1500, 1055)
        Me.Display.TabIndex = 4
        '
        'usermanagementBTN
        '
        Me.usermanagementBTN.Location = New System.Drawing.Point(36, 143)
        Me.usermanagementBTN.Name = "usermanagementBTN"
        Me.usermanagementBTN.Size = New System.Drawing.Size(271, 119)
        Me.usermanagementBTN.TabIndex = 5
        Me.usermanagementBTN.Text = "User Management"
        Me.usermanagementBTN.UseVisualStyleBackColor = True
        '
        'Dashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1924, 1055)
        Me.Controls.Add(Me.usermanagementBTN)
        Me.Controls.Add(Me.Display)
        Me.Controls.Add(Me.nameLBL)
        Me.Controls.Add(Me.Role)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Dashboard"
        Me.Text = "Dashboard"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Role As Label
    Friend WithEvents nameLBL As Label
    Friend WithEvents Display As Panel
    Friend WithEvents usermanagementBTN As Button
End Class
