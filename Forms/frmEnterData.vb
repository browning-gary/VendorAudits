Imports DevComponents.DotNetBar.Keyboard
Imports DevComponents.DotNetBar

Public Class frmEnterData
    Dim functions As New TFA.VendorAudit.Functions.clsFunctions
    Dim blnNewEntry As Boolean = False
    Dim blnResultChanged As Boolean = False
    Public section, item, result As String

    Public Sub LoadSectionData(ByVal category As String, ByVal audit As String)
        Dim dr As SqlDataReader

        Try
            txtAuditID.Text = audit

            dr = SqlHelper.ExecuteReader(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                                  My.Settings.dbConnection)), _
                                         CommandType.Text, _
                        "SELECT * FROM qrySectionData WHERE AuditID = '" & audit & "' AND RefNo = " & category)
            If dr.HasRows Then
                dr.Read()
                item = dr.Item("itemno").ToString
                If Not IsDBNull(dr.Item("reference")) Then
                    txtSectionText.Text = dr.Item("reference").ToString
                Else
                    txtSectionText.Text = ""
                End If
                If Not IsDBNull(dr.Item("Finding")) Then
                    txtFinding.Text = dr.Item("finding").ToString
                End If
                If Not IsDBNull(dr.Item("result")) Then
                    If dr.Item("Result").ToString.Equals("1") Then
                        chkSatisfactory.Checked = True
                    ElseIf dr.Item("Result").ToString.Equals("2") Then
                        chkUnsatisfactory.Checked = True
                    ElseIf dr.Item("Result").ToString.Equals("3") Then
                        chkNA.Checked = True
                    ElseIf dr.Item("Result").ToString.Equals("4") Then
                        chkObserv.Checked = True
                    Else

                    End If
                    ' cmboResult.SelectedIndex = CInt(CDbl(dr.Item("result").ToString) - 1)
                End If
            Else
                txtFinding.Text = ""
                'cmboResult.SelectedItem = Nothing
                blnNewEntry = True
            End If
            dr.Close()
            txtFinding.Tag = ""
            'cmboResult.Tag = ""
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show("Error loading section results:" & vbNewLine & vbNewLine & ex.ToString, _
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub saveData()
        Dim dr As SqlDataReader
        Dim sql As String = ""
        Dim result As String = ""
        Dim findingText As String = ""

        Try
            If chkSatisfactory.Checked = True Then
                result = "1"
            ElseIf chkUnsatisfactory.Checked = True Then
                result = "2"
            ElseIf chkNA.Checked = True Then
                result = "3"
            ElseIf chkObserv.Checked = True Then
                result = "4"
            End If

            findingText = txtFinding.Text.Replace("'", "''")

            dr = SqlHelper.ExecuteReader(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                                  My.Settings.dbConnection)), CommandType.Text, _
                "SELECT * FROM audit_files WHERE AuditID = '" & txtAuditID.Text & _
                "' AND RefNo = " & section)
            'build the query
            If dr.HasRows = False Then
                sql = "INSERT INTO Audit_Files (AuditID,RefNo,Itemno,Finding,Result,NotTransferred) VALUES " & _
                    "('" & txtAuditID.Text & "'," & section & "," & item & ",'" & findingText & "', " & _
                    result & ",1)"
            Else
                sql = "UPDATE Audit_Files SET Finding = '" & findingText & "', Result = " & _
                    result & ", NotTransferred=1 WHERE AuditID = '" & txtAuditID.Text & _
                "' AND RefNo = " & section
            End If
            dr.Close()

            'run action query
            functions.runStoredProcedure("", Nothing, sql, blnIsRemote)

            txtFinding.Tag = ""
            'cmboResult.Tag = ""
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show("Error saving this category:" & vbNewLine & vbNewLine & ex.ToString, _
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click
        If chkSatisfactory.Checked = False AndAlso chkNA.Checked = False AndAlso chkObserv.Checked = False _
            AndAlso chkUnsatisfactory.Checked = False Then
            MessageBox.Show("Please select the section result.", "No Result Value")
            Exit Sub
        End If
        saveData()
        blnResultChanged = False
        Me.DialogResult = Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        blnResultChanged = False
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub frmEnterData_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If Me.DialogResult = Windows.Forms.DialogResult.Cancel Then
            If txtFinding.Tag.ToString = "M" Then
                If MessageBox.Show("The finding for this section has changed.  Do you want to save?", "Save?",
                                                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    saveData()
                End If
            End If
            If blnResultChanged = True Then
                If MessageBox.Show("The result for this section has changed.  Do you want to save?", "Save?",
                                                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    saveData()
                End If
            End If
        End If
    End Sub

    Private Sub txtFinding_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFinding.TextChanged
        txtFinding.Tag = "M"
    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        If blnShowKeyboard = True Then
            TouchKeyboard1.SetShowTouchKeyboard(txtFinding, TouchKeyboardStyle.Floating)
            'TouchKeyboard1.SetShowTouchKeyboard(cmboResult, TouchKeyboardStyle.Floating)
        End If

    End Sub

    Private Sub txtAuditID_GotFocus(sender As Object, e As EventArgs) Handles txtAuditID.GotFocus

    End Sub

    Private Sub chkSatisfactory_CheckedChanged(sender As Object, e As EventArgs) Handles chkSatisfactory.CheckedChanged
        If chkSatisfactory.Checked = True Then
            result = "S"
            blnResultChanged = True
        End If
    End Sub

    Private Sub chkUnsatisfactory_CheckedChanged(sender As Object, e As EventArgs) Handles chkUnsatisfactory.CheckedChanged
        If chkUnsatisfactory.Checked = True Then
            result = "U"
            blnResultChanged = True
        End If
    End Sub

    Private Sub chkNA_CheckedChanged(sender As Object, e As EventArgs) Handles chkNA.CheckedChanged
        If chkNA.Checked = True Then
            result = "NA"
            blnResultChanged = True
        End If
    End Sub

    Private Sub chkObserv_CheckedChanged(sender As Object, e As EventArgs) Handles chkObserv.CheckedChanged
        If chkObserv.Checked = True Then
            result = "O"
            blnResultChanged = True
        End If
    End Sub
End Class