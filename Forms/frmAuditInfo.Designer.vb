<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAuditInfo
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAuditInfo))
        Me.StyleManager1 = New DevComponents.DotNetBar.StyleManager()
        Me.SuperTabControl1 = New DevComponents.DotNetBar.SuperTabControl()
        Me.SuperTabControlPanel3 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.chkPreview = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.chkPrintLogo = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.chkBlankAudit = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Line4 = New DevComponents.DotNetBar.Controls.Line()
        Me.Line3 = New DevComponents.DotNetBar.Controls.Line()
        Me.Line2 = New DevComponents.DotNetBar.Controls.Line()
        Me.cmboPrinter = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.chkPrintCoverOnly = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.chkPrintAll = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.LabelX21 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX20 = New DevComponents.DotNetBar.LabelX()
        Me.intCopies = New DevComponents.Editors.IntegerInput()
        Me.LabelX18 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX19 = New DevComponents.DotNetBar.LabelX()
        Me.btnPrint = New DevComponents.DotNetBar.ButtonX()
        Me.tabPrint = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel2 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.btnFromExisting = New DevComponents.DotNetBar.ButtonX()
        Me.btnNewVendor = New DevComponents.DotNetBar.ButtonX()
        Me.btnNewAudit = New DevComponents.DotNetBar.ButtonX()
        Me.SuperTabItem2 = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel5 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.ContextMenuBar1 = New DevComponents.DotNetBar.ContextMenuBar()
        Me.mnuCategories = New DevComponents.DotNetBar.ButtonItem()
        Me.mnuExpandAll = New DevComponents.DotNetBar.ButtonItem()
        Me.mnuCollapse = New DevComponents.DotNetBar.ButtonItem()
        Me.btnRemoveCat = New DevComponents.DotNetBar.ButtonItem()
        Me.treeCategories = New DevComponents.AdvTree.AdvTree()
        Me.ColumnHeader5 = New DevComponents.AdvTree.ColumnHeader()
        Me.ColumnHeader6 = New DevComponents.AdvTree.ColumnHeader()
        Me.ColumnHeader7 = New DevComponents.AdvTree.ColumnHeader()
        Me.ColumnHeader11 = New DevComponents.AdvTree.ColumnHeader()
        Me.ColumnHeader8 = New DevComponents.AdvTree.ColumnHeader()
        Me.NodeConnector2 = New DevComponents.AdvTree.NodeConnector()
        Me.ElementStyle2 = New DevComponents.DotNetBar.ElementStyle()
        Me.btnLoadCategories = New DevComponents.DotNetBar.ButtonX()
        Me.btnAllCategories = New DevComponents.DotNetBar.ButtonItem()
        Me.btnSelectCategories = New DevComponents.DotNetBar.ButtonItem()
        Me.tabCategories = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel4 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.SuperTabItem4 = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel1 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.treeRecent = New DevComponents.AdvTree.AdvTree()
        Me.ColumnHeader1 = New DevComponents.AdvTree.ColumnHeader()
        Me.ColumnHeader2 = New DevComponents.AdvTree.ColumnHeader()
        Me.ColumnHeader3 = New DevComponents.AdvTree.ColumnHeader()
        Me.ColumnHeader4 = New DevComponents.AdvTree.ColumnHeader()
        Me.NodeConnector1 = New DevComponents.AdvTree.NodeConnector()
        Me.ElementStyle1 = New DevComponents.DotNetBar.ElementStyle()
        Me.ElementStyle3 = New DevComponents.DotNetBar.ElementStyle()
        Me.SuperTabItem1 = New DevComponents.DotNetBar.SuperTabItem()
        Me.btnSave = New DevComponents.DotNetBar.ButtonItem()
        Me.cmdSave = New DevComponents.DotNetBar.Command()
        Me.btnDelete = New DevComponents.DotNetBar.ButtonItem()
        Me.btnSend = New DevComponents.DotNetBar.ButtonItem()
        Me.btnOpen = New DevComponents.DotNetBar.ButtonItem()
        Me.btnClose = New DevComponents.DotNetBar.ButtonItem()
        Me.LabelItem1 = New DevComponents.DotNetBar.LabelItem()
        Me.MetroStatusBar1 = New DevComponents.DotNetBar.Metro.MetroStatusBar()
        Me.MetroShell1 = New DevComponents.DotNetBar.Metro.MetroShell()
        Me.panQuality = New DevComponents.DotNetBar.Metro.MetroTabPanel()
        Me.chkCommentsYes = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.chkReviewCompleteNo = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.chkReviewCompleteYes = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.LabelX2 = New DevComponents.DotNetBar.LabelX()
        Me.dtiQualityRevDate = New DevComponents.Editors.DateTimeAdv.DateTimeInput()
        Me.LabelX10 = New DevComponents.DotNetBar.LabelX()
        Me.txtQualityRev = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX9 = New DevComponents.DotNetBar.LabelX()
        Me.txtQualityTitle = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX8 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX17 = New DevComponents.DotNetBar.LabelX()
        Me.panMainInfo = New DevComponents.DotNetBar.Metro.MetroTabPanel()
        Me.Line1 = New DevComponents.DotNetBar.Controls.Line()
        Me.txtApprovedToSupply = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX7 = New DevComponents.DotNetBar.LabelX()
        Me.chkAudit = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.chkSurvey = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.txtEvaluationPer = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX6 = New DevComponents.DotNetBar.LabelX()
        Me.chkMaterial = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.chkServices = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.btnSelectVendor = New DevComponents.DotNetBar.ButtonX()
        Me.txtPerformedBy = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX5 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX4 = New DevComponents.DotNetBar.LabelX()
        Me.dtiAuditDate = New DevComponents.Editors.DateTimeAdv.DateTimeInput()
        Me.txtIssuedTo = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX3 = New DevComponents.DotNetBar.LabelX()
        Me.txtVendorID = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.txtAuditID = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        Me.panOtherInfo = New DevComponents.DotNetBar.Metro.MetroTabPanel()
        Me.btnRemoveDoc = New DevComponents.DotNetBar.ButtonX()
        Me.cmboApprovedBy = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.ComboItem4 = New DevComponents.Editors.ComboItem()
        Me.ComboItem5 = New DevComponents.Editors.ComboItem()
        Me.ComboItem6 = New DevComponents.Editors.ComboItem()
        Me.ComboItem1 = New DevComponents.Editors.ComboItem()
        Me.cmboReviewedBy = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.itemJP = New DevComponents.Editors.ComboItem()
        Me.itemSM = New DevComponents.Editors.ComboItem()
        Me.itemSS = New DevComponents.Editors.ComboItem()
        Me.itemBW = New DevComponents.Editors.ComboItem()
        Me.TextBoxX1 = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX23 = New DevComponents.DotNetBar.LabelX()
        Me.btnViewDoc = New DevComponents.DotNetBar.ButtonX()
        Me.Line5 = New DevComponents.DotNetBar.Controls.Line()
        Me.lstDocuments = New System.Windows.Forms.ListView()
        Me.ColumnHeader10 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.btnImportDoc = New DevComponents.DotNetBar.ButtonX()
        Me.LabelX22 = New DevComponents.DotNetBar.LabelX()
        Me.txtApprovedDate = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX16 = New DevComponents.DotNetBar.LabelX()
        Me.txtReviewedDate = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX15 = New DevComponents.DotNetBar.LabelX()
        Me.chkApproved = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.chkReviewed = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.txtQIR = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX14 = New DevComponents.DotNetBar.LabelX()
        Me.chkQIR = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.panContactInfo = New DevComponents.DotNetBar.Metro.MetroTabPanel()
        Me.txtEvalLocation = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX13 = New DevComponents.DotNetBar.LabelX()
        Me.txtContactPhone = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX12 = New DevComponents.DotNetBar.LabelX()
        Me.txtContact = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX11 = New DevComponents.DotNetBar.LabelX()
        Me.btnFile = New DevComponents.DotNetBar.Metro.MetroAppButton()
        Me.tabMainInfo = New DevComponents.DotNetBar.Metro.MetroTabItem()
        Me.MetroTabItem2 = New DevComponents.DotNetBar.Metro.MetroTabItem()
        Me.MetroTabItem3 = New DevComponents.DotNetBar.Metro.MetroTabItem()
        Me.MetroTabItem4 = New DevComponents.DotNetBar.Metro.MetroTabItem()
        Me.MetroTabItem5 = New DevComponents.DotNetBar.Metro.MetroTabItem()
        Me.ButtonItem1 = New DevComponents.DotNetBar.ButtonItem()
        Me.TouchKeyboard1 = New DevComponents.DotNetBar.Keyboard.TouchKeyboard()
        Me.cmdLoadAudit = New DevComponents.DotNetBar.Command()
        Me.RadialMenu1 = New DevComponents.DotNetBar.RadialMenu()
        Me.mnuSave = New DevComponents.DotNetBar.RadialMenuItem()
        Me.mnuPrint = New DevComponents.DotNetBar.RadialMenuItem()
        CType(Me.SuperTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuperTabControl1.SuspendLayout()
        Me.SuperTabControlPanel3.SuspendLayout()
        CType(Me.intCopies, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuperTabControlPanel2.SuspendLayout()
        Me.SuperTabControlPanel5.SuspendLayout()
        CType(Me.ContextMenuBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.treeCategories, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuperTabControlPanel1.SuspendLayout()
        CType(Me.treeRecent, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MetroShell1.SuspendLayout()
        Me.panQuality.SuspendLayout()
        CType(Me.dtiQualityRevDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panMainInfo.SuspendLayout()
        CType(Me.dtiAuditDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panOtherInfo.SuspendLayout()
        Me.panContactInfo.SuspendLayout()
        Me.SuspendLayout()
        '
        'StyleManager1
        '
        Me.StyleManager1.ManagerStyle = DevComponents.DotNetBar.eStyle.Metro
        Me.StyleManager1.MetroColorParameters = New DevComponents.DotNetBar.Metro.ColorTables.MetroColorGeneratorParameters(System.Drawing.Color.White, System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(0, Byte), Integer)))
        '
        'SuperTabControl1
        '
        Me.SuperTabControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SuperTabControl1.BackColor = System.Drawing.Color.White
        '
        '
        '
        '
        '
        '
        Me.SuperTabControl1.ControlBox.CloseBox.Name = ""
        '
        '
        '
        Me.SuperTabControl1.ControlBox.MenuBox.Name = ""
        Me.SuperTabControl1.ControlBox.Name = ""
        Me.SuperTabControl1.ControlBox.SubItems.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.SuperTabControl1.ControlBox.MenuBox, Me.SuperTabControl1.ControlBox.CloseBox})
        Me.SuperTabControl1.ControlBox.Visible = False
        Me.SuperTabControl1.Controls.Add(Me.SuperTabControlPanel3)
        Me.SuperTabControl1.Controls.Add(Me.SuperTabControlPanel2)
        Me.SuperTabControl1.Controls.Add(Me.SuperTabControlPanel5)
        Me.SuperTabControl1.Controls.Add(Me.SuperTabControlPanel4)
        Me.SuperTabControl1.Controls.Add(Me.SuperTabControlPanel1)
        Me.SuperTabControl1.ForeColor = System.Drawing.Color.Black
        Me.SuperTabControl1.ItemPadding.Left = 6
        Me.SuperTabControl1.ItemPadding.Right = 4
        Me.SuperTabControl1.ItemPadding.Top = 4
        Me.SuperTabControl1.Location = New System.Drawing.Point(0, 24)
        Me.SuperTabControl1.Name = "SuperTabControl1"
        Me.SuperTabControl1.ReorderTabsEnabled = False
        Me.SuperTabControl1.SelectedTabFont = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.SuperTabControl1.SelectedTabIndex = 6
        Me.SuperTabControl1.Size = New System.Drawing.Size(1014, 626)
        Me.SuperTabControl1.TabAlignment = DevComponents.DotNetBar.eTabStripAlignment.Left
        Me.SuperTabControl1.TabFont = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SuperTabControl1.TabHorizontalSpacing = 16
        Me.SuperTabControl1.TabIndex = 1
        Me.SuperTabControl1.Tabs.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.btnSave, Me.btnDelete, Me.btnSend, Me.btnOpen, Me.btnClose, Me.SuperTabItem1, Me.SuperTabItem2, Me.tabPrint, Me.SuperTabItem4, Me.tabCategories})
        Me.SuperTabControl1.TabStyle = DevComponents.DotNetBar.eSuperTabStyle.Office2010BackstageBlue
        Me.SuperTabControl1.TabVerticalSpacing = 8
        Me.SuperTabControl1.Text = "Categories"
        '
        'SuperTabControlPanel3
        '
        Me.SuperTabControlPanel3.Controls.Add(Me.chkPreview)
        Me.SuperTabControlPanel3.Controls.Add(Me.chkPrintLogo)
        Me.SuperTabControlPanel3.Controls.Add(Me.chkBlankAudit)
        Me.SuperTabControlPanel3.Controls.Add(Me.Line4)
        Me.SuperTabControlPanel3.Controls.Add(Me.Line3)
        Me.SuperTabControlPanel3.Controls.Add(Me.Line2)
        Me.SuperTabControlPanel3.Controls.Add(Me.cmboPrinter)
        Me.SuperTabControlPanel3.Controls.Add(Me.chkPrintCoverOnly)
        Me.SuperTabControlPanel3.Controls.Add(Me.chkPrintAll)
        Me.SuperTabControlPanel3.Controls.Add(Me.LabelX21)
        Me.SuperTabControlPanel3.Controls.Add(Me.LabelX20)
        Me.SuperTabControlPanel3.Controls.Add(Me.intCopies)
        Me.SuperTabControlPanel3.Controls.Add(Me.LabelX18)
        Me.SuperTabControlPanel3.Controls.Add(Me.LabelX19)
        Me.SuperTabControlPanel3.Controls.Add(Me.btnPrint)
        Me.SuperTabControlPanel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel3.Location = New System.Drawing.Point(117, 0)
        Me.SuperTabControlPanel3.Name = "SuperTabControlPanel3"
        Me.SuperTabControlPanel3.Size = New System.Drawing.Size(897, 626)
        Me.SuperTabControlPanel3.TabIndex = 3
        Me.SuperTabControlPanel3.TabItem = Me.tabPrint
        '
        'chkPreview
        '
        Me.chkPreview.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.chkPreview.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkPreview.ForeColor = System.Drawing.Color.Black
        Me.chkPreview.Location = New System.Drawing.Point(66, 190)
        Me.chkPreview.Name = "chkPreview"
        Me.chkPreview.Size = New System.Drawing.Size(162, 23)
        Me.chkPreview.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkPreview.TabIndex = 27
        Me.chkPreview.Text = "Print Preview"
        '
        'chkPrintLogo
        '
        Me.chkPrintLogo.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.chkPrintLogo.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkPrintLogo.Checked = True
        Me.chkPrintLogo.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkPrintLogo.CheckValue = "Y"
        Me.chkPrintLogo.ForeColor = System.Drawing.Color.Black
        Me.chkPrintLogo.Location = New System.Drawing.Point(299, 53)
        Me.chkPrintLogo.Name = "chkPrintLogo"
        Me.chkPrintLogo.Size = New System.Drawing.Size(162, 23)
        Me.chkPrintLogo.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkPrintLogo.TabIndex = 26
        Me.chkPrintLogo.Text = "Print TFA Logo"
        '
        'chkBlankAudit
        '
        Me.chkBlankAudit.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.chkBlankAudit.BackgroundStyle.BackColor = System.Drawing.Color.Transparent
        Me.chkBlankAudit.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkBlankAudit.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.chkBlankAudit.ForeColor = System.Drawing.Color.Black
        Me.chkBlankAudit.Location = New System.Drawing.Point(66, 325)
        Me.chkBlankAudit.Name = "chkBlankAudit"
        Me.chkBlankAudit.Size = New System.Drawing.Size(190, 23)
        Me.chkBlankAudit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkBlankAudit.TabIndex = 25
        Me.chkBlankAudit.Text = "PRINT BLANK AUDIT"
        '
        'Line4
        '
        Me.Line4.BackColor = System.Drawing.Color.Transparent
        Me.Line4.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot
        Me.Line4.ForeColor = System.Drawing.Color.Black
        Me.Line4.Location = New System.Drawing.Point(33, 257)
        Me.Line4.Name = "Line4"
        Me.Line4.Size = New System.Drawing.Size(344, 15)
        Me.Line4.TabIndex = 24
        Me.Line4.Text = "Line4"
        '
        'Line3
        '
        Me.Line3.BackColor = System.Drawing.Color.Transparent
        Me.Line3.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot
        Me.Line3.ForeColor = System.Drawing.Color.Black
        Me.Line3.Location = New System.Drawing.Point(33, 143)
        Me.Line3.Name = "Line3"
        Me.Line3.Size = New System.Drawing.Size(344, 11)
        Me.Line3.TabIndex = 23
        Me.Line3.Text = "Line3"
        '
        'Line2
        '
        Me.Line2.BackColor = System.Drawing.Color.Transparent
        Me.Line2.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot
        Me.Line2.ForeColor = System.Drawing.Color.Black
        Me.Line2.Location = New System.Drawing.Point(128, 42)
        Me.Line2.Name = "Line2"
        Me.Line2.Size = New System.Drawing.Size(286, 10)
        Me.Line2.TabIndex = 22
        Me.Line2.Text = "Line2"
        '
        'cmboPrinter
        '
        Me.cmboPrinter.DisplayMember = "Text"
        Me.cmboPrinter.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmboPrinter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmboPrinter.ForeColor = System.Drawing.Color.Black
        Me.cmboPrinter.FormattingEnabled = True
        Me.cmboPrinter.ItemHeight = 17
        Me.cmboPrinter.Location = New System.Drawing.Point(66, 160)
        Me.cmboPrinter.Name = "cmboPrinter"
        Me.cmboPrinter.Size = New System.Drawing.Size(223, 23)
        Me.cmboPrinter.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.cmboPrinter.TabIndex = 9
        '
        'chkPrintCoverOnly
        '
        Me.chkPrintCoverOnly.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.chkPrintCoverOnly.BackgroundStyle.BackColor = System.Drawing.Color.Transparent
        Me.chkPrintCoverOnly.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkPrintCoverOnly.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.chkPrintCoverOnly.ForeColor = System.Drawing.Color.Black
        Me.chkPrintCoverOnly.Location = New System.Drawing.Point(66, 296)
        Me.chkPrintCoverOnly.Name = "chkPrintCoverOnly"
        Me.chkPrintCoverOnly.Size = New System.Drawing.Size(190, 23)
        Me.chkPrintCoverOnly.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkPrintCoverOnly.TabIndex = 8
        Me.chkPrintCoverOnly.Text = "PRINT COVER PAGE ONLY"
        '
        'chkPrintAll
        '
        Me.chkPrintAll.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.chkPrintAll.BackgroundStyle.BackColor = System.Drawing.Color.Transparent
        Me.chkPrintAll.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkPrintAll.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.chkPrintAll.Checked = True
        Me.chkPrintAll.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkPrintAll.CheckValue = "Y"
        Me.chkPrintAll.ForeColor = System.Drawing.Color.Black
        Me.chkPrintAll.Location = New System.Drawing.Point(66, 267)
        Me.chkPrintAll.Name = "chkPrintAll"
        Me.chkPrintAll.Size = New System.Drawing.Size(160, 23)
        Me.chkPrintAll.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkPrintAll.TabIndex = 7
        Me.chkPrintAll.Text = "PRINT ALL PAGES"
        '
        'LabelX21
        '
        Me.LabelX21.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX21.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX21.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelX21.ForeColor = System.Drawing.Color.Black
        Me.LabelX21.Location = New System.Drawing.Point(33, 235)
        Me.LabelX21.Name = "LabelX21"
        Me.LabelX21.Size = New System.Drawing.Size(162, 26)
        Me.LabelX21.TabIndex = 5
        Me.LabelX21.Text = "Settings"
        '
        'LabelX20
        '
        Me.LabelX20.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX20.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX20.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelX20.ForeColor = System.Drawing.Color.Black
        Me.LabelX20.Location = New System.Drawing.Point(33, 122)
        Me.LabelX20.Name = "LabelX20"
        Me.LabelX20.Size = New System.Drawing.Size(147, 26)
        Me.LabelX20.TabIndex = 4
        Me.LabelX20.Text = "Printer"
        '
        'intCopies
        '
        Me.intCopies.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.intCopies.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.intCopies.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.intCopies.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.intCopies.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.intCopies.ForeColor = System.Drawing.Color.Black
        Me.intCopies.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Left
        Me.intCopies.Location = New System.Drawing.Point(191, 53)
        Me.intCopies.MaxValue = 10
        Me.intCopies.MinValue = 0
        Me.intCopies.Name = "intCopies"
        Me.intCopies.ShowUpDown = True
        Me.intCopies.Size = New System.Drawing.Size(80, 22)
        Me.intCopies.TabIndex = 2
        Me.intCopies.Value = 1
        '
        'LabelX18
        '
        Me.LabelX18.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX18.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX18.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelX18.ForeColor = System.Drawing.Color.Black
        Me.LabelX18.Location = New System.Drawing.Point(128, 19)
        Me.LabelX18.Name = "LabelX18"
        Me.LabelX18.Size = New System.Drawing.Size(147, 26)
        Me.LabelX18.TabIndex = 1
        Me.LabelX18.Text = "Options"
        '
        'LabelX19
        '
        Me.LabelX19.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX19.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX19.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelX19.ForeColor = System.Drawing.Color.Black
        Me.LabelX19.Location = New System.Drawing.Point(128, 52)
        Me.LabelX19.Name = "LabelX19"
        Me.LabelX19.Size = New System.Drawing.Size(67, 26)
        Me.LabelX19.TabIndex = 3
        Me.LabelX19.Text = "Copies"
        '
        'btnPrint
        '
        Me.btnPrint.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnPrint.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.btnPrint.Image = Global.VendorAudits.My.Resources.Resources.printer
        Me.btnPrint.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top
        Me.btnPrint.Location = New System.Drawing.Point(33, 20)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(77, 68)
        Me.btnPrint.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnPrint.TabIndex = 0
        Me.btnPrint.Text = "Print"
        '
        'tabPrint
        '
        Me.tabPrint.AttachedControl = Me.SuperTabControlPanel3
        Me.tabPrint.GlobalItem = False
        Me.tabPrint.KeyTips = "P"
        Me.tabPrint.Name = "tabPrint"
        Me.tabPrint.Shortcuts.Add(DevComponents.DotNetBar.eShortcut.CtrlP)
        Me.tabPrint.Text = "Print"
        '
        'SuperTabControlPanel2
        '
        Me.SuperTabControlPanel2.Controls.Add(Me.btnFromExisting)
        Me.SuperTabControlPanel2.Controls.Add(Me.btnNewVendor)
        Me.SuperTabControlPanel2.Controls.Add(Me.btnNewAudit)
        Me.SuperTabControlPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel2.Location = New System.Drawing.Point(117, 0)
        Me.SuperTabControlPanel2.Name = "SuperTabControlPanel2"
        Me.SuperTabControlPanel2.Size = New System.Drawing.Size(897, 626)
        Me.SuperTabControlPanel2.TabIndex = 2
        Me.SuperTabControlPanel2.TabItem = Me.SuperTabItem2
        '
        'btnFromExisting
        '
        Me.btnFromExisting.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnFromExisting.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.btnFromExisting.Image = Global.VendorAudits.My.Resources.Resources.DocumentFromTemplate
        Me.btnFromExisting.Location = New System.Drawing.Point(243, 21)
        Me.btnFromExisting.Name = "btnFromExisting"
        Me.btnFromExisting.Size = New System.Drawing.Size(90, 85)
        Me.btnFromExisting.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnFromExisting.TabIndex = 2
        Me.btnFromExisting.Text = "New From Existing"
        '
        'btnNewVendor
        '
        Me.btnNewVendor.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnNewVendor.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.btnNewVendor.Image = Global.VendorAudits.My.Resources.Resources.User2New
        Me.btnNewVendor.Location = New System.Drawing.Point(135, 21)
        Me.btnNewVendor.Name = "btnNewVendor"
        Me.btnNewVendor.Size = New System.Drawing.Size(91, 85)
        Me.btnNewVendor.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnNewVendor.TabIndex = 1
        Me.btnNewVendor.Text = "New Vendor"
        '
        'btnNewAudit
        '
        Me.btnNewAudit.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnNewAudit.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.btnNewAudit.Image = Global.VendorAudits.My.Resources.Resources.new_page1
        Me.btnNewAudit.Location = New System.Drawing.Point(33, 21)
        Me.btnNewAudit.Name = "btnNewAudit"
        Me.btnNewAudit.Size = New System.Drawing.Size(86, 85)
        Me.btnNewAudit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnNewAudit.TabIndex = 0
        Me.btnNewAudit.Text = "Blank Audit"
        '
        'SuperTabItem2
        '
        Me.SuperTabItem2.AttachedControl = Me.SuperTabControlPanel2
        Me.SuperTabItem2.GlobalItem = False
        Me.SuperTabItem2.KeyTips = "N"
        Me.SuperTabItem2.Name = "SuperTabItem2"
        Me.SuperTabItem2.Shortcuts.Add(DevComponents.DotNetBar.eShortcut.F1)
        Me.SuperTabItem2.Text = "New"
        '
        'SuperTabControlPanel5
        '
        Me.SuperTabControlPanel5.Controls.Add(Me.ContextMenuBar1)
        Me.SuperTabControlPanel5.Controls.Add(Me.btnLoadCategories)
        Me.SuperTabControlPanel5.Controls.Add(Me.treeCategories)
        Me.SuperTabControlPanel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel5.Location = New System.Drawing.Point(117, 0)
        Me.SuperTabControlPanel5.Name = "SuperTabControlPanel5"
        Me.SuperTabControlPanel5.Size = New System.Drawing.Size(897, 626)
        Me.SuperTabControlPanel5.TabIndex = 0
        Me.SuperTabControlPanel5.TabItem = Me.tabCategories
        '
        'ContextMenuBar1
        '
        Me.ContextMenuBar1.AntiAlias = True
        Me.ContextMenuBar1.DockSide = DevComponents.DotNetBar.eDockSide.Document
        Me.ContextMenuBar1.Font = New System.Drawing.Font("Segoe UI", 8.765218!)
        Me.ContextMenuBar1.IsMaximized = False
        Me.ContextMenuBar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.mnuCategories})
        Me.ContextMenuBar1.Location = New System.Drawing.Point(257, 10)
        Me.ContextMenuBar1.Name = "ContextMenuBar1"
        Me.ContextMenuBar1.Size = New System.Drawing.Size(75, 25)
        Me.ContextMenuBar1.Stretch = True
        Me.ContextMenuBar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.ContextMenuBar1.TabIndex = 3
        Me.ContextMenuBar1.TabStop = False
        Me.ContextMenuBar1.Text = "ContextMenuBar1"
        '
        'mnuCategories
        '
        Me.mnuCategories.AutoExpandOnClick = True
        Me.mnuCategories.Name = "mnuCategories"
        Me.mnuCategories.SubItems.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.mnuExpandAll, Me.mnuCollapse, Me.btnRemoveCat})
        Me.mnuCategories.Text = "ButtonItem2"
        '
        'mnuExpandAll
        '
        Me.mnuExpandAll.AutoCheckOnClick = True
        Me.mnuExpandAll.Name = "mnuExpandAll"
        Me.mnuExpandAll.Text = "Expand All Categories"
        '
        'mnuCollapse
        '
        Me.mnuCollapse.AutoCheckOnClick = True
        Me.mnuCollapse.BeginGroup = True
        Me.mnuCollapse.Name = "mnuCollapse"
        Me.mnuCollapse.Text = "Collapse All"
        '
        'btnRemoveCat
        '
        Me.btnRemoveCat.BeginGroup = True
        Me.btnRemoveCat.Name = "btnRemoveCat"
        Me.btnRemoveCat.Text = "Remove Category"
        '
        'treeCategories
        '
        Me.treeCategories.AccessibleRole = System.Windows.Forms.AccessibleRole.Outline
        Me.treeCategories.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.treeCategories.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.treeCategories.BackgroundStyle.Class = "TreeBorderKey"
        Me.treeCategories.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.treeCategories.Columns.Add(Me.ColumnHeader5)
        Me.treeCategories.Columns.Add(Me.ColumnHeader6)
        Me.treeCategories.Columns.Add(Me.ColumnHeader7)
        Me.treeCategories.Columns.Add(Me.ColumnHeader11)
        Me.treeCategories.Columns.Add(Me.ColumnHeader8)
        Me.ContextMenuBar1.SetContextMenuEx(Me.treeCategories, Me.mnuCategories)
        Me.treeCategories.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.treeCategories.ForeColor = System.Drawing.Color.Black
        Me.treeCategories.GridRowLines = True
        Me.treeCategories.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        Me.treeCategories.Location = New System.Drawing.Point(3, 40)
        Me.treeCategories.Name = "treeCategories"
        Me.treeCategories.NodesConnector = Me.NodeConnector2
        Me.treeCategories.NodeStyle = Me.ElementStyle2
        Me.treeCategories.PathSeparator = ";"
        Me.treeCategories.Size = New System.Drawing.Size(882, 574)
        Me.treeCategories.Styles.Add(Me.ElementStyle2)
        Me.treeCategories.TabIndex = 1
        Me.treeCategories.Text = "AdvTree1"
        '
        'ColumnHeader5
        '
        Me.ColumnHeader5.Name = "ColumnHeader5"
        Me.ColumnHeader5.Text = "Item"
        Me.ColumnHeader5.Width.Absolute = 75
        '
        'ColumnHeader6
        '
        Me.ColumnHeader6.Name = "ColumnHeader6"
        Me.ColumnHeader6.Text = "Category"
        Me.ColumnHeader6.Width.Absolute = 275
        '
        'ColumnHeader7
        '
        Me.ColumnHeader7.Name = "ColumnHeader7"
        Me.ColumnHeader7.Text = "Section"
        Me.ColumnHeader7.Width.Absolute = 70
        '
        'ColumnHeader11
        '
        Me.ColumnHeader11.Name = "ColumnHeader11"
        Me.ColumnHeader11.Text = "Result"
        Me.ColumnHeader11.Width.Absolute = 75
        '
        'ColumnHeader8
        '
        Me.ColumnHeader8.Name = "ColumnHeader8"
        Me.ColumnHeader8.StretchToFill = True
        Me.ColumnHeader8.Text = "Description"
        Me.ColumnHeader8.Width.Absolute = 200
        Me.ColumnHeader8.Width.AutoSize = True
        '
        'NodeConnector2
        '
        Me.NodeConnector2.LineColor = System.Drawing.Color.FromArgb(CType(CType(135, Byte), Integer), CType(CType(135, Byte), Integer), CType(CType(135, Byte), Integer))
        '
        'ElementStyle2
        '
        Me.ElementStyle2.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ElementStyle2.Name = "ElementStyle2"
        Me.ElementStyle2.TextColor = System.Drawing.Color.Black
        '
        'btnLoadCategories
        '
        Me.btnLoadCategories.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnLoadCategories.AutoExpandOnClick = True
        Me.btnLoadCategories.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.btnLoadCategories.Location = New System.Drawing.Point(3, 3)
        Me.btnLoadCategories.Name = "btnLoadCategories"
        Me.btnLoadCategories.Size = New System.Drawing.Size(162, 31)
        Me.btnLoadCategories.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnLoadCategories.SubItems.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.btnAllCategories, Me.btnSelectCategories})
        Me.btnLoadCategories.TabIndex = 2
        Me.btnLoadCategories.Text = "Load Categories"
        '
        'btnAllCategories
        '
        Me.btnAllCategories.Name = "btnAllCategories"
        Me.btnAllCategories.Text = "All Categories"
        '
        'btnSelectCategories
        '
        Me.btnSelectCategories.Name = "btnSelectCategories"
        Me.btnSelectCategories.Text = "Select Categories..."
        '
        'tabCategories
        '
        Me.tabCategories.AttachedControl = Me.SuperTabControlPanel5
        Me.tabCategories.BeginGroup = True
        Me.tabCategories.GlobalItem = False
        Me.tabCategories.Name = "tabCategories"
        Me.tabCategories.Shortcuts.Add(DevComponents.DotNetBar.eShortcut.F5)
        Me.tabCategories.Text = "Categories"
        '
        'SuperTabControlPanel4
        '
        Me.SuperTabControlPanel4.BackgroundImage = CType(resources.GetObject("SuperTabControlPanel4.BackgroundImage"), System.Drawing.Image)
        Me.SuperTabControlPanel4.BackgroundImagePosition = DevComponents.DotNetBar.eStyleBackgroundImage.BottomRight
        Me.SuperTabControlPanel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel4.Location = New System.Drawing.Point(117, 0)
        Me.SuperTabControlPanel4.Name = "SuperTabControlPanel4"
        Me.SuperTabControlPanel4.Size = New System.Drawing.Size(897, 626)
        Me.SuperTabControlPanel4.TabIndex = 4
        Me.SuperTabControlPanel4.TabItem = Me.SuperTabItem4
        '
        'SuperTabItem4
        '
        Me.SuperTabItem4.AttachedControl = Me.SuperTabControlPanel4
        Me.SuperTabItem4.GlobalItem = False
        Me.SuperTabItem4.KeyTips = "H"
        Me.SuperTabItem4.Name = "SuperTabItem4"
        Me.SuperTabItem4.Text = "Help"
        '
        'SuperTabControlPanel1
        '
        Me.SuperTabControlPanel1.Controls.Add(Me.treeRecent)
        Me.SuperTabControlPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel1.Location = New System.Drawing.Point(117, 0)
        Me.SuperTabControlPanel1.Name = "SuperTabControlPanel1"
        Me.SuperTabControlPanel1.Size = New System.Drawing.Size(897, 626)
        Me.SuperTabControlPanel1.TabIndex = 1
        Me.SuperTabControlPanel1.TabItem = Me.SuperTabItem1
        '
        'treeRecent
        '
        Me.treeRecent.AccessibleRole = System.Windows.Forms.AccessibleRole.Outline
        Me.treeRecent.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.treeRecent.BackgroundStyle.Class = "TreeBorderKey"
        Me.treeRecent.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.treeRecent.Columns.Add(Me.ColumnHeader1)
        Me.treeRecent.Columns.Add(Me.ColumnHeader2)
        Me.treeRecent.Columns.Add(Me.ColumnHeader3)
        Me.treeRecent.Columns.Add(Me.ColumnHeader4)
        Me.treeRecent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.treeRecent.ForeColor = System.Drawing.Color.Black
        Me.treeRecent.GridLinesColor = System.Drawing.Color.Black
        Me.treeRecent.GridRowLines = True
        Me.treeRecent.HotTracking = True
        Me.treeRecent.Indent = 10
        Me.treeRecent.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        Me.treeRecent.Location = New System.Drawing.Point(0, 0)
        Me.treeRecent.Name = "treeRecent"
        Me.treeRecent.NodesConnector = Me.NodeConnector1
        Me.treeRecent.NodeStyle = Me.ElementStyle1
        Me.treeRecent.NodeStyleSelected = Me.ElementStyle3
        Me.treeRecent.PathSeparator = ";"
        Me.treeRecent.SelectionBoxStyle = DevComponents.AdvTree.eSelectionStyle.NodeMarker
        Me.treeRecent.Size = New System.Drawing.Size(897, 626)
        Me.treeRecent.Styles.Add(Me.ElementStyle1)
        Me.treeRecent.Styles.Add(Me.ElementStyle3)
        Me.treeRecent.TabIndex = 0
        Me.treeRecent.Text = "AdvTree1"
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Name = "ColumnHeader1"
        Me.ColumnHeader1.Text = "Audit ID"
        Me.ColumnHeader1.Width.Absolute = 125
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Name = "ColumnHeader2"
        Me.ColumnHeader2.Text = "Audit Date"
        Me.ColumnHeader2.Width.Absolute = 100
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Name = "ColumnHeader3"
        Me.ColumnHeader3.Text = "Vendor"
        Me.ColumnHeader3.Width.Absolute = 200
        '
        'ColumnHeader4
        '
        Me.ColumnHeader4.Name = "ColumnHeader4"
        Me.ColumnHeader4.StretchToFill = True
        Me.ColumnHeader4.Text = "Location"
        Me.ColumnHeader4.Width.Absolute = 250
        Me.ColumnHeader4.Width.AutoSize = True
        '
        'NodeConnector1
        '
        Me.NodeConnector1.LineColor = System.Drawing.Color.FromArgb(CType(CType(135, Byte), Integer), CType(CType(135, Byte), Integer), CType(CType(135, Byte), Integer))
        '
        'ElementStyle1
        '
        Me.ElementStyle1.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ElementStyle1.Name = "ElementStyle1"
        Me.ElementStyle1.TextColor = System.Drawing.Color.Black
        '
        'ElementStyle3
        '
        Me.ElementStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(77, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(152, Byte), Integer))
        Me.ElementStyle3.BackColor2 = System.Drawing.Color.Navy
        Me.ElementStyle3.BackColorGradientAngle = 90
        Me.ElementStyle3.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.ElementStyle3.BorderBottomWidth = 1
        Me.ElementStyle3.BorderColor = System.Drawing.Color.Navy
        Me.ElementStyle3.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.ElementStyle3.BorderLeftWidth = 1
        Me.ElementStyle3.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.ElementStyle3.BorderRightWidth = 1
        Me.ElementStyle3.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.ElementStyle3.BorderTopWidth = 1
        Me.ElementStyle3.CornerDiameter = 4
        Me.ElementStyle3.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ElementStyle3.Description = "BlueNight"
        Me.ElementStyle3.Name = "ElementStyle3"
        Me.ElementStyle3.PaddingBottom = 1
        Me.ElementStyle3.PaddingLeft = 1
        Me.ElementStyle3.PaddingRight = 1
        Me.ElementStyle3.PaddingTop = 1
        Me.ElementStyle3.TextColor = System.Drawing.Color.White
        '
        'SuperTabItem1
        '
        Me.SuperTabItem1.AttachedControl = Me.SuperTabControlPanel1
        Me.SuperTabItem1.BeginGroup = True
        Me.SuperTabItem1.GlobalItem = False
        Me.SuperTabItem1.KeyTips = "R"
        Me.SuperTabItem1.Name = "SuperTabItem1"
        Me.SuperTabItem1.Text = "Recent"
        '
        'btnSave
        '
        Me.btnSave.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.btnSave.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue
        Me.btnSave.Command = Me.cmdSave
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.ImagePaddingHorizontal = 18
        Me.btnSave.ImagePaddingVertical = 10
        Me.btnSave.KeyTips = "S"
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Shortcuts.Add(DevComponents.DotNetBar.eShortcut.CtrlS)
        Me.btnSave.Stretch = True
        Me.btnSave.Text = "Save"
        '
        'cmdSave
        '
        Me.cmdSave.Name = "cmdSave"
        '
        'btnDelete
        '
        Me.btnDelete.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.btnDelete.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue
        Me.btnDelete.Image = Global.VendorAudits.My.Resources.Resources.Delete1
        Me.btnDelete.ImagePaddingHorizontal = 18
        Me.btnDelete.ImagePaddingVertical = 10
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Stretch = True
        Me.btnDelete.Text = "Delete"
        '
        'btnSend
        '
        Me.btnSend.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.btnSend.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue
        Me.btnSend.Image = Global.VendorAudits.My.Resources.Resources.Mail
        Me.btnSend.ImagePaddingHorizontal = 18
        Me.btnSend.ImagePaddingVertical = 10
        Me.btnSend.Name = "btnSend"
        Me.btnSend.Stretch = True
        Me.btnSend.Text = "Send..."
        Me.btnSend.Tooltip = "Send audit via Email"
        '
        'btnOpen
        '
        Me.btnOpen.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.btnOpen.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue
        Me.btnOpen.Image = CType(resources.GetObject("btnOpen.Image"), System.Drawing.Image)
        Me.btnOpen.ImagePaddingHorizontal = 18
        Me.btnOpen.ImagePaddingVertical = 10
        Me.btnOpen.KeyTips = "O"
        Me.btnOpen.Name = "btnOpen"
        Me.btnOpen.Shortcuts.Add(DevComponents.DotNetBar.eShortcut.CtrlO)
        Me.btnOpen.Stretch = True
        Me.btnOpen.Text = "Open"
        '
        'btnClose
        '
        Me.btnClose.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.btnClose.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.ImagePaddingHorizontal = 18
        Me.btnClose.ImagePaddingVertical = 10
        Me.btnClose.KeyTips = "C"
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Shortcuts.Add(DevComponents.DotNetBar.eShortcut.CtrlC)
        Me.btnClose.Stretch = True
        Me.btnClose.Text = "Close"
        '
        'LabelItem1
        '
        Me.LabelItem1.Name = "LabelItem1"
        Me.LabelItem1.Text = "READY"
        '
        'MetroStatusBar1
        '
        Me.MetroStatusBar1.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.MetroStatusBar1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.MetroStatusBar1.ContainerControlProcessDialogKey = True
        Me.MetroStatusBar1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.MetroStatusBar1.DragDropSupport = True
        Me.MetroStatusBar1.Font = New System.Drawing.Font("Segoe UI", 10.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MetroStatusBar1.ForeColor = System.Drawing.Color.Black
        Me.MetroStatusBar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.LabelItem1})
        Me.MetroStatusBar1.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        Me.MetroStatusBar1.Location = New System.Drawing.Point(0, 628)
        Me.MetroStatusBar1.Name = "MetroStatusBar1"
        Me.MetroStatusBar1.Size = New System.Drawing.Size(1014, 22)
        Me.MetroStatusBar1.TabIndex = 2
        Me.MetroStatusBar1.Text = "X"
        '
        'MetroShell1
        '
        Me.MetroShell1.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.MetroShell1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.MetroShell1.Controls.Add(Me.panQuality)
        Me.MetroShell1.Controls.Add(Me.panMainInfo)
        Me.MetroShell1.Controls.Add(Me.panOtherInfo)
        Me.MetroShell1.Controls.Add(Me.panContactInfo)
        Me.MetroShell1.Dock = System.Windows.Forms.DockStyle.Top
        Me.MetroShell1.ForeColor = System.Drawing.Color.Black
        Me.MetroShell1.HelpButtonText = Nothing
        Me.MetroShell1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.btnFile, Me.tabMainInfo, Me.MetroTabItem2, Me.MetroTabItem3, Me.MetroTabItem4, Me.MetroTabItem5})
        Me.MetroShell1.KeyTipsFont = New System.Drawing.Font("Tahoma", 7.0!)
        Me.MetroShell1.Location = New System.Drawing.Point(0, 0)
        Me.MetroShell1.Name = "MetroShell1"
        Me.MetroShell1.QuickToolbarItems.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.ButtonItem1})
        Me.MetroShell1.Size = New System.Drawing.Size(1014, 588)
        Me.MetroShell1.SystemText.MaximizeRibbonText = "&Maximize the Ribbon"
        Me.MetroShell1.SystemText.MinimizeRibbonText = "Mi&nimize the Ribbon"
        Me.MetroShell1.SystemText.QatAddItemText = "&Add to Quick Access Toolbar"
        Me.MetroShell1.SystemText.QatCustomizeMenuLabel = "<b>Customize Quick Access Toolbar</b>"
        Me.MetroShell1.SystemText.QatCustomizeText = "&Customize Quick Access Toolbar..."
        Me.MetroShell1.SystemText.QatDialogAddButton = "&Add >>"
        Me.MetroShell1.SystemText.QatDialogCancelButton = "Cancel"
        Me.MetroShell1.SystemText.QatDialogCaption = "Customize Quick Access Toolbar"
        Me.MetroShell1.SystemText.QatDialogCategoriesLabel = "&Choose commands from:"
        Me.MetroShell1.SystemText.QatDialogOkButton = "OK"
        Me.MetroShell1.SystemText.QatDialogPlacementCheckbox = "&Place Quick Access Toolbar below the Ribbon"
        Me.MetroShell1.SystemText.QatDialogRemoveButton = "&Remove"
        Me.MetroShell1.SystemText.QatPlaceAboveRibbonText = "&Place Quick Access Toolbar above the Ribbon"
        Me.MetroShell1.SystemText.QatPlaceBelowRibbonText = "&Place Quick Access Toolbar below the Ribbon"
        Me.MetroShell1.SystemText.QatRemoveItemText = "&Remove from Quick Access Toolbar"
        Me.MetroShell1.TabIndex = 0
        Me.MetroShell1.TabStripFont = New System.Drawing.Font("Segoe UI", 10.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MetroShell1.Text = "MetroShell1"
        '
        'panQuality
        '
        Me.panQuality.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.panQuality.Controls.Add(Me.chkCommentsYes)
        Me.panQuality.Controls.Add(Me.chkReviewCompleteNo)
        Me.panQuality.Controls.Add(Me.chkReviewCompleteYes)
        Me.panQuality.Controls.Add(Me.LabelX2)
        Me.panQuality.Controls.Add(Me.dtiQualityRevDate)
        Me.panQuality.Controls.Add(Me.LabelX10)
        Me.panQuality.Controls.Add(Me.txtQualityRev)
        Me.panQuality.Controls.Add(Me.LabelX9)
        Me.panQuality.Controls.Add(Me.txtQualityTitle)
        Me.panQuality.Controls.Add(Me.LabelX8)
        Me.panQuality.Controls.Add(Me.LabelX17)
        Me.panQuality.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panQuality.Location = New System.Drawing.Point(0, 26)
        Me.panQuality.Name = "panQuality"
        Me.panQuality.Padding = New System.Windows.Forms.Padding(3, 0, 3, 3)
        Me.panQuality.Size = New System.Drawing.Size(1014, 562)
        '
        '
        '
        Me.panQuality.Style.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.panQuality.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.panQuality.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.panQuality.TabIndex = 2
        '
        'chkCommentsYes
        '
        Me.chkCommentsYes.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.chkCommentsYes.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkCommentsYes.ForeColor = System.Drawing.Color.Black
        Me.chkCommentsYes.Location = New System.Drawing.Point(142, 219)
        Me.chkCommentsYes.Name = "chkCommentsYes"
        Me.chkCommentsYes.Size = New System.Drawing.Size(181, 23)
        Me.chkCommentsYes.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkCommentsYes.TabIndex = 5
        Me.chkCommentsYes.Text = "YES"
        '
        'chkReviewCompleteNo
        '
        Me.chkReviewCompleteNo.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.chkReviewCompleteNo.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkReviewCompleteNo.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.chkReviewCompleteNo.ForeColor = System.Drawing.Color.Black
        Me.chkReviewCompleteNo.Location = New System.Drawing.Point(142, 175)
        Me.chkReviewCompleteNo.Name = "chkReviewCompleteNo"
        Me.chkReviewCompleteNo.Size = New System.Drawing.Size(100, 23)
        Me.chkReviewCompleteNo.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkReviewCompleteNo.TabIndex = 4
        Me.chkReviewCompleteNo.Text = "NO"
        '
        'chkReviewCompleteYes
        '
        Me.chkReviewCompleteYes.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.chkReviewCompleteYes.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkReviewCompleteYes.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.chkReviewCompleteYes.ForeColor = System.Drawing.Color.Black
        Me.chkReviewCompleteYes.Location = New System.Drawing.Point(142, 145)
        Me.chkReviewCompleteYes.Name = "chkReviewCompleteYes"
        Me.chkReviewCompleteYes.Size = New System.Drawing.Size(100, 23)
        Me.chkReviewCompleteYes.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkReviewCompleteYes.TabIndex = 3
        Me.chkReviewCompleteYes.Text = "YES"
        '
        'LabelX2
        '
        Me.LabelX2.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX2.ForeColor = System.Drawing.Color.Black
        Me.LabelX2.Location = New System.Drawing.Point(12, 145)
        Me.LabelX2.Name = "LabelX2"
        Me.LabelX2.Size = New System.Drawing.Size(141, 23)
        Me.LabelX2.TabIndex = 10
        Me.LabelX2.Text = "Review Completed?"
        '
        'dtiQualityRevDate
        '
        Me.dtiQualityRevDate.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.dtiQualityRevDate.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.dtiQualityRevDate.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.dtiQualityRevDate.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown
        Me.dtiQualityRevDate.ButtonDropDown.Visible = True
        Me.dtiQualityRevDate.FocusHighlightEnabled = True
        Me.dtiQualityRevDate.ForeColor = System.Drawing.Color.Black
        Me.dtiQualityRevDate.IsPopupCalendarOpen = False
        Me.dtiQualityRevDate.Location = New System.Drawing.Point(109, 81)
        '
        '
        '
        '
        '
        '
        Me.dtiQualityRevDate.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.dtiQualityRevDate.MonthCalendar.CalendarDimensions = New System.Drawing.Size(1, 1)
        Me.dtiQualityRevDate.MonthCalendar.ClearButtonVisible = True
        '
        '
        '
        Me.dtiQualityRevDate.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.dtiQualityRevDate.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90
        Me.dtiQualityRevDate.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.dtiQualityRevDate.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.dtiQualityRevDate.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder
        Me.dtiQualityRevDate.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1
        Me.dtiQualityRevDate.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.dtiQualityRevDate.MonthCalendar.DisplayMonth = New Date(2013, 11, 1, 0, 0, 0, 0)
        '
        '
        '
        Me.dtiQualityRevDate.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.dtiQualityRevDate.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90
        Me.dtiQualityRevDate.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.dtiQualityRevDate.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.dtiQualityRevDate.MonthCalendar.TodayButtonVisible = True
        Me.dtiQualityRevDate.Name = "dtiQualityRevDate"
        Me.dtiQualityRevDate.Size = New System.Drawing.Size(131, 22)
        Me.dtiQualityRevDate.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.dtiQualityRevDate.TabIndex = 2
        '
        'LabelX10
        '
        Me.LabelX10.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX10.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX10.ForeColor = System.Drawing.Color.Black
        Me.LabelX10.Location = New System.Drawing.Point(12, 83)
        Me.LabelX10.Name = "LabelX10"
        Me.LabelX10.Size = New System.Drawing.Size(91, 23)
        Me.LabelX10.TabIndex = 6
        Me.LabelX10.Text = "Revision Date"
        '
        'txtQualityRev
        '
        Me.txtQualityRev.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtQualityRev.Border.Class = "TextBoxBorder"
        Me.txtQualityRev.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtQualityRev.DisabledBackColor = System.Drawing.Color.White
        Me.txtQualityRev.FocusHighlightEnabled = True
        Me.txtQualityRev.ForeColor = System.Drawing.Color.Black
        Me.txtQualityRev.Location = New System.Drawing.Point(109, 50)
        Me.txtQualityRev.Name = "txtQualityRev"
        Me.txtQualityRev.Size = New System.Drawing.Size(131, 22)
        Me.txtQualityRev.TabIndex = 1
        '
        'LabelX9
        '
        Me.LabelX9.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX9.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX9.ForeColor = System.Drawing.Color.Black
        Me.LabelX9.Location = New System.Drawing.Point(12, 49)
        Me.LabelX9.Name = "LabelX9"
        Me.LabelX9.Size = New System.Drawing.Size(75, 23)
        Me.LabelX9.TabIndex = 4
        Me.LabelX9.Text = "Revision"
        '
        'txtQualityTitle
        '
        Me.txtQualityTitle.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtQualityTitle.Border.Class = "TextBoxBorder"
        Me.txtQualityTitle.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtQualityTitle.DisabledBackColor = System.Drawing.Color.White
        Me.txtQualityTitle.FocusHighlightEnabled = True
        Me.txtQualityTitle.ForeColor = System.Drawing.Color.Black
        Me.txtQualityTitle.Location = New System.Drawing.Point(109, 19)
        Me.txtQualityTitle.Name = "txtQualityTitle"
        Me.txtQualityTitle.Size = New System.Drawing.Size(327, 22)
        Me.txtQualityTitle.TabIndex = 0
        '
        'LabelX8
        '
        Me.LabelX8.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX8.ForeColor = System.Drawing.Color.Black
        Me.LabelX8.Location = New System.Drawing.Point(12, 18)
        Me.LabelX8.Name = "LabelX8"
        Me.LabelX8.Size = New System.Drawing.Size(75, 23)
        Me.LabelX8.TabIndex = 2
        Me.LabelX8.Text = "Title"
        '
        'LabelX17
        '
        Me.LabelX17.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX17.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX17.ForeColor = System.Drawing.Color.Black
        Me.LabelX17.Location = New System.Drawing.Point(12, 219)
        Me.LabelX17.Name = "LabelX17"
        Me.LabelX17.Size = New System.Drawing.Size(141, 23)
        Me.LabelX17.TabIndex = 11
        Me.LabelX17.Text = "Comments Attached"
        '
        'panMainInfo
        '
        Me.panMainInfo.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Windows7
        Me.panMainInfo.Controls.Add(Me.Line1)
        Me.panMainInfo.Controls.Add(Me.txtApprovedToSupply)
        Me.panMainInfo.Controls.Add(Me.LabelX7)
        Me.panMainInfo.Controls.Add(Me.chkAudit)
        Me.panMainInfo.Controls.Add(Me.chkSurvey)
        Me.panMainInfo.Controls.Add(Me.txtEvaluationPer)
        Me.panMainInfo.Controls.Add(Me.LabelX6)
        Me.panMainInfo.Controls.Add(Me.chkMaterial)
        Me.panMainInfo.Controls.Add(Me.chkServices)
        Me.panMainInfo.Controls.Add(Me.btnSelectVendor)
        Me.panMainInfo.Controls.Add(Me.txtPerformedBy)
        Me.panMainInfo.Controls.Add(Me.LabelX5)
        Me.panMainInfo.Controls.Add(Me.LabelX4)
        Me.panMainInfo.Controls.Add(Me.dtiAuditDate)
        Me.panMainInfo.Controls.Add(Me.txtIssuedTo)
        Me.panMainInfo.Controls.Add(Me.LabelX3)
        Me.panMainInfo.Controls.Add(Me.txtVendorID)
        Me.panMainInfo.Controls.Add(Me.txtAuditID)
        Me.panMainInfo.Controls.Add(Me.LabelX1)
        Me.panMainInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panMainInfo.Location = New System.Drawing.Point(0, 26)
        Me.panMainInfo.Name = "panMainInfo"
        Me.panMainInfo.Padding = New System.Windows.Forms.Padding(3, 0, 3, 3)
        Me.panMainInfo.Size = New System.Drawing.Size(1014, 562)
        '
        '
        '
        Me.panMainInfo.Style.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.panMainInfo.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.panMainInfo.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.panMainInfo.TabIndex = 1
        Me.panMainInfo.Visible = False
        '
        'Line1
        '
        Me.Line1.BackColor = System.Drawing.Color.White
        Me.Line1.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot
        Me.Line1.ForeColor = System.Drawing.Color.Black
        Me.Line1.Location = New System.Drawing.Point(834, 79)
        Me.Line1.Name = "Line1"
        Me.Line1.Size = New System.Drawing.Size(155, 10)
        Me.Line1.TabIndex = 21
        Me.Line1.Text = "Line1"
        '
        'txtApprovedToSupply
        '
        Me.txtApprovedToSupply.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtApprovedToSupply.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtApprovedToSupply.Border.Class = "TextBoxBorder"
        Me.txtApprovedToSupply.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtApprovedToSupply.DisabledBackColor = System.Drawing.Color.White
        Me.txtApprovedToSupply.FocusHighlightEnabled = True
        Me.txtApprovedToSupply.ForeColor = System.Drawing.Color.Black
        Me.txtApprovedToSupply.Location = New System.Drawing.Point(109, 361)
        Me.txtApprovedToSupply.Multiline = True
        Me.txtApprovedToSupply.Name = "txtApprovedToSupply"
        Me.txtApprovedToSupply.Size = New System.Drawing.Size(879, 136)
        Me.txtApprovedToSupply.TabIndex = 6
        '
        'LabelX7
        '
        Me.LabelX7.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX7.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX7.ForeColor = System.Drawing.Color.Black
        Me.LabelX7.Location = New System.Drawing.Point(12, 361)
        Me.LabelX7.Name = "LabelX7"
        Me.LabelX7.Size = New System.Drawing.Size(91, 39)
        Me.LabelX7.TabIndex = 19
        Me.LabelX7.Text = "Approved To Supply"
        Me.LabelX7.WordWrap = True
        '
        'chkAudit
        '
        Me.chkAudit.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.chkAudit.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkAudit.CheckBoxPosition = DevComponents.DotNetBar.eCheckBoxPosition.Right
        Me.chkAudit.ForeColor = System.Drawing.Color.Black
        Me.chkAudit.Location = New System.Drawing.Point(867, 124)
        Me.chkAudit.Name = "chkAudit"
        Me.chkAudit.Size = New System.Drawing.Size(121, 23)
        Me.chkAudit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkAudit.TabIndex = 12
        Me.chkAudit.Text = "Audit"
        '
        'chkSurvey
        '
        Me.chkSurvey.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.chkSurvey.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkSurvey.CheckBoxPosition = DevComponents.DotNetBar.eCheckBoxPosition.Right
        Me.chkSurvey.ForeColor = System.Drawing.Color.Black
        Me.chkSurvey.Location = New System.Drawing.Point(867, 95)
        Me.chkSurvey.Name = "chkSurvey"
        Me.chkSurvey.Size = New System.Drawing.Size(121, 23)
        Me.chkSurvey.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkSurvey.TabIndex = 11
        Me.chkSurvey.Text = "Survey"
        '
        'txtEvaluationPer
        '
        Me.txtEvaluationPer.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtEvaluationPer.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtEvaluationPer.Border.Class = "TextBoxBorder"
        Me.txtEvaluationPer.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtEvaluationPer.DisabledBackColor = System.Drawing.Color.White
        Me.txtEvaluationPer.FocusHighlightEnabled = True
        Me.txtEvaluationPer.ForeColor = System.Drawing.Color.Black
        Me.txtEvaluationPer.Location = New System.Drawing.Point(109, 191)
        Me.txtEvaluationPer.Multiline = True
        Me.txtEvaluationPer.Name = "txtEvaluationPer"
        Me.txtEvaluationPer.Size = New System.Drawing.Size(879, 149)
        Me.txtEvaluationPer.TabIndex = 5
        '
        'LabelX6
        '
        Me.LabelX6.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX6.ForeColor = System.Drawing.Color.Black
        Me.LabelX6.Location = New System.Drawing.Point(12, 190)
        Me.LabelX6.Name = "LabelX6"
        Me.LabelX6.Size = New System.Drawing.Size(91, 23)
        Me.LabelX6.TabIndex = 15
        Me.LabelX6.Text = "Evaluation Per"
        '
        'chkMaterial
        '
        Me.chkMaterial.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.chkMaterial.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkMaterial.CheckBoxPosition = DevComponents.DotNetBar.eCheckBoxPosition.Right
        Me.chkMaterial.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.chkMaterial.ForeColor = System.Drawing.Color.Black
        Me.chkMaterial.Location = New System.Drawing.Point(826, 46)
        Me.chkMaterial.Name = "chkMaterial"
        Me.chkMaterial.Size = New System.Drawing.Size(162, 23)
        Me.chkMaterial.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkMaterial.TabIndex = 10
        Me.chkMaterial.Text = "Material Supplier"
        '
        'chkServices
        '
        Me.chkServices.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.chkServices.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkServices.CheckBoxPosition = DevComponents.DotNetBar.eCheckBoxPosition.Right
        Me.chkServices.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.chkServices.ForeColor = System.Drawing.Color.Black
        Me.chkServices.Location = New System.Drawing.Point(826, 17)
        Me.chkServices.Name = "chkServices"
        Me.chkServices.Size = New System.Drawing.Size(162, 23)
        Me.chkServices.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkServices.TabIndex = 9
        Me.chkServices.Text = "Services Supplier"
        '
        'btnSelectVendor
        '
        Me.btnSelectVendor.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnSelectVendor.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.btnSelectVendor.Location = New System.Drawing.Point(6, 47)
        Me.btnSelectVendor.Name = "btnSelectVendor"
        Me.btnSelectVendor.Size = New System.Drawing.Size(90, 29)
        Me.btnSelectVendor.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnSelectVendor.TabIndex = 16
        Me.btnSelectVendor.Text = "Vendor"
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
        Me.txtPerformedBy.FocusHighlightEnabled = True
        Me.txtPerformedBy.ForeColor = System.Drawing.Color.Black
        Me.txtPerformedBy.Location = New System.Drawing.Point(109, 145)
        Me.txtPerformedBy.Name = "txtPerformedBy"
        Me.txtPerformedBy.Size = New System.Drawing.Size(397, 22)
        Me.txtPerformedBy.TabIndex = 4
        '
        'LabelX5
        '
        Me.LabelX5.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX5.ForeColor = System.Drawing.Color.Black
        Me.LabelX5.Location = New System.Drawing.Point(12, 144)
        Me.LabelX5.Name = "LabelX5"
        Me.LabelX5.Size = New System.Drawing.Size(91, 23)
        Me.LabelX5.TabIndex = 8
        Me.LabelX5.Text = "Performed By"
        '
        'LabelX4
        '
        Me.LabelX4.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX4.ForeColor = System.Drawing.Color.Black
        Me.LabelX4.Location = New System.Drawing.Point(12, 111)
        Me.LabelX4.Name = "LabelX4"
        Me.LabelX4.Size = New System.Drawing.Size(75, 23)
        Me.LabelX4.TabIndex = 7
        Me.LabelX4.Text = "Issued To"
        '
        'dtiAuditDate
        '
        Me.dtiAuditDate.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.dtiAuditDate.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.dtiAuditDate.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.dtiAuditDate.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown
        Me.dtiAuditDate.ButtonDropDown.Visible = True
        Me.dtiAuditDate.FocusHighlightEnabled = True
        Me.dtiAuditDate.ForeColor = System.Drawing.Color.Black
        Me.dtiAuditDate.IsPopupCalendarOpen = False
        Me.dtiAuditDate.Location = New System.Drawing.Point(109, 81)
        '
        '
        '
        '
        '
        '
        Me.dtiAuditDate.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.dtiAuditDate.MonthCalendar.CalendarDimensions = New System.Drawing.Size(1, 1)
        Me.dtiAuditDate.MonthCalendar.ClearButtonVisible = True
        '
        '
        '
        Me.dtiAuditDate.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.dtiAuditDate.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90
        Me.dtiAuditDate.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.dtiAuditDate.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.dtiAuditDate.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder
        Me.dtiAuditDate.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1
        Me.dtiAuditDate.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.dtiAuditDate.MonthCalendar.DisplayMonth = New Date(2013, 11, 1, 0, 0, 0, 0)
        '
        '
        '
        Me.dtiAuditDate.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.dtiAuditDate.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90
        Me.dtiAuditDate.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.dtiAuditDate.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.dtiAuditDate.MonthCalendar.TodayButtonVisible = True
        Me.dtiAuditDate.Name = "dtiAuditDate"
        Me.dtiAuditDate.Size = New System.Drawing.Size(166, 22)
        Me.dtiAuditDate.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.dtiAuditDate.TabIndex = 2
        Me.dtiAuditDate.Tag = "AuditDate"
        '
        'txtIssuedTo
        '
        Me.txtIssuedTo.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtIssuedTo.Border.Class = "TextBoxBorder"
        Me.txtIssuedTo.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtIssuedTo.DisabledBackColor = System.Drawing.Color.White
        Me.txtIssuedTo.FocusHighlightEnabled = True
        Me.txtIssuedTo.ForeColor = System.Drawing.Color.Black
        Me.txtIssuedTo.Location = New System.Drawing.Point(109, 112)
        Me.txtIssuedTo.Name = "txtIssuedTo"
        Me.txtIssuedTo.Size = New System.Drawing.Size(397, 22)
        Me.txtIssuedTo.TabIndex = 3
        '
        'LabelX3
        '
        Me.LabelX3.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX3.ForeColor = System.Drawing.Color.Black
        Me.LabelX3.Location = New System.Drawing.Point(12, 78)
        Me.LabelX3.Name = "LabelX3"
        Me.LabelX3.Size = New System.Drawing.Size(75, 23)
        Me.LabelX3.TabIndex = 4
        Me.LabelX3.Text = "Audit Date"
        '
        'txtVendorID
        '
        Me.txtVendorID.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtVendorID.Border.Class = "TextBoxBorder"
        Me.txtVendorID.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtVendorID.DisabledBackColor = System.Drawing.Color.White
        Me.txtVendorID.FocusHighlightEnabled = True
        Me.txtVendorID.ForeColor = System.Drawing.Color.Black
        Me.txtVendorID.Location = New System.Drawing.Point(109, 50)
        Me.txtVendorID.Name = "txtVendorID"
        Me.txtVendorID.Size = New System.Drawing.Size(397, 22)
        Me.txtVendorID.TabIndex = 1
        Me.txtVendorID.Tag = "65"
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
        Me.txtAuditID.FocusHighlightEnabled = True
        Me.txtAuditID.ForeColor = System.Drawing.Color.Black
        Me.txtAuditID.Location = New System.Drawing.Point(109, 19)
        Me.txtAuditID.Name = "txtAuditID"
        Me.txtAuditID.Size = New System.Drawing.Size(131, 22)
        Me.txtAuditID.TabIndex = 0
        '
        'LabelX1
        '
        Me.LabelX1.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX1.ForeColor = System.Drawing.Color.Black
        Me.LabelX1.Location = New System.Drawing.Point(12, 18)
        Me.LabelX1.Name = "LabelX1"
        Me.LabelX1.Size = New System.Drawing.Size(75, 23)
        Me.LabelX1.TabIndex = 0
        Me.LabelX1.Text = "Audit ID"
        '
        'panOtherInfo
        '
        Me.panOtherInfo.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.panOtherInfo.Controls.Add(Me.btnRemoveDoc)
        Me.panOtherInfo.Controls.Add(Me.cmboApprovedBy)
        Me.panOtherInfo.Controls.Add(Me.cmboReviewedBy)
        Me.panOtherInfo.Controls.Add(Me.TextBoxX1)
        Me.panOtherInfo.Controls.Add(Me.LabelX23)
        Me.panOtherInfo.Controls.Add(Me.btnViewDoc)
        Me.panOtherInfo.Controls.Add(Me.Line5)
        Me.panOtherInfo.Controls.Add(Me.lstDocuments)
        Me.panOtherInfo.Controls.Add(Me.btnImportDoc)
        Me.panOtherInfo.Controls.Add(Me.LabelX22)
        Me.panOtherInfo.Controls.Add(Me.txtApprovedDate)
        Me.panOtherInfo.Controls.Add(Me.LabelX16)
        Me.panOtherInfo.Controls.Add(Me.txtReviewedDate)
        Me.panOtherInfo.Controls.Add(Me.LabelX15)
        Me.panOtherInfo.Controls.Add(Me.chkApproved)
        Me.panOtherInfo.Controls.Add(Me.chkReviewed)
        Me.panOtherInfo.Controls.Add(Me.txtQIR)
        Me.panOtherInfo.Controls.Add(Me.LabelX14)
        Me.panOtherInfo.Controls.Add(Me.chkQIR)
        Me.panOtherInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panOtherInfo.Location = New System.Drawing.Point(0, 26)
        Me.panOtherInfo.Name = "panOtherInfo"
        Me.panOtherInfo.Padding = New System.Windows.Forms.Padding(3, 0, 3, 3)
        Me.panOtherInfo.Size = New System.Drawing.Size(1014, 562)
        '
        '
        '
        Me.panOtherInfo.Style.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.panOtherInfo.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.panOtherInfo.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.panOtherInfo.TabIndex = 5
        Me.panOtherInfo.Visible = False
        '
        'btnRemoveDoc
        '
        Me.btnRemoveDoc.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnRemoveDoc.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.btnRemoveDoc.Location = New System.Drawing.Point(593, 430)
        Me.btnRemoveDoc.Name = "btnRemoveDoc"
        Me.btnRemoveDoc.Size = New System.Drawing.Size(122, 36)
        Me.btnRemoveDoc.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnRemoveDoc.TabIndex = 24
        Me.btnRemoveDoc.Text = "Remove Document"
        '
        'cmboApprovedBy
        '
        Me.cmboApprovedBy.DisplayMember = "Text"
        Me.cmboApprovedBy.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmboApprovedBy.ForeColor = System.Drawing.Color.Black
        Me.cmboApprovedBy.FormattingEnabled = True
        Me.cmboApprovedBy.ItemHeight = 17
        Me.cmboApprovedBy.Items.AddRange(New Object() {Me.ComboItem4, Me.ComboItem5, Me.ComboItem6, Me.ComboItem1})
        Me.cmboApprovedBy.Location = New System.Drawing.Point(300, 86)
        Me.cmboApprovedBy.Name = "cmboApprovedBy"
        Me.cmboApprovedBy.Size = New System.Drawing.Size(136, 23)
        Me.cmboApprovedBy.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.cmboApprovedBy.TabIndex = 23
        '
        'ComboItem4
        '
        Me.ComboItem4.Text = "JPeachey"
        Me.ComboItem4.Value = "JP"
        '
        'ComboItem5
        '
        Me.ComboItem5.Text = "SMarshall"
        Me.ComboItem5.Value = "SM"
        '
        'ComboItem6
        '
        Me.ComboItem6.Text = "Suresh"
        Me.ComboItem6.Value = "SS"
        '
        'ComboItem1
        '
        Me.ComboItem1.Text = "BWhite"
        Me.ComboItem1.Value = "BW"
        '
        'cmboReviewedBy
        '
        Me.cmboReviewedBy.DisplayMember = "Text"
        Me.cmboReviewedBy.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmboReviewedBy.ForeColor = System.Drawing.Color.Black
        Me.cmboReviewedBy.FormattingEnabled = True
        Me.cmboReviewedBy.ItemHeight = 17
        Me.cmboReviewedBy.Items.AddRange(New Object() {Me.itemJP, Me.itemSM, Me.itemSS, Me.itemBW})
        Me.cmboReviewedBy.Location = New System.Drawing.Point(300, 52)
        Me.cmboReviewedBy.Name = "cmboReviewedBy"
        Me.cmboReviewedBy.Size = New System.Drawing.Size(136, 23)
        Me.cmboReviewedBy.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.cmboReviewedBy.TabIndex = 22
        '
        'itemJP
        '
        Me.itemJP.Text = "JPeachey"
        Me.itemJP.Value = "JP"
        '
        'itemSM
        '
        Me.itemSM.Text = "SMarshall"
        Me.itemSM.Value = "SM"
        '
        'itemSS
        '
        Me.itemSS.Text = "Suresh"
        Me.itemSS.Value = "SS"
        '
        'itemBW
        '
        Me.itemBW.Text = "BWhite"
        Me.itemBW.Value = "BW"
        '
        'TextBoxX1
        '
        Me.TextBoxX1.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.TextBoxX1.Border.Class = "TextBoxBorder"
        Me.TextBoxX1.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextBoxX1.DisabledBackColor = System.Drawing.Color.White
        Me.TextBoxX1.FocusHighlightEnabled = True
        Me.TextBoxX1.ForeColor = System.Drawing.Color.Black
        Me.TextBoxX1.Location = New System.Drawing.Point(129, 145)
        Me.TextBoxX1.Multiline = True
        Me.TextBoxX1.Name = "TextBoxX1"
        Me.TextBoxX1.Size = New System.Drawing.Size(738, 155)
        Me.TextBoxX1.TabIndex = 20
        '
        'LabelX23
        '
        Me.LabelX23.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX23.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX23.ForeColor = System.Drawing.Color.Black
        Me.LabelX23.Location = New System.Drawing.Point(32, 144)
        Me.LabelX23.Name = "LabelX23"
        Me.LabelX23.Size = New System.Drawing.Size(94, 41)
        Me.LabelX23.TabIndex = 21
        Me.LabelX23.Text = "Additional Comments"
        Me.LabelX23.WordWrap = True
        '
        'btnViewDoc
        '
        Me.btnViewDoc.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnViewDoc.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.btnViewDoc.Location = New System.Drawing.Point(593, 388)
        Me.btnViewDoc.Name = "btnViewDoc"
        Me.btnViewDoc.Size = New System.Drawing.Size(122, 36)
        Me.btnViewDoc.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnViewDoc.TabIndex = 19
        Me.btnViewDoc.Text = "View Document"
        '
        'Line5
        '
        Me.Line5.BackColor = System.Drawing.Color.White
        Me.Line5.ForeColor = System.Drawing.Color.Black
        Me.Line5.Location = New System.Drawing.Point(21, 111)
        Me.Line5.Name = "Line5"
        Me.Line5.Size = New System.Drawing.Size(846, 23)
        Me.Line5.TabIndex = 18
        Me.Line5.Text = "Line5"
        '
        'lstDocuments
        '
        Me.lstDocuments.BackColor = System.Drawing.Color.White
        Me.lstDocuments.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader10})
        Me.lstDocuments.ForeColor = System.Drawing.Color.Black
        Me.lstDocuments.HideSelection = False
        Me.lstDocuments.Location = New System.Drawing.Point(129, 346)
        Me.lstDocuments.Name = "lstDocuments"
        Me.lstDocuments.Size = New System.Drawing.Size(458, 168)
        Me.lstDocuments.TabIndex = 16
        Me.lstDocuments.UseCompatibleStateImageBehavior = False
        Me.lstDocuments.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader10
        '
        Me.ColumnHeader10.Text = "Document"
        Me.ColumnHeader10.Width = 347
        '
        'btnImportDoc
        '
        Me.btnImportDoc.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnImportDoc.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.btnImportDoc.Location = New System.Drawing.Point(593, 346)
        Me.btnImportDoc.Name = "btnImportDoc"
        Me.btnImportDoc.Size = New System.Drawing.Size(122, 36)
        Me.btnImportDoc.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnImportDoc.TabIndex = 15
        Me.btnImportDoc.Text = "Import Document"
        '
        'LabelX22
        '
        Me.LabelX22.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX22.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX22.ForeColor = System.Drawing.Color.Black
        Me.LabelX22.Location = New System.Drawing.Point(25, 346)
        Me.LabelX22.Name = "LabelX22"
        Me.LabelX22.Size = New System.Drawing.Size(141, 23)
        Me.LabelX22.TabIndex = 17
        Me.LabelX22.Text = "Document Files"
        '
        'txtApprovedDate
        '
        Me.txtApprovedDate.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtApprovedDate.Border.Class = "TextBoxBorder"
        Me.txtApprovedDate.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtApprovedDate.DisabledBackColor = System.Drawing.Color.White
        Me.txtApprovedDate.FocusHighlightEnabled = True
        Me.txtApprovedDate.ForeColor = System.Drawing.Color.Black
        Me.txtApprovedDate.Location = New System.Drawing.Point(466, 86)
        Me.txtApprovedDate.Name = "txtApprovedDate"
        Me.txtApprovedDate.ReadOnly = True
        Me.txtApprovedDate.Size = New System.Drawing.Size(136, 22)
        Me.txtApprovedDate.TabIndex = 5
        '
        'LabelX16
        '
        Me.LabelX16.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX16.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX16.ForeColor = System.Drawing.Color.Black
        Me.LabelX16.Location = New System.Drawing.Point(203, 83)
        Me.LabelX16.Name = "LabelX16"
        Me.LabelX16.Size = New System.Drawing.Size(94, 23)
        Me.LabelX16.TabIndex = 12
        Me.LabelX16.Text = "Approved By"
        '
        'txtReviewedDate
        '
        Me.txtReviewedDate.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtReviewedDate.Border.Class = "TextBoxBorder"
        Me.txtReviewedDate.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtReviewedDate.DisabledBackColor = System.Drawing.Color.White
        Me.txtReviewedDate.FocusHighlightEnabled = True
        Me.txtReviewedDate.ForeColor = System.Drawing.Color.Black
        Me.txtReviewedDate.Location = New System.Drawing.Point(466, 52)
        Me.txtReviewedDate.Name = "txtReviewedDate"
        Me.txtReviewedDate.ReadOnly = True
        Me.txtReviewedDate.Size = New System.Drawing.Size(136, 22)
        Me.txtReviewedDate.TabIndex = 3
        '
        'LabelX15
        '
        Me.LabelX15.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX15.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX15.ForeColor = System.Drawing.Color.Black
        Me.LabelX15.Location = New System.Drawing.Point(203, 51)
        Me.LabelX15.Name = "LabelX15"
        Me.LabelX15.Size = New System.Drawing.Size(94, 23)
        Me.LabelX15.TabIndex = 10
        Me.LabelX15.Text = "Reviewed By"
        '
        'chkApproved
        '
        Me.chkApproved.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.chkApproved.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkApproved.CheckBoxPosition = DevComponents.DotNetBar.eCheckBoxPosition.Right
        Me.chkApproved.ForeColor = System.Drawing.Color.Black
        Me.chkApproved.Location = New System.Drawing.Point(15, 86)
        Me.chkApproved.Name = "chkApproved"
        Me.chkApproved.Size = New System.Drawing.Size(138, 23)
        Me.chkApproved.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkApproved.TabIndex = 4
        Me.chkApproved.Text = "Audit Approved"
        '
        'chkReviewed
        '
        Me.chkReviewed.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.chkReviewed.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkReviewed.CheckBoxPosition = DevComponents.DotNetBar.eCheckBoxPosition.Right
        Me.chkReviewed.ForeColor = System.Drawing.Color.Black
        Me.chkReviewed.Location = New System.Drawing.Point(15, 53)
        Me.chkReviewed.Name = "chkReviewed"
        Me.chkReviewed.Size = New System.Drawing.Size(138, 23)
        Me.chkReviewed.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkReviewed.TabIndex = 2
        Me.chkReviewed.Text = "Audit Reviewed"
        '
        'txtQIR
        '
        Me.txtQIR.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtQIR.Border.Class = "TextBoxBorder"
        Me.txtQIR.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtQIR.DisabledBackColor = System.Drawing.Color.White
        Me.txtQIR.FocusHighlightEnabled = True
        Me.txtQIR.ForeColor = System.Drawing.Color.Black
        Me.txtQIR.Location = New System.Drawing.Point(300, 21)
        Me.txtQIR.Name = "txtQIR"
        Me.txtQIR.ReadOnly = True
        Me.txtQIR.Size = New System.Drawing.Size(136, 22)
        Me.txtQIR.TabIndex = 1
        '
        'LabelX14
        '
        Me.LabelX14.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX14.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX14.ForeColor = System.Drawing.Color.Black
        Me.LabelX14.Location = New System.Drawing.Point(203, 20)
        Me.LabelX14.Name = "LabelX14"
        Me.LabelX14.Size = New System.Drawing.Size(94, 23)
        Me.LabelX14.TabIndex = 6
        Me.LabelX14.Text = "QIR Number"
        '
        'chkQIR
        '
        Me.chkQIR.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.chkQIR.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkQIR.CheckBoxPosition = DevComponents.DotNetBar.eCheckBoxPosition.Right
        Me.chkQIR.ForeColor = System.Drawing.Color.Black
        Me.chkQIR.Location = New System.Drawing.Point(15, 21)
        Me.chkQIR.Name = "chkQIR"
        Me.chkQIR.Size = New System.Drawing.Size(138, 23)
        Me.chkQIR.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkQIR.TabIndex = 0
        Me.chkQIR.Text = "QIR Attached"
        '
        'panContactInfo
        '
        Me.panContactInfo.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.panContactInfo.Controls.Add(Me.txtEvalLocation)
        Me.panContactInfo.Controls.Add(Me.LabelX13)
        Me.panContactInfo.Controls.Add(Me.txtContactPhone)
        Me.panContactInfo.Controls.Add(Me.LabelX12)
        Me.panContactInfo.Controls.Add(Me.txtContact)
        Me.panContactInfo.Controls.Add(Me.LabelX11)
        Me.panContactInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panContactInfo.Location = New System.Drawing.Point(0, 26)
        Me.panContactInfo.Name = "panContactInfo"
        Me.panContactInfo.Padding = New System.Windows.Forms.Padding(3, 0, 3, 3)
        Me.panContactInfo.Size = New System.Drawing.Size(1014, 562)
        '
        '
        '
        Me.panContactInfo.Style.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.panContactInfo.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.panContactInfo.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.panContactInfo.TabIndex = 4
        Me.panContactInfo.Visible = False
        '
        'txtEvalLocation
        '
        Me.txtEvalLocation.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtEvalLocation.Border.Class = "TextBoxBorder"
        Me.txtEvalLocation.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtEvalLocation.DisabledBackColor = System.Drawing.Color.White
        Me.txtEvalLocation.FocusHighlightEnabled = True
        Me.txtEvalLocation.ForeColor = System.Drawing.Color.Black
        Me.txtEvalLocation.Location = New System.Drawing.Point(109, 84)
        Me.txtEvalLocation.Multiline = True
        Me.txtEvalLocation.Name = "txtEvalLocation"
        Me.txtEvalLocation.Size = New System.Drawing.Size(327, 145)
        Me.txtEvalLocation.TabIndex = 2
        '
        'LabelX13
        '
        Me.LabelX13.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX13.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX13.ForeColor = System.Drawing.Color.Black
        Me.LabelX13.Location = New System.Drawing.Point(12, 83)
        Me.LabelX13.Name = "LabelX13"
        Me.LabelX13.Size = New System.Drawing.Size(94, 36)
        Me.LabelX13.TabIndex = 8
        Me.LabelX13.Text = "Evaluation Location"
        Me.LabelX13.WordWrap = True
        '
        'txtContactPhone
        '
        Me.txtContactPhone.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtContactPhone.Border.Class = "TextBoxBorder"
        Me.txtContactPhone.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtContactPhone.DisabledBackColor = System.Drawing.Color.White
        Me.txtContactPhone.FocusHighlightEnabled = True
        Me.txtContactPhone.ForeColor = System.Drawing.Color.Black
        Me.txtContactPhone.Location = New System.Drawing.Point(109, 50)
        Me.txtContactPhone.Name = "txtContactPhone"
        Me.txtContactPhone.Size = New System.Drawing.Size(327, 22)
        Me.txtContactPhone.TabIndex = 1
        '
        'LabelX12
        '
        Me.LabelX12.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX12.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX12.ForeColor = System.Drawing.Color.Black
        Me.LabelX12.Location = New System.Drawing.Point(12, 49)
        Me.LabelX12.Name = "LabelX12"
        Me.LabelX12.Size = New System.Drawing.Size(94, 23)
        Me.LabelX12.TabIndex = 6
        Me.LabelX12.Text = "Contact Phone"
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
        Me.txtContact.FocusHighlightEnabled = True
        Me.txtContact.ForeColor = System.Drawing.Color.Black
        Me.txtContact.Location = New System.Drawing.Point(109, 19)
        Me.txtContact.Name = "txtContact"
        Me.txtContact.Size = New System.Drawing.Size(327, 22)
        Me.txtContact.TabIndex = 0
        '
        'LabelX11
        '
        Me.LabelX11.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX11.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX11.ForeColor = System.Drawing.Color.Black
        Me.LabelX11.Location = New System.Drawing.Point(12, 18)
        Me.LabelX11.Name = "LabelX11"
        Me.LabelX11.Size = New System.Drawing.Size(94, 23)
        Me.LabelX11.TabIndex = 4
        Me.LabelX11.Text = "Contact Name"
        '
        'btnFile
        '
        Me.btnFile.AutoExpandOnClick = True
        Me.btnFile.BackstageTab = Me.SuperTabControl1
        Me.btnFile.CanCustomize = False
        Me.btnFile.ImageFixedSize = New System.Drawing.Size(16, 16)
        Me.btnFile.ImagePaddingHorizontal = 0
        Me.btnFile.ImagePaddingVertical = 0
        Me.btnFile.Name = "btnFile"
        Me.btnFile.ShowSubItems = False
        Me.btnFile.Text = "&File"
        '
        'tabMainInfo
        '
        Me.tabMainInfo.Name = "tabMainInfo"
        Me.tabMainInfo.Panel = Me.panMainInfo
        Me.tabMainInfo.Text = "&MAIN INFO"
        '
        'MetroTabItem2
        '
        Me.MetroTabItem2.Checked = True
        Me.MetroTabItem2.Name = "MetroTabItem2"
        Me.MetroTabItem2.Panel = Me.panQuality
        Me.MetroTabItem2.Text = "&QUALITY PROGRAM"
        '
        'MetroTabItem3
        '
        Me.MetroTabItem3.Name = "MetroTabItem3"
        Me.MetroTabItem3.Text = "CONTACT INFO"
        Me.MetroTabItem3.Visible = False
        '
        'MetroTabItem4
        '
        Me.MetroTabItem4.Name = "MetroTabItem4"
        Me.MetroTabItem4.Panel = Me.panContactInfo
        Me.MetroTabItem4.Text = "&CONTACT INFO"
        '
        'MetroTabItem5
        '
        Me.MetroTabItem5.Name = "MetroTabItem5"
        Me.MetroTabItem5.Panel = Me.panOtherInfo
        Me.MetroTabItem5.Text = "&OTHER INFO"
        '
        'ButtonItem1
        '
        Me.ButtonItem1.Name = "ButtonItem1"
        Me.ButtonItem1.Text = "ButtonItem1"
        '
        'TouchKeyboard1
        '
        Me.TouchKeyboard1.FloatingLocation = New System.Drawing.Point(0, 0)
        Me.TouchKeyboard1.FloatingSize = New System.Drawing.Size(740, 250)
        Me.TouchKeyboard1.Location = New System.Drawing.Point(20, 100)
        Me.TouchKeyboard1.Text = "Keyboard"
        '
        'cmdLoadAudit
        '
        Me.cmdLoadAudit.Name = "cmdLoadAudit"
        '
        'RadialMenu1
        '
        Me.RadialMenu1.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.RadialMenu1.Colors.RadialMenuItemDisabledForeground = System.Drawing.Color.Empty
        Me.RadialMenu1.ForeColor = System.Drawing.Color.Black
        Me.RadialMenu1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.mnuSave, Me.mnuPrint})
        Me.RadialMenu1.Location = New System.Drawing.Point(478, 594)
        Me.RadialMenu1.Name = "RadialMenu1"
        Me.RadialMenu1.Size = New System.Drawing.Size(28, 28)
        Me.RadialMenu1.Symbol = ""
        Me.RadialMenu1.TabIndex = 22
        Me.RadialMenu1.Text = "RadialMenu1"
        '
        'mnuSave
        '
        Me.mnuSave.Command = Me.cmdSave
        Me.mnuSave.Image = Global.VendorAudits.My.Resources.Resources.Save
        Me.mnuSave.Name = "mnuSave"
        Me.mnuSave.Text = "Save"
        Me.mnuSave.Tooltip = "Save"
        '
        'mnuPrint
        '
        Me.mnuPrint.Image = Global.VendorAudits.My.Resources.Resources.printer
        Me.mnuPrint.Name = "mnuPrint"
        Me.mnuPrint.Text = "Print"
        Me.mnuPrint.Tooltip = "Print"
        '
        'frmAuditInfo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1014, 650)
        Me.Controls.Add(Me.SuperTabControl1)
        Me.Controls.Add(Me.RadialMenu1)
        Me.Controls.Add(Me.MetroShell1)
        Me.Controls.Add(Me.MetroStatusBar1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "frmAuditInfo"
        Me.SettingsButtonVisible = True
        Me.Text = "Audit Information"
        CType(Me.SuperTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SuperTabControl1.ResumeLayout(False)
        Me.SuperTabControlPanel3.ResumeLayout(False)
        CType(Me.intCopies, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SuperTabControlPanel2.ResumeLayout(False)
        Me.SuperTabControlPanel5.ResumeLayout(False)
        CType(Me.ContextMenuBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.treeCategories, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SuperTabControlPanel1.ResumeLayout(False)
        CType(Me.treeRecent, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MetroShell1.ResumeLayout(False)
        Me.MetroShell1.PerformLayout()
        Me.panQuality.ResumeLayout(False)
        CType(Me.dtiQualityRevDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panMainInfo.ResumeLayout(False)
        CType(Me.dtiAuditDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panOtherInfo.ResumeLayout(False)
        Me.panContactInfo.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SuperTabControl1 As DevComponents.DotNetBar.SuperTabControl
    Friend WithEvents SuperTabControlPanel4 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents SuperTabItem4 As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents SuperTabControlPanel3 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents tabPrint As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents SuperTabControlPanel2 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents SuperTabItem2 As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents SuperTabControlPanel1 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents SuperTabItem1 As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents btnSave As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnOpen As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnClose As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents LabelItem1 As DevComponents.DotNetBar.LabelItem
    Friend WithEvents MetroStatusBar1 As DevComponents.DotNetBar.Metro.MetroStatusBar
    Friend WithEvents MetroShell1 As DevComponents.DotNetBar.Metro.MetroShell
    Friend WithEvents panMainInfo As DevComponents.DotNetBar.Metro.MetroTabPanel
    Friend WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents panQuality As DevComponents.DotNetBar.Metro.MetroTabPanel
    Friend WithEvents panContactInfo As DevComponents.DotNetBar.Metro.MetroTabPanel
    Friend WithEvents btnFile As DevComponents.DotNetBar.Metro.MetroAppButton
    Friend WithEvents tabMainInfo As DevComponents.DotNetBar.Metro.MetroTabItem
    Friend WithEvents MetroTabItem2 As DevComponents.DotNetBar.Metro.MetroTabItem
    Friend WithEvents MetroTabItem3 As DevComponents.DotNetBar.Metro.MetroTabItem
    Friend WithEvents MetroTabItem4 As DevComponents.DotNetBar.Metro.MetroTabItem
    Friend WithEvents ButtonItem1 As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents txtVendorID As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents txtAuditID As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents dtiAuditDate As DevComponents.Editors.DateTimeAdv.DateTimeInput
    Friend WithEvents txtIssuedTo As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX4 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX5 As DevComponents.DotNetBar.LabelX
    Friend WithEvents chkServices As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents chkSurvey As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents chkMaterial As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents chkAudit As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents txtPerformedBy As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents txtEvaluationPer As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX6 As DevComponents.DotNetBar.LabelX
    Friend WithEvents TouchKeyboard1 As DevComponents.DotNetBar.Keyboard.TouchKeyboard
    Friend WithEvents txtQualityTitle As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX8 As DevComponents.DotNetBar.LabelX
    Friend WithEvents txtQualityRev As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX9 As DevComponents.DotNetBar.LabelX
    Friend WithEvents dtiQualityRevDate As DevComponents.Editors.DateTimeAdv.DateTimeInput
    Friend WithEvents LabelX10 As DevComponents.DotNetBar.LabelX
    Friend WithEvents chkCommentsYes As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents chkReviewCompleteNo As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents chkReviewCompleteYes As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents txtContact As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX11 As DevComponents.DotNetBar.LabelX
    Friend WithEvents txtContactPhone As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX12 As DevComponents.DotNetBar.LabelX
    Friend WithEvents txtEvalLocation As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX13 As DevComponents.DotNetBar.LabelX
    Friend WithEvents panOtherInfo As DevComponents.DotNetBar.Metro.MetroTabPanel
    Friend WithEvents MetroTabItem5 As DevComponents.DotNetBar.Metro.MetroTabItem
    Friend WithEvents chkQIR As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents txtQIR As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX14 As DevComponents.DotNetBar.LabelX
    Friend WithEvents chkApproved As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents chkReviewed As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents txtApprovedDate As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX16 As DevComponents.DotNetBar.LabelX
    Friend WithEvents txtReviewedDate As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX15 As DevComponents.DotNetBar.LabelX
    Friend WithEvents treeRecent As DevComponents.AdvTree.AdvTree
    Friend WithEvents ColumnHeader1 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents ColumnHeader2 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents ColumnHeader3 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents ColumnHeader4 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents NodeConnector1 As DevComponents.AdvTree.NodeConnector
    Friend WithEvents ElementStyle1 As DevComponents.DotNetBar.ElementStyle
    Friend WithEvents btnSelectVendor As DevComponents.DotNetBar.ButtonX
    Public WithEvents StyleManager1 As DevComponents.DotNetBar.StyleManager
    Friend WithEvents txtApprovedToSupply As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX7 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX17 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX21 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX20 As DevComponents.DotNetBar.LabelX
    Friend WithEvents intCopies As DevComponents.Editors.IntegerInput
    Friend WithEvents LabelX18 As DevComponents.DotNetBar.LabelX
    Friend WithEvents btnPrint As DevComponents.DotNetBar.ButtonX
    Friend WithEvents LabelX19 As DevComponents.DotNetBar.LabelX
    Friend WithEvents cmboPrinter As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents chkPrintCoverOnly As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents chkPrintAll As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents btnNewVendor As DevComponents.DotNetBar.ButtonX
    Friend WithEvents btnNewAudit As DevComponents.DotNetBar.ButtonX
    Friend WithEvents SuperTabControlPanel5 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents tabCategories As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents btnLoadCategories As DevComponents.DotNetBar.ButtonX
    Friend WithEvents treeCategories As DevComponents.AdvTree.AdvTree
    Friend WithEvents ColumnHeader5 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents ColumnHeader6 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents ColumnHeader7 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents ColumnHeader8 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents NodeConnector2 As DevComponents.AdvTree.NodeConnector
    Friend WithEvents ElementStyle2 As DevComponents.DotNetBar.ElementStyle
    Friend WithEvents btnAllCategories As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnSelectCategories As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnFromExisting As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Line4 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents Line3 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents Line2 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents Line1 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents btnViewDoc As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Line5 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents lstDocuments As System.Windows.Forms.ListView
    Friend WithEvents ColumnHeader10 As System.Windows.Forms.ColumnHeader
    Friend WithEvents btnImportDoc As DevComponents.DotNetBar.ButtonX
    Friend WithEvents LabelX22 As DevComponents.DotNetBar.LabelX
    Friend WithEvents cmdLoadAudit As DevComponents.DotNetBar.Command
    Friend WithEvents ElementStyle3 As DevComponents.DotNetBar.ElementStyle
    Friend WithEvents ColumnHeader11 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents cmdSave As DevComponents.DotNetBar.Command
    Friend WithEvents TextBoxX1 As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX23 As DevComponents.DotNetBar.LabelX
    Friend WithEvents RadialMenu1 As DevComponents.DotNetBar.RadialMenu
    Friend WithEvents mnuSave As DevComponents.DotNetBar.RadialMenuItem
    Friend WithEvents mnuPrint As DevComponents.DotNetBar.RadialMenuItem
    Friend WithEvents chkBlankAudit As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents chkPreview As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents chkPrintLogo As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents btnDelete As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents cmboApprovedBy As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents ComboItem4 As DevComponents.Editors.ComboItem
    Friend WithEvents ComboItem5 As DevComponents.Editors.ComboItem
    Friend WithEvents ComboItem6 As DevComponents.Editors.ComboItem
    Friend WithEvents cmboReviewedBy As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents itemJP As DevComponents.Editors.ComboItem
    Friend WithEvents itemSM As DevComponents.Editors.ComboItem
    Friend WithEvents itemSS As DevComponents.Editors.ComboItem
    Friend WithEvents btnSend As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents ContextMenuBar1 As DevComponents.DotNetBar.ContextMenuBar
    Friend WithEvents mnuCategories As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents mnuExpandAll As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents mnuCollapse As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnRemoveCat As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnRemoveDoc As DevComponents.DotNetBar.ButtonX
    Friend WithEvents ComboItem1 As DevComponents.Editors.ComboItem
    Friend WithEvents itemBW As DevComponents.Editors.ComboItem
End Class
