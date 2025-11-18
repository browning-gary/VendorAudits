Imports DevComponents.DotNetBar.Keyboard

Public Class frmEditCategory

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        Me.DialogResult = Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()


        If blnShowKeyboard = True Then
            TouchKeyboard1.SetShowTouchKeyboard(txtDescription, TouchKeyboardStyle.Floating)
            TouchKeyboard1.SetShowTouchKeyboard(txtReference, TouchKeyboardStyle.Floating)
        End If

    End Sub
End Class