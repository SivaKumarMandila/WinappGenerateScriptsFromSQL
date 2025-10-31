Imports System.IO
Imports System.Data.SqlClient

Public Class Form1
    Dim crossDataTable As New DataTable



    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If DataSource.Text = "" Or UserID.Text = "" Or PWD.Text = "" Or ServerLink.Text = "" Then
            ErrMsg.Text = "Enter Data source, respective user id and password" : ErrMsg.ForeColor = Color.Red : Exit Sub
        End If
        ErrMsg.Text = ""
        Try
            If Script.Text = "" Then ErrMsg.Text = "enter the script to execute" : ErrMsg.ForeColor = Color.Red : Exit Sub
            Dim ConnectionString As String = "Data Source=#SERVERLINK#;initial catalog=#DATASOURCE#;uid=#USERID#;pwd=#PASSWORD#"
            ConnectionString = ConnectionString.Replace("#SERVERLINK#", ServerLink.Text).Replace("#DATASOURCE#", DataSource.Text).Replace("#USERID#", UserID.Text).Replace("#PASSWORD#", PWD.Text)
            Dim Conx, Cmdx, dax As Object
            ''Conx = New SqlClient.SqlConnection("Data Source=192.168.2.18\MSSQLSERVER2016;initial catalog=RenovaEthosAvivaUAT;uid=sa;pwd=welcome1!")
            ''Cmdx = New SqlClient.SqlCommand("", Conx)
            Dim SQLCommand As String = Script.Text
            dax = New SqlClient.SqlDataAdapter(SQLCommand, ConnectionString)
            Dim dtx As New DataTable
            dax.Fill(dtx)
            dax.Dispose()
            DataGridView1.DataSource = dtx
            crossDataTable = dtx
        Catch ex As Exception
            ErrMsg.Text = ex.Message.ToString : ErrMsg.ForeColor = Color.Red
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ErrMsg.Text = ""
        If DownloadPath.Text = "" Then ErrMsg.Text = "Download Path Mandatory" : ErrMsg.ForeColor = Color.Red : Exit Sub
        Dim Separator As String
        Separator = IIf(delimeter.SelectedItem = "comma", ","c, vbTab)

        Try
            Dim csv As String = String.Empty
            Dim CSVLineEntry As String = String.Empty
            If chkHeaders.Checked Then
                For Each column As DataColumn In crossDataTable.Columns
                    CSVLineEntry += IIf(CSVLineEntry = String.Empty, column.ColumnName, Separator & column.ColumnName) ''enhancement on 27022023
                    ''csv += column.ColumnName & Separator ''commented on 27022023
                Next
                csv += CSVLineEntry + vbCr & vbLf ''enhancement on 27022023
                CSVLineEntry = String.Empty ''enhancement on 27022023
            End If
            For i As Integer = 0 To crossDataTable.Rows.Count - 1
                For j As Integer = 0 To crossDataTable.Columns.Count - 1
                    ''csv += crossDataTable.Rows(i)(j).ToString.Replace(",", ";") & Separator  ''comented on 27022023
                    CSVLineEntry += IIf(CSVLineEntry = String.Empty, crossDataTable.Rows(i)(j).ToString.Replace(",", ";"), Separator & crossDataTable.Rows(i)(j).ToString.Replace(",", ";"))
                Next
                ''csv += vbCr & vbLf ''comment on 27022023
                csv += CSVLineEntry + vbCr & vbLf ''enhancement on 27022023
                CSVLineEntry = String.Empty ''enhancement on 27022023
                LogMsg(csv, DownloadPath.Text & "\" & Filename.Text & IIf(delimeter.SelectedItem = "comma", ".csv", ".txt")) : csv = String.Empty
            Next
            ''  Dim folderPath As String = DownloadPath.Text
            ''  File.WriteAllText(folderPath & "\" & Filename.Text & IIf(delimeter.SelectedItem = "comma", ".csv", ".txt"), csv)
            ErrMsg.Text = "Successfully Downloaded at " & DownloadPath.Text : ErrMsg.ForeColor = Color.Green
        Catch ex As Exception
            ErrMsg.Text = ex.Message.ToString() : ErrMsg.ForeColor = Color.Red
        End Try

    End Sub

    Public Sub LogMsg(ByVal fstrMsg As String, ByVal LOGFILENAME As String)

        Dim LogFileNameDt As String = LOGFILENAME.Replace("#Date#", Format(Today, "ddMMyyyy"))
        System.IO.File.AppendAllText(LogFileNameDt, fstrMsg)

    End Sub

    Private Sub PrepareScriptToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PrepareScriptToolStripMenuItem.Click
        ScriptPrepare.Show()
    End Sub


End Class
