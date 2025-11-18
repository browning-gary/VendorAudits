Public Class frmMainForm

    Private Sub btnOpen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOpen.Click
        frmSelectAudit.ShowDialog()
        txtAuditID.Text = frmSelectAudit.selectedAudit
        'cmdLoadAudit.Execute()
    End Sub

    Private Sub frmMainForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnViewCategories_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnViewCategories.Click
        frmAuditFindings.txtAuditID.Text = Me.txtAuditID.Text
        frmAuditFindings.Show()
    End Sub

    Private Sub SuperTabControl1_SelectedTabChanged(ByVal sender As System.Object, ByVal e As DevComponents.DotNetBar.SuperTabStripSelectedTabChangedEventArgs) Handles SuperTabControl1.SelectedTabChanged

    End Sub

    Private Sub cmdLoadAudit_Executed(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdLoadAudit.Executed
        Dim ds As New DataSet
        Dim data As New TFAAuditData.TFA.VendorAudits.AuditData

        'data.getAuditDate(txtAuditID.Text, ds)
        'If ds.Tables(0).Rows.Count > 0 Then
        '    txtVendor.Text = ds.Tables(0).Rows(0).Item("Vendor").ToString
        '    dtAuditDate.Text = ds.Tables(0).Rows(0).Item("AuditDate").ToString
        '    txtIssuedTo.Text = ds.Tables(0).Rows(0).Item("Issued").ToString
        '    txtPerformedBy.Text = ds.Tables(0).Rows(0).Item("Performed").ToString
        '    If Not IsDBNull(ds.Tables(0).Rows(0).Item("SorA")) Then
        '        If ds.Tables(0).Rows(0).Item("SorA").ToString = "2" Then
        '            chkAudit.Checked = True
        '        End If
        '        If ds.Tables(0).Rows(0).Item("SorA").ToString = "1" Then
        '            chkSurvey.Checked = True
        '        End If
        '    End If
        '    txtEvaluationPer.Text = ds.Tables(0).Rows(0).Item("Evaluation").ToString
        '    txtApproved.Text = ds.Tables(0).Rows(0).Item("Supply").ToString
        '    txtTitle.Text = ds.Tables(0).Rows(0).Item("ProgTitle").ToString
        '    txtRev.Text = ds.Tables(0).Rows(0).Item("ProgRev").ToString
        '    txtRevDate.Text = FormatDateTime(CDate(ds.Tables(0).Rows(0).Item("ProgDate")), DateFormat.ShortDate).ToString
        '    If Not IsDBNull(ds.Tables(0).Rows(0).Item("Completed")) Then
        '        If ds.Tables(0).Rows(0).Item("Completed").ToString = "2" Then
        '            chkCompleteNo.Checked = True
        '        End If
        '        If ds.Tables(0).Rows(0).Item("Completed").ToString = "1" Then
        '            chkCompleteYes.Checked = True
        '        End If
        '    End If
        '    If Not IsDBNull(ds.Tables(0).Rows(0).Item("Comments")) Then
        '        If ds.Tables(0).Rows(0).Item("Comments").ToString = "2" Then
        '            chkAttachedNo.Checked = True
        '        End If
        '        If ds.Tables(0).Rows(0).Item("Comments").ToString = "1" Then
        '            chkAttachedYes.Checked = True
        '        End If
        '    End If
        '    txtContact.Text = ds.Tables(0).Rows(0).Item("Contact").ToString
        '    txtEvalLocation.Text = ds.Tables(0).Rows(0).Item("Location").ToString
        '    txtPhone.Text = ds.Tables(0).Rows(0).Item("LocPhone").ToString()

        '    txtQIR.Text = ds.Tables(0).Rows(0).Item("QIR").ToString
        '    If ds.Tables(0).Rows(0).Item("Approved").Equals(True) Then
        '        chkApproved.Checked = True
        '    End If
        '    txtApprovedBy.Text = ds.Tables(0).Rows(0).Item("Approved_By").ToString
        '    If ds.Tables(0).Rows(0).Item("Reviewed").Equals(True) Then
        '        chkReviewed.Checked = True
        '    End If
        '    txtReviewedBy.Text = ds.Tables(0).Rows(0).Item("Reviewed_by").ToString

        'End If
        'ds = Nothing

    End Sub

    Private Sub cmdNewAudit_Executed(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdNewAudit.Executed

    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click

    End Sub
End Class
