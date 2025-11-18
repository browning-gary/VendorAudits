Imports DevComponents.DotNetBar

Public Class frmBlankAudit
    Dim dsPrint As New dsPrintAudit
    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        Try
            Call loadAuditCategories()

            Dim rpt As New rptBlankAuditForm

            rpt.SetDataSource(dsPrint)

            rpt.SetParameterValue(0, CStr(IIf(txtVendor.TextLength > 0, txtVendor.Text, "")))
            rpt.SetParameterValue(1, CStr(IIf(txtLocation.TextLength > 0, txtLocation.Text, "")))
            rpt.SetParameterValue(2, CStr(IIf(txtContact.TextLength > 0, txtContact.Text, "")))
            rpt.SetParameterValue(3, CStr(IIf(txtPhone.TextLength > 0, txtPhone.Text, "")))
            rpt.SetParameterValue(4, CStr(IIf(dtEvalDate.Value <> #12:00:00 AM#, _
                                              dtEvalDate.Value.ToShortDateString, "")))
            rpt.SetParameterValue(5, CStr(IIf(txtPerformedBy.TextLength > 0, txtPerformedBy.Text, "")))
            rpt.SetParameterValue(6, CStr(IIf(cmbSupplierType.Text.Length > 0, _
                                              cmbSupplierType.Text, "")))
            rpt.SetParameterValue(7, CStr(IIf(cmbAuditType.Text.Length > 0, _
                                              cmbAuditType.Text, "")))
            Dim fPreview As New frmPreview
            fPreview.CrystalReportViewer1.ReportSource = rpt
            fPreview.WindowState = FormWindowState.Maximized
            fPreview.Show()

            rpt = Nothing

        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show("Error printing report:" & vbNewLine & vbNewLine & _
                              ex.ToString, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try


    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub
    Private Sub loadAuditCategories()
        Try
            Dim cmd As New SqlCommand
            Dim da As New SqlDataAdapter

            dsPrint.Tables(0).Rows.Clear()
            dsPrint.Tables(1).Rows.Clear()
            dsPrint.Tables(2).Rows.Clear()
            dsPrint.Tables(3).Rows.Clear()
            dsPrint.Tables(4).Rows.Clear()

            cmd.Connection = New SqlConnection(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                                   My.Settings.dbConnection)))
            cmd.CommandType = CommandType.Text
            da.SelectCommand = cmd

            cmd.Connection.Open()

            cmd.CommandText = "SELECT * FROM Categories"
            da.Fill(dsPrint, "Categories")

            cmd.CommandText = "SELECT * FROM Audit_Master"
            da.Fill(dsPrint, "Audit_Master")

            cmd.Connection.Close()

        Catch ex As Exception

        End Try

    End Sub
End Class