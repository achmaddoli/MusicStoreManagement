<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MusikCD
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MusikCD))
        MenuStrip1 = New MenuStrip()
        AkunToolStripMenuItem = New ToolStripMenuItem()
        LoginToolStripMenuItem = New ToolStripMenuItem()
        LogoutToolStripMenuItem = New ToolStripMenuItem()
        ExitToolStripMenuItem = New ToolStripMenuItem()
        DataBarangToolStripMenuItem = New ToolStripMenuItem()
        DataPelangganToolStripMenuItem = New ToolStripMenuItem()
        TransaksiToolStripMenuItem = New ToolStripMenuItem()
        Label1 = New Label()
        Timer1 = New Timer(components)
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = Color.MediumPurple
        MenuStrip1.Font = New Font("Comic Sans MS", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point)
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {AkunToolStripMenuItem, DataBarangToolStripMenuItem, DataPelangganToolStripMenuItem, TransaksiToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Padding = New Padding(5, 1, 0, 1)
        MenuStrip1.Size = New Size(871, 35)
        MenuStrip1.TabIndex = 5
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' AkunToolStripMenuItem
        ' 
        AkunToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {LoginToolStripMenuItem, LogoutToolStripMenuItem, ExitToolStripMenuItem})
        AkunToolStripMenuItem.Font = New Font("BrushBesh", 16.3018856F, FontStyle.Bold, GraphicsUnit.Point)
        AkunToolStripMenuItem.ForeColor = Color.White
        AkunToolStripMenuItem.Name = "AkunToolStripMenuItem"
        AkunToolStripMenuItem.Size = New Size(73, 33)
        AkunToolStripMenuItem.Text = "Akun"
        ' 
        ' LoginToolStripMenuItem
        ' 
        LoginToolStripMenuItem.ForeColor = Color.DarkCyan
        LoginToolStripMenuItem.Name = "LoginToolStripMenuItem"
        LoginToolStripMenuItem.Size = New Size(198, 34)
        LoginToolStripMenuItem.Text = "Login"
        ' 
        ' LogoutToolStripMenuItem
        ' 
        LogoutToolStripMenuItem.ForeColor = Color.DarkCyan
        LogoutToolStripMenuItem.Name = "LogoutToolStripMenuItem"
        LogoutToolStripMenuItem.Size = New Size(198, 34)
        LogoutToolStripMenuItem.Text = "Logout"
        ' 
        ' ExitToolStripMenuItem
        ' 
        ExitToolStripMenuItem.ForeColor = Color.DarkCyan
        ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        ExitToolStripMenuItem.Size = New Size(198, 34)
        ExitToolStripMenuItem.Text = "Exit"
        ' 
        ' DataBarangToolStripMenuItem
        ' 
        DataBarangToolStripMenuItem.Font = New Font("BrushBesh", 16.3018856F, FontStyle.Bold, GraphicsUnit.Point)
        DataBarangToolStripMenuItem.ForeColor = Color.White
        DataBarangToolStripMenuItem.Name = "DataBarangToolStripMenuItem"
        DataBarangToolStripMenuItem.Size = New Size(143, 33)
        DataBarangToolStripMenuItem.Text = "Data Barang"
        ' 
        ' DataPelangganToolStripMenuItem
        ' 
        DataPelangganToolStripMenuItem.Font = New Font("BrushBesh", 16.3018856F, FontStyle.Bold, GraphicsUnit.Point)
        DataPelangganToolStripMenuItem.ForeColor = Color.White
        DataPelangganToolStripMenuItem.Name = "DataPelangganToolStripMenuItem"
        DataPelangganToolStripMenuItem.Size = New Size(174, 33)
        DataPelangganToolStripMenuItem.Text = "Data Pelanggan"
        ' 
        ' TransaksiToolStripMenuItem
        ' 
        TransaksiToolStripMenuItem.Font = New Font("BrushBesh", 16.3018856F, FontStyle.Bold, GraphicsUnit.Point)
        TransaksiToolStripMenuItem.ForeColor = Color.White
        TransaksiToolStripMenuItem.Name = "TransaksiToolStripMenuItem"
        TransaksiToolStripMenuItem.Size = New Size(118, 33)
        TransaksiToolStripMenuItem.Text = "Transaksi"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Bahnschrift", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point)
        Label1.ForeColor = Color.LightCyan
        Label1.Location = New Point(303, 500)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(0, 36)
        Label1.TabIndex = 6
        ' 
        ' Timer1
        ' 
        Timer1.Enabled = True
        ' 
        ' MusikCD
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaption
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        ClientSize = New Size(871, 714)
        Controls.Add(MenuStrip1)
        Controls.Add(Label1)
        Margin = New Padding(2)
        Name = "MusikCD"
        Text = " Musik CD"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents AkunToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LoginToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataBarangToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataPelangganToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TransaksiToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label1 As Label
    Friend WithEvents Timer1 As Timer
End Class
