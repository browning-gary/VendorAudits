Module modMainModule
    Public blnShowKeyboard As Boolean
    Public blnIsRemote As Boolean
    Public Sub showMessageBox(ByVal displayText As String, ByVal titleText As String)



    End Sub
    Public Sub showErrorMessage(ByVal displayText As String, ByVal formname As String, ByVal subName As String)


    End Sub
    Public Function showYesNoCancelBox(ByVal displayText As String, ByVal titleText As String, ByVal cancel As Boolean) As DialogResult



    End Function
    Public Function JulianDate(dteConvertDate As Date) As String
        Dim sTempDate As String

        If Left(Format(dteConvertDate, "YYYY"), 2) = "19" Then
            JulianDate = "0"
        Else : JulianDate = "1"
        End If

        sTempDate = Format(dteConvertDate, "yyy")

        JulianDate = JulianDate & Left(sTempDate, 2)

        If Len(sTempDate) = 3 Then
            JulianDate = JulianDate & "00" & Mid(sTempDate, 3)
        ElseIf Len(sTempDate) = 4 Then
            JulianDate = JulianDate & "0" & Mid(sTempDate, 3)
        Else
            JulianDate = JulianDate & Mid(sTempDate, 3)
        End If
    End Function
End Module
