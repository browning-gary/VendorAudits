Imports TFAAuditData.TFA.VendorAudits

Public Class frmSelectVendor
    Public selectedVendor As String
    Private Sub frmSelectVendor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim data As New AuditData
        Try
            Dim dr As SqlDataReader
            dr = data.GetVendorList(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                                My.Settings.dbConnection)))
            If dr.HasRows = True Then
                While (dr.Read)
                    Dim row As String() = {dr.Item("VendorID").ToString, dr.Item("Vendor").ToString, _
                                           dr.Item("City").ToString, dr.Item("State").ToString}
                    dgVendors.Rows.Add(row)
                End While
            End If
            dr.Close()
        Catch se As SqlException
            MessageBox.Show(se.Message)
        Catch ex As Exception
            MessageBox.Show(ex.ToString)

        Finally
            data.Dispose()
            data = Nothing
        End Try


    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        If dgVendors.SelectedRows Is Nothing Then
            MessageBox.Show("Please select a vendor")
            Exit Sub
        End If
        For x As Integer = 0 To dgVendors.Rows.Count - 1
            If dgVendors.Rows(x).Selected = True Then
                selectedVendor = dgVendors.Rows(x).Cells(0).Value.ToString & "|" & _
                                dgVendors.Rows(x).Cells(1).Value.ToString()
            End If
        Next

        Me.DialogResult = Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub
End Class