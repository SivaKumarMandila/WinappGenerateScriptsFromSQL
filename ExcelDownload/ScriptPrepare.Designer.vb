<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ScriptPrepare
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.ServerLink = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnPrepareInsert = New System.Windows.Forms.Button()
        Me.PWD = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.UserID = New System.Windows.Forms.TextBox()
        Me.DataSource = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Script = New System.Windows.Forms.TextBox()
        Me.Errmsg = New System.Windows.Forms.Label()
        Me.Result = New System.Windows.Forms.TextBox()
        Me.btnPrepareUpdate = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(1111, 109)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(53, 13)
        Me.Label7.TabIndex = 30
        Me.Label7.Text = "Password"
        '
        'ServerLink
        '
        Me.ServerLink.Location = New System.Drawing.Point(1179, 19)
        Me.ServerLink.Name = "ServerLink"
        Me.ServerLink.Size = New System.Drawing.Size(245, 20)
        Me.ServerLink.TabIndex = 29
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(1105, 19)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(59, 13)
        Me.Label4.TabIndex = 28
        Me.Label4.Text = "server Link"
        '
        'btnPrepareInsert
        '
        Me.btnPrepareInsert.Location = New System.Drawing.Point(1103, 152)
        Me.btnPrepareInsert.Name = "btnPrepareInsert"
        Me.btnPrepareInsert.Size = New System.Drawing.Size(105, 23)
        Me.btnPrepareInsert.TabIndex = 27
        Me.btnPrepareInsert.Text = "Prepare Insert"
        Me.btnPrepareInsert.UseVisualStyleBackColor = True
        '
        'PWD
        '
        Me.PWD.Location = New System.Drawing.Point(1179, 102)
        Me.PWD.Name = "PWD"
        Me.PWD.Size = New System.Drawing.Size(245, 20)
        Me.PWD.TabIndex = 26
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(1121, 83)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(43, 13)
        Me.Label3.TabIndex = 25
        Me.Label3.Text = "User ID"
        '
        'UserID
        '
        Me.UserID.Location = New System.Drawing.Point(1179, 76)
        Me.UserID.Name = "UserID"
        Me.UserID.Size = New System.Drawing.Size(245, 20)
        Me.UserID.TabIndex = 24
        '
        'DataSource
        '
        Me.DataSource.Location = New System.Drawing.Point(1179, 45)
        Me.DataSource.Name = "DataSource"
        Me.DataSource.Size = New System.Drawing.Size(245, 20)
        Me.DataSource.TabIndex = 23
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(1100, 52)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 13)
        Me.Label1.TabIndex = 22
        Me.Label1.Text = "DataSource"
        '
        'Script
        '
        Me.Script.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Script.Location = New System.Drawing.Point(12, 12)
        Me.Script.Multiline = True
        Me.Script.Name = "Script"
        Me.Script.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.Script.Size = New System.Drawing.Size(1059, 254)
        Me.Script.TabIndex = 21
        '
        'Errmsg
        '
        Me.Errmsg.AutoSize = True
        Me.Errmsg.Location = New System.Drawing.Point(13, 273)
        Me.Errmsg.Name = "Errmsg"
        Me.Errmsg.Size = New System.Drawing.Size(0, 13)
        Me.Errmsg.TabIndex = 31
        '
        'Result
        '
        Me.Result.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Result.Location = New System.Drawing.Point(16, 291)
        Me.Result.MaxLength = 0
        Me.Result.Multiline = True
        Me.Result.Name = "Result"
        Me.Result.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.Result.Size = New System.Drawing.Size(1059, 344)
        Me.Result.TabIndex = 32
        '
        'btnPrepareUpdate
        '
        Me.btnPrepareUpdate.Location = New System.Drawing.Point(1226, 152)
        Me.btnPrepareUpdate.Name = "btnPrepareUpdate"
        Me.btnPrepareUpdate.Size = New System.Drawing.Size(105, 23)
        Me.btnPrepareUpdate.TabIndex = 33
        Me.btnPrepareUpdate.Text = "Prepare Update"
        Me.btnPrepareUpdate.UseVisualStyleBackColor = True
        '
        'ScriptPrepare
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1436, 761)
        Me.Controls.Add(Me.btnPrepareUpdate)
        Me.Controls.Add(Me.Result)
        Me.Controls.Add(Me.Errmsg)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.ServerLink)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.btnPrepareInsert)
        Me.Controls.Add(Me.PWD)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.UserID)
        Me.Controls.Add(Me.DataSource)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Script)
        Me.Name = "ScriptPrepare"
        Me.Text = "ScriptPrepare"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label7 As Label
    Friend WithEvents ServerLink As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents btnPrepareInsert As Button
    Friend WithEvents PWD As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents UserID As TextBox
    Friend WithEvents DataSource As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Script As TextBox
    Friend WithEvents Errmsg As Label
    Friend WithEvents Result As TextBox
    Friend WithEvents btnPrepareUpdate As Button
End Class
