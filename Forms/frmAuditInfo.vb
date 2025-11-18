Imports DevComponents.DotNetBar.Keyboard
Imports TFAAuditData.TFA.VendorAudits
Imports DevComponents.DotNetBar
Imports System.Drawing.Printing

Public Class frmAuditInfo
    Dim data As New AuditData
    Dim functions As New TFA.VendorAudit.Functions.clsFunctions
    Dim dsPrint As New dsPrintAudit
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        If blnShowKeyboard = True Then
            TouchKeyboard1.SetShowTouchKeyboard(txtAuditID, TouchKeyboardStyle.Inline)
            TouchKeyboard1.SetShowTouchKeyboard(txtIssuedTo, TouchKeyboardStyle.Inline)
            TouchKeyboard1.SetShowTouchKeyboard(txtApprovedToSupply, TouchKeyboardStyle.Floating)
            TouchKeyboard1.SetShowTouchKeyboard(txtEvaluationPer, TouchKeyboardStyle.Floating)
            TouchKeyboard1.SetShowTouchKeyboard(txtPerformedBy, TouchKeyboardStyle.Inline)
            TouchKeyboard1.SetShowTouchKeyboard(txtQualityTitle, TouchKeyboardStyle.Inline)
            TouchKeyboard1.SetShowTouchKeyboard(txtQualityRev, TouchKeyboardStyle.Inline)
            TouchKeyboard1.SetShowTouchKeyboard(txtContact, TouchKeyboardStyle.Inline)
            TouchKeyboard1.SetShowTouchKeyboard(txtContactPhone, TouchKeyboardStyle.Inline)
            TouchKeyboard1.SetShowTouchKeyboard(txtEvalLocation, TouchKeyboardStyle.Inline)
            TouchKeyboard1.SetShowTouchKeyboard(txtQIR, TouchKeyboardStyle.Inline)
            TouchKeyboard1.SetShowTouchKeyboard(txtReviewedDate, TouchKeyboardStyle.Inline)
            TouchKeyboard1.SetShowTouchKeyboard(txtApprovedDate, TouchKeyboardStyle.Inline)
        End If
    End Sub

    Private Sub btnOpen_Click(sender As Object, e As EventArgs) Handles btnOpen.Click
        frmSelectAudit.ShowDialog()
        If frmSelectAudit.DialogResult = Windows.Forms.DialogResult.OK Then
            Call clearTheForm()
            txtAuditID.Text = frmSelectAudit.selectedAudit
            cmdLoadAudit.Execute()
            btnFile.Expanded = False
        End If
        frmSelectAudit.Dispose()


    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        clearTheForm()

    End Sub

    Private Sub btnAll_Click(sender As Object, e As EventArgs) Handles btnAllCategories.Click
        Dim dr As SqlDataReader

        Try
            treeCategories.BeginUpdate()
            dr = data.getCategoryList(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, My.Settings.dbConnection)))
            If dr.HasRows Then
                While (dr.Read)
                    Dim node2 As DevComponents.AdvTree.Node =
                                          Me.treeCategories.FindNodeByCellText(dr.Item(1).ToString)
                    If node2 Is Nothing Then
                        Dim newNode As New DevComponents.AdvTree.Node With {
                            .Text = dr.Item(0).ToString,
                            .Tag = "Add"
                        }
                        newNode.Cells.Add(New DevComponents.AdvTree.Cell(dr.Item(1).ToString))
                        newNode.Cells.Add(New DevComponents.AdvTree.Cell(""))
                        newNode.ExpandVisibility = DevComponents.AdvTree.eNodeExpandVisibility.Visible
                        newNode.CheckBoxVisible = True
                        treeCategories.Nodes.Add(newNode)
                    End If
                End While
            End If
            dr.Close()
            treeCategories.EndUpdate()

            Call loadSections(True)

            treeCategories.Nodes.Sort()

        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show("Error loading the category list:" & vbNewLine & vbNewLine &
                              ex.ToString,
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error)
        End Try



    End Sub
    Private Sub loadCategoryValues()
        Dim dr As SqlDataReader

        'check node if entries made
        For Each node As DevComponents.AdvTree.Node In treeCategories.Nodes
            dr = data.getCategoryValue(txtAuditID.Text, node.Text,
                                                   CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection,
                                                            My.Settings.dbConnection)))
            If dr IsNot Nothing Then
                If dr.HasRows Then
                    'node.Checked = True
                End If
                dr.Close()
            End If
        Next


    End Sub
    Private Sub loadSections()
        Dim dr As SqlDataReader

        treeCategories.BeginUpdate()

        For Each node As DevComponents.AdvTree.Node In treeCategories.Nodes
            dr = data.getAuditSections(txtAuditID.Text, node.Text,
                                       CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection,
                                                My.Settings.dbConnection)))
            If dr.HasRows Then
                While (dr.Read)
                    Dim newNode As New DevComponents.AdvTree.Node With {
                        .Text = "",
                        .Tag = dr.Item("refno").ToString
                    }
                    newNode.Cells.Add(New DevComponents.AdvTree.Cell(""))
                    newNode.Cells.Add(New DevComponents.AdvTree.Cell(dr.Item("Refno").ToString))
                    newNode.Cells.Add(New DevComponents.AdvTree.Cell(data.sectionResult(txtAuditID.Text, dr.Item("refno").ToString,
                                                          CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection,
                                                My.Settings.dbConnection)))))
                    newNode.Cells.Add(New DevComponents.AdvTree.Cell(dr.Item("desc").ToString))
                    newNode.ExpandVisibility = DevComponents.AdvTree.eNodeExpandVisibility.Auto
                    newNode.CheckBoxVisible = True
                    newNode.Checked = data.sectionHasData(txtAuditID.Text, dr.Item("refno").ToString,
                                                          CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection,
                                                My.Settings.dbConnection)))
                    node.Nodes.Add(newNode)
                End While
            End If
            dr.Close()
        Next
        treeCategories.EndUpdate()
    End Sub

    Private Sub treeCategories_BeforeExpand(sender As Object, e As DevComponents.AdvTree.AdvTreeNodeCancelEventArgs) Handles treeCategories.BeforeExpand

    End Sub

    Private Sub treeCategories_NodeDoubleClick(ByVal sender As Object, ByVal e As DevComponents.AdvTree.TreeNodeMouseEventArgs) Handles treeCategories.NodeDoubleClick

        Try
            If e.Node.HasChildNodes = False Then
                frmEnterData.lblSection.Text = e.Node.Cells(2).Text & " - " & e.Node.Cells(4).Text
                frmEnterData.section = e.Node.Cells(2).Text
                frmEnterData.item = e.Node.Parent.Text
                frmEnterData.LoadSectionData(e.Node.Cells(2).Text, txtAuditID.Text)
                frmEnterData.ShowDialog()
                If frmEnterData.DialogResult = Windows.Forms.DialogResult.OK Then
                    ' If e.Node.Checked = False Then
                    e.Node.Checked = True
                    e.Node.Parent.Checked = True
                    e.Node.Cells(3).Text = frmEnterData.result
                    'End If
                End If
                frmEnterData.Dispose()
            End If
        Catch ex As Exception
            MessageBox.Show("Problem trying to display the section information:" & vbNewLine & vbNewLine & ex.ToString,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try



    End Sub

    Private Sub cmdLoadAudit_Executed(sender As Object, e As EventArgs) Handles cmdLoadAudit.Executed
        Dim dr As SqlDataReader

        Try
            dr = data.getAuditData(txtAuditID.Text, CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection,
                                                       My.Settings.dbConnection)))
            If dr IsNot Nothing Then
                If dr.HasRows = True Then
                    dr.Read()
                    txtVendorID.Text = dr.Item("Vendor").ToString
                    txtVendorID.Tag = dr.Item("VendorID").ToString
                    dtiAuditDate.Text = dr.Item("AuditDate").ToString
                    txtIssuedTo.Text = dr.Item("IssuedTo").ToString
                    txtPerformedBy.Text = dr.Item("PerformedBy").ToString
                    If Not IsDBNull(dr.Item("AuditType")) Then
                        If dr.Item("AuditType").ToString = "2" Then
                            chkAudit.Checked = True
                        End If
                        If dr.Item("AuditType").ToString = "1" Then
                            chkSurvey.Checked = True
                        End If
                    End If
                    If Not IsDBNull(dr.Item("VendorType")) Then
                        If dr.Item("VendorType").ToString = "2" Then
                            chkMaterial.Checked = True
                        End If
                        If dr.Item("VendorType").ToString = "1" Then
                            chkServices.Checked = True
                        End If
                    End If
                    txtEvaluationPer.Text = dr.Item("EvaluationPer").ToString
                    txtApprovedToSupply.Text = dr.Item("ApprovedToSupply").ToString
                    txtQualityTitle.Text = dr.Item("ProgTitle").ToString
                    txtQualityRev.Text = dr.Item("ProgRev").ToString
                    If Not IsDBNull(dr.Item("ProgDate")) Then
                        dtiQualityRevDate.Text = FormatDateTime(CDate(dr.Item("ProgDate")), DateFormat.ShortDate).ToString
                    Else
                        dtiQualityRevDate.Text = ""
                    End If
                    If Not IsDBNull(dr.Item("Completed")) Then
                        If CBool(dr.Item("Completed").ToString).Equals(False) Then
                            chkReviewCompleteNo.Checked = True
                        ElseIf CBool(dr.Item("Completed").ToString).Equals(True) Then
                            chkReviewCompleteYes.Checked = True
                        End If
                    End If
                    If Not IsDBNull(dr.Item("Comments")) Then
                        If CBool(dr.Item("Comments").ToString).Equals(False) Then
                            chkCommentsYes.Checked = False
                        ElseIf CBool(dr.Item("Comments").ToString).Equals(False) Then
                            chkCommentsYes.Checked = True
                        End If
                    End If
                    txtContact.Text = dr.Item("Contact").ToString
                    txtEvalLocation.Text = dr.Item("Location").ToString
                    txtContactPhone.Text = dr.Item("ContactPhone").ToString()
                    txtQIR.Text = dr.Item("QIR").ToString
                    If dr.Item("Approved").Equals(True) Then
                        chkApproved.Checked = True
                        If Not IsDBNull(dr.Item("dateapproved")) Then
                            txtApprovedDate.Text = FormatDateTime(CDate(dr.Item("DateApproved")), DateFormat.ShortDate)
                        End If
                        If Not IsDBNull(dr.Item("approved_by")) Then
                            cmboApprovedBy.SelectedIndex =
                                                       cmboApprovedBy.FindString(dr.Item("Approved_By").ToString)
                        End If

                    End If
                    If dr.Item("Reviewed").Equals(True) Then
                        chkReviewed.Checked = True
                        If Not IsDBNull(dr.Item("datereviewed")) Then
                            txtReviewedDate.Text = FormatDateTime(CDate(dr.Item("DateReviewed")), DateFormat.ShortDate)
                        End If

                        If Not IsDBNull(dr.Item("reviewed_by")) Then
                            cmboReviewedBy.SelectedIndex =
                                                    cmboReviewedBy.FindString(dr.Item("Reviewed_By").ToString)
                        End If

                    End If
                    Me.Text = "Audit Information for " & txtAuditID.Text
                Else
                    MessageBox.Show("No record for audit " & txtAuditID.Text)
                End If
                dr.Close()
            End If

            functions.loadCategories(treeCategories, txtAuditID.Text)
            Call loadCategoryValues()
            functions.loadSections(treeCategories, txtAuditID.Text)
            ' Call CategoryResults()
            Call loadToRecentList()
            Call loadAttachments()

        Catch ex As Exception
            MessageBox.Show("Problem trying to load the audit:" & vbNewLine & vbNewLine & ex.ToString,
                           "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub loadAttachments()
        Dim dr As SqlDataReader

        Try
            dr = data.getAuditAttachments(txtAuditID.Text, blnIsRemote, CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection,
                                                   My.Settings.dbConnection)))
            If dr IsNot Nothing Then
                If dr.HasRows = True Then
                    While (dr.Read)
                        Dim item As New ListViewItem
                        item = lstDocuments.Items.Add(dr.Item("FileName").ToString)
                        item.Tag = dr.Item("FileNumber").ToString
                    End While
                End If
            End If
            dr.Close()
        Catch ex As Exception
            Cursor.Current = Cursors.Default
            MessageBox.Show("Error getting audit file attachments:" & vbNewLine & vbNewLine &
                            ex.ToString, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub loadToRecentList()

        For x As Int32 = 0 To treeRecent.Nodes.Count - 1
            If treeRecent.Nodes(x).Text = txtAuditID.Text Then
                Exit Sub
            End If
        Next

        treeRecent.BeginUpdate()
        Dim newNode As New DevComponents.AdvTree.Node With {
            .Text = txtAuditID.Text,
            .Tag = txtAuditID.Text
        }
        newNode.Cells.Add(New DevComponents.AdvTree.Cell(dtiAuditDate.Text.ToString))
        newNode.Cells.Add(New DevComponents.AdvTree.Cell(txtVendorID.Text))
        newNode.Cells.Add(New DevComponents.AdvTree.Cell(""))
        newNode.ExpandVisibility = DevComponents.AdvTree.eNodeExpandVisibility.Hidden
        newNode.CheckBoxVisible = False
        treeRecent.Nodes.Add(newNode)
        treeRecent.EndUpdate()

        'save recent list
    End Sub

    Private Sub treeRecent_Click(sender As Object, e As EventArgs) Handles treeRecent.NodeClick
        Dim selectedAudit As String

        selectedAudit = treeRecent.SelectedNode.Text
        clearTheForm()
        txtAuditID.Text = selectedAudit
        cmdLoadAudit.Execute()
        btnFile.Expanded = False

    End Sub
    Private Function loadSavedRecentList() As Boolean

    End Function
    Private Function clearTheForm() As Boolean
        Dim obj1, subObj1 As Control
        Dim obj2 As DevComponents.DotNetBar.Controls.CheckBoxX
        Dim obj3 As DevComponents.Editors.DateTimeAdv.DateTimeInput

        'loop through the controls
        'and reset based on control type
        For Each obj1 In Me.MetroShell1.Controls
            If TypeOf obj1 Is DevComponents.DotNetBar.Metro.MetroTabPanel Then
                For Each subObj1 In obj1.Controls
                    If TypeOf subObj1 Is TextBox Then
                        subObj1.Text = ""
                    End If
                    If TypeOf subObj1 Is DevComponents.DotNetBar.Controls.CheckBoxX Then
                        obj2 = CType(subObj1, DevComponents.DotNetBar.Controls.CheckBoxX)
                        obj2.Checked = False
                    End If
                    If TypeOf subObj1 Is DevComponents.Editors.DateTimeAdv.DateTimeInput Then
                        obj3 = CType(subObj1, DevComponents.Editors.DateTimeAdv.DateTimeInput)
                        obj3.Text = ""
                    End If
                Next
            End If
        Next


        treeCategories.Nodes.Clear()

    End Function

    Private Sub frmAuditInfo_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        data.Dispose()
        data = Nothing

    End Sub

    Private Sub frmAuditInfo_Load(sender As Object, e As EventArgs) Handles Me.Load

        'get the saved recently viewed audit list
        Call loadSavedRecentList()
        Call loadPrinters()

        txtAuditID.Focus()
    End Sub
    Private Sub CategoryResults()
        Dim result As Integer
        Dim resultString As String

        treeCategories.BeginUpdate()

        For x As Int32 = 0 To treeCategories.Nodes.Count - 1
            For y As Integer = 0 To treeCategories.Nodes(x).Nodes.Count - 1
                If treeCategories.Nodes(x).Nodes(y).Checked = True Then
                    result = data.getCategoryAuditResult(txtAuditID.Text,
                                                         treeCategories.Nodes(x).Nodes(y).Cells(2).Text,
                                                         CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection,
                                                                  My.Settings.dbConnection)))
                    Select Case result
                        Case Is = 1
                            resultString = "S"
                        Case Is = 2
                            resultString = "U"
                        Case Is = 3
                            resultString = "N/A"
                        Case Is = 4
                            resultString = "Observ"
                        Case Else
                            resultString = ""
                    End Select
                    treeCategories.Nodes(x).Nodes(y).Cells(3).Text = resultString
                End If
            Next y
        Next
        treeCategories.EndUpdate()
    End Sub

    Private Sub txtAuditID_GotFocus(sender As Object, e As EventArgs) Handles txtAuditID.GotFocus
        txtAuditID.Tag = txtAuditID.Text
        txtAuditID.SelectAll()
    End Sub

    Private Sub txtAuditID_TextChanged(sender As Object, e As EventArgs) Handles txtAuditID.TextChanged

    End Sub

    Private Sub txtAuditID_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtAuditID.Validating
        If txtAuditID.Tag IsNot Nothing Then
            If txtAuditID.TextLength > 0 Then
                If Not txtAuditID.Text.Equals(txtAuditID.Tag.ToString) Then
                    Dim audit As String = txtAuditID.Text
                    Call clearTheForm()
                    txtAuditID.Text = audit
                    cmdLoadAudit.Execute()
                End If
            End If
        End If
    End Sub

    Private Sub btnSelectCategories_Click(sender As Object, e As EventArgs) Handles btnSelectCategories.Click
        'load the category list
        frmSelectCategories.loadCategoryList()
        'identify the ones currently on the shipment
        frmSelectCategories.loadCurrentCategories(Me.treeCategories)
        'show the window and wait for response
        frmSelectCategories.ShowDialog()
        If frmSelectCategories.DialogResult = Windows.Forms.DialogResult.OK Then
            'user responded OK
            'load the selected categories
            treeCategories.BeginUpdate()
            For Each node1 As DevComponents.AdvTree.Node In frmSelectCategories.treeCategories.Nodes
                If node1.Enabled = True And node1.Checked = True Then
                    Dim node As DevComponents.AdvTree.Node =
                        treeCategories.FindNodeByCellText(node1.Cells(1).Text)
                    If node Is Nothing Then
                        Dim newNode As New DevComponents.AdvTree.Node With {
                            .Text = node1.Text,
                            .Name = node1.Text,
                            .Tag = "Add"
                        }
                        newNode.Cells.Add(New DevComponents.AdvTree.Cell(node1.Cells(1).Text))
                        newNode.Cells.Add(New DevComponents.AdvTree.Cell(""))
                        newNode.ExpandVisibility = DevComponents.AdvTree.eNodeExpandVisibility.Auto
                        newNode.CheckBoxVisible = True
                        treeCategories.Nodes.Add(newNode)
                    End If
                End If
            Next

            treeCategories.EndUpdate()
            'load the sections for the categories
            Call loadSections(True)
        End If
        frmSelectCategories.Dispose()

        'sort the tree
        Me.treeCategories.Nodes.Sort()

    End Sub
    Private Sub loadSections(add As Boolean)
        'load the sections for the added categories
        Dim dr As SqlDataReader
        treeCategories.BeginUpdate()
        For Each node As DevComponents.AdvTree.Node In Me.treeCategories.Nodes
            If node.TagString = "Add" Then
                dr = data.getAuditSections(txtAuditID.Text, node.Text,
                                           CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection,
                                            My.Settings.dbConnection)))
                If dr.HasRows Then
                    While (dr.Read)
                        Dim newNode As New DevComponents.AdvTree.Node With {
                            .Text = "",
                            .Tag = dr.Item("refno").ToString,
                            .Name = dr.Item("refno").ToString
                        }
                        newNode.Cells.Add(New DevComponents.AdvTree.Cell(""))
                        newNode.Cells.Add(New DevComponents.AdvTree.Cell(dr.Item("Refno").ToString))
                        newNode.Cells.Add(New DevComponents.AdvTree.Cell(""))
                        newNode.Cells.Add(New DevComponents.AdvTree.Cell(dr.Item("desc").ToString))
                        newNode.ExpandVisibility = DevComponents.AdvTree.eNodeExpandVisibility.Auto
                        newNode.CheckBoxVisible = True
                        newNode.Checked = data.sectionHasData(txtAuditID.Text, dr.Item("refno").ToString,
                                            CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection,
                                            My.Settings.dbConnection)))
                        node.Nodes.Add(newNode)

                        data.addAuditSection(txtAuditID.Text, dr.Item("refno").ToString, blnIsRemote,
                                             CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection,
                                            My.Settings.dbConnection)))
                    End While
                End If
                dr.Close()
                'reset the tag value
                node.Tag = node.Text
                node.Name = node.Text
            End If
        Next

        treeCategories.EndUpdate()
    End Sub
    Private Sub cmdSave_Executed(sender As Object, e As EventArgs) Handles cmdSave.Executed
        Dim str As String
        Dim combBox As ComboBox
        Dim approvedBy As String = ""
        Dim reviewedBy As String = ""

        combBox = CType(cmboApprovedBy, ComboBox)
        If combBox.SelectedItem IsNot Nothing Then
            Dim curValue = CType(combBox.SelectedItem, DevComponents.Editors.ComboItem)
            approvedBy = curValue.Value.ToString
        End If
        combBox = CType(cmboReviewedBy, ComboBox)
        If combBox.SelectedItem IsNot Nothing Then
            Dim curValue = CType(combBox.SelectedItem, DevComponents.Editors.ComboItem)
            reviewedBy = curValue.Value.ToString
        End If

        Try

            btnFile.RaiseClick()

            'build the save string
            If data.AuditExists(txtAuditID.Text, blnIsRemote) = True Then
                'build update query string
                str = "UPDATE Audit_Info SET "
                str += "VendorID = " + functions.returnFieldValue(txtVendorID.Tag.ToString, True)
                str += "AuditDate = " + functions.returnFieldValue(dtiAuditDate.Text, True)
                If chkServices.Checked = True Then
                    str += "VendorType = 2, "
                ElseIf chkMaterial.Checked = True Then
                    str += "VendorType = 1, "
                End If
                If chkSurvey.Checked = True Then
                    str += "AuditType = 1, "
                ElseIf chkAudit.Checked = True Then
                    str += "AuditType = 2, "
                End If
                str += "EvaluationPer = " + functions.returnFieldValue(txtEvaluationPer.Text, True)
                str += "IssuedTo = " + functions.returnFieldValue(txtIssuedTo.Text, True)
                str += "PerformedBy = " + functions.returnFieldValue(txtPerformedBy.Text, True)
                str += "ApprovedToSupply = " + functions.returnFieldValue(txtApprovedToSupply.Text, True)
                str += "ProgTitle = " + functions.returnFieldValue(txtQualityTitle.Text, True)
                str += "ProgRev = " + functions.returnFieldValue(txtQualityRev.Text, True)
                str += "ProgDate = " + functions.returnFieldValue(dtiQualityRevDate.Text, True)
                If chkReviewCompleteYes.Checked = True Then
                    str += "Completed = 1, "
                Else
                    str += "Completed = 0, "
                End If
                If chkCommentsYes.Checked = True Then
                    str += "Comments = 1, "
                Else
                    str += "Comments = 0, "
                End If
                str += "Contact = " + functions.returnFieldValue(txtContact.Text, True)
                str += "ContactPhone = " + functions.returnFieldValue(txtContactPhone.Text, True)
                str += "Location = " + functions.returnFieldValue(txtEvalLocation.Text, True)
                str += "QIR_Attached = " + functions.returnFieldValue(chkQIR.Checked.ToString, , , True)
                str += "QIR = " + functions.returnFieldValue(txtQIR.Text, True)
                str += "Approved = " + functions.returnFieldValue(chkApproved.Checked.ToString, , , True)
                str += "Approved_By = " + functions.returnFieldValue(approvedBy, True)
                str += "Reviewed = " + functions.returnFieldValue(chkReviewed.Checked.ToString, , , True)
                str += "Reviewed_By = " + functions.returnFieldValue(reviewedBy, True, False)
                str += "DateApproved= " & functions.returnFieldValue(txtApprovedDate.Text, True, False)
                str += "DateReviewed= " & functions.returnFieldValue(txtReviewedDate.Text, True, True)
                str += "WHERE (AuditID = '" & txtAuditID.Text & "')"
            Else
                'build the insert query string
                str = "INSERT INTO Audit_Info (AuditID,VendorID,AuditDate,AuditType,EvaluationPer,IssuedTo,Location," &
                    "ContactPhone,Contact,VendorType,PerformedBy,ApprovedtoSupply,ProgTitle,ProgRev,ProgDate," &
                    "Completed,Comments,QIR_Attached,QIR,Approved,Approved_By,Reviewed,Reviewed_By) VALUES ("
                str += functions.returnFieldValue(txtAuditID.Text, True)
                str += functions.returnFieldValue(txtVendorID.Tag.ToString, True)
                str += functions.returnFieldValue(dtiAuditDate.Text, True)
                If chkSurvey.Checked = True Then
                    str += "1, "
                ElseIf chkAudit.Checked = True Then
                    str += "2, "
                Else
                    str += "Null,"
                End If
                str += functions.returnFieldValue(txtEvaluationPer.Text, True)
                str += functions.returnFieldValue(txtIssuedTo.Text, True)
                str += functions.returnFieldValue(txtEvalLocation.Text, True)
                str += functions.returnFieldValue(txtContactPhone.Text, True)
                str += functions.returnFieldValue(txtContact.Text, True)
                If chkMaterial.Checked = True Then
                    str += "2, "
                ElseIf chkServices.Checked = True Then
                    str += "1, "
                Else
                    str += "Null, "
                End If
                str += functions.returnFieldValue(txtPerformedBy.Text, True)
                str += functions.returnFieldValue(txtApprovedToSupply.Text, True)
                str += functions.returnFieldValue(txtQualityTitle.Text, True)
                str += functions.returnFieldValue(txtQualityRev.Text, True)
                str += functions.returnFieldValue(dtiQualityRevDate.Text, True)
                If chkReviewCompleteYes.Checked = True Then
                    str += "1, "
                Else
                    str += "0, "
                End If
                If chkCommentsYes.Checked = True Then
                    str += "1, "
                Else
                    str += "0, "
                End If
                If chkQIR.Checked = True Then
                    str += "1, "
                Else
                    str += "0, "
                End If
                str += functions.returnFieldValue(txtQIR.Text, True)
                If chkApproved.Checked = True Then
                    str += "1, "
                Else
                    str += "0, "
                End If
                str += functions.returnFieldValue(approvedBy, True)
                If chkReviewed.Checked = True Then
                    str += "1,"
                Else
                    str += "0,"
                End If
                str += functions.returnFieldValue(reviewedBy, True, True)
                str += ")"
            End If

            'run the query
            If functions.runStoredProcedure("", Nothing, str, blnIsRemote) = True Then
                ToastNotification.DefaultToastPosition = eToastPosition.TopCenter
                ToastNotification.DefaultToastGlowColor = eToastGlowColor.Blue
                ToastNotification.Show(Me.MetroShell1, "Audit " & txtAuditID.Text & " saved.", eToastPosition.MiddleCenter)
            End If

            If treeCategories.Nodes.Count = 0 Then
                functions.loadCategories(treeCategories, txtAuditID.Text)
            End If

            btnFile.Expanded = False
        Catch ex As Exception
            MessageBox.Show("Problem trying to save the audit:" & vbNewLine & vbNewLine & ex.ToString,
                           "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try


    End Sub

    Private Sub btnNewAudit_Click(sender As Object, e As EventArgs) Handles btnNewAudit.Click
        Dim newAuditID As String

        clearTheForm()

        newAuditID = functions.GetNewAuditID
        txtAuditID.Text = newAuditID
        btnFile.Expanded = False
        panMainInfo.Focus()

    End Sub

    Private Sub btnNewVendor_Click(sender As Object, e As EventArgs) Handles btnNewVendor.Click
        frmVendors.txtVendorID.Text = "(new)"
        frmVendors.ShowDialog()
        If frmVendors.DialogResult = Windows.Forms.DialogResult.OK Then
            txtVendorID.Text = frmVendors.txtVendorName.Text
            txtVendorID.Tag = frmVendors.txtVendorID.Text
        End If
        frmVendors.Dispose()
        btnFile.Expanded = False
    End Sub

    Private Sub btnFromExisting_Click(sender As Object, e As EventArgs) Handles btnFromExisting.Click
        clearTheForm()

        'get the new audit id
        Dim newAuditID As String
        newAuditID = functions.GetNewAuditID

        'copy
        If functions.CreateAuditFromCopy(newAuditID) = True Then
            txtAuditID.Text = newAuditID
            cmdLoadAudit.Execute()
            btnFile.Expanded = False
            txtAuditID.ReadOnly = True
            txtAuditID.Focus()
        End If

    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Try
            If chkBlankAudit.Checked = True Then
                frmBlankAudit.Show()
            Else
                'load the audit to the temp printing tables
                Call loadAuditToPrint()
                'load the report
                Dim rpt As New rptAuditReport
                'set data source to the temp tables
                rpt.SetDataSource(dsPrint)

                'set parameter values
                'based on options selected
                If chkPrintLogo.Checked = True Then
                    rpt.SetParameterValue(0, True)
                Else
                    rpt.SetParameterValue(0, False)
                End If
                If chkPrintCoverOnly.Checked = True Then
                    rpt.SetParameterValue(1, True)
                Else
                    rpt.SetParameterValue(1, False)
                End If

                rpt.ReadRecords()

                If chkPreview.Checked = True Then
                    'preview the report
                    Dim fPreview As New frmPreview
                    fPreview.CrystalReportViewer1.ReportSource = rpt
                    fPreview.WindowState = FormWindowState.Maximized
                    fPreview.Show()
                Else
                    'send to printer and settings specified
                    rpt.PrintOptions.PrinterName = cmboPrinter.Text
                    rpt.PrintToPrinter(intCopies.Value, True, 0, 0)
                End If

                If txtQIR.TextLength > 0 Then
                    'print QIR report if needed
                    If MessageBox.Show("Do you want to print the QIR assigned to this audit?",
                                         "Print QIR?", MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                        Dim rptQIR As New rptQualityReport
                        rptQIR.RecordSelectionFormula = "{qryReportInformation.ReportID} = " & txtQIR.Text
                        If chkPreview.Checked = True Then
                            Dim fPreview As New frmPreview
                            fPreview.CrystalReportViewer1.ReportSource = rptQIR
                            fPreview.Show()
                        Else
                            rptQIR.PrintOptions.PrinterName = cmboPrinter.Text
                            rptQIR.PrintToPrinter(1, True, 0, 0)
                        End If
                    End If
                End If

            End If
        Catch ex As Exception
            MessageBox.Show("Problem trying to print the audit:" & vbNewLine & vbNewLine & ex.ToString,
                           "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub btnSelectVendor_Click(sender As Object, e As EventArgs) Handles btnSelectVendor.Click
        frmSelectVendor.ShowDialog()
        If frmSelectVendor.DialogResult = Windows.Forms.DialogResult.OK Then
            Dim vendor() As String
            vendor = frmSelectVendor.selectedVendor.Split(CChar("|"))
            txtVendorID.Text = vendor(1)
            txtVendorID.Tag = vendor(0)
        End If
    End Sub

    Private Sub frmAuditInfo_SettingsButtonClick(sender As Object, e As EventArgs) Handles Me.SettingsButtonClick
        frmOptions.ShowDialog()
        frmOptions.Dispose()
    End Sub
    Private Sub mnuSave_Click(sender As Object, e As EventArgs) Handles mnuSave.Click

    End Sub

    Private Sub mnuPrint_Click(sender As Object, e As EventArgs) Handles mnuPrint.Click

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

    End Sub

    Private Sub tabMainInfo_Click(sender As Object, e As EventArgs) Handles tabMainInfo.Click

    End Sub

    Private Sub treeCategories_Click(sender As Object, e As EventArgs) Handles treeCategories.Click

    End Sub
    Private Sub loadPrinters()
        Dim installedPrinters As String

        For Each installedPrinters In PrinterSettings.InstalledPrinters
            cmboPrinter.Items.Add(installedPrinters)
        Next
    End Sub
    Private Sub loadAuditToPrint()
        Try
            Dim cmd As New SqlCommand
            Dim da As New SqlDataAdapter

            dsPrint.Tables(0).Rows.Clear()
            dsPrint.Tables(1).Rows.Clear()
            dsPrint.Tables(2).Rows.Clear()
            dsPrint.Tables(3).Rows.Clear()
            dsPrint.Tables(4).Rows.Clear()

            cmd.Connection = New SqlConnection(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection,
                                                   My.Settings.dbConnection)))
            cmd.CommandType = CommandType.Text
            da.SelectCommand = cmd

            cmd.Connection.Open()

            cmd.CommandText = "SELECT * FROM Audit_Files WHERE (AuditID='" & txtAuditID.Text & "')"
            da.Fill(dsPrint, "Audit_Files")

            cmd.CommandText = "SELECT * FROM Audit_Info WHERE (AuditID='" & txtAuditID.Text & "')"
            da.Fill(dsPrint, "Audit_Info")

            cmd.CommandText = "SELECT * FROM Categories"
            da.Fill(dsPrint, "Categories")

            cmd.CommandText = "SELECT * FROM Audit_Master"
            da.Fill(dsPrint, "Audit_Master")

            cmd.CommandText = "SELECT Vendor_Master.VendorID, Vendor_Master.Vendor, Vendor_Master.Address, " &
                                        "Vendor_Master.City, Vendor_Master.State, Vendor_Master.Zipcode, Vendor_Master.Country, " &
                                        "Vendor_Master.Type, Vendor_Master.NotTransferred " &
                                        "FROM    Vendor_Master INNER JOIN " &
                                        "Audit_Info ON Vendor_Master.VendorID = Audit_Info.VendorID " &
                                        "WHERE AuditID = '" & txtAuditID.Text & "'"
            da.Fill(dsPrint, "Vendor_Master")

            cmd.Connection.Close()

            Call loadCategoryFindings()


        Catch ex As Exception
            MessageBox.Show("Problem trying to load the data to print:" & vbNewLine & vbNewLine & ex.ToString,
                           "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    Private Sub loadCategoryFindings()
        Try
            For Each drow As DataRow In dsPrint.Tables("Categories").Rows
                drow.Item("Finding") = ""
                drow.Item("Finding") = data.getAuditFindings(txtAuditID.Text, drow.Item("ItemNo").ToString,
                                        CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection,
                                                   My.Settings.dbConnection)))
            Next
        Catch ex As Exception
            MessageBox.Show("Problem trying to load category findings for the report:" & vbNewLine & vbNewLine & ex.ToString,
                           "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub chkPreview_CheckedChanged(sender As Object, e As EventArgs) Handles chkPreview.CheckedChanged
        If chkPreview.Checked = True Then
            cmboPrinter.Enabled = False
        Else
            cmboPrinter.Enabled = True
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If MessageBox.Show("Do you want to delete this audit?", "Delete?",
                             MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
            If data.deleteAudit(txtAuditID.Text, CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection,
                                                       My.Settings.dbConnection))) = True Then
                clearTheForm()
                btnFile.RaiseClick()
                MessageBox.Show("Audit deleted")
                btnFile.Expanded = False
                Me.Text = "Audit Information"
            End If
        End If
    End Sub

    Private Sub chkReviewed_CheckedChanged(sender As Object, e As EventArgs) Handles chkReviewed.CheckedChanged
        If chkReviewed.Checked = True Then
            txtReviewedDate.Text = Today.ToShortDateString
            cmboReviewedBy.Focus()
        End If
    End Sub

    Private Sub chkApproved_CheckedChanged(sender As Object, e As EventArgs) Handles chkApproved.CheckedChanged
        If chkApproved.Checked = True Then
            txtApprovedDate.Text = Today.ToShortDateString
            cmboApprovedBy.Focus()
        End If
    End Sub

    Private Sub btnSend_Click(sender As Object, e As EventArgs) Handles btnSend.Click
        Try
            'Dim outApp As New Microsoft.Office.Interop.Outlook.Application
            'Dim outMessage As Microsoft.Office.Interop.Outlook.MailItem

            'outMessage = CType(outApp.CreateItem(Microsoft.Office.Interop.Outlook.OlItemType.olMailItem),  _
            '                    Outlook.MailItem)

            'outMessage.Subject = "TFA Vendor Audit " & txtAuditID.Text

            'Dim file As String
            'file = IO.Path.Combine(Application.StartupPath, "TFA Quality Audit " & txtAuditID.Text & ".pdf")
            'If Create_Attachment(file) = True Then
            '    If IO.File.Exists(file) Then
            '        outMessage.Attachments.Add(file)
            '    End If
            'End If
            'Cursor = Cursors.Default
            'outMessage.Display()

            'releaseObject(outMessage)
            'releaseObject(outApp)
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show("Error creating Outlook email:" & vbNewLine & vbNewLine &
                              ex.ToString, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Function Create_Attachment(ByVal FilePath As String) As Boolean
        Try
            'load the audit to the temp printing tables
            Call loadAuditToPrint()
            'load the report
            Dim rpt As New rptAuditReport
            'set data source to the temp tables
            rpt.SetDataSource(dsPrint)
            'set parameter values
            'based on options selected
            If chkPrintLogo.Checked = True Then
                rpt.SetParameterValue(0, True)
            Else
                rpt.SetParameterValue(0, False)
            End If
            If chkPrintCoverOnly.Checked = True Then
                rpt.SetParameterValue(1, True)
            Else
                rpt.SetParameterValue(1, False)
            End If

            If IO.File.Exists(FilePath) Then
                IO.File.Delete(FilePath)
            End If
            rpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat,
                             FilePath)

            rpt = Nothing

            Return True
        Catch ex As Exception
            MessageBox.Show("Error creating Outlook email attachment:" & vbNewLine & vbNewLine &
                              ex.ToString, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try

    End Function


    Private Sub ButtonX2_Click(sender As Object, e As EventArgs) Handles btnImportDoc.Click
        Dim newFile As String = ""
        Dim item As ListViewItem

        newFile = data.importAuditDocument(txtAuditID.Text, blnIsRemote)
        If newFile.Length > 0 Then
            item = lstDocuments.Items.Add(newFile)
            item.Tag = lstDocuments.Items.Count
        End If

    End Sub

    Private Sub btnViewDoc_Click(sender As Object, e As EventArgs) Handles btnViewDoc.Click
        If lstDocuments.SelectedItems.Count > 0 Then
            Dim file As String = ""
            For Each item As ListViewItem In lstDocuments.Items
                If item.Selected = True Then
                    file = functions.createFile(txtAuditID.Text, item.Text, _
                                                CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                                       My.Settings.dbConnection)))
                    If file.Length > 0 Then
                        System.Diagnostics.Process.Start(file)
                    End If
                End If
            Next


        End If
    End Sub
    Private Sub btnRemoveDoc_Click(sender As Object, e As EventArgs) Handles btnRemoveDoc.Click
        If MessageBox.Show("Do you want to remove the selected document?", _
                             "Remove Document?", _
                             MessageBoxButtons.YesNo, _
                             MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then

            For Each item As ListViewItem In lstDocuments.Items
                If item.Selected = True Then
                    If functions.removeFile(txtAuditID.Text, item.Text, _
                                            CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                                    My.Settings.dbConnection))) = True Then
                        lstDocuments.Items.Remove(item)
                    End If
                End If
            Next


        End If
    End Sub
    Private Sub mnuExpandAll_Click(sender As Object, e As EventArgs) Handles mnuExpandAll.Click
        treeCategories.ExpandAll()
        mnuCollapse.Checked = False
    End Sub

    Private Sub mnuCollapse_Click(sender As Object, e As EventArgs) Handles mnuCollapse.Click
        treeCategories.CollapseAll()
        mnuExpandAll.Checked = False
    End Sub
    Private Sub releaseObject(ByVal obj As Object)
        'Release an automation object
        Try
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
            obj = Nothing
        Catch ex As Exception
            obj = Nothing
        Finally
            GC.Collect()
        End Try
    End Sub
End Class