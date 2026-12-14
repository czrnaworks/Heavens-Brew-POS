<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class MainForm
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing Then
                DisposeBrandAssets()
                If components IsNot Nothing Then
                    components.Dispose()
                End If
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlNavBar = New System.Windows.Forms.Panel()
        Me.pnlActiveUnderline = New System.Windows.Forms.Panel()
        Me.btnNavExit = New System.Windows.Forms.Button()
        Me.btnNavDashboard = New System.Windows.Forms.Button()
        Me.btnNavTransactions = New System.Windows.Forms.Button()
        Me.btnNavProducts = New System.Windows.Forms.Button()
        Me.btnNavPOS = New System.Windows.Forms.Button()
        Me.lblBrandSub = New System.Windows.Forms.Label()
        Me.lblBrandName = New System.Windows.Forms.Label()
        Me.picLogo = New System.Windows.Forms.PictureBox()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.toolTipNav = New System.Windows.Forms.ToolTip(Me.components)
        Me.pnlNavBar.SuspendLayout()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlNavBar
        '
        Me.pnlNavBar.BackColor = System.Drawing.Color.White
        Me.pnlNavBar.Controls.Add(Me.pnlActiveUnderline)
        Me.pnlNavBar.Controls.Add(Me.btnNavExit)
        Me.pnlNavBar.Controls.Add(Me.btnNavDashboard)
        Me.pnlNavBar.Controls.Add(Me.btnNavTransactions)
        Me.pnlNavBar.Controls.Add(Me.btnNavProducts)
        Me.pnlNavBar.Controls.Add(Me.btnNavPOS)
        Me.pnlNavBar.Controls.Add(Me.lblBrandSub)
        Me.pnlNavBar.Controls.Add(Me.lblBrandName)
        Me.pnlNavBar.Controls.Add(Me.picLogo)
        Me.pnlNavBar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlNavBar.Location = New System.Drawing.Point(0, 0)
        Me.pnlNavBar.Name = "pnlNavBar"
        Me.pnlNavBar.Size = New System.Drawing.Size(232, 861)
        Me.pnlNavBar.TabIndex = 0
        '
        'picLogo
        '
        Me.picLogo.BackColor = System.Drawing.Color.White
        Me.picLogo.Location = New System.Drawing.Point(16, 24)
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Size = New System.Drawing.Size(38, 42)
        Me.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picLogo.TabIndex = 0
        Me.picLogo.TabStop = False
        '
        'lblBrandName
        '
        Me.lblBrandName.AutoSize = True
        Me.lblBrandName.Font = New System.Drawing.Font("Segoe UI Semibold", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblBrandName.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
        Me.lblBrandName.Location = New System.Drawing.Point(66, 18)
        Me.lblBrandName.Name = "lblBrandName"
        Me.lblBrandName.Size = New System.Drawing.Size(134, 22)
        Me.lblBrandName.TabIndex = 1
        Me.lblBrandName.Text = "Heaven's Brew"
        '
        'lblBrandSub
        '
        Me.lblBrandSub.Font = New System.Drawing.Font("Georgia", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point)
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(75, 74, 75)
        Me.lblBrandSub.Location = New System.Drawing.Point(66, 42)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.Size = New System.Drawing.Size(150, 30)
        Me.lblBrandSub.TabIndex = 2
        Me.lblBrandSub.Text = "Thy Coffee Come," & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Thy Will Be Done."
        '
        'btnNavPOS
        '
        Me.btnNavPOS.BackColor = System.Drawing.Color.FromArgb(240, 240, 240)
        Me.btnNavPOS.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavPOS.FlatAppearance.BorderSize = 0
        Me.btnNavPOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavPOS.Font = New System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnNavPOS.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
        Me.btnNavPOS.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavPOS.Location = New System.Drawing.Point(14, 104)
        Me.btnNavPOS.Name = "btnNavPOS"
        Me.btnNavPOS.Padding = New System.Windows.Forms.Padding(14, 0, 10, 0)
        Me.btnNavPOS.Size = New System.Drawing.Size(204, 40)
        Me.btnNavPOS.TabIndex = 3
        Me.btnNavPOS.Text = "Point of Sale"
        Me.btnNavPOS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavPOS.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnNavPOS.UseVisualStyleBackColor = False
        '
        'btnNavProducts
        '
        Me.btnNavProducts.BackColor = System.Drawing.Color.White
        Me.btnNavProducts.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavProducts.FlatAppearance.BorderSize = 0
        Me.btnNavProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavProducts.Font = New System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnNavProducts.ForeColor = System.Drawing.Color.FromArgb(75, 74, 75)
        Me.btnNavProducts.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavProducts.Location = New System.Drawing.Point(14, 150)
        Me.btnNavProducts.Name = "btnNavProducts"
        Me.btnNavProducts.Padding = New System.Windows.Forms.Padding(14, 0, 10, 0)
        Me.btnNavProducts.Size = New System.Drawing.Size(204, 40)
        Me.btnNavProducts.TabIndex = 4
        Me.btnNavProducts.Text = "Products"
        Me.btnNavProducts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavProducts.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnNavProducts.UseVisualStyleBackColor = False
        '
        'btnNavTransactions
        '
        Me.btnNavTransactions.BackColor = System.Drawing.Color.White
        Me.btnNavTransactions.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavTransactions.FlatAppearance.BorderSize = 0
        Me.btnNavTransactions.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavTransactions.Font = New System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnNavTransactions.ForeColor = System.Drawing.Color.FromArgb(75, 74, 75)
        Me.btnNavTransactions.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavTransactions.Location = New System.Drawing.Point(14, 196)
        Me.btnNavTransactions.Name = "btnNavTransactions"
        Me.btnNavTransactions.Padding = New System.Windows.Forms.Padding(14, 0, 10, 0)
        Me.btnNavTransactions.Size = New System.Drawing.Size(204, 40)
        Me.btnNavTransactions.TabIndex = 5
        Me.btnNavTransactions.Text = "Transactions"
        Me.btnNavTransactions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavTransactions.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnNavTransactions.UseVisualStyleBackColor = False
        '
        'btnNavDashboard
        '
        Me.btnNavDashboard.BackColor = System.Drawing.Color.White
        Me.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavDashboard.FlatAppearance.BorderSize = 0
        Me.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavDashboard.Font = New System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnNavDashboard.ForeColor = System.Drawing.Color.FromArgb(75, 74, 75)
        Me.btnNavDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavDashboard.Location = New System.Drawing.Point(14, 242)
        Me.btnNavDashboard.Name = "btnNavDashboard"
        Me.btnNavDashboard.Padding = New System.Windows.Forms.Padding(14, 0, 10, 0)
        Me.btnNavDashboard.Size = New System.Drawing.Size(204, 40)
        Me.btnNavDashboard.TabIndex = 6
        Me.btnNavDashboard.Text = "Dashboard"
        Me.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavDashboard.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnNavDashboard.UseVisualStyleBackColor = False
        '
        'btnNavExit
        '
        Me.btnNavExit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnNavExit.BackColor = System.Drawing.Color.White
        Me.btnNavExit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavExit.FlatAppearance.BorderSize = 0
        Me.btnNavExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavExit.Font = New System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnNavExit.ForeColor = System.Drawing.Color.FromArgb(75, 74, 75)
        Me.btnNavExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavExit.Location = New System.Drawing.Point(14, 807)
        Me.btnNavExit.Name = "btnNavExit"
        Me.btnNavExit.Padding = New System.Windows.Forms.Padding(14, 0, 10, 0)
        Me.btnNavExit.Size = New System.Drawing.Size(204, 40)
        Me.btnNavExit.TabIndex = 7
        Me.btnNavExit.Text = "Exit"
        Me.btnNavExit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnNavExit.UseVisualStyleBackColor = False
        '
        'pnlActiveUnderline
        '
        Me.pnlActiveUnderline.BackColor = System.Drawing.Color.FromArgb(254, 46, 75)
        Me.pnlActiveUnderline.Location = New System.Drawing.Point(14, 112)
        Me.pnlActiveUnderline.Name = "pnlActiveUnderline"
        Me.pnlActiveUnderline.Size = New System.Drawing.Size(3, 24)
        Me.pnlActiveUnderline.TabIndex = 8
        Me.pnlActiveUnderline.Visible = False
        '
        'pnlContent
        '
        Me.pnlContent.BackColor = System.Drawing.Color.White
        Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlContent.Location = New System.Drawing.Point(232, 0)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Size = New System.Drawing.Size(1192, 861)
        Me.pnlContent.TabIndex = 1
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0F, 96.0F)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1424, 861)
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlNavBar)
        Me.KeyPreview = True
        Me.MinimumSize = New System.Drawing.Size(1100, 700)
        Me.Name = "MainForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Heaven's Brew — Point of Sale"
        Me.pnlNavBar.ResumeLayout(False)
        Me.pnlNavBar.PerformLayout()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlNavBar As System.Windows.Forms.Panel
    Friend WithEvents picLogo As System.Windows.Forms.PictureBox
    Friend WithEvents lblBrandName As System.Windows.Forms.Label
    Friend WithEvents lblBrandSub As System.Windows.Forms.Label
    Friend WithEvents btnNavPOS As System.Windows.Forms.Button
    Friend WithEvents btnNavProducts As System.Windows.Forms.Button
    Friend WithEvents btnNavTransactions As System.Windows.Forms.Button
    Friend WithEvents btnNavDashboard As System.Windows.Forms.Button
    Friend WithEvents btnNavExit As System.Windows.Forms.Button
    Friend WithEvents pnlActiveUnderline As System.Windows.Forms.Panel
    Friend WithEvents pnlContent As System.Windows.Forms.Panel
    Friend WithEvents toolTipNav As System.Windows.Forms.ToolTip
End Class
