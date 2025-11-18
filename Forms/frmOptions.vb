Imports DevComponents.DotNetBar
Imports Microsoft.Win32

Public Class frmOptions
    Dim dsSettings As New DataSet
    Dim settingsFile As String = IO.Path.Combine(Application.StartupPath, "settings.xml")
    Dim blnLoad As Boolean

    Private Sub frmOptions_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        dsSettings.Clear()
        dsSettings = Nothing
    End Sub
    Private Sub frmOptions_Load(sender As Object, e As EventArgs) Handles Me.Load
        blnLoad = True
        Call loadSettings()
        blnLoad = False

    End Sub

    Private Sub LabelX1_Click(sender As Object, e As EventArgs) Handles LabelX1.Click

    End Sub

    Private Sub switchIsRemote_ValueChanged(sender As Object, e As EventArgs) Handles switchIsRemote.ValueChanged
        If blnLoad = False Then
            blnIsRemote = switchIsRemote.Value
            If blnIsRemote = True Then
                Form1.Text = "TFA Vendor Audits (local)"
            Else
                Form1.Text = "TFA Vendor Audits"
            End If
        End If
    End Sub

    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles ButtonX1.Click
        Dim ds As New DataSet
        Dim dr As SqlDataReader

        dr = SqlHelper.ExecuteReader(My.Settings.dbConnection, CommandType.Text, _
                                                 "SELECT * FROM Settings")
        If dr.HasRows = True Then
            Dim tableH As New DataTable
            tableH.TableName = "Settings"
            tableH.Load(dr)
            ds.Tables.Add(tableH)
        End If
        dr.Close()

        ds.WriteXml(Application.StartupPath & "\settings.xml", XmlWriteMode.WriteSchema)

    End Sub
    Private Sub loadSettings()
        Dim regSetting As String

        regSetting = GetSetting("TFA Vendor Audits", "Options", "RemoteDevice")
        If regSetting = "Yes" Then
            blnIsRemote = True
            switchIsRemote.Value = True
        Else
            blnIsRemote = False
            switchIsRemote.Value = False
        End If
        regSetting = GetSetting("TFA Vendor Audits", "Options", "ShowKeyboard")
        If regSetting = "Yes" Then
            blnShowKeyboard = True
            switchShowKeyboard.Value = True
        Else
            blnShowKeyboard = False
            switchShowKeyboard.Value = False
        End If


    End Sub
    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click

        If switchIsRemote.Value = True Then
            SaveSetting("TFA Vendor Audits", "Options", "RemoteDevice", "Yes")
        Else
            SaveSetting("TFA Vendor Audits", "Options", "RemoteDevice", "No")
        End If
        If switchShowKeyboard.Value = True Then
            SaveSetting("TFA Vendor Audits", "Options", "ShowKeyboard", "Yes")
        Else
            SaveSetting("TFA Vendor Audits", "Options", "ShowKeyboard", "No")
        End If

        'close the form
        Me.DialogResult = Windows.Forms.DialogResult.OK
        Me.Close()

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub switchShowKeyboard_ValueChanged(sender As Object, e As EventArgs) Handles switchShowKeyboard.ValueChanged
        If blnLoad = False Then
            blnShowKeyboard = switchShowKeyboard.Value
        End If
    End Sub
End Class