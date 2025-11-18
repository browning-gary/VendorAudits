<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.MetroTilePanel1 = New DevComponents.DotNetBar.Metro.MetroTilePanel()
        Me.ItemContainer1 = New DevComponents.DotNetBar.ItemContainer()
        Me.tileNewAudit = New DevComponents.DotNetBar.Metro.MetroTileItem()
        Me.tileOpenAudit = New DevComponents.DotNetBar.Metro.MetroTileItem()
        Me.tileCategories = New DevComponents.DotNetBar.Metro.MetroTileItem()
        Me.MetroTileItem4 = New DevComponents.DotNetBar.Metro.MetroTileItem()
        Me.tileCategoryMaintenance = New DevComponents.DotNetBar.Metro.MetroTileItem()
        Me.tileVendors = New DevComponents.DotNetBar.Metro.MetroTileItem()
        Me.ItemContainer2 = New DevComponents.DotNetBar.ItemContainer()
        Me.tileImport = New DevComponents.DotNetBar.Metro.MetroTileItem()
        Me.tileExport = New DevComponents.DotNetBar.Metro.MetroTileItem()
        Me.tileOptions = New DevComponents.DotNetBar.Metro.MetroTileItem()
        Me.ItemContainer3 = New DevComponents.DotNetBar.ItemContainer()
        Me.tilePrintTemplate = New DevComponents.DotNetBar.Metro.MetroTileItem()
        Me.tilePrintCover = New DevComponents.DotNetBar.Metro.MetroTileItem()
        Me.tilePrintResults = New DevComponents.DotNetBar.Metro.MetroTileItem()
        Me.MetroTileItem13 = New DevComponents.DotNetBar.Metro.MetroTileItem()
        Me.SuspendLayout()
        '
        'MetroTilePanel1
        '
        Me.MetroTilePanel1.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.MetroTilePanel1.BackgroundStyle.BackgroundImage = Global.VendorAudits.My.Resources.Resources.GreenBack
        Me.MetroTilePanel1.BackgroundStyle.Class = "MetroTilePanel"
        Me.MetroTilePanel1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.MetroTilePanel1.ContainerControlProcessDialogKey = True
        Me.MetroTilePanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MetroTilePanel1.DragDropSupport = True
        Me.MetroTilePanel1.EnableDragDrop = True
        Me.MetroTilePanel1.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MetroTilePanel1.ForeColor = System.Drawing.Color.Black
        Me.MetroTilePanel1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.ItemContainer1, Me.ItemContainer2, Me.ItemContainer3})
        Me.MetroTilePanel1.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        Me.MetroTilePanel1.Location = New System.Drawing.Point(0, 0)
        Me.MetroTilePanel1.MultiLine = True
        Me.MetroTilePanel1.Name = "MetroTilePanel1"
        Me.MetroTilePanel1.Size = New System.Drawing.Size(990, 673)
        Me.MetroTilePanel1.TabIndex = 0
        Me.MetroTilePanel1.Text = "MetroTilePanel1"
        '
        'ItemContainer1
        '
        '
        '
        '
        Me.ItemContainer1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ItemContainer1.ItemSpacing = 8
        Me.ItemContainer1.MultiLine = True
        Me.ItemContainer1.Name = "ItemContainer1"
        Me.ItemContainer1.SubItems.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.tileNewAudit, Me.tileOpenAudit, Me.tileCategories, Me.MetroTileItem4, Me.tileCategoryMaintenance, Me.tileVendors})
        '
        '
        '
        Me.ItemContainer1.TitleStyle.Class = "MetroTileGroupTitle"
        Me.ItemContainer1.TitleStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ItemContainer1.TitleStyle.TextColor = System.Drawing.Color.White
        Me.ItemContainer1.TitleText = "Main"
        '
        'tileNewAudit
        '
        Me.tileNewAudit.ImageTextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.tileNewAudit.Name = "tileNewAudit"
        Me.tileNewAudit.SymbolColor = System.Drawing.Color.Empty
        Me.tileNewAudit.Text = "New Audit"
        Me.tileNewAudit.TileColor = DevComponents.DotNetBar.Metro.eMetroTileColor.[Default]
        Me.tileNewAudit.TileSize = New System.Drawing.Size(120, 120)
        '
        '
        '
        Me.tileNewAudit.TileStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        'tileOpenAudit
        '
        Me.tileOpenAudit.Name = "tileOpenAudit"
        Me.tileOpenAudit.SymbolColor = System.Drawing.Color.Empty
        Me.tileOpenAudit.Text = "Open Audit"
        Me.tileOpenAudit.TileColor = DevComponents.DotNetBar.Metro.eMetroTileColor.[Default]
        Me.tileOpenAudit.TileSize = New System.Drawing.Size(120, 120)
        '
        '
        '
        Me.tileOpenAudit.TileStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        'tileCategories
        '
        Me.tileCategories.Name = "tileCategories"
        Me.tileCategories.SymbolColor = System.Drawing.Color.Empty
        Me.tileCategories.Text = "Audit Categories"
        Me.tileCategories.TileColor = DevComponents.DotNetBar.Metro.eMetroTileColor.[Default]
        '
        '
        '
        Me.tileCategories.TileStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.tileCategories.Visible = False
        '
        'MetroTileItem4
        '
        Me.MetroTileItem4.Name = "MetroTileItem4"
        Me.MetroTileItem4.SymbolColor = System.Drawing.Color.Empty
        Me.MetroTileItem4.TileColor = DevComponents.DotNetBar.Metro.eMetroTileColor.[Default]
        '
        '
        '
        Me.MetroTileItem4.TileStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.MetroTileItem4.Visible = False
        '
        'tileCategoryMaintenance
        '
        Me.tileCategoryMaintenance.Name = "tileCategoryMaintenance"
        Me.tileCategoryMaintenance.SymbolColor = System.Drawing.Color.Empty
        Me.tileCategoryMaintenance.Text = "Category Maintenance"
        Me.tileCategoryMaintenance.TileColor = DevComponents.DotNetBar.Metro.eMetroTileColor.[Default]
        '
        '
        '
        Me.tileCategoryMaintenance.TileStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        'tileVendors
        '
        Me.tileVendors.Name = "tileVendors"
        Me.tileVendors.SymbolColor = System.Drawing.Color.Empty
        Me.tileVendors.Text = "Vendor Maintenance"
        Me.tileVendors.TileColor = DevComponents.DotNetBar.Metro.eMetroTileColor.[Default]
        '
        '
        '
        Me.tileVendors.TileStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        'ItemContainer2
        '
        '
        '
        '
        Me.ItemContainer2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ItemContainer2.MultiLine = True
        Me.ItemContainer2.Name = "ItemContainer2"
        Me.ItemContainer2.SubItems.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.tileImport, Me.tileExport, Me.tileOptions})
        '
        '
        '
        Me.ItemContainer2.TitleStyle.Class = "MetroTileGroupTitle"
        Me.ItemContainer2.TitleStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ItemContainer2.TitleStyle.TextColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ItemContainer2.TitleText = "Tools"
        '
        'tileImport
        '
        Me.tileImport.Name = "tileImport"
        Me.tileImport.SymbolColor = System.Drawing.Color.Empty
        Me.tileImport.Text = "Data Import"
        Me.tileImport.TileColor = DevComponents.DotNetBar.Metro.eMetroTileColor.[Default]
        '
        '
        '
        Me.tileImport.TileStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.tileImport.Visible = False
        '
        'tileExport
        '
        Me.tileExport.Name = "tileExport"
        Me.tileExport.SymbolColor = System.Drawing.Color.Empty
        Me.tileExport.Text = "Audit Data Transfer"
        Me.tileExport.TileColor = DevComponents.DotNetBar.Metro.eMetroTileColor.[Default]
        '
        '
        '
        Me.tileExport.TileStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        'tileOptions
        '
        Me.tileOptions.Name = "tileOptions"
        Me.tileOptions.SymbolColor = System.Drawing.Color.Empty
        Me.tileOptions.Text = "Options..."
        Me.tileOptions.TileColor = DevComponents.DotNetBar.Metro.eMetroTileColor.[Default]
        '
        '
        '
        Me.tileOptions.TileStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        'ItemContainer3
        '
        '
        '
        '
        Me.ItemContainer3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ItemContainer3.MultiLine = True
        Me.ItemContainer3.Name = "ItemContainer3"
        Me.ItemContainer3.SubItems.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.tilePrintTemplate, Me.tilePrintCover, Me.tilePrintResults, Me.MetroTileItem13})
        '
        '
        '
        Me.ItemContainer3.TitleStyle.Class = "MetroTileGroupTitle"
        Me.ItemContainer3.TitleStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ItemContainer3.TitleStyle.TextColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ItemContainer3.TitleText = "Print"
        '
        'tilePrintTemplate
        '
        Me.tilePrintTemplate.Name = "tilePrintTemplate"
        Me.tilePrintTemplate.SymbolColor = System.Drawing.Color.Empty
        Me.tilePrintTemplate.Text = "Audit Template"
        Me.tilePrintTemplate.TileColor = DevComponents.DotNetBar.Metro.eMetroTileColor.[Default]
        '
        '
        '
        Me.tilePrintTemplate.TileStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        'tilePrintCover
        '
        Me.tilePrintCover.Name = "tilePrintCover"
        Me.tilePrintCover.SymbolColor = System.Drawing.Color.Empty
        Me.tilePrintCover.Text = "Audit Cover Page"
        Me.tilePrintCover.TileColor = DevComponents.DotNetBar.Metro.eMetroTileColor.[Default]
        '
        '
        '
        Me.tilePrintCover.TileStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.tilePrintCover.Visible = False
        '
        'tilePrintResults
        '
        Me.tilePrintResults.Name = "tilePrintResults"
        Me.tilePrintResults.SymbolColor = System.Drawing.Color.Empty
        Me.tilePrintResults.Text = "Audit Results"
        Me.tilePrintResults.TileColor = DevComponents.DotNetBar.Metro.eMetroTileColor.[Default]
        '
        '
        '
        Me.tilePrintResults.TileStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.tilePrintResults.Visible = False
        '
        'MetroTileItem13
        '
        Me.MetroTileItem13.Name = "MetroTileItem13"
        Me.MetroTileItem13.SymbolColor = System.Drawing.Color.Empty
        Me.MetroTileItem13.TileColor = DevComponents.DotNetBar.Metro.eMetroTileColor.[Default]
        '
        '
        '
        Me.MetroTileItem13.TileStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(990, 673)
        Me.Controls.Add(Me.MetroTilePanel1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HelpButtonVisible = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.SettingsButtonVisible = True
        Me.Text = "TFA Vendor Audits"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MetroTilePanel1 As DevComponents.DotNetBar.Metro.MetroTilePanel
    Friend WithEvents tileNewAudit As DevComponents.DotNetBar.Metro.MetroTileItem
    Friend WithEvents tileOpenAudit As DevComponents.DotNetBar.Metro.MetroTileItem
    Friend WithEvents tileCategories As DevComponents.DotNetBar.Metro.MetroTileItem
    Friend WithEvents MetroTileItem4 As DevComponents.DotNetBar.Metro.MetroTileItem
    Friend WithEvents ItemContainer2 As DevComponents.DotNetBar.ItemContainer
    Friend WithEvents tileImport As DevComponents.DotNetBar.Metro.MetroTileItem
    Friend WithEvents tileExport As DevComponents.DotNetBar.Metro.MetroTileItem
    Friend WithEvents tileCategoryMaintenance As DevComponents.DotNetBar.Metro.MetroTileItem
    Friend WithEvents tileVendors As DevComponents.DotNetBar.Metro.MetroTileItem
    Private WithEvents ItemContainer1 As DevComponents.DotNetBar.ItemContainer
    Friend WithEvents tilePrintTemplate As DevComponents.DotNetBar.Metro.MetroTileItem
    Friend WithEvents ItemContainer3 As DevComponents.DotNetBar.ItemContainer
    Friend WithEvents tilePrintCover As DevComponents.DotNetBar.Metro.MetroTileItem
    Friend WithEvents tilePrintResults As DevComponents.DotNetBar.Metro.MetroTileItem
    Friend WithEvents MetroTileItem13 As DevComponents.DotNetBar.Metro.MetroTileItem
    Friend WithEvents tileOptions As DevComponents.DotNetBar.Metro.MetroTileItem
End Class
