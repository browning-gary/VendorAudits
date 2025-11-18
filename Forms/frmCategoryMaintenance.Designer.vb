<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCategoryMaintenance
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
        Me.treeCategories = New DevComponents.AdvTree.AdvTree()
        Me.ColumnHeader5 = New DevComponents.AdvTree.ColumnHeader()
        Me.ColumnHeader6 = New DevComponents.AdvTree.ColumnHeader()
        Me.ColumnHeader7 = New DevComponents.AdvTree.ColumnHeader()
        Me.ColumnHeader8 = New DevComponents.AdvTree.ColumnHeader()
        Me.ColumnHeader1 = New DevComponents.AdvTree.ColumnHeader()
        Me.NodeConnector2 = New DevComponents.AdvTree.NodeConnector()
        Me.ElementStyle2 = New DevComponents.DotNetBar.ElementStyle()
        Me.MetroStatusBar1 = New DevComponents.DotNetBar.Metro.MetroStatusBar()
        Me.btnNewCategory = New DevComponents.DotNetBar.ButtonItem()
        Me.btnRemoveCategory = New DevComponents.DotNetBar.ButtonItem()
        Me.btnNewSection = New DevComponents.DotNetBar.ButtonItem()
        Me.btnDeleteSection = New DevComponents.DotNetBar.ButtonItem()
        Me.cmdLoadCategoryList = New DevComponents.DotNetBar.Command(Me.components)
        CType(Me.treeCategories, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'treeCategories
        '
        Me.treeCategories.AccessibleRole = System.Windows.Forms.AccessibleRole.Outline
        Me.treeCategories.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.treeCategories.BackgroundStyle.Class = "TreeBorderKey"
        Me.treeCategories.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.treeCategories.Columns.Add(Me.ColumnHeader5)
        Me.treeCategories.Columns.Add(Me.ColumnHeader6)
        Me.treeCategories.Columns.Add(Me.ColumnHeader7)
        Me.treeCategories.Columns.Add(Me.ColumnHeader8)
        Me.treeCategories.Columns.Add(Me.ColumnHeader1)
        Me.treeCategories.Dock = System.Windows.Forms.DockStyle.Top
        Me.treeCategories.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.treeCategories.ForeColor = System.Drawing.Color.Black
        Me.treeCategories.GridRowLines = True
        Me.treeCategories.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        Me.treeCategories.Location = New System.Drawing.Point(0, 0)
        Me.treeCategories.Name = "treeCategories"
        Me.treeCategories.NodesConnector = Me.NodeConnector2
        Me.treeCategories.NodeStyle = Me.ElementStyle2
        Me.treeCategories.PathSeparator = ";"
        Me.treeCategories.Size = New System.Drawing.Size(802, 584)
        Me.treeCategories.Styles.Add(Me.ElementStyle2)
        Me.treeCategories.TabIndex = 2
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
        Me.ColumnHeader6.Width.Absolute = 300
        '
        'ColumnHeader7
        '
        Me.ColumnHeader7.Name = "ColumnHeader7"
        Me.ColumnHeader7.Text = "Section"
        Me.ColumnHeader7.Width.Absolute = 70
        '
        'ColumnHeader8
        '
        Me.ColumnHeader8.Name = "ColumnHeader8"
        Me.ColumnHeader8.StretchToFill = True
        Me.ColumnHeader8.Text = "Description"
        Me.ColumnHeader8.Width.Absolute = 150
        Me.ColumnHeader8.Width.AutoSize = True
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Name = "ColumnHeader1"
        Me.ColumnHeader1.Text = "Reference"
        Me.ColumnHeader1.Width.Absolute = 150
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
        'MetroStatusBar1
        '
        '
        '
        '
        Me.MetroStatusBar1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.MetroStatusBar1.ContainerControlProcessDialogKey = True
        Me.MetroStatusBar1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.MetroStatusBar1.DragDropSupport = True
        Me.MetroStatusBar1.Font = New System.Drawing.Font("Segoe UI", 10.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MetroStatusBar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.btnNewCategory, Me.btnRemoveCategory, Me.btnNewSection, Me.btnDeleteSection})
        Me.MetroStatusBar1.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        Me.MetroStatusBar1.Location = New System.Drawing.Point(0, 590)
        Me.MetroStatusBar1.Name = "MetroStatusBar1"
        Me.MetroStatusBar1.Size = New System.Drawing.Size(802, 22)
        Me.MetroStatusBar1.TabIndex = 3
        Me.MetroStatusBar1.Text = "MetroStatusBar1"
        '
        'btnNewCategory
        '
        Me.btnNewCategory.Name = "btnNewCategory"
        Me.btnNewCategory.NotificationMarkPosition = DevComponents.DotNetBar.eNotificationMarkPosition.TopLeft
        Me.btnNewCategory.Text = "New Category"
        '
        'btnRemoveCategory
        '
        Me.btnRemoveCategory.Name = "btnRemoveCategory"
        Me.btnRemoveCategory.Text = "Delete Category"
        '
        'btnNewSection
        '
        Me.btnNewSection.BeginGroup = True
        Me.btnNewSection.Name = "btnNewSection"
        Me.btnNewSection.Text = "New Section"
        '
        'btnDeleteSection
        '
        Me.btnDeleteSection.Name = "btnDeleteSection"
        Me.btnDeleteSection.Text = "Delete Section"
        '
        'cmdLoadCategoryList
        '
        Me.cmdLoadCategoryList.Name = "cmdLoadCategoryList"
        '
        'frmCategoryMaintenance
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(802, 612)
        Me.Controls.Add(Me.MetroStatusBar1)
        Me.Controls.Add(Me.treeCategories)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "frmCategoryMaintenance"
        Me.SettingsButtonVisible = True
        Me.Text = "Category Maintenance"
        CType(Me.treeCategories, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents treeCategories As DevComponents.AdvTree.AdvTree
    Friend WithEvents ColumnHeader5 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents ColumnHeader6 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents ColumnHeader7 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents ColumnHeader8 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents NodeConnector2 As DevComponents.AdvTree.NodeConnector
    Friend WithEvents ElementStyle2 As DevComponents.DotNetBar.ElementStyle
    Friend WithEvents ColumnHeader1 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents MetroStatusBar1 As DevComponents.DotNetBar.Metro.MetroStatusBar
    Friend WithEvents btnNewCategory As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnNewSection As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnRemoveCategory As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents btnDeleteSection As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents cmdLoadCategoryList As DevComponents.DotNetBar.Command
End Class
