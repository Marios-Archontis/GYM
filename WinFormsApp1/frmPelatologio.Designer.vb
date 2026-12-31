<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPelatologio
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPelatologio))
        grbSearchOptions = New GroupBox()
        lblsearchString = New Label()
        txtSearchString = New TextBox()
        rdoMobile = New RadioButton()
        radLastName = New RadioButton()
        lstSearchResults = New ListBox()
        lblSearchResults = New Label()
        grbSearchOptions.SuspendLayout()
        SuspendLayout()
        ' 
        ' grbSearchOptions
        ' 
        grbSearchOptions.BackColor = Color.Transparent
        grbSearchOptions.Controls.Add(lblsearchString)
        grbSearchOptions.Controls.Add(txtSearchString)
        grbSearchOptions.Controls.Add(rdoMobile)
        grbSearchOptions.Controls.Add(radLastName)
        grbSearchOptions.Location = New Point(149, 439)
        grbSearchOptions.Name = "grbSearchOptions"
        grbSearchOptions.Size = New Size(1586, 193)
        grbSearchOptions.TabIndex = 0
        grbSearchOptions.TabStop = False
        grbSearchOptions.Text = "Αναζήτηση βάσει"
        ' 
        ' lblsearchString
        ' 
        lblsearchString.AutoSize = True
        lblsearchString.Location = New Point(115, 108)
        lblsearchString.Name = "lblsearchString"
        lblsearchString.Size = New Size(732, 32)
        lblsearchString.TabIndex = 3
        lblsearchString.Text = "Πληκτρολογήστε για αναζήτηση βάσει του επιλεγμένου κριτηρίου"
        ' 
        ' txtSearchString
        ' 
        txtSearchString.Location = New Point(111, 148)
        txtSearchString.Name = "txtSearchString"
        txtSearchString.Size = New Size(792, 39)
        txtSearchString.TabIndex = 2
        ' 
        ' rdoMobile
        ' 
        rdoMobile.AutoSize = True
        rdoMobile.Location = New Point(351, 53)
        rdoMobile.Name = "rdoMobile"
        rdoMobile.Size = New Size(118, 36)
        rdoMobile.TabIndex = 1
        rdoMobile.TabStop = True
        rdoMobile.Text = "Κινητό"
        rdoMobile.UseVisualStyleBackColor = True
        ' 
        ' radLastName
        ' 
        radLastName.AutoSize = True
        radLastName.Checked = True
        radLastName.Location = New Point(111, 53)
        radLastName.Name = "radLastName"
        radLastName.Size = New Size(145, 36)
        radLastName.TabIndex = 0
        radLastName.TabStop = True
        radLastName.Text = "Επώνυμο"
        radLastName.UseVisualStyleBackColor = True
        ' 
        ' lstSearchResults
        ' 
        lstSearchResults.Cursor = Cursors.Hand
        lstSearchResults.FormattingEnabled = True
        lstSearchResults.Location = New Point(104, 723)
        lstSearchResults.Name = "lstSearchResults"
        lstSearchResults.Size = New Size(1684, 260)
        lstSearchResults.TabIndex = 1
        ' 
        ' lblSearchResults
        ' 
        lblSearchResults.AutoSize = True
        lblSearchResults.BackColor = Color.Transparent
        lblSearchResults.Location = New Point(104, 679)
        lblSearchResults.Name = "lblSearchResults"
        lblSearchResults.Size = New Size(1126, 32)
        lblSearchResults.TabIndex = 2
        lblSearchResults.Text = "Αποτελέσματα αναζήτησης (κάντε click σε ένα από τα αποτελέσματα για να δείτε τα πλήρη στοιχεία)"
        ' 
        ' frmPelatologio
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.Control
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Center
        ClientSize = New Size(1894, 1009)
        Controls.Add(lblSearchResults)
        Controls.Add(lstSearchResults)
        Controls.Add(grbSearchOptions)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "frmPelatologio"
        Text = "Πελατολόγιο"
        grbSearchOptions.ResumeLayout(False)
        grbSearchOptions.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents grbSearchOptions As GroupBox
    Friend WithEvents radLastName As RadioButton
    Friend WithEvents txtSearchString As TextBox
    Friend WithEvents rdoMobile As RadioButton
    Friend WithEvents lstSearchResults As ListBox
    Friend WithEvents lblsearchString As Label
    Friend WithEvents lblSearchResults As Label

End Class
