<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBlankAudit
    Inherits DevComponents.DotNetBar.Metro.MetroForm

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
        Me.components = New System.ComponentModel.Container()
        Me.StyleManager1 = New DevComponents.DotNetBar.StyleManager(Me.components)
        Me.PanelEx1 = New DevComponents.DotNetBar.PanelEx()
        Me.LabelX8 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX7 = New DevComponents.DotNetBar.LabelX()
        Me.cmbSupplierType = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.ComboItem3 = New DevComponents.Editors.ComboItem()
        Me.ComboItem4 = New DevComponents.Editors.ComboItem()
        Me.cmbAuditType = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.ComboItem1 = New DevComponents.Editors.ComboItem()
        Me.ComboItem2 = New DevComponents.Editors.ComboItem()
        Me.dtEvalDate = New DevComponents.Editors.DateTimeAdv.DateTimeInput()
        Me.txtPerformedBy = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX6 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX5 = New DevComponents.DotNetBar.LabelX()
        Me.txtPhone = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX4 = New DevComponents.DotNetBar.LabelX()
        Me.txtContact = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX3 = New DevComponents.DotNetBar.LabelX()
        Me.txtLocation = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX2 = New DevComponents.DotNetBar.LabelX()
        Me.txtVendor = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        Me.btnCancel = New DevComponents.DotNetBar.ButtonX()
        Me.btnOK = New DevComponents.DotNetBar.ButtonX()
        Me.PanelEx1.SuspendLayout()
        CType(Me.dtEvalDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'StyleManager1
        '
        Me.StyleManager1.ManagerStyle = DevComponents.DotNetBar.eStyle.Metro
        Me.StyleManager1.MetroColorParameters = New DevComponents.DotNetBar.Metro.ColorTables.MetroColorGeneratorParameters(System.Drawing.Color.White, System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(0, Byte), Integer)))
        '
        'PanelEx1
        '
        Me.PanelEx1.CanvasColor = System.Drawing.SystemColors.Control
        Me.PanelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.PanelEx1.Controls.Add(Me.LabelX8)
        Me.PanelEx1.Controls.Add(Me.LabelX7)
        Me.PanelEx1.Controls.Add(Me.cmbSupplierType)
        Me.PanelEx1.Controls.Add(Me.cmbAuditType)
        Me.PanelEx1.Controls.Add(Me.dtEvalDate)
        Me.PanelEx1.Controls.Add(Me.txtPerformedBy)
        Me.PanelEx1.Controls.Add(Me.LabelX6)
        Me.PanelEx1.Controls.Add(Me.LabelX5)
        Me.PanelEx1.Controls.Add(Me.txtPhone)
        Me.PanelEx1.Controls.Add(Me.LabelX4)
        Me.PanelEx1.Controls.Add(Me.txtContact)
        Me.PanelEx1.Controls.Add(Me.LabelX3)
        Me.PanelEx1.Controls.Add(Me.txtLocation)
        Me.PanelEx1.Controls.Add(Me.LabelX2)
        Me.PanelEx1.Controls.Add(Me.txtVendor)
        Me.PanelEx1.Controls.Add(Me.LabelX1)
        Me.PanelEx1.Controls.Add(Me.btnCancel)
        Me.PanelEx1.Controls.Add(Me.btnOK)
        Me.PanelEx1.DisabledBackColor = System.Drawing.Color.Empty
        Me.PanelEx1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelEx1.Location = New System.Drawing.Point(0, 0)
        Me.PanelEx1.Name = "PanelEx1"
        Me.PanelEx1.Size = New System.Drawing.Size(612, 418)
        Me.PanelEx1.Style.Alignment = System.Drawing.StringAlignment.Center
        Me.PanelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.PanelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine
        Me.PanelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.PanelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.PanelEx1.Style.GradientAngle = 90
        Me.PanelEx1.TabIndex = 0
        '
        'LabelX8
        '
        '
        '
        '
        Me.LabelX8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX8.Location = New System.Drawing.Point(14, 283)
        Me.LabelX8.Name = "LabelX8"
        Me.LabelX8.Size = New System.Drawing.Size(159, 26)
        Me.LabelX8.TabIndex = 29
        Me.LabelX8.Text = "Audit Type"
        '
        'LabelX7
        '
        '
        '
        '
        Me.LabelX7.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX7.Location = New System.Drawing.Point(12, 315)
        Me.LabelX7.Name = "LabelX7"
        Me.LabelX7.Size = New System.Drawing.Size(159, 26)
        Me.LabelX7.TabIndex = 28
        Me.LabelX7.Text = "Supplier Type"
        '
        'cmbSupplierType
        '
        Me.cmbSupplierType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbSupplierType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbSupplierType.DisplayMember = "Text"
        Me.cmbSupplierType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbSupplierType.FormattingEnabled = True
        Me.cmbSupplierType.ItemHeight = 20
        Me.cmbSupplierType.Items.AddRange(New Object() {Me.ComboItem3, Me.ComboItem4})
        Me.cmbSupplierType.Location = New System.Drawing.Point(179, 315)
        Me.cmbSupplierType.Name = "cmbSupplierType"
        Me.cmbSupplierType.Size = New System.Drawing.Size(177, 26)
        Me.cmbSupplierType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.cmbSupplierType.TabIndex = 7
        '
        'ComboItem3
        '
        Me.ComboItem3.Text = "Material Supplier"
        Me.ComboItem3.Value = "M"
        '
        'ComboItem4
        '
        Me.ComboItem4.Text = "Services"
        Me.ComboItem4.Value = "S"
        '
        'cmbAuditType
        '
        Me.cmbAuditType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbAuditType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbAuditType.DisplayMember = "Text"
        Me.cmbAuditType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbAuditType.FormattingEnabled = True
        Me.cmbAuditType.ItemHeight = 20
        Me.cmbAuditType.Items.AddRange(New Object() {Me.ComboItem1, Me.ComboItem2})
        Me.cmbAuditType.Location = New System.Drawing.Point(179, 283)
        Me.cmbAuditType.Name = "cmbAuditType"
        Me.cmbAuditType.Size = New System.Drawing.Size(177, 26)
        Me.cmbAuditType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.cmbAuditType.TabIndex = 6
        '
        'ComboItem1
        '
        Me.ComboItem1.Text = "Survey"
        Me.ComboItem1.Value = "S"
        '
        'ComboItem2
        '
        Me.ComboItem2.Text = "Audit"
        Me.ComboItem2.Value = "A"
        '
        'dtEvalDate
        '
        '
        '
        '
        Me.dtEvalDate.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.dtEvalDate.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.dtEvalDate.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown
        Me.dtEvalDate.ButtonDropDown.Visible = True
        Me.dtEvalDate.IsPopupCalendarOpen = False
        Me.dtEvalDate.Location = New System.Drawing.Point(179, 219)
        '
        '
        '
        Me.dtEvalDate.MonthCalendar.AnnuallyMarkedDates = New Date(-1) {}
        '
        '
        '
        Me.dtEvalDate.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.dtEvalDate.MonthCalendar.CalendarDimensions = New System.Drawing.Size(1, 1)
        Me.dtEvalDate.MonthCalendar.ClearButtonVisible = True
        '
        '
        '
        Me.dtEvalDate.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.dtEvalDate.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90
        Me.dtEvalDate.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.dtEvalDate.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.dtEvalDate.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder
        Me.dtEvalDate.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1
        Me.dtEvalDate.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.dtEvalDate.MonthCalendar.DisplayMonth = New Date(2014, 3, 1, 0, 0, 0, 0)
        Me.dtEvalDate.MonthCalendar.MarkedDates = New Date(-1) {}
        Me.dtEvalDate.MonthCalendar.MonthlyMarkedDates = New Date(-1) {}
        '
        '
        '
        Me.dtEvalDate.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.dtEvalDate.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90
        Me.dtEvalDate.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.dtEvalDate.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.dtEvalDate.MonthCalendar.TodayButtonVisible = True
        Me.dtEvalDate.MonthCalendar.WeeklyMarkedDays = New System.DayOfWeek(-1) {}
        Me.dtEvalDate.Name = "dtEvalDate"
        Me.dtEvalDate.Size = New System.Drawing.Size(200, 26)
        Me.dtEvalDate.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.dtEvalDate.TabIndex = 4
        '
        'txtPerformedBy
        '
        Me.txtPerformedBy.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtPerformedBy.Border.Class = "TextBoxBorder"
        Me.txtPerformedBy.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtPerformedBy.DisabledBackColor = System.Drawing.Color.White
        Me.txtPerformedBy.ForeColor = System.Drawing.Color.Black
        Me.txtPerformedBy.Location = New System.Drawing.Point(179, 251)
        Me.txtPerformedBy.Name = "txtPerformedBy"
        Me.txtPerformedBy.PreventEnterBeep = True
        Me.txtPerformedBy.Size = New System.Drawing.Size(278, 26)
        Me.txtPerformedBy.TabIndex = 5
        '
        'LabelX6
        '
        '
        '
        '
        Me.LabelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX6.Location = New System.Drawing.Point(14, 249)
        Me.LabelX6.Name = "LabelX6"
        Me.LabelX6.Size = New System.Drawing.Size(159, 26)
        Me.LabelX6.TabIndex = 23
        Me.LabelX6.Text = "Performed By"
        '
        'LabelX5
        '
        '
        '
        '
        Me.LabelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX5.Location = New System.Drawing.Point(14, 217)
        Me.LabelX5.Name = "LabelX5"
        Me.LabelX5.Size = New System.Drawing.Size(159, 26)
        Me.LabelX5.TabIndex = 21
        Me.LabelX5.Text = "Date of Evaluation"
        '
        'txtPhone
        '
        Me.txtPhone.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtPhone.Border.Class = "TextBoxBorder"
        Me.txtPhone.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtPhone.DisabledBackColor = System.Drawing.Color.White
        Me.txtPhone.ForeColor = System.Drawing.Color.Black
        Me.txtPhone.Location = New System.Drawing.Point(179, 187)
        Me.txtPhone.Name = "txtPhone"
        Me.txtPhone.PreventEnterBeep = True
        Me.txtPhone.Size = New System.Drawing.Size(278, 26)
        Me.txtPhone.TabIndex = 3
        '
        'LabelX4
        '
        '
        '
        '
        Me.LabelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX4.Location = New System.Drawing.Point(14, 185)
        Me.LabelX4.Name = "LabelX4"
        Me.LabelX4.Size = New System.Drawing.Size(86, 26)
        Me.LabelX4.TabIndex = 19
        Me.LabelX4.Text = "Phone"
        '
        'txtContact
        '
        Me.txtContact.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtContact.Border.Class = "TextBoxBorder"
        Me.txtContact.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtContact.DisabledBackColor = System.Drawing.Color.White
        Me.txtContact.ForeColor = System.Drawing.Color.Black
        Me.txtContact.Location = New System.Drawing.Point(179, 155)
        Me.txtContact.Name = "txtContact"
        Me.txtContact.PreventEnterBeep = True
        Me.txtContact.Size = New System.Drawing.Size(278, 26)
        Me.txtContact.TabIndex = 2
        '
        'LabelX3
        '
        '
        '
        '
        Me.LabelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX3.Location = New System.Drawing.Point(14, 153)
        Me.LabelX3.Name = "LabelX3"
        Me.LabelX3.Size = New System.Drawing.Size(159, 26)
        Me.LabelX3.TabIndex = 17
        Me.LabelX3.Text = "Contact Name"
        '
        'txtLocation
        '
        Me.txtLocation.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtLocation.Border.Class = "TextBoxBorder"
        Me.txtLocation.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtLocation.DisabledBackColor = System.Drawing.Color.White
        Me.txtLocation.ForeColor = System.Drawing.Color.Black
        Me.txtLocation.Location = New System.Drawing.Point(179, 47)
        Me.txtLocation.Multiline = True
        Me.txtLocation.Name = "txtLocation"
        Me.txtLocation.PreventEnterBeep = True
        Me.txtLocation.Size = New System.Drawing.Size(406, 101)
        Me.txtLocation.TabIndex = 1
        '
        'LabelX2
        '
        '
        '
        '
        Me.LabelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX2.Location = New System.Drawing.Point(14, 45)
        Me.LabelX2.Name = "LabelX2"
        Me.LabelX2.Size = New System.Drawing.Size(86, 26)
        Me.LabelX2.TabIndex = 15
        Me.LabelX2.Text = "Location"
        '
        'txtVendor
        '
        Me.txtVendor.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtVendor.Border.Class = "TextBoxBorder"
        Me.txtVendor.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtVendor.DisabledBackColor = System.Drawing.Color.White
        Me.txtVendor.ForeColor = System.Drawing.Color.Black
        Me.txtVendor.Location = New System.Drawing.Point(179, 15)
        Me.txtVendor.Name = "txtVendor"
        Me.txtVendor.PreventEnterBeep = True
        Me.txtVendor.Size = New System.Drawing.Size(406, 26)
        Me.txtVendor.TabIndex = 0
        '
        'LabelX1
        '
        '
        '
        '
        Me.LabelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX1.Location = New System.Drawing.Point(14, 13)
        Me.LabelX1.Name = "LabelX1"
        Me.LabelX1.Size = New System.Drawing.Size(86, 26)
        Me.LabelX1.TabIndex = 11
        Me.LabelX1.Text = "Vendor"
        '
        'btnCancel
        '
        Me.btnCancel.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCancel.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCancel.Location = New System.Drawing.Point(483, 367)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(102, 39)
        Me.btnCancel.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnCancel.TabIndex = 10
        Me.btnCancel.Text = "Cancel"
        '
        'btnOK
        '
        Me.btnOK.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnOK.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnOK.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.btnOK.Location = New System.Drawing.Point(349, 367)
        Me.btnOK.Name = "btnOK"
        Me.btnOK.Size = New System.Drawing.Size(102, 39)
        Me.btnOK.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnOK.TabIndex = 8
        Me.btnOK.Text = "OK"
        '
        'frmBlankAudit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(612, 418)
        Me.Controls.Add(Me.PanelEx1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Segoe UI", 8.765218!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmBlankAudit"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Print Audit Form"
        Me.PanelEx1.ResumeLayout(False)
        CType(Me.dtEvalDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents StyleManager1 As DevComponents.DotNetBar.StyleManager
    Friend WithEvents PanelEx1 As DevComponents.DotNetBar.PanelEx
    Friend WithEvents btnCancel As DevComponents.DotNetBar.ButtonX
    Friend WithEvents btnOK As DevComponents.DotNetBar.ButtonX
    Friend WithEvents dtEvalDate As DevComponents.Editors.DateTimeAdv.DateTimeInput
    Friend WithEvents txtPerformedBy As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX6 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX5 As DevComponents.DotNetBar.LabelX
    Friend WithEvents txtPhone As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX4 As DevComponents.DotNetBar.LabelX
    Friend WithEvents txtContact As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents txtLocation As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents txtVendor As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX8 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX7 As DevComponents.DotNetBar.LabelX
    Friend WithEvents cmbSupplierType As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents ComboItem3 As DevComponents.Editors.ComboItem
    Friend WithEvents ComboItem4 As DevComponents.Editors.ComboItem
    Friend WithEvents cmbAuditType As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents ComboItem1 As DevComponents.Editors.ComboItem
    Friend WithEvents ComboItem2 As DevComponents.Editors.ComboItem
End Class
