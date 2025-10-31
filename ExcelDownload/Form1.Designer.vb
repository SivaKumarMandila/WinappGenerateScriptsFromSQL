<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Script = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DataSource = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.UserID = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.PWD = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.ErrMsg = New System.Windows.Forms.Label()
        Me.ServerLink = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.DownloadPath = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Filename = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.chkHeaders = New System.Windows.Forms.CheckBox()
        Me.delimeter = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.ExcelDownloadToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PrepareScriptToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Script
        '
        Me.Script.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Script.Location = New System.Drawing.Point(12, 27)
        Me.Script.Multiline = True
        Me.Script.Name = "Script"
        Me.Script.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.Script.Size = New System.Drawing.Size(1059, 254)
        Me.Script.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(1100, 67)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "DataSource"
        '
        'DataSource
        '
        Me.DataSource.Location = New System.Drawing.Point(1179, 60)
        Me.DataSource.Name = "DataSource"
        Me.DataSource.Size = New System.Drawing.Size(245, 20)
        Me.DataSource.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(1121, 98)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(43, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "User ID"
        '
        'UserID
        '
        Me.UserID.Location = New System.Drawing.Point(1179, 91)
        Me.UserID.Name = "UserID"
        Me.UserID.Size = New System.Drawing.Size(245, 20)
        Me.UserID.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(1237, 211)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(51, 13)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Delimeter"
        '
        'PWD
        '
        Me.PWD.Location = New System.Drawing.Point(1179, 117)
        Me.PWD.Name = "PWD"
        Me.PWD.Size = New System.Drawing.Size(245, 20)
        Me.PWD.TabIndex = 6
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(1213, 151)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 8
        Me.Button1.Text = "Execute"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(1327, 152)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 23)
        Me.Button2.TabIndex = 9
        Me.Button2.Text = "Download"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(16, 341)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(1408, 408)
        Me.DataGridView1.TabIndex = 10
        '
        'ErrMsg
        '
        Me.ErrMsg.AutoSize = True
        Me.ErrMsg.Location = New System.Drawing.Point(13, 310)
        Me.ErrMsg.Name = "ErrMsg"
        Me.ErrMsg.Size = New System.Drawing.Size(0, 13)
        Me.ErrMsg.TabIndex = 11
        '
        'ServerLink
        '
        Me.ServerLink.Location = New System.Drawing.Point(1179, 34)
        Me.ServerLink.Name = "ServerLink"
        Me.ServerLink.Size = New System.Drawing.Size(245, 20)
        Me.ServerLink.TabIndex = 13
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(1105, 34)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(59, 13)
        Me.Label4.TabIndex = 12
        Me.Label4.Text = "server Link"
        '
        'DownloadPath
        '
        Me.DownloadPath.Location = New System.Drawing.Point(98, 287)
        Me.DownloadPath.Name = "DownloadPath"
        Me.DownloadPath.Size = New System.Drawing.Size(337, 20)
        Me.DownloadPath.TabIndex = 15
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(13, 290)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(80, 13)
        Me.Label5.TabIndex = 14
        Me.Label5.Text = "Download Path"
        '
        'Filename
        '
        Me.Filename.Location = New System.Drawing.Point(577, 290)
        Me.Filename.Name = "Filename"
        Me.Filename.Size = New System.Drawing.Size(129, 20)
        Me.Filename.TabIndex = 17
        Me.Filename.Text = "default"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(492, 293)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(51, 13)
        Me.Label6.TabIndex = 16
        Me.Label6.Text = "FileName"
        '
        'chkHeaders
        '
        Me.chkHeaders.AutoSize = True
        Me.chkHeaders.Location = New System.Drawing.Point(1088, 209)
        Me.chkHeaders.Name = "chkHeaders"
        Me.chkHeaders.Size = New System.Drawing.Size(66, 17)
        Me.chkHeaders.TabIndex = 18
        Me.chkHeaders.Text = "Headers"
        Me.chkHeaders.UseVisualStyleBackColor = True
        '
        'delimeter
        '
        Me.delimeter.FormattingEnabled = True
        Me.delimeter.Items.AddRange(New Object() {"comma", "tab"})
        Me.delimeter.Location = New System.Drawing.Point(1303, 205)
        Me.delimeter.Name = "delimeter"
        Me.delimeter.Size = New System.Drawing.Size(121, 21)
        Me.delimeter.TabIndex = 19
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(1111, 124)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(53, 13)
        Me.Label7.TabIndex = 20
        Me.Label7.Text = "Password"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExcelDownloadToolStripMenuItem, Me.PrepareScriptToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1436, 24)
        Me.MenuStrip1.TabIndex = 21
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'ExcelDownloadToolStripMenuItem
        '
        Me.ExcelDownloadToolStripMenuItem.Name = "ExcelDownloadToolStripMenuItem"
        Me.ExcelDownloadToolStripMenuItem.Size = New System.Drawing.Size(99, 20)
        Me.ExcelDownloadToolStripMenuItem.Text = "ExcelDownload"
        '
        'PrepareScriptToolStripMenuItem
        '
        Me.PrepareScriptToolStripMenuItem.Name = "PrepareScriptToolStripMenuItem"
        Me.PrepareScriptToolStripMenuItem.Size = New System.Drawing.Size(92, 20)
        Me.PrepareScriptToolStripMenuItem.Text = "Prepare Script"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(1436, 761)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.delimeter)
        Me.Controls.Add(Me.chkHeaders)
        Me.Controls.Add(Me.Filename)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.DownloadPath)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.ServerLink)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.ErrMsg)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.PWD)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.UserID)
        Me.Controls.Add(Me.DataSource)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Script)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Name = "Form1"
        Me.RightToLeftLayout = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form1"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Script As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents DataSource As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents UserID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents PWD As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents ErrMsg As Label
    Friend WithEvents ServerLink As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents DownloadPath As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Filename As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents chkHeaders As CheckBox
    Friend WithEvents delimeter As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ExcelDownloadToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PrepareScriptToolStripMenuItem As ToolStripMenuItem
End Class
