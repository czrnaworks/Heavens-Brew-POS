Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Public Class ReceiptForm
        Inherits System.Windows.Forms.Form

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

        Private components As System.ComponentModel.IContainer

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Me.pnlHeader = New System.Windows.Forms.Panel()
            Me.lblTitle = New System.Windows.Forms.Label()
            Me.lblSubtitle = New System.Windows.Forms.Label()
            Me.pnlPaperHost = New System.Windows.Forms.Panel()
            Me.pnlPaper = New System.Windows.Forms.Panel()
            Me.txtReceipt = New System.Windows.Forms.TextBox()
            Me.pnlFooter = New System.Windows.Forms.Panel()
            Me.btnPrint = New System.Windows.Forms.Button()
            Me.btnSaveText = New System.Windows.Forms.Button()
            Me.btnClose = New System.Windows.Forms.Button()
            Me.pnlHeader.SuspendLayout()
            Me.pnlPaperHost.SuspendLayout()
            Me.pnlPaper.SuspendLayout()
            Me.pnlFooter.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlHeader
            '
            Me.pnlHeader.BackColor = System.Drawing.Color.White
            Me.pnlHeader.Controls.Add(Me.lblSubtitle)
            Me.pnlHeader.Controls.Add(Me.lblTitle)
            Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
            Me.pnlHeader.Name = "pnlHeader"
            Me.pnlHeader.Size = New System.Drawing.Size(480, 68)
            Me.pnlHeader.TabIndex = 0
            '
            'lblTitle
            '
            Me.lblTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 14.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblTitle.Location = New System.Drawing.Point(20, 12)
            Me.lblTitle.Name = "lblTitle"
            Me.lblTitle.Size = New System.Drawing.Size(320, 26)
            Me.lblTitle.TabIndex = 0
            Me.lblTitle.Text = "Receipt Preview"
            '
            'lblSubtitle
            '
            Me.lblSubtitle.Font = New System.Drawing.Font("Georgia", 8.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point)
            Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(75, 74, 75)
            Me.lblSubtitle.Location = New System.Drawing.Point(20, 40)
            Me.lblSubtitle.Name = "lblSubtitle"
            Me.lblSubtitle.Size = New System.Drawing.Size(440, 18)
            Me.lblSubtitle.TabIndex = 1
            Me.lblSubtitle.Text = "Thy Coffee Come, Thy Will Be Done."
            '
            'pnlPaperHost
            '
            Me.pnlPaperHost.BackColor = System.Drawing.Color.FromArgb(250, 250, 250)
            Me.pnlPaperHost.Controls.Add(Me.pnlPaper)
            Me.pnlPaperHost.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlPaperHost.Location = New System.Drawing.Point(0, 68)
            Me.pnlPaperHost.Name = "pnlPaperHost"
            Me.pnlPaperHost.Padding = New System.Windows.Forms.Padding(24, 16, 24, 16)
            Me.pnlPaperHost.Size = New System.Drawing.Size(480, 520)
            Me.pnlPaperHost.TabIndex = 1
            '
            'pnlPaper
            '
            Me.pnlPaper.BackColor = System.Drawing.Color.White
            Me.pnlPaper.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.pnlPaper.Controls.Add(Me.txtReceipt)
            Me.pnlPaper.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlPaper.Location = New System.Drawing.Point(24, 16)
            Me.pnlPaper.Name = "pnlPaper"
            Me.pnlPaper.Padding = New System.Windows.Forms.Padding(16)
            Me.pnlPaper.Size = New System.Drawing.Size(432, 488)
            Me.pnlPaper.TabIndex = 0
            '
            'txtReceipt
            '
            Me.txtReceipt.BackColor = System.Drawing.Color.White
            Me.txtReceipt.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtReceipt.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtReceipt.Font = New System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.txtReceipt.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.txtReceipt.Location = New System.Drawing.Point(16, 16)
            Me.txtReceipt.Multiline = True
            Me.txtReceipt.Name = "txtReceipt"
            Me.txtReceipt.ReadOnly = True
            Me.txtReceipt.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.txtReceipt.Size = New System.Drawing.Size(398, 454)
            Me.txtReceipt.TabIndex = 0
            Me.txtReceipt.TabStop = False
            Me.txtReceipt.WordWrap = False
            '
            'pnlFooter
            '
            Me.pnlFooter.BackColor = System.Drawing.Color.White
            Me.pnlFooter.Controls.Add(Me.btnClose)
            Me.pnlFooter.Controls.Add(Me.btnSaveText)
            Me.pnlFooter.Controls.Add(Me.btnPrint)
            Me.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlFooter.Location = New System.Drawing.Point(0, 588)
            Me.pnlFooter.Name = "pnlFooter"
            Me.pnlFooter.Size = New System.Drawing.Size(480, 68)
            Me.pnlFooter.TabIndex = 2
            '
            'btnPrint
            '
            Me.btnPrint.Location = New System.Drawing.Point(24, 14)
            Me.btnPrint.Name = "btnPrint"
            Me.btnPrint.Size = New System.Drawing.Size(140, 40)
            Me.btnPrint.TabIndex = 0
            Me.btnPrint.Text = "Print Receipt"
            '
            'btnSaveText
            '
            Me.btnSaveText.Location = New System.Drawing.Point(176, 14)
            Me.btnSaveText.Name = "btnSaveText"
            Me.btnSaveText.Size = New System.Drawing.Size(144, 40)
            Me.btnSaveText.TabIndex = 1
            Me.btnSaveText.Text = "Save as Text"
            '
            'btnClose
            '
            Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.OK
            Me.btnClose.Location = New System.Drawing.Point(336, 14)
            Me.btnClose.Name = "btnClose"
            Me.btnClose.Size = New System.Drawing.Size(120, 40)
            Me.btnClose.TabIndex = 2
            Me.btnClose.Text = "Close"
            '
            'ReceiptForm
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0F, 96.0F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.FromArgb(245, 245, 245)
            Me.CancelButton = Me.btnClose
            Me.ClientSize = New System.Drawing.Size(480, 656)
            Me.Controls.Add(Me.pnlPaperHost)
            Me.Controls.Add(Me.pnlFooter)
            Me.Controls.Add(Me.pnlHeader)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "ReceiptForm"
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Heaven's Brew — Receipt"
            Me.pnlHeader.ResumeLayout(False)
            Me.pnlPaperHost.ResumeLayout(False)
            Me.pnlPaper.ResumeLayout(False)
            Me.pnlPaper.PerformLayout()
            Me.pnlFooter.ResumeLayout(False)
            Me.ResumeLayout(False)
        End Sub

        Friend WithEvents pnlHeader As System.Windows.Forms.Panel
        Friend WithEvents lblTitle As System.Windows.Forms.Label
        Friend WithEvents lblSubtitle As System.Windows.Forms.Label
        Friend WithEvents pnlPaperHost As System.Windows.Forms.Panel
        Friend WithEvents pnlPaper As System.Windows.Forms.Panel
        Friend WithEvents txtReceipt As System.Windows.Forms.TextBox
        Friend WithEvents pnlFooter As System.Windows.Forms.Panel
        Friend WithEvents btnPrint As System.Windows.Forms.Button
        Friend WithEvents btnSaveText As System.Windows.Forms.Button
        Friend WithEvents btnClose As System.Windows.Forms.Button
    End Class
End Namespace
