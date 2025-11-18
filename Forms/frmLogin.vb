Imports DevComponents.DotNetBar.Keyboard
Imports DevComponents.DotNetBar

Public Class frmLogin
    Dim functions As New TFA.VendorAudit.Functions.clsFunctions
    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click

        If functions.userLogin(txtUser.Text, txtPassword.Text) = True Then
            Me.DialogResult = Windows.Forms.DialogResult.OK
            Me.Close()
        Else
            MessageBox.Show("The user name and/or password do not match, or the user name does not exist.", _
                              "Invalid Entry")
        End If

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub frmLogin_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        functions.Dispose()
        functions = Nothing
    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles Me.Load
        'load application settings
        functions.loadProgramSettings()

        txtUser.Text = System.Environment.UserName.ToString
        txtUser.Focus()
        'txtUser.Text = "gbrowning"
        'txtPassword.Text = "mikmacmo3"
    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        If blnShowKeyboard = True Then
            TouchKeyboard1.SetShowTouchKeyboard(txtUser, TouchKeyboardStyle.Floating)
            TouchKeyboard1.SetShowTouchKeyboard(txtPassword, TouchKeyboardStyle.Floating)
        End If

    End Sub

    Private Sub txtUser_GotFocus(sender As Object, e As EventArgs) Handles txtUser.GotFocus
        txtUser.SelectAll()
    End Sub

    Private Sub txtPassword_GotFocus(sender As Object, e As EventArgs) Handles txtPassword.GotFocus
        txtPassword.SelectAll()
    End Sub
End Class