Public Class frmSelectCategories
    Dim functions As New TFA.VendorAudit.Functions.clsFunctions
    Private Sub frmSelectCategories_Load(sender As Object, e As EventArgs) Handles Me.Load
       



    End Sub
    
    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        Me.DialogResult = Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub
    Public Sub loadCategoryList()
        functions.loadCategories(Me.treeCategories, "")
    End Sub
    Public Sub loadCurrentCategories(whichTree As DevComponents.AdvTree.AdvTree)
        For Each node As DevComponents.AdvTree.Node In whichTree.Nodes
            Dim node2 As DevComponents.AdvTree.Node = _
                                  Me.treeCategories.FindNodeByText(node.Text)

            If Not node2 Is Nothing Then
                node2.Checked = True
                node2.Enabled = False
            End If
        Next

    End Sub
End Class