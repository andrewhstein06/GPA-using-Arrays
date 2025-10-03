<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.lstnameoutput = New System.Windows.Forms.ListBox()
        Me.lstgpaoutput = New System.Windows.Forms.ListBox()
        Me.txtnameinput = New System.Windows.Forms.TextBox()
        Me.lblnameinput = New System.Windows.Forms.Label()
        Me.btnGO = New System.Windows.Forms.Button()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClearToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CloseToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.btnLookup = New System.Windows.Forms.Button()
        Me.lbloutput = New System.Windows.Forms.Label()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lstnameoutput
        '
        Me.lstnameoutput.FormattingEnabled = True
        Me.lstnameoutput.Location = New System.Drawing.Point(24, 92)
        Me.lstnameoutput.Name = "lstnameoutput"
        Me.lstnameoutput.Size = New System.Drawing.Size(100, 147)
        Me.lstnameoutput.TabIndex = 0
        '
        'lstgpaoutput
        '
        Me.lstgpaoutput.FormattingEnabled = True
        Me.lstgpaoutput.Location = New System.Drawing.Point(149, 92)
        Me.lstgpaoutput.Name = "lstgpaoutput"
        Me.lstgpaoutput.Size = New System.Drawing.Size(100, 147)
        Me.lstgpaoutput.TabIndex = 1
        '
        'txtnameinput
        '
        Me.txtnameinput.Location = New System.Drawing.Point(23, 56)
        Me.txtnameinput.Name = "txtnameinput"
        Me.txtnameinput.Size = New System.Drawing.Size(100, 20)
        Me.txtnameinput.TabIndex = 2
        '
        'lblnameinput
        '
        Me.lblnameinput.AutoSize = True
        Me.lblnameinput.Location = New System.Drawing.Point(20, 37)
        Me.lblnameinput.Name = "lblnameinput"
        Me.lblnameinput.Size = New System.Drawing.Size(180, 13)
        Me.lblnameinput.TabIndex = 4
        Me.lblnameinput.Text = "Please input the name of the student"
        '
        'btnGO
        '
        Me.btnGO.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.btnGO.Location = New System.Drawing.Point(129, 54)
        Me.btnGO.Name = "btnGO"
        Me.btnGO.Size = New System.Drawing.Size(81, 23)
        Me.btnGO.TabIndex = 6
        Me.btnGO.Text = "GO"
        Me.btnGO.UseVisualStyleBackColor = False
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(286, 24)
        Me.MenuStrip1.TabIndex = 7
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ClearToolStripMenuItem, Me.CloseToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'ClearToolStripMenuItem
        '
        Me.ClearToolStripMenuItem.Name = "ClearToolStripMenuItem"
        Me.ClearToolStripMenuItem.Size = New System.Drawing.Size(103, 22)
        Me.ClearToolStripMenuItem.Text = "Clear"
        '
        'CloseToolStripMenuItem
        '
        Me.CloseToolStripMenuItem.Name = "CloseToolStripMenuItem"
        Me.CloseToolStripMenuItem.Size = New System.Drawing.Size(103, 22)
        Me.CloseToolStripMenuItem.Text = "Close"
        '
        'btnLookup
        '
        Me.btnLookup.BackColor = System.Drawing.Color.DarkSalmon
        Me.btnLookup.Location = New System.Drawing.Point(12, 268)
        Me.btnLookup.Name = "btnLookup"
        Me.btnLookup.Size = New System.Drawing.Size(90, 23)
        Me.btnLookup.TabIndex = 8
        Me.btnLookup.Text = "Look Up Name"
        Me.btnLookup.UseVisualStyleBackColor = False
        '
        'lbloutput
        '
        Me.lbloutput.AutoSize = True
        Me.lbloutput.Location = New System.Drawing.Point(12, 247)
        Me.lbloutput.Name = "lbloutput"
        Me.lbloutput.Size = New System.Drawing.Size(42, 13)
        Me.lbloutput.TabIndex = 9
        Me.lbloutput.Text = "Output:"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGray
        Me.ClientSize = New System.Drawing.Size(286, 306)
        Me.Controls.Add(Me.lbloutput)
        Me.Controls.Add(Me.btnLookup)
        Me.Controls.Add(Me.btnGO)
        Me.Controls.Add(Me.lblnameinput)
        Me.Controls.Add(Me.txtnameinput)
        Me.Controls.Add(Me.lstgpaoutput)
        Me.Controls.Add(Me.lstnameoutput)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "GPA Calculation"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lstnameoutput As ListBox
    Friend WithEvents lstgpaoutput As ListBox
    Friend WithEvents txtnameinput As TextBox
    Friend WithEvents lblnameinput As Label
    Friend WithEvents btnGO As Button
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClearToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CloseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnLookup As Button
    Friend WithEvents lbloutput As Label
End Class
