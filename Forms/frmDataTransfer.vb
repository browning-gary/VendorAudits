Imports TFAAuditData.TFA.VendorAudits
Imports System.IO
Imports System.Xml

Public Class frmDataTransfer
    Public TransferDirection As Integer
    Dim conn As String
    Dim folderPath As String = ""
    Dim data As New AuditData
    Dim dsSettings As New DataSet
    
    Private Sub frmDataTransfer_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        data.Dispose()
        data = Nothing
    End Sub
    Private Sub frmDataTransfer_Load(sender As Object, e As EventArgs) Handles Me.Load
        
    End Sub
    Private Sub loadGrid(Optional folderPath As String = "")
        Dim dr As SqlDataReader

        Try
            dgAuditList.Rows.Clear()
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show("Error connecting to database: " & ex.ToString, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End Try

        Try
            If blnIsRemote = True And TransferDirection = 2 Then
                conn = My.Settings.dbLocalConnection
            Else
                conn = My.Settings.dbConnection
            End If
            If chkNetwork.Checked = True Then
                dr = SqlHelper.ExecuteReader(conn, CommandType.Text, "select * from qryAuditList")
                If dr.HasRows = True Then
                    dgAuditList.AllowUserToAddRows = True
                    While (dr.Read)
                        Dim newRow As DataGridViewRow = CType(dgAuditList.Rows(dgAuditList.NewRowIndex).Clone, DataGridViewRow)
                        newRow.Cells(0).Value = "False"
                        newRow.Cells(1).Value = dr.Item(0).ToString
                        If Not IsDBNull(dr.Item(1)) Then
                            newRow.Cells(2).Value = FormatDateTime(Convert.ToDateTime(dr.Item(1)),
                                                        DateFormat.ShortDate).ToString
                        Else
                            newRow.Cells(2).Value = ""
                        End If
                        newRow.Cells(3).Value = dr.Item(2).ToString
                        dgAuditList.Rows.Add(newRow)

                    End While
                    dgAuditList.AllowUserToAddRows = False
                End If
                dr.Close()
            Else
                If TransferDirection = 2 Then
                    dr = SqlHelper.ExecuteReader(conn, CommandType.Text, "select * from qryAuditList")
                    If dr.HasRows = True Then
                        dgAuditList.AllowUserToAddRows = True
                        While (dr.Read)
                            Dim newRow As DataGridViewRow = CType(dgAuditList.Rows(dgAuditList.NewRowIndex).Clone, DataGridViewRow)
                            newRow.Cells(0).Value = "False"
                            newRow.Cells(1).Value = dr.Item(0).ToString
                            If Not IsDBNull(dr.Item(1)) Then
                                newRow.Cells(2).Value = FormatDateTime(Convert.ToDateTime(dr.Item(1)),
                                                            DateFormat.ShortDate).ToString
                            Else
                                newRow.Cells(2).Value = ""
                            End If
                            newRow.Cells(3).Value = dr.Item(2).ToString
                            dgAuditList.Rows.Add(newRow)
                        End While
                        dgAuditList.AllowUserToAddRows = False
                    End If
                    dr.Close()
                Else
                    If IO.Directory.Exists(folderPath) Then
                        Dim diTopLevel As New DirectoryInfo(folderPath)
                        For Each fi In diTopLevel.EnumerateFiles("Audit*.xml", SearchOption.TopDirectoryOnly)
                            If fi.Name.Contains("_") Then
                                Dim id As String = IO.Path.GetFileNameWithoutExtension(fi.Name)
                                id = id.Substring(InStr(id, "_"))
                                Dim xmlfile As XmlReader
                                xmlfile = XmlReader.Create(fi.FullName, New XmlReaderSettings)
                                Dim ds As New DataSet
                                Dim dv As New DataView
                                Dim audDate As String = ""
                                Dim vend As String = ""

                                ds.ReadXml(xmlfile)
                                If ds.Tables.Count > 0 Then
                                    If ds.Tables("Audit_Info") IsNot Nothing Then
                                        dv = New DataView(ds.Tables("Audit_Info"))
                                        audDate = dv(0).Item("AuditDate").ToString
                                    End If
                                    If ds.Tables("Vendor_Master") IsNot Nothing Then
                                        dv = New DataView(ds.Tables("Vendor_Master"))
                                        vend = dv(0).Item("Vendor").ToString
                                    End If
                                    dv.Dispose()
                                    Dim rowdata As String() = {"False", id, FormatDateTime(CDate(audDate), DateFormat.ShortDate).ToString,
                                                               vend}
                                    dgAuditList.Rows.Add(rowdata)
                                End If
                            End If
                        Next
                    End If
                End If

            End If
        Catch ex As Exception
            showErrorMessage("Error getting list of audits: " & ex.ToString, "Main Form", "Form.Load")
        End Try
    End Sub

    Private Sub chkImport_CheckedChanged(sender As Object, e As EventArgs)
        ' If chkImport.Checked = True Then
        TransferDirection = 1
        If chkNetwork.Checked = True Then
            conn = My.Settings.dbConnection
            lblAudits.Text = "Select Audits on Server to Import"
        Else
            Dim dlg As New FolderBrowserDialog With {
                .Description = "Select folder/directory to import files from",
                .RootFolder = Environment.SpecialFolder.MyComputer
            }
            If dlg.ShowDialog = Windows.Forms.DialogResult.OK Then
                folderPath = dlg.SelectedPath
                lblAudits.Text = "Select Audits in Directory To Import"
            End If
            dlg.Dispose()
        End If
        loadGrid(folderPath)
        'End If
    End Sub

    Private Sub chkExport_CheckedChanged(sender As Object, e As EventArgs)

        TransferDirection = 2

        conn = My.Settings.dbConnection
       
        lblAudits.Text = "Select Local Audits to Transfer"
        loadGrid(folderPath)

    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        Try
            'loop through datagrid to find audits to transfer
            dgAuditList.EndEdit()
            Dim cnt As Integer = 0
            For Each row As DataGridViewRow In dgAuditList.Rows
                If row.Cells(0).Value.ToString.Equals("True") Then
                    cnt += 1
                End If
            Next
            If cnt > 0 Then
                If MessageBox.Show("Do you want to continue and transfer the selected audits?", "Transfer?", _
                                   MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
                    Exit Sub
                End If
                'transfer selected audits using specified method
                For Each row As DataGridViewRow In dgAuditList.Rows
                    If row.Cells(0).Value.ToString.Equals("True") Then
                        'transfer selected audit
                        If chkNetwork.Checked = True Then
                            data.transferData(row.Cells(1).Value.ToString, TransferDirection, chkNetwork.Checked, _
                                              blnIsRemote)
                        Else
                            data.transferData(row.Cells(1).Value.ToString, TransferDirection, chkNetwork.Checked, _
                                              blnIsRemote, folderPath)
                        End If
                    End If
                Next
                MessageBox.Show("Transfer complete.")
            Else
                MessageBox.Show("Please select audit(s) to transfer.", "No Selection")
            End If
        Catch ex As Exception

        Finally

        End Try

    End Sub

    Private Sub btnSelectAll_Click(sender As Object, e As EventArgs) Handles btnSelectAll.Click
        For x As Integer = 0 To dgAuditList.Rows.Count - 1
            If dgAuditList.Rows(x).Cells(0).Value.ToString = "False" Then
                dgAuditList.Rows(x).Cells(0).Value = "True"
            Else
                dgAuditList.Rows(x).Cells(0).Value = "False"
            End If
        Next
    End Sub

    Private Sub dgAuditList_ColumnHeaderMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgAuditList.ColumnHeaderMouseClick
        If e.ColumnIndex = 2 Then
            Dim col As DataGridViewColumn = dgAuditList.Columns(2)
            For Each r As DataGridViewRow In dgAuditList.Rows
                r.Cells(col.Index).Value = Convert.ToDateTime(r.Cells(col.Index).Value)
            Next
            dgAuditList.Sort(Column2, System.ComponentModel.ListSortDirection.Ascending)
        End If
    End Sub

    Private Sub btnImport_Click(sender As Object, e As EventArgs) Handles btnImport.Click

    End Sub

    Private Sub btnExportToFile_Click(sender As Object, e As EventArgs) Handles btnExportToFile.Click
        Try
            dgAuditList.EndEdit()
            TransferDirection = 2
            btnExport.Checked = True
            btnImport.Checked = False
            chkNetwork.Checked = False

            Dim dlg As New FolderBrowserDialog With {
                .Description = "Select folder/directory for Audit Files",
                .RootFolder = Environment.SpecialFolder.MyComputer
            }
            If dlg.ShowDialog = Windows.Forms.DialogResult.OK Then
                folderPath = dlg.SelectedPath
                lblExport.Text = "Export to directory " & folderPath
                lblExport.Show()
                lblImport.Hide()
                loadGrid("")
                ' dsSettings.Tables("Settings").Rows(0).Item("XferFileTo") = dlg.SelectedPath
            Else
                Exit Try
            End If
            dlg.Dispose()

        Catch ex As Exception

        End Try

    End Sub

    Private Sub btnExportNetwork_Click(sender As Object, e As EventArgs) Handles btnExportNetwork.Click
        chkNetwork.Checked = True
        TransferDirection = 2
        btnExport.Checked = True
        btnImport.Checked = False
        lblExport.Text = "Export to network"
        If blnIsRemote = True Then
            lblAudits.Text = "Select Local Audits to Export"
        Else
            lblAudits.Text = "Select Audits to Export"
        End If

        lblExport.Show()
        lblImport.Hide()
        loadGrid("")
    End Sub

    Private Sub ButtonItem1_Click(sender As Object, e As EventArgs) Handles btnImportNetwork.Click
        TransferDirection = 1
        chkNetwork.Checked = True
        conn = My.Settings.dbConnection
        If blnIsRemote = True Then
            lblAudits.Text = "Select Audits on Server to Import"
        Else
            lblAudits.Text = "Select Audits to Import"
        End If
        lblImport.Text = "Import from network"
        lblExport.Hide()
        lblImport.Show()
        loadGrid(folderPath)
        btnImport.Checked = True
        btnExport.Checked = False
    End Sub

    Private Sub btnImportFromFile_Click(sender As Object, e As EventArgs) Handles btnImportFromFile.Click
        TransferDirection = 1
        btnImport.Checked = True
        btnExport.Checked = False
        chkNetwork.Checked = False

        Dim dlg As New FolderBrowserDialog With {
            .Description = "Select folder/directory to import files from",
            .RootFolder = Environment.SpecialFolder.MyComputer
        }
        If dlg.ShowDialog = Windows.Forms.DialogResult.OK Then
            folderPath = dlg.SelectedPath
            lblAudits.Text = "Select Audits in Selected Directory To Import"
            lblImport.Text = "Import from directory " & folderPath
            lblExport.Hide()
            lblImport.Show()
            'dsSettings.Tables("Settings").Rows(0).Item("XferFileFrom") = folderPath
        End If
        dlg.Dispose()
        loadGrid(folderPath)


    End Sub
End Class