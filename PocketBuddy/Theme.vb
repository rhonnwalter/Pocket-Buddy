Imports System.Drawing
Imports System.Windows.Forms
Imports Charting = System.Windows.Forms.DataVisualization.Charting

' Soft, low-glare colour theme shared by the whole Dashboard window:
'   * the dark-teal sidebar on the left
'   * the light mint content area on the right
' Every text/background pair below is at least WCAG AA (4.5:1) contrast, most are AAA (7:1+),
' while staying away from pure white / pure black to reduce eye strain.
' Colours only - login, PinForm and the database are not touched.
Module Theme
    ' ---------- Content area (right side) ----------
    Public ReadOnly PageBack As Color = Color.FromArgb(236, 241, 240)
    Public ReadOnly PanelBack As Color = Color.FromArgb(222, 232, 229)
    Public ReadOnly CardBack As Color = Color.FromArgb(250, 252, 251)
    Public ReadOnly TextDark As Color = Color.FromArgb(31, 45, 43)
    Public ReadOnly TextMuted As Color = Color.FromArgb(70, 89, 85)
    Public ReadOnly Accent As Color = Color.FromArgb(20, 94, 81)
    Public ReadOnly AccentHover As Color = Color.FromArgb(28, 120, 103)
    Public ReadOnly AccentDark As Color = Color.FromArgb(20, 59, 55)
    Public ReadOnly RowAlt As Color = Color.FromArgb(243, 248, 246)
    Public ReadOnly RowSelect As Color = Color.FromArgb(200, 226, 219)
    Public ReadOnly GridLine As Color = Color.FromArgb(214, 224, 221)

    ' ---------- Sidebar (left side) ----------
    Public ReadOnly SideBack As Color = Color.FromArgb(20, 59, 55)       ' panel background
    Public ReadOnly SideItem As Color = Color.FromArgb(31, 78, 72)       ' resting menu button
    Public ReadOnly SideHover As Color = Color.FromArgb(44, 102, 93)     ' mouse over
    Public ReadOnly SideActive As Color = Color.FromArgb(214, 235, 228)  ' selected menu button
    Public ReadOnly SideActiveText As Color = Color.FromArgb(14, 48, 44)
    Public ReadOnly SideText As Color = Color.FromArgb(238, 245, 242)    ' main text (soft white)
    Public ReadOnly SideCaption As Color = Color.FromArgb(178, 214, 205) ' "Name :", "Role :" ...
    Public ReadOnly SideGold As Color = Color.FromArgb(242, 207, 122)    ' highlighted values
    Public ReadOnly Danger As Color = Color.FromArgb(168, 58, 52)        ' log out
    Public ReadOnly DangerHover As Color = Color.FromArgb(140, 46, 42)

    ' ---------- Chart colours (all readable with white labels) ----------
    Public ReadOnly ChartDeep As Color = Color.FromArgb(20, 59, 55)
    Public ReadOnly ChartTeal As Color = Color.FromArgb(31, 122, 104)
    Public ReadOnly ChartAmber As Color = Color.FromArgb(150, 96, 8)
    Public ReadOnly ChartSlate As Color = Color.FromArgb(84, 104, 112)

    Private ReadOnly MenuFont As New Font("Segoe UI", 10.0F, FontStyle.Bold)

    Public Sub ApplyTheme(root As Control)
        Dim f As Form = TryCast(root, Form)
        If f IsNot Nothing Then
            f.BackColor = PageBack
            f.ForeColor = TextDark
        End If
        For Each c As Control In root.Controls
            StyleControl(c)
        Next
    End Sub

    Private Sub StyleControl(c As Control)
        If TypeOf c Is DataGridView Then
            StyleGrid(DirectCast(c, DataGridView))
        ElseIf TypeOf c Is Charting.Chart Then
            StyleChart(DirectCast(c, Charting.Chart))
        ElseIf TypeOf c Is MenuStrip Then
            Dim m As MenuStrip = DirectCast(c, MenuStrip)
            m.Renderer = New ToolStripProfessionalRenderer(New ThemeColorTable())
            m.BackColor = PanelBack
            For Each it As ToolStripItem In m.Items
                StyleMenuItem(it)
            Next
        ElseIf TypeOf c Is TabControl Then
            For Each tp As TabPage In DirectCast(c, TabControl).TabPages
                tp.BackColor = PageBack
                For Each ch As Control In tp.Controls
                    StyleControl(ch)
                Next
            Next
        ElseIf TypeOf c Is Button Then
            ' keep the existing coloured action buttons (Receive / Sell)
            Dim b As Button = DirectCast(c, Button)
            If b.BackColor = SystemColors.Control OrElse b.UseVisualStyleBackColor Then
                b.FlatStyle = FlatStyle.Flat
                b.FlatAppearance.BorderSize = 0
                b.FlatAppearance.MouseOverBackColor = AccentHover
                b.FlatAppearance.MouseDownBackColor = AccentDark
                b.BackColor = Accent
                b.ForeColor = Color.White
                b.UseVisualStyleBackColor = False
                b.Cursor = Cursors.Hand
            End If
        ElseIf TypeOf c Is Label Then
            c.BackColor = Color.Transparent
            If c.ForeColor = Color.Black OrElse c.ForeColor = SystemColors.ControlText OrElse c.ForeColor = SystemColors.Desktop Then
                c.ForeColor = TextDark
            ElseIf c.ForeColor = Color.DimGray OrElse c.ForeColor = Color.Gray OrElse c.ForeColor = Color.Silver OrElse c.ForeColor = Color.DarkGray Then
                ' grey captions are hard to read on the mint background - use the readable muted teal instead
                c.ForeColor = TextMuted
            End If
        ElseIf TypeOf c Is CheckBox OrElse TypeOf c Is RadioButton OrElse TypeOf c Is GroupBox Then
            c.ForeColor = TextDark
        ElseIf TypeOf c Is TextBox OrElse TypeOf c Is ComboBox OrElse TypeOf c Is NumericUpDown Then
            c.BackColor = Color.White
            c.ForeColor = TextDark
        ElseIf TypeOf c Is PictureBox Then
            ' leave images alone
        ElseIf TypeOf c Is Panel OrElse TypeOf c Is TableLayoutPanel OrElse TypeOf c Is FlowLayoutPanel Then
            If c.BackColor = Color.White Then
                c.BackColor = CardBack
            Else
                c.BackColor = PanelBack
            End If
        End If

        If Not (TypeOf c Is TabControl OrElse TypeOf c Is DataGridView) Then
            For Each ch As Control In c.Controls
                StyleControl(ch)
            Next
        End If
    End Sub

    Private Sub StyleMenuItem(it As ToolStripItem)
        it.BackColor = PanelBack
        it.ForeColor = AccentDark
        it.Font = MenuFont
        Dim mi As ToolStripMenuItem = TryCast(it, ToolStripMenuItem)
        If mi IsNot Nothing Then
            For Each sub1 As ToolStripItem In mi.DropDownItems
                StyleMenuItem(sub1)
            Next
        End If
    End Sub

    Public Sub StyleGrid(g As DataGridView)
        g.BackgroundColor = PageBack
        g.BorderStyle = BorderStyle.None
        g.GridColor = GridLine
        g.EnableHeadersVisualStyles = False
        g.ColumnHeadersDefaultCellStyle.BackColor = AccentDark
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = AccentDark
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White
        g.DefaultCellStyle.BackColor = CardBack
        g.DefaultCellStyle.ForeColor = TextDark
        g.DefaultCellStyle.SelectionBackColor = RowSelect
        g.DefaultCellStyle.SelectionForeColor = TextDark
        g.AlternatingRowsDefaultCellStyle.BackColor = RowAlt
        g.AlternatingRowsDefaultCellStyle.ForeColor = TextDark
        g.AlternatingRowsDefaultCellStyle.SelectionBackColor = RowSelect
        g.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextDark
    End Sub

    Public Sub StyleChart(ch As Charting.Chart)
        ch.BackColor = CardBack
        ch.ForeColor = TextDark
        ch.BorderlineColor = GridLine
        For Each ca As Charting.ChartArea In ch.ChartAreas
            ca.BackColor = Color.Transparent
            ca.AxisX.LabelStyle.ForeColor = TextDark
            ca.AxisY.LabelStyle.ForeColor = TextDark
            ca.AxisX.LineColor = TextMuted
            ca.AxisY.LineColor = TextMuted
            ca.AxisX.MajorGrid.LineColor = GridLine
            ca.AxisY.MajorGrid.LineColor = GridLine
        Next
        For Each t As Charting.Title In ch.Titles
            t.ForeColor = TextDark
        Next
        For Each lg As Charting.Legend In ch.Legends
            lg.BackColor = Color.Transparent
            lg.ForeColor = TextDark
        Next
    End Sub
