Imports DevComponents.DotNetBar

Public Class frmCategoryMaintenance
    Dim data As New TFAAuditData.TFA.VendorAudits.AuditData

    Private Sub frmCategoryMaintenance_Load(sender As Object, e As EventArgs) Handles Me.Load
        cmdLoadCategoryList.Execute()
    End Sub
    Private Sub frmCategoryMaintenance_SettingsButtonClick(sender As Object, e As EventArgs) Handles Me.SettingsButtonClick
        frmOptions.ShowDialog()
        frmOptions.Dispose()
    End Sub

    Private Sub loadCategories()
        Dim dr As SqlDataReader
        'clear the current tree
        treeCategories.Nodes.Clear()
        'load tree with current values
        treeCategories.BeginUpdate()
        dr = data.getCategoryList(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, My.Settings.dbConnection)))
        If dr.HasRows Then
            While (dr.Read)
                Dim newNode As New DevComponents.AdvTree.Node
                newNode.Text = dr.Item(0).ToString
                newNode.Tag = dr.Item(0).ToString
                newNode.Cells.Add(New DevComponents.AdvTree.Cell(dr.Item(1).ToString))
                newNode.Cells.Add(New DevComponents.AdvTree.Cell(""))
                newNode.ExpandVisibility = DevComponents.AdvTree.eNodeExpandVisibility.Visible
                treeCategories.Nodes.Add(newNode)
            End While
        End If
        dr.Close()
        treeCategories.EndUpdate()
    End Sub
    Private Sub loadSections()
        Dim dr As SqlDataReader

        treeCategories.BeginUpdate()

        For x As Int32 = 0 To treeCategories.Nodes.Count - 1
            dr = data.getAuditSections("", treeCategories.Nodes(x).Text, _
                                       CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                                My.Settings.dbConnection)))
            If dr.HasRows Then
                While (dr.Read)
                    Dim newNode As New DevComponents.AdvTree.Node With {
                        .Text = "",
                        .Tag = dr.Item("refno").ToString
                    }
                    newNode.Cells.Add(New DevComponents.AdvTree.Cell(""))
                    newNode.Cells.Add(New DevComponents.AdvTree.Cell(dr.Item("Refno").ToString))
                    newNode.Cells.Add(New DevComponents.AdvTree.Cell(dr.Item("desc").ToString))
                    newNode.Cells.Add(New DevComponents.AdvTree.Cell(dr.Item("reference").ToString))
                    newNode.ExpandVisibility = DevComponents.AdvTree.eNodeExpandVisibility.Auto
                    treeCategories.Nodes(x).Nodes.Add(newNode)
                End While
            End If
            dr.Close()
        Next
        treeCategories.EndUpdate()
    End Sub

    Private Sub treeCategories_Click(sender As Object, e As EventArgs) Handles treeCategories.Click

    End Sub

    Private Sub expandNodeToSection(category As String)
        'expand the node to show the new section
        For Each xNode As DevComponents.AdvTree.Node In treeCategories.Nodes
            If xNode.Text = category Then
                xNode.Expand()
                Exit For
            End If
        Next
    End Sub

    Private Sub treeCategories_NodeDoubleClick(sender As Object, e As DevComponents.AdvTree.TreeNodeMouseEventArgs) Handles treeCategories.NodeDoubleClick
        frmEditCategory.txtItem.Text = e.Node.Cells(2).Text
        frmEditCategory.txtDescription.Text = e.Node.Cells(3).Text
        frmEditCategory.txtReference.Text = e.Node.Cells(4).Text
        frmEditCategory.Text = "Edit Category (" & e.Node.Parent.Text & ") " & e.Node.Parent.Cells(1).Text
        frmEditCategory.ShowDialog()
        If frmEditCategory.DialogResult = Windows.Forms.DialogResult.OK Then
            Dim category As String = e.Node.Parent.Text
            If data.updateSection(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, My.Settings.dbConnection)), _
                               e.Node.Parent.Text, e.Node.Cells(2).Text, _
                               frmEditCategory.txtDescription.Text, _
                               frmEditCategory.txtReference.Text) = True Then
                'reload the list
                cmdLoadCategoryList.Execute()
                Application.DoEvents()

                'expand the node to show the new section
                Call expandNodeToSection(category)

            End If
        End If
        frmEditCategory.Dispose()
    End Sub

    Private Sub btnNewCategory_Click(sender As Object, e As EventArgs) Handles btnNewCategory.Click
        Dim response As String = ""
        Dim newID As Integer

        frmNewCategoryvb.ShowDialog()
        If frmNewCategoryvb.DialogResult = Windows.Forms.DialogResult.OK Then
            newID = data.getNextCategoryID(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                                            My.Settings.dbConnection)), _
                                                    frmNewCategoryvb.txtDescription.Text)
            'reload the list
            cmdLoadCategoryList.Execute()
            Application.DoEvents()

            ToastNotification.DefaultToastPosition = eToastPosition.TopCenter
            ToastNotification.DefaultToastGlowColor = eToastGlowColor.Blue
            ToastNotification.Show(Me, "New category added.", eToastPosition.MiddleCenter)
        End If
        frmNewCategoryvb.Dispose()


    End Sub

    Private Sub btnNewSection_Click(sender As Object, e As EventArgs) Handles btnNewSection.Click
        If treeCategories.SelectedNodes.Count = 0 Then
            MessageBox.Show("Please select a category to modify.", "No Selection")
        Else
            If treeCategories.SelectedNode.Text.Length = 0 Then
                MessageBox.Show("Please select the category to modify.", "No Selection")
                Exit Sub
            End If

            frmEditCategory.txtItem.Hide()
            frmEditCategory.lblItem.Hide()
            frmEditCategory.Text = "New Section for Category " & treeCategories.SelectedNode.Text
            frmEditCategory.ShowDialog()
            If frmEditCategory.DialogResult = Windows.Forms.DialogResult.OK Then
                Dim snode As DevComponents.AdvTree.Node = treeCategories.SelectedNode
                Dim category As String = snode.Text

                data.addNewSection((CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, My.Settings.dbConnection))),
                                   snode.Text, frmEditCategory.txtDescription.Text,
                                   frmEditCategory.txtReference.Text)
                'reload the list
                cmdLoadCategoryList.Execute()

                ToastNotification.DefaultToastPosition = eToastPosition.TopCenter
                ToastNotification.DefaultToastGlowColor = eToastGlowColor.Blue
                ToastNotification.Show(Me, "New section added.", eToastPosition.MiddleCenter)

                'expand the node to show the new section
                Call expandNodeToSection(category)

            End If
            frmEditCategory.Dispose()


        End If


    End Sub

    Private Sub cmdLoadCategoryList_Executed(sender As Object, e As EventArgs) Handles cmdLoadCategoryList.Executed
        Call loadCategories()
        Call loadSections()
    End Sub

    Private Sub btnRemoveCategory_Click(sender As Object, e As EventArgs) Handles btnRemoveCategory.Click
        Try
            If treeCategories.SelectedNodes.Count = 0 Then
                MessageBox.Show("Please select a category to delete.", "No Selection")
                Exit Try
            End If

            Dim node As DevComponents.AdvTree.Node = treeCategories.SelectedNode

            If node IsNot Nothing Then
                If MessageBox.Show("Do you want to remove the selected category?", "Delete?",
                                  MessageBoxButtons.OKCancel, MessageBoxIcon.Question) = Windows.Forms.DialogResult.OK Then
                    'delete the category
                    If data.deleteCategory(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection,
                                               My.Settings.dbConnection)),
                                           node.Text) = True Then
                        'reload the list
                        cmdLoadCategoryList.Execute()

                        ToastNotification.DefaultToastPosition = eToastPosition.TopCenter
                        ToastNotification.DefaultToastGlowColor = eToastGlowColor.Blue
                        ToastNotification.Show(Me, "Category deleted.", eToastPosition.MiddleCenter)
                    End If

                End If
            Else
                MessageBox.Show("Please select a category to delete.", "No Selection")
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub btnDeleteSection_Click(sender As Object, e As EventArgs) Handles btnDeleteSection.Click
        Try
            If treeCategories.SelectedNodes.Count = 0 Then
                MessageBox.Show("Please select a section to delete.", "No Selection")
                Exit Try
            End If

            Dim node As DevComponents.AdvTree.Node = treeCategories.SelectedNode

            If node IsNot Nothing Then
                If node.Text.Length > 0 Then
                    MessageBox.Show("Please select the section to remove.", "No Selection")
                    Exit Sub
                End If
                If MessageBox.Show("Do you want to remove the selected section?", "Delete?",
                                  MessageBoxButtons.OKCancel, MessageBoxIcon.Question) = Windows.Forms.DialogResult.OK Then
                    Dim category As String = node.Parent.Text

                    'delete the category
                    If data.deleteSection(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection,
                                               My.Settings.dbConnection)),
                                           node.Parent.Text, node.Cells(2).Text) = True Then
                        'reload the list
                        cmdLoadCategoryList.Execute()
                    End If
                    'expand the node to show the new section
                    Call expandNodeToSection(category)

                    ToastNotification.DefaultToastPosition = eToastPosition.TopCenter
                    ToastNotification.DefaultToastGlowColor = eToastGlowColor.Blue
                    ToastNotification.Show(Me, "Section removed.", eToastPosition.MiddleCenter)
                End If
            Else
                MessageBox.Show("Please select a section to delete.", "No Selection")
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class