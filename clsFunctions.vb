Imports DevComponents.DotNetBar
Imports System.Globalization
Imports Microsoft.Win32

Namespace TFA.VendorAudit.Functions
    Public Class clsFunctions
        Inherits CObjectDispose
        Dim conn As New SqlConnection()

        Public Function runStoredProcedure(ByVal whichProc As String, ByVal params() As SqlParameter, _
                                           Optional ByVal runQuery As String = "", _
                                           Optional ByVal toLocal As Boolean = False) As Boolean
            Try
                Dim trans As SqlTransaction
                'open db connection
                conn.ConnectionString = My.Settings.dbConnection
                If toLocal = True Then
                    conn.ConnectionString = "Data Source=.\SQLEXPRESS;Initial Catalog=VendorAudits;Integrated Security=True"
                End If
                If conn.State = ConnectionState.Closed Then conn.Open()
                trans = conn.BeginTransaction
                Try
                    'run procedure
                    If runQuery.Length = 0 Then
                        SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, whichProc, params)
                    Else
                        SqlHelper.ExecuteNonQuery(trans, CommandType.Text, runQuery)
                    End If
                    trans.Commit()
                Catch ex As Exception
                    trans.Rollback()
                    Debug.WriteLine("Param values:")
                    For x As Integer = 0 To params.Length - 1
                        Debug.WriteLine(params(x).ParameterName.ToString & ": " & params(x).Value.ToString)
                    Next
                    MessageBox.Show("Error running SQL stored procedure: " & vbNewLine & vbNewLine & _
                                      "Procedure name: " & whichProc & vbNewLine & "Error: " & ex.ToString, _
                                      "SQL Error", _
                                      MessageBoxButtons.OK, _
                                      MessageBoxIcon.Error)
                    Return False
                Finally
                    'close connection
                    conn.Close()
                End Try
                Return True
            Catch ex As Exception
                MessageBox.Show("Error initializing SQL stored procedure: " & vbNewLine & vbNewLine & _
                                      "Procedure name: " & whichProc & vbNewLine & "Error: " & ex.ToString, _
                                      "SQL Error", _
                                      MessageBoxButtons.OK, _
                                      MessageBoxIcon.Error)
                Return False
            End Try
        End Function
        Public Function loadCategories(ByVal whichTree As DevComponents.AdvTree.AdvTree, _
                                       audit As String) As Boolean
            Dim dr As SqlDataReader
            Dim data As New TFAAuditData.TFA.VendorAudits.AuditData

            Try
                whichTree.BeginUpdate()

                'see if audit has categories
                If audit.Length > 0 Then
                    If data.auditHasCategories(audit, CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                                   My.Settings.dbConnection))) Then
                        dr = data.getAuditCategoryList(audit, CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                                      My.Settings.dbConnection)))
                    Else
                        dr = data.getCategoryList(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                                                          My.Settings.dbConnection)))
                    End If

                Else
                    dr = data.getCategoryList(CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                                                          My.Settings.dbConnection)))
                End If

                If dr.HasRows Then
                    While (dr.Read)
                        Dim newNode As New DevComponents.AdvTree.Node
                        newNode.Text = dr.Item(0).ToString
                        newNode.Name = dr.Item(0).ToString
                        newNode.Tag = dr.Item(0).ToString
                        newNode.Cells.Add(New DevComponents.AdvTree.Cell(dr.Item(1).ToString))
                        newNode.Cells.Add(New DevComponents.AdvTree.Cell(""))
                        newNode.ExpandVisibility = DevComponents.AdvTree.eNodeExpandVisibility.Auto
                        newNode.CheckBoxVisible = True
                        whichTree.Nodes.Add(newNode)
                    End While
                End If
                dr.Close()

                whichTree.EndUpdate()
            Catch ex As Exception

            Finally
                data.Dispose()
                data = Nothing
            End Try
        End Function
        Public Function loadSections(ByVal whichTree As DevComponents.AdvTree.AdvTree, _
                                     ByVal audit As String) As Boolean
            Dim dr As SqlDataReader
            Dim data As New TFAAuditData.TFA.VendorAudits.AuditData
            Dim result As String
            Try
                whichTree.BeginUpdate()

                For Each node As DevComponents.AdvTree.Node In whichTree.Nodes
                    dr = data.getAuditSections(audit, node.Text, _
                                               CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                                My.Settings.dbConnection)))
                    If dr.HasRows Then
                        While (dr.Read)
                            result = data.sectionResult(audit, dr.Item("refno").ToString, CStr(IIf(blnIsRemote = True, _
                                                        My.Settings.dbLocalConnection, _
                                                        My.Settings.dbConnection)))
                            Dim newNode As New DevComponents.AdvTree.Node
                            newNode.Text = ""
                            newNode.Tag = dr.Item("refno").ToString
                            newNode.Cells.Add(New DevComponents.AdvTree.Cell(""))
                            newNode.Cells.Add(New DevComponents.AdvTree.Cell(dr.Item("Refno").ToString))
                            newNode.Cells.Add(New DevComponents.AdvTree.Cell(result))
                            newNode.Cells.Add(New DevComponents.AdvTree.Cell(dr.Item("desc").ToString))
                            newNode.ExpandVisibility = DevComponents.AdvTree.eNodeExpandVisibility.Auto
                            newNode.CheckBoxVisible = True
                            newNode.Checked = data.sectionHasData(audit, dr.Item("refno").ToString, _
                                                    CStr(IIf(blnIsRemote = True, My.Settings.dbLocalConnection, _
                                                    My.Settings.dbConnection)))
                            If newNode.Checked = True Then
                                node.Checked = True
                            End If
                            node.Nodes.Add(newNode)
                        End While
                    End If
                    dr.Close()
                Next
                whichTree.EndUpdate()
            Catch ex As Exception

            Finally
                data.Dispose()
                data = Nothing
            End Try

        End Function
        Public Function returnFieldValue(ByVal fieldvalue As String, Optional ByVal blnString As Boolean = False, _
                Optional ByVal laststring As Boolean = False, Optional ByVal bit As Boolean = False) As String

            Dim returnvalue As String

            If fieldvalue.Length = 0 Then
                If laststring = True Then
                    returnvalue = "null "
                Else
                    returnvalue = "null, "
                End If
            Else
                If blnString = False Then
                    If bit = True Then
                        If fieldvalue.Equals("True") Then
                            returnvalue = "1"
                        Else
                            returnvalue = "0"
                        End If
                        If laststring = False Then
                            returnvalue = returnvalue & ", "
                        End If
                    Else
                        If laststring = True Then
                            returnvalue = fieldvalue
                        Else
                            returnvalue = fieldvalue & ", "
                        End If
                    End If
                Else
                    fieldvalue = fieldvalue.Replace("'", "''")
                    If laststring = True Then
                        returnvalue = "'" & fieldvalue & "' "
                    Else
                        returnvalue = "'" & fieldvalue & "', "
                    End If
                End If
            End If

            Return returnvalue

        End Function
        Public Function CreateAuditFromCopy(ByVal newID As String) As Boolean
            Dim auditToCopy As String = ""
            Dim sqlToRun As String = ""
            Dim retval As Boolean

            Try
                'pick which audit to copy
                frmSelectAudit.ShowDialog()
                If frmSelectAudit.DialogResult = Windows.Forms.DialogResult.OK Then
                    auditToCopy = frmSelectAudit.selectedAudit


                    Dim params() As SqlParameter = SqlHelperParameterCache.GetSpParameterSet(My.Settings.dbConnection, _
                                                                                             "spCopyAudit")
                    params(0).Value = newID
                    params(1).Value = auditToCopy
                    If MessageBox.Show("Do you want to copy the audit findings?", "Copy Findings", _
                                          MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                        params(2).Value = CBool("1")
                    Else
                        params(2).Value = CBool("0")
                    End If

                    runStoredProcedure("spCopyAudit", params, , blnIsRemote)

                    'copy the audit header
                    'sqlToRun = "INSERT INTO [dbo].[Audit_Info] ([AuditID], [VendorID],[AuditDate],[AuditType],[EvaluationPer]" & _
                    '     ",[IssuedTo],[Location],[ContactPhone],[Contact],[VendorType],[PerformedBy],[ApprovedToSupply]" & _
                    '     ",[ProgTitle],[ProgRev],[ProgDate],[Completed],[Comments],[QIR_Attached],[QIR],[Approved]" & _
                    '     ",[Approved_By],[Reviewed],[Reviewed_By],[DateApproved],[DateReviewed]) " & _
                    '     "SELECT '" & newID & "',VendorID,GETDATE(),audittype,EvaluationPer,IssuedTo," & _
                    '     "Location,ContactPhone, Contact,VendorType,PerformedBy,ApprovedToSupply,ProgTitle," & _
                    '     "ProgRev, ProgDate,Completed, Comments, QIR_Attached, QIR, Approved, Approved_By, Reviewed, " & _
                    '     "Reviewed_By, DateApproved, DateReviewed FROM Audit_Info WHERE AuditID='" & auditToCopy & "'"
                    'If sqlToRun.Length > 0 Then
                    '    runStoredProcedure("", Nothing, sqlToRun, blnIsRemote)
                    'End If
                    ''prompt user to copy the findings
                    'If MessageBox.Show("Do you want to copy the audit findings?", "Copy Findings", _
                    '                      MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    '    'copy the findings
                    '    sqlToRun = "INSERT INTO Audit_Files (AuditID,RefNo,ItemNo,Finding,Result,NotTransferred) " & _
                    '            "SELECT '" & newID & "',RefNo,ItemNo,Finding,Results,NotTransferred " & _
                    '            "FROM Audit_Files WHERE AuditID = '" & auditToCopy & "'"
                    '    If sqlToRun.Length > 0 Then
                    '        runStoredProcedure("", Nothing, sqlToRun, blnIsRemote)
                    '    End If
                    'End If
                    retval = True
                Else
                    retval = False
                End If
                frmSelectAudit.Dispose()

                Return retval
            Catch ex As Exception
                Cursor.Current = Cursors.Default
                MessageBox.Show("Error copying audit files:" & vbNewLine & vbNewLine & ex.ToString, _
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End Try

        End Function

        Private Function loadAuditToCopy(ByVal whichAudit As String, newID As String) As String
            Dim sql As String = ""

            Try


                Return sql
            Catch ex As Exception

                Return ""
            End Try

        End Function

        Public Function GetNewAuditID() As String
            Dim newAuditID As String
            Dim randomNum As Integer
            Static Generator As System.Random = New System.Random

            Randomize()
            randomNum = Generator.Next(1, 50)

            newAuditID = "AUD-" & JulianDate(Today.Date) & randomNum

            Return newAuditID
        End Function

        Public Sub loadCountries(ByVal cmbbox As ComboBox)
            Dim countryList As New SortedDictionary(Of String, String)
            For Each ci As CultureInfo In CultureInfo.GetCultures(CultureTypes.FrameworkCultures)
                Dim ri As RegionInfo
                Try
                    ri = New RegionInfo(ci.Name)
                Catch
                    'If a RegionInfo object could not be created don't use the CultureInfo for the country list.
                    Continue For
                End Try
                ' Create new country dictionary entry.
                Dim newKeyValuePair As New KeyValuePair(Of String, String)(ri.EnglishName, ri.ThreeLetterISORegionName)
                ' If the country is not already in the countryList add it...
                If Not countryList.ContainsKey(ri.EnglishName) Then
                    countryList.Add(newKeyValuePair.Key, newKeyValuePair.Value)
                    cmbbox.Items.Add(ri.EnglishName.ToUpper)
                End If
            Next
            cmbbox.Sorted = True
        End Sub
        Public Sub loadProgramSettings()
            Dim regSetting As String

            regSetting = GetSetting("TFA Vendor Audits", "Options", "RemoteDevice", "No")
            If regSetting = "Yes" Then
                blnIsRemote = True
            Else
                blnIsRemote = False
            End If
            regSetting = GetSetting("TFA Vendor Audits", "Options", "ShowKeyboard", "No")
            If regSetting = "Yes" Then
                blnShowKeyboard = True
            Else
                blnShowKeyboard = False
            End If

            'If regSubKey Is Nothing Then
            '    regSubKey = regObject.CreateSubKey("SOFTWARE\TFA\VendorAudits")
            '    regSubKey.SetValue("RemoteDevice", "No")
            '    regSubKey.SetValue("ShowKeyboard", "No")

            '    SaveSetting("VendorAudits", "Options", "RemoteDevice", "Yes")
            '    SaveSetting("VendorAudits", "Options", "ShowKeyboard", "No")

            '    blnIsRemote = False
            '    blnShowKeyboard = False
            'Else
            '    regSetting = CStr(regSubKey.GetValue("RemoteDevice", ""))
            '    If regSetting = "Yes" Then
            '        blnIsRemote = True
            '    Else
            '        blnIsRemote = False
            '    End If
            '    regSetting = CStr(regSubKey.GetValue("ShowKeyboard", ""))
            '    If regSetting = "Yes" Then
            '        blnShowKeyboard = True
            '    Else
            '        blnShowKeyboard = False
            '    End If
            'End If

            '   regSubKey.Dispose()
            '  regObject.Dispose()

            'Dim dsSettings As New DataSet
            'Dim settingsFile As String = IO.Path.Combine(Application.StartupPath, "settings.xml")
            ''load settings from the settings file
            'If IO.File.Exists(settingsFile) Then
            '    dsSettings.ReadXml(settingsFile)
            '    'show each setting
            '    For Each drow As DataRow In dsSettings.Tables("Settings").Rows
            '        'set remote workstation
            '        blnIsRemote = CBool(drow.Item("RemoteDevice").ToString)
            '        blnShowKeyboard = CBool(drow.Item("ShowKeyboard").ToString)
            '    Next
            'End If
            'dsSettings.Clear()
            'dsSettings = Nothing
        End Sub
        Public Function userLogin(ByVal user As String, ByVal password As String) As Boolean
            Dim connectString As String = ""
            Dim retval As Boolean

            If blnIsRemote = True Then
                connectString = My.Settings.dbLocalConnection
            Else
                connectString = My.Settings.dbConnection
            End If

            Dim dr As SqlDataReader

            dr = SqlHelper.ExecuteReader(connectString, CommandType.Text, _
                                         "SELECT * FROM Security WHERE UserID='" & user & "' AND " & _
                                         "Password = '" & password & "'")
            If dr.HasRows = True Then
                retval = True
            Else
                retval = False
            End If
            dr.Close()

            Return retval

        End Function
        Public Function removeFile(ByVal whichAudit As String, ByVal whichFile As String, connectString As String) As Boolean
            Dim x As Integer = 0
            Dim query As String = ""

            Try
                query = "DELETE FROM Audit_Attachments WHERE (FileName = '" & whichFile & "') " & _
                                     "AND (AuditID ='" & whichAudit & "')"
                x = CInt(SqlHelper.ExecuteNonQuery(connectString, CommandType.Text, query))
                If x = 1 Then
                    Return True
                Else
                    Return False
                End If
            Catch ex As Exception
                Cursor.Current = Cursors.Default
                MessageBox.Show("Error deleting the selected file: " & ex.ToString, _
                                  "Error", _
                                  MessageBoxButtons.OK, _
                                  MessageBoxIcon.Error)
                Return False
            End Try


        End Function
        Public Function createFile(ByVal whichAudit As String, whichFile As String, connectString As String) As String
            Dim dr As SqlDataReader
            Dim sFile As String
            Dim fileType As String

            Try
                'get the document from the table
                dr = SqlHelper.ExecuteReader(connectString, CommandType.Text, _
                     "select * from Audit_Attachments where (FileName = '" & whichFile & "') " & _
                     "AND (AuditID ='" & whichAudit & "')")
                If dr.HasRows = True Then
                    dr.Read()
                    If Not IsDBNull(dr.Item(3)) Then
                        'get the file type
                        fileType = dr.Item("FileName").ToString & dr.Item("FileType").ToString
                        'get the bytes from the sql table
                        'for the document
                        Dim b(CInt(dr.GetBytes(3, 0, Nothing, 0, Integer.MaxValue) - 1)) As Byte
                        dr.GetBytes(3, 0, b, 0, b.Length)
                        dr.Close()
                        'create the temp document
                        sFile = CStr(IO.Path.Combine(getLocalDirectory, fileType))
                        Dim fs As New IO.FileStream(sFile, IO.FileMode.Create, IO.FileAccess.Write)
                        fs.Write(b, 0, b.Length)
                        fs.Close()
                    Else
                        MessageBox.Show("There is not a file for the specified attachment for Audit " & whichAudit, "Problem", _
                                      MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        sFile = ""
                    End If
                Else
                    MessageBox.Show("There is not a file for the specified attachment for Audit " & whichAudit, "Problem", _
                                       MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    sFile = ""
                End If
                dr.Close()

                'return the file path string
                Return sFile
            Catch ex As Exception
                Cursor.Current = Cursors.Default
                MessageBox.Show("Error creating Word file from selection: " & ex.ToString, _
                                  "Error", _
                                  MessageBoxButtons.OK, _
                                  MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function getLocalDirectory() As String
            Dim localPath As String = String.Empty

            Try
                localPath = My.Computer.FileSystem.SpecialDirectories.Temp
                If Not IO.Directory.Exists(localPath) Then
                    IO.Directory.CreateDirectory(localPath)
                End If

                Return localPath
            Catch ex As Exception
                MessageBox.Show("Error setting local directory: " & ex.ToString, _
                                  "Error", _
                                  MessageBoxButtons.OK, _
                                  MessageBoxIcon.Error)
                Return localPath
            End Try


        End Function
    End Class

    'Implement the IDisposal Interface to enable the Garbage Collection (GC)
    Public Class CObjectDispose
        Implements IDisposable
        Public Sub Dispose() Implements IDisposable.Dispose
            GC.SuppressFinalize(Me)
        End Sub
    End Class
End Namespace