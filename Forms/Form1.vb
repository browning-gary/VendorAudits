Public Class Form1
    Dim functions As New TFA.VendorAudit.Functions.clsFunctions
    Private Sub MetroTileItem2_Click(sender As Object, e As EventArgs) Handles tileOpenAudit.Click
        frmSelectAudit.ShowDialog()
        If frmSelectAudit.DialogResult = Windows.Forms.DialogResult.OK Then
            'get the selected audit
            frmAuditInfo.txtAuditID.Text = frmSelectAudit.selectedAudit
            Cursor = Cursors.WaitCursor
            'load the audit
            frmAuditInfo.cmdLoadAudit.Execute()
            Cursor = Cursors.Default
            'show the form
            frmAuditInfo.Show()
        End If
        frmSelectAudit.Dispose()
    End Sub

    Private Sub MetroTileItem1_Click(sender As Object, e As EventArgs) Handles tileNewAudit.Click
        frmAuditInfo.btnNewAudit.PerformClick()
        frmAuditInfo.Show()
    End Sub

    Private Sub MetroTileItem10_Click(sender As Object, e As EventArgs) Handles tileVendors.Click
        Cursor = Cursors.WaitCursor
        frmVendors.Show()
        Cursor = Cursors.Default
    End Sub

    Private Sub tileOptions_Click(sender As Object, e As EventArgs) Handles tileOptions.Click
        frmOptions.ShowDialog()
        frmOptions.Dispose()
    End Sub

    Private Sub MetroTileItem9_Click(sender As Object, e As EventArgs) Handles tileCategoryMaintenance.Click
        frmCategoryMaintenance.Show()
    End Sub

    Private Sub Form1_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        functions.Dispose()
        functions = Nothing

        GC.Collect()
        GC.WaitForFullGCComplete()

    End Sub

    Private Sub Form1_HelpButtonClick(sender As Object, e As EventArgs) Handles Me.HelpButtonClick
        MessageBox.Show("HELP!")
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load
        'load application settings
        functions.loadProgramSettings()

        If blnIsRemote = True Then
            Me.Text = "TFA Vendor Audits (local)"
        Else
            Me.Text = "TFA Vendor Audits"
        End If

        frmLogin.ShowDialog()
        If frmLogin.DialogResult = Windows.Forms.DialogResult.OK Then


        ElseIf frmLogin.DialogResult = Windows.Forms.DialogResult.Cancel Then
            Application.Exit()
        End If
    End Sub

    Private Sub Form1_SettingsButtonClick(sender As Object, e As EventArgs) Handles Me.SettingsButtonClick
        frmOptions.ShowDialog()
        frmOptions.Dispose()
    End Sub

    Private Sub tileExport_Click(sender As Object, e As EventArgs) Handles tileExport.Click
        frmDataTransfer.TransferDirection = 1
        frmDataTransfer.Show()
    End Sub

    Private Sub tileImport_Click(sender As Object, e As EventArgs) Handles tileImport.Click
        frmDataTransfer.TransferDirection = 2
        frmDataTransfer.Show()
    End Sub

    Private Sub tilePrintTemplate_Click(sender As Object, e As EventArgs) Handles tilePrintTemplate.Click
        frmBlankAudit.Show()

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub
End Class