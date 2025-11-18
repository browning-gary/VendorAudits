Public Class frmSelectAudit
    Public selectedAudit As String

    Private Sub frmSelectAudit_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim dr As SqlDataReader
        Dim connect As String

        Try
            dgAuditList.Rows.Clear()

            If blnIsRemote = True Then
                connect = My.Settings.dbLocalConnection
            Else
                connect = My.Settings.dbConnection
            End If
            dr = SqlHelper.ExecuteReader(connect, CommandType.Text, "select * from qryAuditList")
            If dr.HasRows = True Then
                dgAuditList.AllowUserToAddRows = True
                While (dr.Read)
                    Dim newRow As DataGridViewRow = CType(dgAuditList.Rows(dgAuditList.NewRowIndex).Clone, DataGridViewRow)
                    newRow.Cells(0).Value = dr.Item(0).ToString
                    If Not IsDBNull(dr.Item(1)) Then
                        newRow.Cells(1).Value = FormatDateTime(Convert.ToDateTime(dr.Item(1)), _
                                                    DateFormat.ShortDate).ToString
                    Else
                        newRow.Cells(1).Value = ""
                    End If
                    newRow.Cells(2).Value = dr.Item(2).ToString
                    dgAuditList.Rows.Add(newRow)
                End While
                dgAuditList.AllowUserToAddRows = False
            End If
            dr.Close()

        Catch ex As Exception
            showErrorMessage("Error getting list of audits: " & ex.ToString, "Main Form", "Form.Load")
        End Try
    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        selectedAudit = dgAuditList.CurrentRow.Cells(0).Value.ToString
        Me.DialogResult = Windows.Forms.DialogResult.OK
        Me.Hide()
    End Sub

    Private Sub dgAuditList_ColumnHeaderMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgAuditList.ColumnHeaderMouseClick
        If e.ColumnIndex = 1 Then
            Dim Column2 As DataGridViewColumn = dgAuditList.Columns(1)
            For Each r As DataGridViewRow In dgAuditList.Rows
                r.Cells(Column2.Index).Value = CDate(r.Cells(Column2.Index).Value)
            Next
        End If
    End Sub

    Private Sub dgAuditList_ColumnSortModeChanged(sender As Object, e As DataGridViewColumnEventArgs) Handles dgAuditList.ColumnSortModeChanged
        If e.Column.Index = 1 Then
            Dim Column2 As DataGridViewColumn = dgAuditList.Columns(1)
            For Each r As DataGridViewRow In dgAuditList.Rows
                r.Cells(Column2.Index).Value = Convert.ToDateTime(r.Cells(Column2.Index).Value)
            Next
        End If
    End Sub
    Private Sub dgAuditList_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgAuditList.DoubleClick
        btnSelect.RaiseClick()
    End Sub

    Private Sub dgAuditList_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgAuditList.CellContentClick

    End Sub
End Class