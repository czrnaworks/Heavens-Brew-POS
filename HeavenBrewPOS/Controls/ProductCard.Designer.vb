Namespace Controls
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Public Class ProductCard
        Inherits System.Windows.Forms.UserControl

        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            Try
                If disposing Then
                    DisposeProductImage()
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
            Me.pnlImageFrame = New System.Windows.Forms.Panel()
            Me.lblStockBadge = New System.Windows.Forms.Label()
            Me.picProduct = New System.Windows.Forms.PictureBox()
            Me.lblProductName = New System.Windows.Forms.Label()
            Me.lblDescription = New System.Windows.Forms.Label()
            Me.lblPrice = New System.Windows.Forms.Label()
            Me.btnAdd = New System.Windows.Forms.Button()
            Me.pnlImageFrame.SuspendLayout()
            CType(Me.picProduct, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'pnlImageFrame
            '
            Me.pnlImageFrame.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pnlImageFrame.BackColor = System.Drawing.Color.FromArgb(245, 245, 245)
            Me.pnlImageFrame.Controls.Add(Me.lblStockBadge)
            Me.pnlImageFrame.Controls.Add(Me.picProduct)
            Me.pnlImageFrame.Location = New System.Drawing.Point(0, 0)
            Me.pnlImageFrame.Name = "pnlImageFrame"
            Me.pnlImageFrame.Padding = New System.Windows.Forms.Padding(10, 8, 10, 8)
            Me.pnlImageFrame.Size = New System.Drawing.Size(208, 146)
            Me.pnlImageFrame.TabIndex = 0
            '
            'picProduct
            '
            Me.picProduct.BackColor = System.Drawing.Color.FromArgb(245, 245, 245)
            Me.picProduct.Dock = System.Windows.Forms.DockStyle.Fill
            Me.picProduct.Location = New System.Drawing.Point(10, 8)
            Me.picProduct.Name = "picProduct"
            Me.picProduct.Size = New System.Drawing.Size(188, 130)
            Me.picProduct.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
            Me.picProduct.TabIndex = 0
            Me.picProduct.TabStop = False
            '
            'lblStockBadge
            '
            Me.lblStockBadge.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblStockBadge.AutoSize = True
            Me.lblStockBadge.BackColor = System.Drawing.Color.FromArgb(255, 242, 244)
            Me.lblStockBadge.Font = New System.Drawing.Font("Segoe UI Semibold", 7.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblStockBadge.ForeColor = System.Drawing.Color.FromArgb(254, 46, 75)
            Me.lblStockBadge.Location = New System.Drawing.Point(142, 8)
            Me.lblStockBadge.Name = "lblStockBadge"
            Me.lblStockBadge.Padding = New System.Windows.Forms.Padding(5, 2, 5, 2)
            Me.lblStockBadge.Size = New System.Drawing.Size(58, 17)
            Me.lblStockBadge.TabIndex = 1
            Me.lblStockBadge.Text = "4 left"
            Me.lblStockBadge.Visible = False
            '
            'lblProductName
            '
            Me.lblProductName.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblProductName.AutoEllipsis = True
            Me.lblProductName.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblProductName.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblProductName.Location = New System.Drawing.Point(2, 154)
            Me.lblProductName.Name = "lblProductName"
            Me.lblProductName.Size = New System.Drawing.Size(204, 36)
            Me.lblProductName.TabIndex = 1
            Me.lblProductName.Text = "Amerikanong Puyat"
            '
            'lblDescription
            '
            Me.lblDescription.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblDescription.AutoEllipsis = True
            Me.lblDescription.Font = New System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblDescription.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblDescription.Location = New System.Drawing.Point(2, 190)
            Me.lblDescription.Name = "lblDescription"
            Me.lblDescription.Size = New System.Drawing.Size(204, 18)
            Me.lblDescription.TabIndex = 2
            Me.lblDescription.Text = "Americano"
            '
            'lblPrice
            '
            Me.lblPrice.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblPrice.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblPrice.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblPrice.Location = New System.Drawing.Point(2, 212)
            Me.lblPrice.Name = "lblPrice"
            Me.lblPrice.Size = New System.Drawing.Size(166, 30)
            Me.lblPrice.TabIndex = 3
            Me.lblPrice.Text = "₱95.00"
            Me.lblPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'btnAdd
            '
            Me.btnAdd.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnAdd.BackColor = System.Drawing.Color.White
            Me.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnAdd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 232, 232)
            Me.btnAdd.FlatAppearance.BorderSize = 1
            Me.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.btnAdd.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.btnAdd.Location = New System.Drawing.Point(176, 212)
            Me.btnAdd.Name = "btnAdd"
            Me.btnAdd.Size = New System.Drawing.Size(30, 30)
            Me.btnAdd.TabIndex = 4
            Me.btnAdd.Text = "+"
            Me.btnAdd.UseVisualStyleBackColor = False
            '
            'ProductCard
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0F, 96.0F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.Controls.Add(Me.btnAdd)
            Me.Controls.Add(Me.lblPrice)
            Me.Controls.Add(Me.lblDescription)
            Me.Controls.Add(Me.lblProductName)
            Me.Controls.Add(Me.pnlImageFrame)
            Me.Margin = New System.Windows.Forms.Padding(0, 0, 16, 20)
            Me.Name = "ProductCard"
            Me.Size = New System.Drawing.Size(208, 246)
            Me.pnlImageFrame.ResumeLayout(False)
            Me.pnlImageFrame.PerformLayout()
            CType(Me.picProduct, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
        End Sub

        Friend WithEvents pnlImageFrame As System.Windows.Forms.Panel
        Friend WithEvents picProduct As System.Windows.Forms.PictureBox
        Friend WithEvents lblStockBadge As System.Windows.Forms.Label
        Friend WithEvents lblProductName As System.Windows.Forms.Label
        Friend WithEvents lblDescription As System.Windows.Forms.Label
        Friend WithEvents lblPrice As System.Windows.Forms.Label
        Friend WithEvents btnAdd As System.Windows.Forms.Button
    End Class
End Namespace