End Module

' Menu-bar hover / pressed colours, so the menus use the same teal family
' instead of the default blue-orange Windows highlight.
Friend Class ThemeColorTable
    Inherits ProfessionalColorTable

    Public Overrides ReadOnly Property MenuItemSelected As Color
        Get
            Return Theme.RowSelect
        End Get
    End Property
    Public Overrides ReadOnly Property MenuItemBorder As Color
        Get
            Return Theme.Accent
        End Get
    End Property
    Public Overrides ReadOnly Property MenuItemSelectedGradientBegin As Color
        Get
            Return Theme.RowSelect
        End Get
    End Property
    Public Overrides ReadOnly Property MenuItemSelectedGradientEnd As Color
        Get
            Return Theme.RowSelect
        End Get
    End Property
    Public Overrides ReadOnly Property MenuItemPressedGradientBegin As Color
        Get
            Return Theme.RowSelect
        End Get
    End Property
    Public Overrides ReadOnly Property MenuItemPressedGradientMiddle As Color
        Get
            Return Theme.RowSelect
        End Get
    End Property
    Public Overrides ReadOnly Property MenuItemPressedGradientEnd As Color
        Get
            Return Theme.RowSelect
        End Get
    End Property
    Public Overrides ReadOnly Property MenuStripGradientBegin As Color
        Get
            Return Theme.PanelBack
        End Get
    End Property
    Public Overrides ReadOnly Property MenuStripGradientEnd As Color
        Get
            Return Theme.PanelBack
        End Get
    End Property
    Public Overrides ReadOnly Property ToolStripDropDownBackground As Color
        Get
            Return Theme.CardBack
        End Get
    End Property
    Public Overrides ReadOnly Property ImageMarginGradientBegin As Color
        Get
            Return Theme.CardBack
        End Get
    End Property
    Public Overrides ReadOnly Property ImageMarginGradientMiddle As Color
        Get
            Return Theme.CardBack
        End Get
    End Property
    Public Overrides ReadOnly Property ImageMarginGradientEnd As Color
        Get
            Return Theme.CardBack
        End Get
    End Property
    Public Overrides ReadOnly Property MenuBorder As Color
        Get
            Return Theme.GridLine
        End Get
    End Property
End Class
