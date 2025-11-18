Imports DevComponents.DotNetBar.Keyboard
Imports DevComponents.DotNetBar

Public Class frmVendors
    Dim functions As New TFA.VendorAudit.Functions.clsFunctions
    Dim data As New TFAAuditData.TFA.VendorAudits.AuditData
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        If blnShowKeyboard = True Then
            TouchKeyboard1.SetShowTouchKeyboard(txtVendorID, TouchKeyboardStyle.Floating)
            TouchKeyboard1.SetShowTouchKeyboard(txtVendorName, TouchKeyboardStyle.Floating)
            TouchKeyboard1.SetShowTouchKeyboard(txtAddress, TouchKeyboardStyle.Floating)
            TouchKeyboard1.SetShowTouchKeyboard(txtCity, TouchKeyboardStyle.Floating)
            TouchKeyboard1.SetShowTouchKeyboard(txtState, TouchKeyboardStyle.Floating)
            TouchKeyboard1.SetShowTouchKeyboard(txtZip, TouchKeyboardStyle.Floating)
            TouchKeyboard1.SetShowTouchKeyboard(cmbCountry, TouchKeyboardStyle.Floating)
        End If

        functions.loadCountries(cmbCountry)

    End Sub
    Private Sub btnSelectVendor_Click(sender As Object, e As EventArgs) Handles btnSelectVendor.Click
        Try
            frmSelectVendor.ShowDialog()
            If frmSelectVendor.DialogResult = Windows.Forms.DialogResult.OK Then
                Dim vendor() As String
                vendor = frmSelectVendor.selectedVendor.Split(CChar("|"))
                txtVendorName.Text = vendor(1)
                txtVendorName.Tag = vendor(0)
                txtVendorID.Text = vendor(0)
                Call loadVendor()
            End If
            frmSelectVendor.Dispose()
        Catch SE As SqlClient.SqlException
            MessageBox.Show(SE.Message)
        Catch ex As Exception
            MessageBox.Show(ex.ToString)
        End Try

    End Sub

    Private Sub frmVendors_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        functions.Dispose()
        functions = Nothing
        data.Dispose()
        data = Nothing
    End Sub

    Private Sub frmVendors_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub frmVendors_SettingsButtonClick(sender As Object, e As EventArgs) Handles Me.SettingsButtonClick
        frmOptions.ShowDialog()
        frmOptions.Dispose()
    End Sub
    Private Sub clearForm()
        Dim ctl As Control

        For Each ctl In Me.Controls
            If TypeOf ctl Is TextBox Then
                ctl.Text = ""
            End If
            If TypeOf ctl Is ComboBox Then
                ctl.Text = ""
            End If
        Next
    End Sub

    Private Sub cmdNew_Executed(sender As Object, e As EventArgs) Handles cmdNew.Executed
        clearForm()
        txtVendorID.Text = "0"
        txtVendorName.Focus()
    End Sub

    Private Sub cmdSave_Executed(sender As Object, e As EventArgs) Handles cmdSave.Executed
        Dim id As Integer
        Dim vendorID As String


        Try
            If txtVendorID.TextLength = 0 Then
                vendorID = "0"
            Else
                vendorID = txtVendorID.Text
            End If
            id = data.saveVendor(vendorID, txtVendorName.Text, txtAddress.Text, _
                                   txtCity.Text, txtState.Text, txtZip.Text, cmbCountry.Text, _
                                   CInt(IIf(chkService.Checked = True, "1", "2")), _
                                   CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, My.Settings.dbConnection)))
            If txtVendorID.Text.Equals("0") And id > 0 Then
                txtVendorID.Text = id.ToString
            End If
            ToastNotification.DefaultToastPosition = eToastPosition.TopCenter
            ToastNotification.DefaultToastGlowColor = eToastGlowColor.Blue
            ToastNotification.Show(Me, "Vendor saved.", eToastPosition.MiddleCenter)
        Catch ex As Exception
            MessageBox.Show("Error saving the vendor:" & vbNewLine & vbNewLine & ex.ToString, _
                             "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub cmdDelete_Executed(sender As Object, e As EventArgs) Handles cmdDelete.Executed
        Try
            Dim connectString As String = CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, My.Settings.dbConnection))
            If MessageBox.Show("Do you want to delete this vendor/supplier?", "Delete?", _
                                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) = _
                            Windows.Forms.DialogResult.OK Then
                If data.vendorHasData(connectString, txtVendorID.Text) = True Then
                    MessageBox.Show("This vendor has audits assigned to it.  Cannot delete.", "Has Data", _
                               MessageBoxButtons.OK, MessageBoxIcon.Stop)
                Else
                    If data.deleteVendor(connectString, txtVendorID.Text) = True Then
                        clearForm()
                        ToastNotification.DefaultToastPosition = eToastPosition.TopCenter
                        ToastNotification.DefaultToastGlowColor = eToastGlowColor.Blue
                        ToastNotification.Show(Me, "Vendor deleted.", eToastPosition.MiddleCenter)
                    End If
                End If
            End If

        Catch ex As Exception
            MessageBox.Show("Error deleting the vendor:" & vbNewLine & vbNewLine & ex.ToString, _
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub
    Private Sub loadVendor()
        Dim dr As SqlDataReader

        If txtVendorID.TextLength > 0 Then
            dr = data.getVendor(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, My.Settings.dbConnection)), _
                                txtVendorID.Text)
            If dr IsNot Nothing Then
                If dr.HasRows = True Then
                    dr.Read()
                    txtVendorName.Text = dr.Item("Vendor").ToString
                    txtAddress.Text = dr.Item("Address").ToString
                    txtCity.Text = dr.Item("City").ToString
                    txtState.Text = dr.Item("state").ToString
                    txtZip.Text = dr.Item("zipcode").ToString
                    cmbCountry.Text = dr.Item("Country").ToString
                    If dr.Item("Type").ToString.Equals("1") Then
                        chkService.Checked = True
                    ElseIf dr.Item("Type").ToString.Equals("2") Then
                        chkMaterial.Checked = True
                    End If
                End If
            End If
            dr.Close()
        End If
    End Sub

    Private Sub txtVendorID_LostFocus(sender As Object, e As EventArgs) Handles txtVendorID.LostFocus
        loadVendor()
    End Sub

    Private Sub txtVendorID_TextChanged(sender As Object, e As EventArgs) Handles txtVendorID.TextChanged

    End Sub
End Class