Public Class frmAuditFindings

    Private Sub frmAuditFindings_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Call loadCategories()
        Call loadSections()

    End Sub

    Private Sub loadCategories()
        Dim dr As SqlDataReader

        treeCategories.BeginUpdate()
        dr = SqlHelper.ExecuteReader(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                                My.Settings.dbConnection)), CommandType.Text, _
                                         "SELECT Itemno,Item FROM Categories")
        If dr.HasRows Then

            While (dr.Read)
                Dim newNode As New DevComponents.AdvTree.Node
                newNode.Text = dr.Item(0).ToString
                newNode.Tag = dr.Item(0).ToString
                newNode.Cells.Add(New DevComponents.AdvTree.Cell(dr.Item(1).ToString))
                newNode.ExpandVisibility = DevComponents.AdvTree.eNodeExpandVisibility.Auto
                newNode.CheckBoxVisible = True
                treeCategories.Nodes.Add(newNode)
            End While
        End If
        dr.Close()
        'check node if entries made
        For x As Int32 = 0 To treeCategories.Nodes.Count - 1
            dr = SqlHelper.ExecuteReader(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                               My.Settings.dbConnection)), CommandType.Text, _
                   "SELECT Audit_Files.Itemno, Audit_Files.Result, Audit_Files.AuditID " & _
                   "FROM  Audit_Files INNER JOIN " & _
                   "Categories ON Audit_Files.Itemno = Categories.ItemNo " & _
                   "WHERE (Audit_Files.AuditID = N'" & txtAuditID.Text & "') AND (Audit_Files.Itemno=" & _
                   treeCategories.Nodes(x).Text & ")")
            If dr.HasRows Then
                treeCategories.Nodes(x).Checked = True
            End If
            dr.Close()
        Next
        treeCategories.EndUpdate()

    End Sub
    Private Sub loadSections()
        Dim dr As SqlDataReader

        treeCategories.BeginUpdate()

        For x As Int32 = 0 To treeCategories.Nodes.Count - 1
            dr = SqlHelper.ExecuteReader(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                               My.Settings.dbConnection)), CommandType.Text, _
                                       "SELECT * from Audit_Master where itemno = " & treeCategories.Nodes(x).Text)
            If dr.HasRows Then
                While (dr.Read)
                    Dim newNode As New DevComponents.AdvTree.Node
                    newNode.Text = ""
                    newNode.Tag = dr.Item("refno").ToString
                    newNode.Cells.Add(New DevComponents.AdvTree.Cell(""))
                    newNode.Cells.Add(New DevComponents.AdvTree.Cell(dr.Item("Refno").ToString))
                    newNode.Cells.Add(New DevComponents.AdvTree.Cell(dr.Item("desc").ToString))
                    newNode.ExpandVisibility = DevComponents.AdvTree.eNodeExpandVisibility.Auto
                    newNode.CheckBoxVisible = True
                    newNode.Checked = sectionHasData(dr.Item("refno").ToString)
                    treeCategories.Nodes(x).Nodes.Add(newNode)
                End While
            End If
            dr.Close()
        Next
        treeCategories.EndUpdate()
    End Sub
    Private Function sectionHasData(ByVal refno As String) As Boolean
        Dim dr1 As SqlDataReader
        Dim cmd As New SqlCommand
        Dim retval As Boolean

        dr1 = SqlHelper.ExecuteReader(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                                My.Settings.dbConnection)), CommandType.Text, _
                                        "SELECT * FROM Audit_Files WHERE AuditID = '" & txtAuditID.Text & "' AND " & _
            "Refno = " & refno)
        If dr1.HasRows Then
            retval = True
        Else
            retval = False
        End If
        dr1.Close()

        Return retval

    End Function

    Private Sub treeCategories_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles treeCategories.Click

    End Sub

    Private Sub treeCategories_NodeDoubleClick(ByVal sender As Object, ByVal e As DevComponents.AdvTree.TreeNodeMouseEventArgs) Handles treeCategories.NodeDoubleClick

        frmEnterData.lblSection.Text = e.Node.Cells(2).Text & " - " & e.Node.Cells(3).Text
        frmEnterData.section = e.Node.Cells(2).Text
        frmEnterData.LoadSectionData(e.Node.Cells(2).Text, txtAuditID.Text)
        frmEnterData.ShowDialog()

    End Sub
End Class