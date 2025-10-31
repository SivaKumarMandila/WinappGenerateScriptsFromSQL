Public Class ScriptPrepare

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnPrepareInsert.Click
        Errmsg.Text = ""
        ChkConnString()
        Try
            If Errmsg.Text <> "" Then Exit Sub
            Dim RowLevelScript, finalscript, tableName As String, dtx As New DataTable
            'If Script.Text = "" Then Errmsg.Text = "enter the script to execute" : Errmsg.ForeColor = Color.Red : Exit Sub
            'Dim selectedText As String
            'If Script.SelectionLength > 0 Then
            '    selectedText = Script.Text.Substring(Script.SelectionStart, Script.SelectionLength)
            'Else
            '    selectedText = Script.Text
            'End If
            'selectedText = selectedText.Replace(";", "")
            'Dim ConnectionString As String = "Data Source=#SERVERLINK#;initial catalog=#DATASOURCE#;uid=#USERID#;pwd=#PASSWORD#"
            'ConnectionString = ConnectionString.Replace("#SERVERLINK#", ServerLink.Text).Replace("#DATASOURCE#", DataSource.Text).Replace("#USERID#", UserID.Text).Replace("#PASSWORD#", PWD.Text)
            'Dim Conx, Cmdx, dax As Object
            '''Conx = New SqlClient.SqlConnection("Data Source=192.168.2.18\MSSQLSERVER2016;initial catalog=RenovaEthosAvivaUAT;uid=sa;pwd=welcome1!")
            '''Cmdx = New SqlClient.SqlCommand("", Conx)
            'Dim SQLCommand As String = selectedText
            'dax = New SqlClient.SqlDataAdapter(SQLCommand, ConnectionString)
            'Dim dtx As New DataTable
            'dax.Fill(dtx)
            'dax.Dispose()
            'Dim RowLevelScript, finalscript, tableName As String
            'If LTrim(selectedText.Substring(selectedText.IndexOf("from") + 4)).IndexOf(" ") = -1 Then
            '    tableName = LTrim(selectedText.Substring(selectedText.IndexOf("from", StringComparison.OrdinalIgnoreCase) + 4))
            'Else
            '    tableName = LTrim(selectedText.Substring(selectedText.IndexOf("from", StringComparison.OrdinalIgnoreCase) + 4))
            '    tableName = tableName.Substring(0, tableName.IndexOf(" "))
            'End If

            GetDataTableFromQuery(tableName, dtx)

            If Errmsg.Text <> "" Then Exit Sub

            Dim InsScript As String = "insert into " & tableName & "("
            For i As Integer = 0 To dtx.Columns.Count - 1
                InsScript += dtx.Columns(i).ColumnName & ","
            Next
            InsScript = InsScript.Substring(0, InsScript.Length - 1)
            InsScript = InsScript & ") values ("
            For i As Integer = 0 To dtx.Rows.Count - 1
                RowLevelScript = InsScript
                For j As Integer = 0 To dtx.Columns.Count - 1
                    If IsDBNull(dtx.Rows(i)(j).ToString) Then
                        RowLevelScript += "NULL,"
                    ElseIf dtx.Rows(i)(j).ToString = "" Then
                        RowLevelScript += "NULL,"
                    ElseIf IsDate(dtx.Rows(i)(j).ToString) = True And dtx.Rows(i)(j).ToString.Replace("'", "''").ToString.Contains("/") Then
                        Dim Datetime As String
                        Datetime = Format(Convert.ToDateTime(dtx.Rows(i)(j).ToString.Replace("'", "''")), "dd/MM/yyyy")
                        RowLevelScript += "convert(date,'" & Datetime & "',103),"
                    Else
                        RowLevelScript += "'" & dtx.Rows(i)(j).ToString.Replace("'", "''") & "',"
                    End If
                Next
                RowLevelScript = RowLevelScript.Substring(0, RowLevelScript.Length - 1) & ");"

                finalscript += RowLevelScript & vbCr & vbLf & vbCr & vbLf & vbCr & vbLf
            Next
            Result.Text = finalscript
        Catch ex As Exception
            Errmsg.Text = ex.Message.ToString : Errmsg.ForeColor = Color.Red
        End Try
    End Sub


    Public Sub ChkConnString()
        If DataSource.Text = "" Or UserID.Text = "" Or PWD.Text = "" Or ServerLink.Text = "" Then
            Errmsg.Text = "Enter Data source, respective user id and password" : Errmsg.ForeColor = Color.Red : Exit Sub
        End If
    End Sub
    Public Sub GetDataTableFromQuery(ByRef tableName As String, ByRef dtx As DataTable, Optional ByVal SQLQuery As String = "")
        If Script.Text = "" Then Errmsg.Text = "enter the script to execute" : Errmsg.ForeColor = Color.Red : Exit Sub
        Dim selectedText As String
        If Script.SelectionLength > 0 And SQLQuery = "" Then
            selectedText = Script.Text.Substring(Script.SelectionStart, Script.SelectionLength)
        ElseIf SQLQuery = "" Then
            selectedText = Script.Text
        Else
            selectedText = SQLQuery
        End If
        selectedText = selectedText.Replace(";", "")
        Dim ConnectionString As String = "Data Source=#SERVERLINK#;initial catalog=#DATASOURCE#;uid=#USERID#;pwd=#PASSWORD#"
        ConnectionString = ConnectionString.Replace("#SERVERLINK#", ServerLink.Text).Replace("#DATASOURCE#", DataSource.Text).Replace("#USERID#", UserID.Text).Replace("#PASSWORD#", PWD.Text)
        Dim Conx, Cmdx, dax As Object
        ''Conx = New SqlClient.SqlConnection("Data Source=192.168.2.18\MSSQLSERVER2016;initial catalog=RenovaEthosAvivaUAT;uid=sa;pwd=welcome1!")
        ''Cmdx = New SqlClient.SqlCommand("", Conx)
        Dim SQLCommand As String = selectedText
        dax = New SqlClient.SqlDataAdapter(SQLCommand, ConnectionString)
        ''Dim dtx As New DataTable
        dax.Fill(dtx)
        dax.Dispose()
        If tableName = "DUMMY" Then Exit Sub
        If LTrim(selectedText.Substring(selectedText.IndexOf("from") + 4)).IndexOf(" ") = -1 Then
            tableName = LTrim(selectedText.Substring(selectedText.IndexOf("from", StringComparison.OrdinalIgnoreCase) + 4))
        Else
            tableName = LTrim(selectedText.Substring(selectedText.IndexOf("from", StringComparison.OrdinalIgnoreCase) + 4))
            tableName = tableName.Substring(0, tableName.IndexOf(" "))
        End If
    End Sub
    Private Sub Result_KeyDown(sender As Object, e As KeyEventArgs) Handles Result.KeyDown
        If e.Modifiers = Keys.Control AndAlso e.KeyCode = Keys.A Then
            Result.SelectAll()
        End If
    End Sub

    Private Sub btnPrepareUpdate_Click(sender As Object, e As EventArgs) Handles btnPrepareUpdate.Click
        Errmsg.Text = ""
        ChkConnString()
        Try
            If Errmsg.Text <> "" Then Exit Sub
            Dim RowLevelScript, finalscript, tableName As String, dtx As New DataTable, isPKDT As New DataTable, updateScript As String, cnt As Integer = 0
            GetDataTableFromQuery(tableName, dtx)
            Dim getPKSQL As String = "SELECT A.COLUMNNAME COLUMNNAME,SUM(A.PRIMARYKEY) ISPK FROM (SELECT c.name 'ColumnName', t.Name 'Data type', c.max_length 'Max Length', c.precision , c.scale , c.is_nullable, CONVERT(NUMERIC,ISNULL(i.is_primary_key, 0)) 'PrimaryKey' FROM sys.columns c INNER JOIN sys.types t ON c.user_type_id = t.user_type_id LEFT OUTER JOIN sys.index_columns ic ON ic.object_id = c.object_id AND ic.column_id = c.column_id LEFT OUTER JOIN sys.indexes i ON ic.object_id = i.object_id AND ic.index_id = i.index_id WHERE c.object_id = OBJECT_ID('#TABLENAME#')) A GROUP BY A.COLUMNNAME".Replace("#TABLENAME#", tableName)
            GetDataTableFromQuery("DUMMY", isPKDT, getPKSQL)
            If Errmsg.Text <> "" Then Exit Sub
            For i As Integer = 0 To dtx.Rows.Count - 1
                updateScript = "update " & tableName & " set "
                Dim NonPkDT As DataTable = isPKDT.Select("ISPK=0").CopyToDataTable
                For j As Integer = 0 To NonPkDT.Rows.Count - 1
                    If Not dtx.Columns.Contains(NonPkDT.Rows(j)(0).ToString) Then Continue For
                    cnt = 1
                    If IsDBNull(dtx.Rows(i)(NonPkDT.Rows(j)(0).ToString)) Then
                        updateScript += NonPkDT.Rows(j)(0).ToString & "= NULL"
                    ElseIf dtx.Rows(i)(NonPkDT.Rows(j)(0).ToString).ToString = "" Then
                        updateScript += NonPkDT.Rows(j)(0).ToString & "= NULL"
                    ElseIf IsDate(dtx.Rows(i)(NonPkDT.Rows(j)(0).ToString)) = True And dtx.Rows(i)(NonPkDT.Rows(j)(0).ToString).ToString.Contains("/") Then
                        Dim Datetime As String
                        Datetime = Format(Convert.ToDateTime(dtx.Rows(i)(NonPkDT.Rows(j)(0).ToString).ToString.Replace("'", "''")), "dd/MM/yyyy")
                        updateScript += NonPkDT.Rows(j)(0).ToString & "=" & "convert(date,'" & Datetime & "',103)"
                    Else
                        updateScript += NonPkDT.Rows(j)(0).ToString & "='" & dtx.Rows(i)(NonPkDT.Rows(j)(0).ToString).ToString.Replace("'", "''") & "'"
                    End If
                    If j <> NonPkDT.Rows.Count - 1 Then updateScript += ","
                Next
                If cnt = 0 Then Errmsg.Text = "No columns selected to prepare update statement" : Errmsg.ForeColor = Color.Red : Exit Sub
                cnt = 0
                updateScript += " where "
                Dim PKDT As DataTable = isPKDT.Select("ispk=1").CopyToDataTable
                For j As Integer = 0 To PKDT.Rows.Count - 1
                    If Not dtx.Columns.Contains(PKDT.Rows(j)(0).ToString) Then Continue For
                    cnt = 1
                    If IsDBNull(dtx.Rows(i)(PKDT.Rows(j)(0).ToString).ToString) Then
                        updateScript += PKDT.Rows(j)(0).ToString & "= NULL"
                    ElseIf dtx.Rows(i)(PKDT.Rows(j)(0).ToString).ToString = "" Then
                        updateScript += PKDT.Rows(j)(0).ToString & "= NULL"
                    ElseIf IsDate(dtx.Rows(i)(PKDT.Rows(j)(0).ToString).ToString) = True And dtx.Rows(i)(PKDT.Rows(j)(0).ToString).ToString.Contains("/") Then
                        Dim Datetime As String
                        Datetime = Format(Convert.ToDateTime(dtx.Rows(i)(PKDT.Rows(j)(0).ToString).ToString.Replace("'", "''")), "dd/MM/yyyy")
                        updateScript += PKDT.Rows(j)(0).ToString & "=" & "convert(date,'" & Datetime & "',103)"
                    Else
                        updateScript += PKDT.Rows(j)(0).ToString & "='" & dtx.Rows(i)(PKDT.Rows(j)(0).ToString).ToString.Replace("'", "''") & "'"
                    End If
                    If j <> PKDT.Rows.Count - 1 Then updateScript += " and "
                Next
                If cnt = 0 Then Errmsg.Text = "No primary key columns selected to prepare update" : Errmsg.ForeColor = Color.Red : Exit Sub
                updateScript = updateScript & ";"
                finalscript += updateScript & vbCr & vbLf & vbCr & vbLf & vbCr & vbLf
            Next
            Result.Text = finalscript
        Catch ex As Exception
            Errmsg.Text = ex.Message.ToString : Errmsg.ForeColor = Color.Red
        End Try

    End Sub
End Class