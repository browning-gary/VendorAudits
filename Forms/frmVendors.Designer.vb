<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVendors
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
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        Me.txtVendorID = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.btnSelectVendor = New DevComponents.DotNetBar.ButtonX()
        Me.txtAddress = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX2 = New DevComponents.DotNetBar.LabelX()
        Me.txtCity = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX3 = New DevComponents.DotNetBar.LabelX()
        Me.txtState = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX4 = New DevComponents.DotNetBar.LabelX()
        Me.txtZip = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX5 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX6 = New DevComponents.DotNetBar.LabelX()
        Me.cmbCountry = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.chkService = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.chkMaterial = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.RadialMenu1 = New DevComponents.DotNetBar.RadialMenu()
        Me.menuSave = New DevComponents.DotNetBar.RadialMenuItem()
        Me.cmdSave = New DevComponents.DotNetBar.Command(Me.components)
        Me.menuNewVendor = New DevComponents.DotNetBar.RadialMenuItem()
        Me.cmdNew = New DevComponents.DotNetBar.Command(Me.components)
        Me.mnuDelete = New DevComponents.DotNetBar.RadialMenuItem()
        Me.cmdDelete = New DevComponents.DotNetBar.Command(Me.components)
        Me.TouchKeyboard1 = New DevComponents.DotNetBar.Keyboard.TouchKeyboard()
        Me.txtVendorName = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.SuspendLayout()
        '
        'LabelX1
        '
        Me.LabelX1.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX1.ForeColor = System.Drawing.Color.Black
        Me.LabelX1.Location = New System.Drawing.Point(12, 12)
        Me.LabelX1.Name = "LabelX1"
        Me.LabelX1.Size = New System.Drawing.Size(91, 23)
        Me.LabelX1.TabIndex = 0
        Me.LabelX1.Text = "Vendor ID"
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
        Me.txtVendorID.ForeColor = System.Drawing.Color.Black
        Me.txtVendorID.Location = New System.Drawing.Point(109, 13)
        Me.txtVendorID.Name = "txtVendorID"
        Me.txtVendorID.Size = New System.Drawing.Size(100, 25)
        Me.txtVendorID.TabIndex = 0
        '
        'btnSelectVendor
        '
        Me.btnSelectVendor.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnSelectVendor.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.btnSelectVendor.Location = New System.Drawing.Point(6, 41)
        Me.btnSelectVendor.Name = "btnSelectVendor"
        Me.btnSelectVendor.Size = New System.Drawing.Size(90, 29)
        Me.btnSelectVendor.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnSelectVendor.TabIndex = 18
        Me.btnSelectVendor.Text = "Vendor"
        '
        'txtAddress
        '
        Me.txtAddress.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtAddress.Border.Class = "TextBoxBorder"
        Me.txtAddress.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtAddress.DisabledBackColor = System.Drawing.Color.White
        Me.txtAddress.ForeColor = System.Drawing.Color.Black
        Me.txtAddress.Location = New System.Drawing.Point(109, 75)
        Me.txtAddress.Multiline = True
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(397, 120)
        Me.txtAddress.TabIndex = 2
        '
        'LabelX2
        '
        Me.LabelX2.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX2.ForeColor = System.Drawing.Color.Black
        Me.LabelX2.Location = New System.Drawing.Point(12, 74)
        Me.LabelX2.Name = "LabelX2"
        Me.LabelX2.Size = New System.Drawing.Size(91, 23)
        Me.LabelX2.TabIndex = 19
        Me.LabelX2.Text = "Address"
        '
        'txtCity
        '
        Me.txtCity.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtCity.Border.Class = "TextBoxBorder"
        Me.txtCity.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtCity.DisabledBackColor = System.Drawing.Color.White
        Me.txtCity.ForeColor = System.Drawing.Color.Black
        Me.txtCity.Location = New System.Drawing.Point(109, 201)
        Me.txtCity.Name = "txtCity"
        Me.txtCity.Size = New System.Drawing.Size(244, 25)
        Me.txtCity.TabIndex = 3
        '
        'LabelX3
        '
        Me.LabelX3.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX3.ForeColor = System.Drawing.Color.Black
        Me.LabelX3.Location = New System.Drawing.Point(12, 200)
        Me.LabelX3.Name = "LabelX3"
        Me.LabelX3.Size = New System.Drawing.Size(91, 23)
        Me.LabelX3.TabIndex = 21
        Me.LabelX3.Text = "City"
        '
        'txtState
        '
        Me.txtState.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtState.Border.Class = "TextBoxBorder"
        Me.txtState.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtState.DisabledBackColor = System.Drawing.Color.White
        Me.txtState.ForeColor = System.Drawing.Color.Black
        Me.txtState.Location = New System.Drawing.Point(109, 232)
        Me.txtState.Name = "txtState"
        Me.txtState.Size = New System.Drawing.Size(100, 25)
        Me.txtState.TabIndex = 4
        '
        'LabelX4
        '
        Me.LabelX4.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX4.ForeColor = System.Drawing.Color.Black
        Me.LabelX4.Location = New System.Drawing.Point(12, 231)
        Me.LabelX4.Name = "LabelX4"
        Me.LabelX4.Size = New System.Drawing.Size(91, 23)
        Me.LabelX4.TabIndex = 23
        Me.LabelX4.Text = "State"
        '
        'txtZip
        '
        Me.txtZip.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtZip.Border.Class = "TextBoxBorder"
        Me.txtZip.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtZip.DisabledBackColor = System.Drawing.Color.White
        Me.txtZip.ForeColor = System.Drawing.Color.Black
        Me.txtZip.Location = New System.Drawing.Point(109, 263)
        Me.txtZip.Name = "txtZip"
        Me.txtZip.Size = New System.Drawing.Size(100, 25)
        Me.txtZip.TabIndex = 5
        '
        'LabelX5
        '
        Me.LabelX5.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX5.ForeColor = System.Drawing.Color.Black
        Me.LabelX5.Location = New System.Drawing.Point(12, 262)
        Me.LabelX5.Name = "LabelX5"
        Me.LabelX5.Size = New System.Drawing.Size(91, 23)
        Me.LabelX5.TabIndex = 25
        Me.LabelX5.Text = "Zip Code"
        '
        'LabelX6
        '
        Me.LabelX6.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.LabelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX6.ForeColor = System.Drawing.Color.Black
        Me.LabelX6.Location = New System.Drawing.Point(12, 294)
        Me.LabelX6.Name = "LabelX6"
        Me.LabelX6.Size = New System.Drawing.Size(91, 23)
        Me.LabelX6.TabIndex = 27
        Me.LabelX6.Text = "Country"
        '
        'cmbCountry
        '
        Me.cmbCountry.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbCountry.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbCountry.DisplayMember = "Text"
        Me.cmbCountry.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbCountry.ForeColor = System.Drawing.Color.Black
        Me.cmbCountry.FormattingEnabled = True
        Me.cmbCountry.ItemHeight = 19
        Me.cmbCountry.Location = New System.Drawing.Point(109, 294)
        Me.cmbCountry.Name = "cmbCountry"
        Me.cmbCountry.Size = New System.Drawing.Size(397, 25)
        Me.cmbCountry.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.cmbCountry.TabIndex = 6
        '
        'chkService
        '
        Me.chkService.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.chkService.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkService.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.chkService.ForeColor = System.Drawing.Color.Black
        Me.chkService.Location = New System.Drawing.Point(109, 341)
        Me.chkService.Name = "chkService"
        Me.chkService.Size = New System.Drawing.Size(155, 23)
        Me.chkService.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkService.TabIndex = 7
        Me.chkService.Text = "Service Supplier"
        '
        'chkMaterial
        '
        Me.chkMaterial.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.chkMaterial.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.chkMaterial.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.chkMaterial.ForeColor = System.Drawing.Color.Black
        Me.chkMaterial.Location = New System.Drawing.Point(109, 370)
        Me.chkMaterial.Name = "chkMaterial"
        Me.chkMaterial.Size = New System.Drawing.Size(175, 23)
        Me.chkMaterial.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.chkMaterial.TabIndex = 8
        Me.chkMaterial.Text = "Raw Material Supplier"
        '
        'RadialMenu1
        '
        Me.RadialMenu1.BackColor = System.Drawing.Color.White
        Me.RadialMenu1.ForeColor = System.Drawing.Color.Black
        Me.RadialMenu1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.menuSave, Me.menuNewVendor, Me.mnuDelete})
        Me.RadialMenu1.Location = New System.Drawing.Point(312, 435)
        Me.RadialMenu1.Name = "RadialMenu1"
        Me.RadialMenu1.Size = New System.Drawing.Size(28, 28)
        Me.RadialMenu1.Symbol = ""
        Me.RadialMenu1.TabIndex = 31
        Me.RadialMenu1.Text = "RadialMenu1"
        '
        'menuSave
        '
        Me.menuSave.Command = Me.cmdSave
        Me.menuSave.Image = Global.VendorAudits.My.Resources.Resources.Save
        Me.menuSave.Name = "menuSave"
        Me.menuSave.Text = "Save"
        '
        'cmdSave
        '
        Me.cmdSave.Name = "cmdSave"
        '
        'menuNewVendor
        '
        Me.menuNewVendor.Command = Me.cmdNew
        Me.menuNewVendor.Image = Global.VendorAudits.My.Resources.Resources.new_page
        Me.menuNewVendor.Name = "menuNewVendor"
        Me.menuNewVendor.Text = "New"
        '
        'cmdNew
        '
        Me.cmdNew.Name = "cmdNew"
        '
        'mnuDelete
        '
        Me.mnuDelete.Command = Me.cmdDelete
        Me.mnuDelete.Image = Global.VendorAudits.My.Resources.Resources.Delete
        Me.mnuDelete.Name = "mnuDelete"
        Me.mnuDelete.Text = "Delete"
        '
        'cmdDelete
        '
        Me.cmdDelete.Name = "cmdDelete"
        '
        'TouchKeyboard1
        '
        Me.TouchKeyboard1.FloatingLocation = New System.Drawing.Point(0, 0)
        Me.TouchKeyboard1.FloatingSize = New System.Drawing.Size(740, 250)
        Me.TouchKeyboard1.Location = New System.Drawing.Point(0, 0)
        Me.TouchKeyboard1.Size = New System.Drawing.Size(740, 250)
        Me.TouchKeyboard1.Text = ""
        '
        'txtVendorName
        '
        Me.txtVendorName.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.txtVendorName.Border.Class = "TextBoxBorder"
        Me.txtVendorName.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.txtVendorName.DisabledBackColor = System.Drawing.Color.White
        Me.txtVendorName.ForeColor = System.Drawing.Color.Black
        Me.txtVendorName.Location = New System.Drawing.Point(109, 44)
        Me.txtVendorName.Name = "txtVendorName"
        Me.txtVendorName.Size = New System.Drawing.Size(397, 25)
        Me.txtVendorName.TabIndex = 1
        '
        'frmVendors
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(653, 475)
        Me.Controls.Add(Me.txtVendorName)
        Me.Controls.Add(Me.RadialMenu1)
        Me.Controls.Add(Me.chkMaterial)
        Me.Controls.Add(Me.chkService)
        Me.Controls.Add(Me.cmbCountry)
        Me.Controls.Add(Me.LabelX6)
        Me.Controls.Add(Me.txtZip)
        Me.Controls.Add(Me.LabelX5)
        Me.Controls.Add(Me.txtState)
        Me.Controls.Add(Me.LabelX4)
        Me.Controls.Add(Me.txtCity)
        Me.Controls.Add(Me.LabelX3)
        Me.Controls.Add(Me.txtAddress)
        Me.Controls.Add(Me.LabelX2)
        Me.Controls.Add(Me.btnSelectVendor)
        Me.Controls.Add(Me.txtVendorID)
        Me.Controls.Add(Me.LabelX1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "frmVendors"
        Me.SettingsButtonVisible = True
        Me.ShowIcon = False
        Me.Text = "Vendor Maintenance"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents txtVendorID As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents btnSelectVendor As DevComponents.DotNetBar.ButtonX
    Friend WithEvents txtAddress As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents txtCity As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents txtState As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX4 As DevComponents.DotNetBar.LabelX
    Friend WithEvents txtZip As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX5 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX6 As DevComponents.DotNetBar.LabelX
    Friend WithEvents cmbCountry As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents chkService As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents chkMaterial As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents RadialMenu1 As DevComponents.DotNetBar.RadialMenu
    Friend WithEvents menuSave As DevComponents.DotNetBar.RadialMenuItem
    Friend WithEvents menuNewVendor As DevComponents.DotNetBar.RadialMenuItem
    Friend WithEvents mnuDelete As DevComponents.DotNetBar.RadialMenuItem
    Friend WithEvents TouchKeyboard1 As DevComponents.DotNetBar.Keyboard.TouchKeyboard
    Friend WithEvents cmdSave As DevComponents.DotNetBar.Command
    Friend WithEvents cmdNew As DevComponents.DotNetBar.Command
    Friend WithEvents cmdDelete As DevComponents.DotNetBar.Command
    Friend WithEvents txtVendorName As DevComponents.DotNetBar.Controls.TextBoxX
End Class
