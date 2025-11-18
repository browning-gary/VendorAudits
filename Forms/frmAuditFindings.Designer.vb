<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAuditFindings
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
        Me.treeCategories = New DevComponents.AdvTree.AdvTree()
        Me.ColumnHeader1 = New DevComponents.AdvTree.ColumnHeader()
        Me.ColumnHeader2 = New DevComponents.AdvTree.ColumnHeader()
        Me.ColumnHeader3 = New DevComponents.AdvTree.ColumnHeader()
        Me.ColumnHeader4 = New DevComponents.AdvTree.ColumnHeader()
        Me.NodeConnector1 = New DevComponents.AdvTree.NodeConnector()
        Me.ElementStyle1 = New DevComponents.DotNetBar.ElementStyle()
        Me.txtAuditID = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        CType(Me.treeCategories, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'treeCategories
        '
        Me.treeCategories.AccessibleRole = System.Windows.Forms.AccessibleRole.Outline
        Me.treeCategories.AllowDrop = True
        Me.treeCategories.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.treeCategories.BackColor = System.Drawing.SystemColors.Window
        '
        '
        '
        Me.treeCategories.BackgroundStyle.Class = "TreeBorderKey"
        Me.treeCategories.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.treeCategories.Columns.Add(Me.ColumnHeader1)
        Me.treeCategories.Columns.Add(Me.ColumnHeader2)
        Me.treeCategories.Columns.Add(Me.ColumnHeader3)
        Me.treeCategories.Columns.Add(Me.ColumnHeader4)
        Me.treeCategories.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.treeCategories.GridRowLines = True
        Me.treeCategories.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        Me.treeCategories.Location = New System.Drawing.Point(12, 56)
        Me.treeCategories.Name = "treeCategories"
        Me.treeCategories.NodesConnector = Me.NodeConnector1
        Me.treeCategories.NodeStyle = Me.ElementStyle1
        Me.treeCategories.PathSeparator = ";"
        Me.treeCategories.Size = New System.Drawing.Size(826, 255)
        Me.treeCategories.Styles.Add(Me.ElementStyle1)
        Me.treeCategories.TabIndex = 0
        Me.treeCategories.Text = "AdvTree1"
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Name = "ColumnHeader1"
        Me.ColumnHeader1.Text = "Item"
        Me.ColumnHeader1.Width.Absolute = 75
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Name = "ColumnHeader2"
        Me.ColumnHeader2.Text = "Category"
        Me.ColumnHeader2.Width.Absolute = 300
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Name = "ColumnHeader3"
        Me.ColumnHeader3.Text = "Section"
        Me.ColumnHeader3.Width.Absolute = 70
        '
        'ColumnHeader4
        '
        Me.ColumnHeader4.Name = "ColumnHeader4"
        Me.ColumnHeader4.StretchToFill = True
        Me.ColumnHeader4.Text = "Description"
        Me.ColumnHeader4.Width.Absolute = 150
        '
        'NodeConnector1
        '
        Me.NodeConnector1.LineColor = System.Drawing.SystemColors.ControlText
        '
        'ElementStyle1
        '
        Me.ElementStyle1.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ElementStyle1.Name = "ElementStyle1"
        Me.ElementStyle1.TextColor = System.Drawing.SystemColors.ControlText
        '
        'txtAuditID
        '
        Me.txtAuditID.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtAuditID.Border.Class = "TextBoxBorder"
        Me.txtAuditID.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtAuditID.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAuditID.ForeColor = System.Drawing.Color.Black
        Me.txtAuditID.Location = New System.Drawing.Point(93, 7)
        Me.txtAuditID.Name = "txtAuditID"
        Me.txtAuditID.ReadOnly = True
        Me.txtAuditID.Size = New System.Drawing.Size(125, 22)
        Me.txtAuditID.TabIndex = 1
        Me.txtAuditID.Text = "AUD-1070477"
        '
        'LabelX1
        '
        '
        '
        '
        Me.LabelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX1.Location = New System.Drawing.Point(12, 7)
        Me.LabelX1.Name = "LabelX1"
        Me.LabelX1.Size = New System.Drawing.Size(75, 23)
        Me.LabelX1.TabIndex = 2
        Me.LabelX1.Text = "Audit ID:"
        '
        'frmAuditFindings
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(891, 638)
        Me.Controls.Add(Me.LabelX1)
        Me.Controls.Add(Me.txtAuditID)
        Me.Controls.Add(Me.treeCategories)
        Me.DoubleBuffered = True
        Me.Name = "frmAuditFindings"
        Me.Text = "Audit Findings"
        CType(Me.treeCategories, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents treeCategories As DevComponents.AdvTree.AdvTree
    Friend WithEvents NodeConnector1 As DevComponents.AdvTree.NodeConnector
    Friend WithEvents ElementStyle1 As DevComponents.DotNetBar.ElementStyle
    Friend WithEvents ColumnHeader1 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents ColumnHeader2 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents ColumnHeader3 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents ColumnHeader4 As DevComponents.AdvTree.ColumnHeader
    Friend WithEvents txtAuditID As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
End Class
