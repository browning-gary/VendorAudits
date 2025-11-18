Public Class dlgSelectAudit
    Dim conn As New SqlConnection()
    Public selectedAudit As String

    Private Sub dlgSelectAudit_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim dr As SqlDataReader

        Try
            If blnIsRemote = True Then
                conn.ConnectionString = My.Settings.dbLocalConnection
            Else
                conn.ConnectionString = My.Settings.dbConnection
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show("Error connecting to database: " & ex.ToString, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End Try

        Try
            dr = SqlHelper.ExecuteReader(conn, CommandType.Text, "select * from qryAuditList")
            If dr.HasRows = True Then
                While (dr.Read)
                    Dim rowdata As String() = {dr.Item(0).ToString, FormatDateTime(Convert.ToDateTime(dr.Item(1)), DateFormat.ShortDate).ToString, _
                            dr.Item(2).ToString}
                    dgAuditList.Rows.Add(rowdata)
                End While
            End If
            dr.Close()

        Catch ex As Exception
            showErrorMessage("Error getting list of audits: " & ex.ToString, "Main Form", "Form.Load")
        End Try

    End Sub

    Private Sub btnSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelect.Click
        selectedAudit = dgAuditList.CurrentRow.Cells(0).Value.ToString
        Me.DialogResult = Windows.Forms.DialogResult.OK
        Me.Hide()
    End Sub

    Private Sub dgAuditList_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgAuditList.DoubleClick
        btnSelect.RaiseClick()
    End Sub
End Class