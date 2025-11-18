<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDataTransfer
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.chkNetwork = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.lblAudits = New DevComponents.DotNetBar.LabelX()
        Me.Line1 = New DevComponents.DotNetBar.Controls.Line()
        Me.dgAuditList = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.colSelect = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnSelectAll = New DevComponents.DotNetBar.ButtonX()
        Me.Bar1 = New DevComponents.DotNetBar.Bar()
        Me.btnSelect = New DevComponents.DotNetBar.ButtonItem()
        Me.btnImport = New DevComponents.DotNetBar.ButtonX()
        Me.btnImportNetwork = New DevComponents.DotNetBar.ButtonItem()
        Me.btnImportFromFile = New DevComponents.DotNetBar.ButtonItem()
        Me.btnExport = New DevComponents.DotNetBar.ButtonX()
        Me.btnExportNetwork = New DevComponents.DotNetBar.ButtonItem()
        Me.btnExportToFile = New DevComponents.DotNetBar.ButtonItem()
        Me.lblExport = New DevComponents.DotNetBar.LabelX()
        Me.lblImport = New DevComponents.DotNetBar.LabelX()
        CType(Me.dgAuditList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'chkNetwork
        '
        Me.chkNetwork.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.chkNetwork.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.chkNetwork.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkNetwork.CheckBoxPosition = DevComponents.DotNetBar.eCheckBoxPosition.Right
        Me.chkNetwork.Checked = True
        Me.chkNetwork.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkNetwork.CheckValue = "Y"
        Me.chkNetwork.Enabled = False
        Me.chkNetwork.Font = New System.Drawing.Font("Segoe UI", 10.01739!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkNetwork.ForeColor = System.Drawing.Color.Black
        Me.chkNetwork.Location = New System.Drawing.Point(379, 2)
        Me.chkNetwork.Name = "chkNetwork"
        Me.chkNetwork.Size = New System.Drawing.Size(262, 23)
        Me.chkNetwork.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkNetwork.TabIndex = 2
        Me.chkNetwork.TabStop = False
        Me.chkNetwork.Text = "Use Network Connection"
        '
        'lblAudits
        '
        Me.lblAudits.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.lblAudits.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.lblAudits.ForeColor = System.Drawing.Color.Black
        Me.lblAudits.Location = New System.Drawing.Point(12, 83)
        Me.lblAudits.Name = "lblAudits"
        Me.lblAudits.Size = New System.Drawing.Size(223, 23)
        Me.lblAudits.TabIndex = 3
        Me.lblAudits.Text = "Select Audits"
        '
        'Line1
        '
        Me.Line1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Line1.BackColor = System.Drawing.Color.White
        Me.Line1.ForeColor = System.Drawing.Color.Black
        Me.Line1.Location = New System.Drawing.Point(12, 69)
        Me.Line1.Name = "Line1"
        Me.Line1.Size = New System.Drawing.Size(633, 10)
        Me.Line1.TabIndex = 4
        Me.Line1.Text = "Line1"
        '
        'dgAuditList
        '
        Me.dgAuditList.AllowUserToAddRows = False
        Me.dgAuditList.AllowUserToDeleteRows = False
        Me.dgAuditList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgAuditList.BackgroundColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgAuditList.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgAuditList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgAuditList.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colSelect, Me.Column1, Me.Column2, Me.Column3})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgAuditList.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgAuditList.EnableHeadersVisualStyles = False
        Me.dgAuditList.GridColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.dgAuditList.Location = New System.Drawing.Point(12, 112)
        Me.dgAuditList.Name = "dgAuditList"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgAuditList.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.dgAuditList.RowHeadersWidth = 25
        Me.dgAuditList.RowTemplate.Height = 24
        Me.dgAuditList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgAuditList.Size = New System.Drawing.Size(629, 395)
        Me.dgAuditList.TabIndex = 5
        '
        'colSelect
        '
        Me.colSelect.HeaderText = "Select"
        Me.colSelect.Name = "colSelect"
        Me.colSelect.Width = 50
        '
        'Column1
        '
        Me.Column1.HeaderText = "Audit ID"
        Me.Column1.Name = "Column1"
        '
        'Column2
        '
        DataGridViewCellStyle2.Format = "d"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.Column2.DefaultCellStyle = DataGridViewCellStyle2
        Me.Column2.HeaderText = "Audit Date"
        Me.Column2.Name = "Column2"
        Me.Column2.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        '
        'Column3
        '
        Me.Column3.HeaderText = "Vendor"
        Me.Column3.Name = "Column3"
        Me.Column3.Width = 200
        '
        'btnSelectAll
        '
        Me.btnSelectAll.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnSelectAll.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSelectAll.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.btnSelectAll.Location = New System.Drawing.Point(525, 80)
        Me.btnSelectAll.Name = "btnSelectAll"
        Me.btnSelectAll.Size = New System.Drawing.Size(116, 28)
        Me.btnSelectAll.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnSelectAll.TabIndex = 6
        Me.btnSelectAll.Text = "Toggle Select All"
        '
        'Bar1
        '
        Me.Bar1.AccessibleDescription = "DotNetBar Bar (Bar1)"
        Me.Bar1.AccessibleName = "DotNetBar Bar"
        Me.Bar1.AccessibleRole = System.Windows.Forms.AccessibleRole.StatusBar
        Me.Bar1.AntiAlias = True
        Me.Bar1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Bar1.Font = New System.Drawing.Font("Segoe UI", 8.765218!)
        Me.Bar1.GrabHandleStyle = DevComponents.DotNetBar.eGrabHandleStyle.ResizeHandle
        Me.Bar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.btnSelect})
        Me.Bar1.Location = New System.Drawing.Point(0, 517)
        Me.Bar1.Name = "Bar1"
        Me.Bar1.Size = New System.Drawing.Size(653, 28)
        Me.Bar1.Stretch = True
        Me.Bar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Bar1.TabIndex = 7
        Me.Bar1.TabStop = False
        Me.Bar1.Text = "Bar1"
        '
        'btnSelect
        '
        Me.btnSelect.Name = "btnSelect"
        Me.btnSelect.Text = "Transfer Data"
        '
        'btnImport
        '
        Me.btnImport.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnImport.AutoExpandOnClick = True
        Me.btnImport.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.btnImport.Image = Global.VendorAudits.My.Resources.Resources.DocumentImport
        Me.btnImport.Location = New System.Drawing.Point(12, 2)
        Me.btnImport.Name = "btnImport"
        Me.btnImport.Size = New System.Drawing.Size(149, 33)
        Me.btnImport.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnImport.SubItems.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.btnImportNetwork, Me.btnImportFromFile})
        Me.btnImport.TabIndex = 9
        Me.btnImport.Text = "Import Data"
        '
        'btnImportNetwork
        '
        Me.btnImportNetwork.GlobalItem = False
        Me.btnImportNetwork.Image = Global.VendorAudits.My.Resources.Resources.Connect
        Me.btnImportNetwork.Name = "btnImportNetwork"
        Me.btnImportNetwork.Text = "Use Network"
        '
        'btnImportFromFile
        '
        Me.btnImportFromFile.BeginGroup = True
        Me.btnImportFromFile.GlobalItem = False
        Me.btnImportFromFile.Image = Global.VendorAudits.My.Resources.Resources.FolderClosed
        Me.btnImportFromFile.Name = "btnImportFromFile"
        Me.btnImportFromFile.Text = "From File Location"
        '
        'btnExport
        '
        Me.btnExport.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnExport.AutoExpandOnClick = True
        Me.btnExport.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.btnExport.Image = Global.VendorAudits.My.Resources.Resources.DocumentExport
        Me.btnExport.Location = New System.Drawing.Point(179, 2)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(155, 33)
        Me.btnExport.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnExport.SubItems.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.btnExportNetwork, Me.btnExportToFile})
        Me.btnExport.TabIndex = 8
        Me.btnExport.Text = "Export Data"
        '
        'btnExportNetwork
        '
        Me.btnExportNetwork.GlobalItem = False
        Me.btnExportNetwork.Image = Global.VendorAudits.My.Resources.Resources.Connect
        Me.btnExportNetwork.Name = "btnExportNetwork"
        Me.btnExportNetwork.Text = "Use Network"
        '
        'btnExportToFile
        '
        Me.btnExportToFile.BeginGroup = True
        Me.btnExportToFile.GlobalItem = False
        Me.btnExportToFile.Image = Global.VendorAudits.My.Resources.Resources.FolderClosed
        Me.btnExportToFile.Name = "btnExportToFile"
        Me.btnExportToFile.Text = "To File Location"
        '
        'lblExport
        '
        Me.lblExport.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.lblExport.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.lblExport.ForeColor = System.Drawing.Color.Black
        Me.lblExport.Location = New System.Drawing.Point(179, 35)
        Me.lblExport.Name = "lblExport"
        Me.lblExport.Size = New System.Drawing.Size(462, 23)
        Me.lblExport.TabIndex = 10
        '
        'lblImport
        '
        Me.lblImport.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.lblImport.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.lblImport.ForeColor = System.Drawing.Color.Black
        Me.lblImport.Location = New System.Drawing.Point(12, 35)
        Me.lblImport.Name = "lblImport"
        Me.lblImport.Size = New System.Drawing.Size(441, 23)
        Me.lblImport.TabIndex = 11
        '
        'frmDataTransfer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(653, 545)
        Me.Controls.Add(Me.lblImport)
        Me.Controls.Add(Me.lblExport)
        Me.Controls.Add(Me.btnImport)
        Me.Controls.Add(Me.btnExport)
        Me.Controls.Add(Me.Bar1)
        Me.Controls.Add(Me.btnSelectAll)
        Me.Controls.Add(Me.dgAuditList)
        Me.Controls.Add(Me.Line1)
        Me.Controls.Add(Me.lblAudits)
        Me.Controls.Add(Me.chkNetwork)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmDataTransfer"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Audit Data Transfer"
        CType(Me.dgAuditList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents chkNetwork As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents lblAudits As DevComponents.DotNetBar.LabelX
    Friend WithEvents Line1 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents dgAuditList As DevComponents.DotNetBar.Controls.DataGridViewX
    Friend WithEvents btnSelectAll As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Bar1 As DevComponents.DotNetBar.Bar
    Friend WithEvents btnSelect As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents colSelect As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnExport As DevComponents.DotNetBar.ButtonX
    Friend WithEvents btnExportNetwork As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnExportToFile As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnImport As DevComponents.DotNetBar.ButtonX
    Friend WithEvents btnImportNetwork As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnImportFromFile As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents lblExport As DevComponents.DotNetBar.LabelX
    Friend WithEvents lblImport As DevComponents.DotNetBar.LabelX
End Class
