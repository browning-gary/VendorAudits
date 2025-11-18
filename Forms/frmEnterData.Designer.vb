<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEnterData
    Inherits DevComponents.DotNetBar.OfficeForm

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEnterData))
        Me.btnOK = New DevComponents.DotNetBar.ButtonX()
        Me.btnCancel = New DevComponents.DotNetBar.ButtonX()
        Me.Bar1 = New DevComponents.DotNetBar.Bar()
        Me.lblStatus = New DevComponents.DotNetBar.LabelItem()
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        Me.txtAuditID = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.PanelEx1 = New DevComponents.DotNetBar.PanelEx()
        Me.txtSectionText = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.lblSection = New DevComponents.DotNetBar.LabelX()
        Me.LabelX2 = New DevComponents.DotNetBar.LabelX()
        Me.ExpandableSplitter1 = New DevComponents.DotNetBar.ExpandableSplitter()
        Me.PanelEx2 = New DevComponents.DotNetBar.PanelEx()
        Me.chkObserv = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.chkNA = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.chkUnsatisfactory = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.chkSatisfactory = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.LabelX4 = New DevComponents.DotNetBar.LabelX()
        Me.txtFinding = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX3 = New DevComponents.DotNetBar.LabelX()
        Me.TouchKeyboard1 = New DevComponents.DotNetBar.Keyboard.TouchKeyboard()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.Highlighter1 = New DevComponents.DotNetBar.Validator.Highlighter()
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelEx1.SuspendLayout()
        Me.PanelEx2.SuspendLayout()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnOK
        '
        Me.btnOK.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnOK.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnOK.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.btnOK.Location = New System.Drawing.Point(736, 282)
        Me.btnOK.Name = "btnOK"
        Me.btnOK.Size = New System.Drawing.Size(103, 33)
        Me.btnOK.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnOK.TabIndex = 2
        Me.btnOK.Text = "OK"
        '
        'btnCancel
        '
        Me.btnCancel.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCancel.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.btnCancel.Location = New System.Drawing.Point(854, 282)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(103, 33)
        Me.btnCancel.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnCancel.TabIndex = 3
        Me.btnCancel.Text = "Cancel"
        '
        'Bar1
        '
        Me.Bar1.AccessibleDescription = "DotNetBar Bar (Bar1)"
        Me.Bar1.AccessibleName = "DotNetBar Bar"
        Me.Bar1.AccessibleRole = System.Windows.Forms.AccessibleRole.StatusBar
        Me.Bar1.AntiAlias = True
        Me.Bar1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Bar1.Font = New System.Drawing.Font("Tahoma", 8.400001!)
        Me.Bar1.GrabHandleStyle = DevComponents.DotNetBar.eGrabHandleStyle.ResizeHandle
        Me.Bar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.lblStatus})
        Me.Bar1.Location = New System.Drawing.Point(0, 609)
        Me.Bar1.Name = "Bar1"
        Me.Bar1.Size = New System.Drawing.Size(970, 20)
        Me.Bar1.Stretch = True
        Me.Bar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Bar1.TabIndex = 2
        Me.Bar1.TabStop = False
        Me.Bar1.Text = "Bar1"
        '
        'lblStatus
        '
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Text = "Ready"
        '
        'LabelX1
        '
        '
        '
        '
        Me.LabelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX1.Location = New System.Drawing.Point(7, 12)
        Me.LabelX1.Name = "LabelX1"
        Me.LabelX1.Size = New System.Drawing.Size(64, 23)
        Me.LabelX1.TabIndex = 4
        Me.LabelX1.Text = "Audit ID:"
        '
        'txtAuditID
        '
        Me.txtAuditID.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtAuditID.Border.Class = "TextBoxBorder"
        Me.txtAuditID.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtAuditID.DisabledBackColor = System.Drawing.Color.White
        Me.txtAuditID.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAuditID.ForeColor = System.Drawing.Color.Black
        Me.txtAuditID.Location = New System.Drawing.Point(77, 12)
        Me.txtAuditID.Name = "txtAuditID"
        Me.txtAuditID.ReadOnly = True
        Me.txtAuditID.Size = New System.Drawing.Size(126, 22)
        Me.txtAuditID.TabIndex = 3
        Me.txtAuditID.TabStop = False
        '
        'PanelEx1
        '
        Me.PanelEx1.CanvasColor = System.Drawing.SystemColors.Control
        Me.PanelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.PanelEx1.Controls.Add(Me.txtSectionText)
        Me.PanelEx1.Controls.Add(Me.lblSection)
        Me.PanelEx1.Controls.Add(Me.LabelX2)
        Me.PanelEx1.Controls.Add(Me.txtAuditID)
        Me.PanelEx1.Controls.Add(Me.LabelX1)
        Me.PanelEx1.DisabledBackColor = System.Drawing.Color.Empty
        Me.PanelEx1.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelEx1.Location = New System.Drawing.Point(0, 0)
        Me.PanelEx1.Name = "PanelEx1"
        Me.PanelEx1.Size = New System.Drawing.Size(970, 274)
        Me.PanelEx1.Style.Alignment = System.Drawing.StringAlignment.Center
        Me.PanelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.PanelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine
        Me.PanelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.PanelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.PanelEx1.Style.GradientAngle = 90
        Me.PanelEx1.TabIndex = 5
        '
        'txtSectionText
        '
        Me.txtSectionText.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSectionText.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtSectionText.Border.Class = "TextBoxBorder"
        Me.txtSectionText.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtSectionText.DisabledBackColor = System.Drawing.Color.White
        Me.txtSectionText.FocusHighlightEnabled = True
        Me.txtSectionText.ForeColor = System.Drawing.Color.Black
        Me.txtSectionText.Location = New System.Drawing.Point(77, 87)
        Me.txtSectionText.Multiline = True
        Me.txtSectionText.Name = "txtSectionText"
        Me.txtSectionText.ReadOnly = True
        Me.txtSectionText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtSectionText.Size = New System.Drawing.Size(881, 181)
        Me.txtSectionText.TabIndex = 7
        Me.txtSectionText.TabStop = False
        '
        'lblSection
        '
        '
        '
        '
        Me.lblSection.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.lblSection.Location = New System.Drawing.Point(77, 41)
        Me.lblSection.Name = "lblSection"
        Me.lblSection.Size = New System.Drawing.Size(849, 40)
        Me.lblSection.TabIndex = 6
        Me.lblSection.Text = "Section"
        Me.lblSection.TextLineAlignment = System.Drawing.StringAlignment.Near
        Me.lblSection.WordWrap = True
        '
        'LabelX2
        '
        '
        '
        '
        Me.LabelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX2.Location = New System.Drawing.Point(7, 37)
        Me.LabelX2.Name = "LabelX2"
        Me.LabelX2.Size = New System.Drawing.Size(64, 23)
        Me.LabelX2.TabIndex = 5
        Me.LabelX2.Text = "Section"
        '
        'ExpandableSplitter1
        '
        Me.ExpandableSplitter1.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.ExpandableSplitter1.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.ExpandableSplitter1.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.ExpandableSplitter1.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.ExpandableSplitter1.Dock = System.Windows.Forms.DockStyle.Top
        Me.ExpandableSplitter1.ExpandFillColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.ExpandableSplitter1.ExpandFillColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.ExpandableSplitter1.ExpandLineColor = System.Drawing.Color.Black
        Me.ExpandableSplitter1.ExpandLineColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemText
        Me.ExpandableSplitter1.ForeColor = System.Drawing.Color.Black
        Me.ExpandableSplitter1.GripDarkColor = System.Drawing.Color.Black
        Me.ExpandableSplitter1.GripDarkColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemText
        Me.ExpandableSplitter1.GripLightColor = System.Drawing.Color.White
        Me.ExpandableSplitter1.GripLightColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.ExpandableSplitter1.HotBackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.ExpandableSplitter1.HotBackColor2 = System.Drawing.Color.Empty
        Me.ExpandableSplitter1.HotBackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemPressedBackground2
        Me.ExpandableSplitter1.HotBackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemPressedBackground
        Me.ExpandableSplitter1.HotExpandFillColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.ExpandableSplitter1.HotExpandFillColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.ExpandableSplitter1.HotExpandLineColor = System.Drawing.Color.Black
        Me.ExpandableSplitter1.HotExpandLineColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemText
        Me.ExpandableSplitter1.HotGripDarkColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.ExpandableSplitter1.HotGripDarkColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.ExpandableSplitter1.HotGripLightColor = System.Drawing.Color.White
        Me.ExpandableSplitter1.HotGripLightColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.ExpandableSplitter1.Location = New System.Drawing.Point(0, 274)
        Me.ExpandableSplitter1.Name = "ExpandableSplitter1"
        Me.ExpandableSplitter1.Size = New System.Drawing.Size(970, 6)
        Me.ExpandableSplitter1.Style = DevComponents.DotNetBar.eSplitterStyle.Office2007
        Me.ExpandableSplitter1.TabIndex = 6
        Me.ExpandableSplitter1.TabStop = False
        '
        'PanelEx2
        '
        Me.PanelEx2.CanvasColor = System.Drawing.SystemColors.Control
        Me.PanelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.PanelEx2.Controls.Add(Me.chkObserv)
        Me.PanelEx2.Controls.Add(Me.chkNA)
        Me.PanelEx2.Controls.Add(Me.chkUnsatisfactory)
        Me.PanelEx2.Controls.Add(Me.chkSatisfactory)
        Me.PanelEx2.Controls.Add(Me.LabelX4)
        Me.PanelEx2.Controls.Add(Me.txtFinding)
        Me.PanelEx2.Controls.Add(Me.LabelX3)
        Me.PanelEx2.Controls.Add(Me.btnCancel)
        Me.PanelEx2.Controls.Add(Me.btnOK)
        Me.PanelEx2.DisabledBackColor = System.Drawing.Color.Empty
        Me.PanelEx2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelEx2.Location = New System.Drawing.Point(0, 280)
        Me.PanelEx2.Name = "PanelEx2"
        Me.PanelEx2.Size = New System.Drawing.Size(970, 329)
        Me.PanelEx2.Style.Alignment = System.Drawing.StringAlignment.Center
        Me.PanelEx2.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.PanelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine
        Me.PanelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.PanelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.PanelEx2.Style.GradientAngle = 90
        Me.PanelEx2.TabIndex = 0
        '
        'chkObserv
        '
        '
        '
        '
        Me.chkObserv.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkObserv.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.chkObserv.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.765218!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkObserv.Location = New System.Drawing.Point(209, 287)
        Me.chkObserv.Name = "chkObserv"
        Me.chkObserv.Size = New System.Drawing.Size(113, 28)
        Me.chkObserv.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkObserv.TabIndex = 8
        Me.chkObserv.Tag = "O"
        Me.chkObserv.Text = "Observation"
        '
        'chkNA
        '
        '
        '
        '
        Me.chkNA.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkNA.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.chkNA.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.765218!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkNA.Location = New System.Drawing.Point(78, 287)
        Me.chkNA.Name = "chkNA"
        Me.chkNA.Size = New System.Drawing.Size(125, 28)
        Me.chkNA.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkNA.TabIndex = 7
        Me.chkNA.Tag = "NA"
        Me.chkNA.Text = "Not Applicable"
        '
        'chkUnsatisfactory
        '
        '
        '
        '
        Me.chkUnsatisfactory.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkUnsatisfactory.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.chkUnsatisfactory.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.765218!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkUnsatisfactory.Location = New System.Drawing.Point(209, 256)
        Me.chkUnsatisfactory.Name = "chkUnsatisfactory"
        Me.chkUnsatisfactory.Size = New System.Drawing.Size(130, 28)
        Me.chkUnsatisfactory.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkUnsatisfactory.TabIndex = 6
        Me.chkUnsatisfactory.Tag = "U"
        Me.chkUnsatisfactory.Text = "Unsatisfactory"
        Me.chkUnsatisfactory.TextColor = System.Drawing.Color.Red
        '
        'chkSatisfactory
        '
        '
        '
        '
        Me.chkSatisfactory.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkSatisfactory.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.chkSatisfactory.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.765218!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkSatisfactory.Location = New System.Drawing.Point(77, 256)
        Me.chkSatisfactory.Name = "chkSatisfactory"
        Me.chkSatisfactory.Size = New System.Drawing.Size(113, 28)
        Me.chkSatisfactory.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkSatisfactory.TabIndex = 5
        Me.chkSatisfactory.Tag = "S"
        Me.chkSatisfactory.Text = "Satisfactory"
        Me.chkSatisfactory.TextColor = System.Drawing.Color.Green
        '
        'LabelX4
        '
        Me.LabelX4.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        '
        '
        Me.LabelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX4.Location = New System.Drawing.Point(7, 261)
        Me.LabelX4.Name = "LabelX4"
        Me.LabelX4.Size = New System.Drawing.Size(64, 23)
        Me.LabelX4.TabIndex = 4
        Me.LabelX4.Text = "Result:"
        '
        'txtFinding
        '
        Me.txtFinding.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtFinding.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtFinding.Border.Class = "TextBoxBorder"
        Me.txtFinding.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtFinding.DisabledBackColor = System.Drawing.Color.White
        Me.txtFinding.FocusHighlightEnabled = True
        Me.txtFinding.ForeColor = System.Drawing.Color.Black
        Me.txtFinding.Location = New System.Drawing.Point(77, 8)
        Me.txtFinding.Multiline = True
        Me.txtFinding.Name = "txtFinding"
        Me.txtFinding.Size = New System.Drawing.Size(880, 239)
        Me.txtFinding.TabIndex = 0
        '
        'LabelX3
        '
        '
        '
        '
        Me.LabelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX3.Location = New System.Drawing.Point(7, 6)
        Me.LabelX3.Name = "LabelX3"
        Me.LabelX3.Size = New System.Drawing.Size(75, 23)
        Me.LabelX3.TabIndex = 2
        Me.LabelX3.Text = "Finding:"
        '
        'TouchKeyboard1
        '
        Me.TouchKeyboard1.Dock = System.Windows.Forms.DockStyle.Top
        Me.TouchKeyboard1.FloatingLocation = New System.Drawing.Point(200, 100)
        Me.TouchKeyboard1.FloatingSize = New System.Drawing.Size(740, 250)
        Me.TouchKeyboard1.Location = New System.Drawing.Point(0, 0)
        Me.TouchKeyboard1.Size = New System.Drawing.Size(740, 250)
        Me.TouchKeyboard1.Text = ""
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        Me.ErrorProvider1.Icon = CType(resources.GetObject("ErrorProvider1.Icon"), System.Drawing.Icon)
        '
        'Highlighter1
        '
        Me.Highlighter1.ContainerControl = Me
        Me.Highlighter1.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        '
        'frmEnterData
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(970, 629)
        Me.Controls.Add(Me.PanelEx2)
        Me.Controls.Add(Me.ExpandableSplitter1)
        Me.Controls.Add(Me.PanelEx1)
        Me.Controls.Add(Me.Bar1)
        Me.DoubleBuffered = True
        Me.Name = "frmEnterData"
        Me.Text = "Audit Data"
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelEx1.ResumeLayout(False)
        Me.PanelEx2.ResumeLayout(False)
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnOK As DevComponents.DotNetBar.ButtonX
    Friend WithEvents btnCancel As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Bar1 As DevComponents.DotNetBar.Bar
    Friend WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents txtAuditID As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents PanelEx1 As DevComponents.DotNetBar.PanelEx
    Friend WithEvents txtSectionText As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents lblSection As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents ExpandableSplitter1 As DevComponents.DotNetBar.ExpandableSplitter
    Friend WithEvents PanelEx2 As DevComponents.DotNetBar.PanelEx
    Friend WithEvents LabelX4 As DevComponents.DotNetBar.LabelX
    Friend WithEvents txtFinding As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents lblStatus As DevComponents.DotNetBar.LabelItem
    Friend WithEvents TouchKeyboard1 As DevComponents.DotNetBar.Keyboard.TouchKeyboard
    Friend WithEvents chkObserv As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents chkNA As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents chkUnsatisfactory As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents chkSatisfactory As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents ErrorProvider1 As System.Windows.Forms.ErrorProvider
    Friend WithEvents Highlighter1 As DevComponents.DotNetBar.Validator.Highlighter
End Class
