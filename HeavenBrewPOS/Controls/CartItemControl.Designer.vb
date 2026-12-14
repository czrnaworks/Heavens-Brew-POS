Namespace Controls
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Public Class CartItemControl
        Inherits System.Windows.Forms.UserControl

        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            Try
                If disposing Then
                    DisposeThumbnail()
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
            Me.pnlThumb = New System.Windows.Forms.Panel()
            Me.picThumb = New System.Windows.Forms.PictureBox()
            Me.lblName = New System.Windows.Forms.Label()
            Me.lblUnitPrice = New System.Windows.Forms.Label()
            Me.lblLineTotal = New System.Windows.Forms.Label()
            Me.pnlStepper = New System.Windows.Forms.Panel()
            Me.tlpStepper = New System.Windows.Forms.TableLayoutPanel()
            Me.btnDecrease = New System.Windows.Forms.Button()
            Me.lblQuantity = New System.Windows.Forms.Label()
            Me.btnIncrease = New System.Windows.Forms.Button()
            Me.btnRemove = New System.Windows.Forms.Button()
            Me.pnlThumb.SuspendLayout()
            CType(Me.picThumb, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.pnlStepper.SuspendLayout()
            Me.tlpStepper.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlThumb
            '
            Me.pnlThumb.BackColor = System.Drawing.Color.FromArgb(245, 245, 245)
            Me.pnlThumb.Controls.Add(Me.picThumb)
            Me.pnlThumb.Location = New System.Drawing.Point(4, 12)
            Me.pnlThumb.Name = "pnlThumb"
            Me.pnlThumb.Padding = New System.Windows.Forms.Padding(2)
            Me.pnlThumb.Size = New System.Drawing.Size(44, 44)
            Me.pnlThumb.TabIndex = 0
            '
            'picThumb
            '
            Me.picThumb.BackColor = System.Drawing.Color.FromArgb(245, 245, 245)
            Me.picThumb.Dock = System.Windows.Forms.DockStyle.Fill
            Me.picThumb.Location = New System.Drawing.Point(2, 2)
            Me.picThumb.Name = "picThumb"
            Me.picThumb.Size = New System.Drawing.Size(40, 40)
            Me.picThumb.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
            Me.picThumb.TabIndex = 0
            Me.picThumb.TabStop = False
            '
            'lblName
            '
            Me.lblName.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblName.AutoEllipsis = True
            Me.lblName.Font = New System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblName.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblName.Location = New System.Drawing.Point(58, 10)
            Me.lblName.Name = "lblName"
            Me.lblName.Size = New System.Drawing.Size(218, 19)
            Me.lblName.TabIndex = 1
            Me.lblName.Text = "Amerikanong Puyat"
            '
            'lblUnitPrice
            '
            Me.lblUnitPrice.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblUnitPrice.Font = New System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblUnitPrice.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblUnitPrice.Location = New System.Drawing.Point(58, 30)
            Me.lblUnitPrice.Name = "lblUnitPrice"
            Me.lblUnitPrice.Size = New System.Drawing.Size(140, 16)
            Me.lblUnitPrice.TabIndex = 2
            Me.lblUnitPrice.Text = "₱95.00"
            '
            'lblLineTotal
            '
            Me.lblLineTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblLineTotal.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblLineTotal.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblLineTotal.Location = New System.Drawing.Point(278, 10)
            Me.lblLineTotal.Name = "lblLineTotal"
            Me.lblLineTotal.Size = New System.Drawing.Size(84, 19)
            Me.lblLineTotal.TabIndex = 3
            Me.lblLineTotal.Text = "₱190.00"
            Me.lblLineTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'btnRemove
            '
            Me.btnRemove.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnRemove.BackColor = System.Drawing.Color.FromArgb(250, 250, 250)
            Me.btnRemove.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnRemove.FlatAppearance.BorderSize = 0
            Me.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnRemove.Font = New System.Drawing.Font("Segoe UI", 10.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.btnRemove.ForeColor = System.Drawing.Color.FromArgb(130, 128, 130)
            Me.btnRemove.Location = New System.Drawing.Point(366, 7)
            Me.btnRemove.Name = "btnRemove"
            Me.btnRemove.Size = New System.Drawing.Size(24, 24)
            Me.btnRemove.TabIndex = 4
            Me.btnRemove.Text = "×"
            Me.btnRemove.UseVisualStyleBackColor = False
            '
            'pnlStepper
            '
            Me.pnlStepper.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pnlStepper.BackColor = System.Drawing.Color.FromArgb(250, 250, 250)
            Me.pnlStepper.Controls.Add(Me.tlpStepper)
            Me.pnlStepper.Location = New System.Drawing.Point(296, 32)
            Me.pnlStepper.Name = "pnlStepper"
            Me.pnlStepper.Padding = New System.Windows.Forms.Padding(2, 1, 2, 1)
            Me.pnlStepper.Size = New System.Drawing.Size(94, 28)
            Me.pnlStepper.TabIndex = 5
            '
            'tlpStepper
            '
            Me.tlpStepper.BackColor = System.Drawing.Color.White
            Me.tlpStepper.ColumnCount = 3
            Me.tlpStepper.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F))
            Me.tlpStepper.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F))
            Me.tlpStepper.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F))
            Me.tlpStepper.Controls.Add(Me.btnDecrease, 0, 0)
            Me.tlpStepper.Controls.Add(Me.lblQuantity, 1, 0)
            Me.tlpStepper.Controls.Add(Me.btnIncrease, 2, 0)
            Me.tlpStepper.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tlpStepper.Location = New System.Drawing.Point(2, 1)
            Me.tlpStepper.Margin = New System.Windows.Forms.Padding(0)
            Me.tlpStepper.Name = "tlpStepper"
            Me.tlpStepper.Padding = New System.Windows.Forms.Padding(0)
            Me.tlpStepper.RowCount = 1
            Me.tlpStepper.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0F))
            Me.tlpStepper.Size = New System.Drawing.Size(90, 26)
            Me.tlpStepper.TabIndex = 0
            '
            'btnDecrease
            '
            Me.btnDecrease.BackColor = System.Drawing.Color.White
            Me.btnDecrease.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnDecrease.Dock = System.Windows.Forms.DockStyle.Fill
            Me.btnDecrease.FlatAppearance.BorderSize = 0
            Me.btnDecrease.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnDecrease.Font = New System.Drawing.Font("Segoe UI", 9.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.btnDecrease.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.btnDecrease.Location = New System.Drawing.Point(0, 0)
            Me.btnDecrease.Margin = New System.Windows.Forms.Padding(0)
            Me.btnDecrease.Name = "btnDecrease"
            Me.btnDecrease.Padding = New System.Windows.Forms.Padding(0)
            Me.btnDecrease.Size = New System.Drawing.Size(27, 26)
            Me.btnDecrease.TabIndex = 0
            Me.btnDecrease.Text = "−"
            Me.btnDecrease.UseVisualStyleBackColor = False
            '
            'lblQuantity
            '
            Me.lblQuantity.BackColor = System.Drawing.Color.White
            Me.lblQuantity.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblQuantity.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblQuantity.Location = New System.Drawing.Point(27, 0)
            Me.lblQuantity.Margin = New System.Windows.Forms.Padding(0)
            Me.lblQuantity.Name = "lblQuantity"
            Me.lblQuantity.Padding = New System.Windows.Forms.Padding(0)
            Me.lblQuantity.Size = New System.Drawing.Size(28, 26)
            Me.lblQuantity.TabIndex = 1
            Me.lblQuantity.Text = "2"
            Me.lblQuantity.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            '
            'btnIncrease
            '
            Me.btnIncrease.BackColor = System.Drawing.Color.White
            Me.btnIncrease.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnIncrease.Dock = System.Windows.Forms.DockStyle.Fill
            Me.btnIncrease.FlatAppearance.BorderSize = 0
            Me.btnIncrease.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnIncrease.Font = New System.Drawing.Font("Segoe UI", 9.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.btnIncrease.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.btnIncrease.Location = New System.Drawing.Point(55, 0)
            Me.btnIncrease.Margin = New System.Windows.Forms.Padding(0)
            Me.btnIncrease.Name = "btnIncrease"
            Me.btnIncrease.Padding = New System.Windows.Forms.Padding(0)
            Me.btnIncrease.Size = New System.Drawing.Size(27, 26)
            Me.btnIncrease.TabIndex = 2
            Me.btnIncrease.Text = "+"
            Me.btnIncrease.UseVisualStyleBackColor = False
            '
            'CartItemControl
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0F, 96.0F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.FromArgb(250, 250, 250)
            Me.Controls.Add(Me.pnlStepper)
            Me.Controls.Add(Me.btnRemove)
            Me.Controls.Add(Me.lblLineTotal)
            Me.Controls.Add(Me.lblUnitPrice)
            Me.Controls.Add(Me.lblName)
            Me.Controls.Add(Me.pnlThumb)
            Me.Margin = New System.Windows.Forms.Padding(0)
            Me.Name = "CartItemControl"
            Me.Size = New System.Drawing.Size(394, 68)
            Me.pnlThumb.ResumeLayout(False)
            CType(Me.picThumb, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tlpStepper.ResumeLayout(False)
            Me.pnlStepper.ResumeLayout(False)
            Me.ResumeLayout(False)
        End Sub

        Friend WithEvents pnlThumb As System.Windows.Forms.Panel
        Friend WithEvents picThumb As System.Windows.Forms.PictureBox
        Friend WithEvents lblName As System.Windows.Forms.Label
        Friend WithEvents lblUnitPrice As System.Windows.Forms.Label
        Friend WithEvents lblLineTotal As System.Windows.Forms.Label
        Friend WithEvents btnRemove As System.Windows.Forms.Button
        Friend WithEvents pnlStepper As System.Windows.Forms.Panel
        Friend WithEvents tlpStepper As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents btnDecrease As System.Windows.Forms.Button
        Friend WithEvents lblQuantity As System.Windows.Forms.Label
        Friend WithEvents btnIncrease As System.Windows.Forms.Button
    End Class
End Namespace
