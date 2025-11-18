Public Class Form1

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Dim _file As String = Application.StartupPath & "\vendoraudits.exe"

        'kill the process for the application that needs updated
        'if it is running
        KillProcess(_file)

        'delete the current exe file
        If My.Computer.FileSystem.FileExists(_file) Then
            My.Computer.FileSystem.DeleteFile(_file)
        End If
        'download the new update from the server
        My.Computer.Network.DownloadFile("\\Tfavm\mis\vbUpdates\vendoraudits.exe", _file)

        'download updated DLL files
        Dim _CurrentFileVersionInfo As FileVersionInfo
        Dim _NewFileVersionInfo As FileVersionInfo

        _file = Application.StartupPath & "\mtredi.dll"
        If IO.File.Exists(_file) Then
            KillProcess(_file)
            _CurrentFileVersionInfo = FileVersionInfo.GetVersionInfo(_file)
            _NewFileVersionInfo = FileVersionInfo.GetVersionInfo("\\Tfavm\mis\vbUpdates\mtredi.dll")
            If _CurrentFileVersionInfo.FileVersion < _NewFileVersionInfo.FileVersion Then
                My.Computer.FileSystem.DeleteFile(_file)
                My.Computer.Network.DownloadFile("\\Tfavm\mis\vbUpdates\mtredi.dll", _file)
            End If
        Else
            _file = Application.StartupPath & "\mtredi.dll"
            My.Computer.Network.DownloadFile("\\Tfavm\mis\vbUpdates\PrintTestReport.dll", _file)
        End If

        _file = Application.StartupPath & "\PrintTestReport.dll"
        If IO.File.Exists(_file) Then
            KillProcess(_file)
            _CurrentFileVersionInfo = FileVersionInfo.GetVersionInfo(_file)
            _NewFileVersionInfo = FileVersionInfo.GetVersionInfo("\\Tfavm\mis\vbUpdates\PrintTestReport.dll")
            If _CurrentFileVersionInfo.FileVersion < _NewFileVersionInfo.FileVersion Then
                My.Computer.FileSystem.DeleteFile(_file)
                My.Computer.Network.DownloadFile("\\Tfavm\mis\vbUpdates\PrintTestReport.dll", _file)
            End If
        Else
            My.Computer.Network.DownloadFile("\\Tfavm\mis\vbUpdates\PrintTestReport.dll", _file)
        End If

        _file = Application.StartupPath & "\tfa.mtr.pdf.dll"
        If IO.File.Exists(_file) Then
            KillProcess(_file)
            _CurrentFileVersionInfo = FileVersionInfo.GetVersionInfo(_file)
            _NewFileVersionInfo = FileVersionInfo.GetVersionInfo("\\Tfavm\mis\vbUpdates\tfa.mtr.pdf.dll")
            If _CurrentFileVersionInfo.FileVersion < _NewFileVersionInfo.FileVersion Then
                My.Computer.FileSystem.DeleteFile(_file)
                My.Computer.Network.DownloadFile("\\Tfavm\mis\vbUpdates\tfa.mtr.pdf.dll", _file)
            End If
        Else
            My.Computer.Network.DownloadFile("\\Tfavm\mis\vbUpdates\tfa.mtr.pdf.dll", _file)
        End If

        'launch the new update
        _file = Application.StartupPath & "\vendoraudits.exe"
        System.Diagnostics.Process.Start(_file)

        'close the update
        Application.Exit()
    End Sub

    Private Sub KillProcess(file As String)
        Dim localProcesses As Process() = Process.GetProcesses
        Dim x As Integer
        For x = 0 To localProcesses.Length - 1
            If Strings.UCase(localProcesses(x).ProcessName) = Path.GetFileName(file) Then
                localProcesses(x).Kill()
            End If
        Next
    End Sub
End Class
