Namespace Controls
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Public Class SummaryCard
        Inherits System.Windows.Forms.UserControl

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
            Me.lblTitle = New System.Windows.Forms.Label()
            Me.lblValue = New System.Windows.Forms.Label()
            Me.lblSubtitle = New System.Windows.Forms.Label()
            Me.SuspendLayout()
            '
            'lblTitle
            '
            Me.lblTitle.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 9.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblTitle.Location = New System.Drawing.Point(20, 16)
            Me.lblTitle.Name = "lblTitle"
            Me.lblTitle.Size = New System.Drawing.Size(224, 20)
            Me.lblTitle.TabIndex = 0
            Me.lblTitle.Text = "Today's Sales"
            '
            'lblValue
            '
            Me.lblValue.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblValue.AutoEllipsis = True
            Me.lblValue.Font = New System.Drawing.Font("Segoe UI Semibold", 20.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblValue.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblValue.Location = New System.Drawing.Point(18, 38)
            Me.lblValue.Name = "lblValue"
            Me.lblValue.Size = New System.Drawing.Size(226, 42)
            Me.lblValue.TabIndex = 1
            Me.lblValue.Text = "₱0.00"
            '
            'lblSubtitle
            '
            Me.lblSubtitle.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblSubtitle.AutoEllipsis = True
            Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblSubtitle.Location = New System.Drawing.Point(20, 84)
            Me.lblSubtitle.Name = "lblSubtitle"
            Me.lblSubtitle.Size = New System.Drawing.Size(224, 18)
            Me.lblSubtitle.TabIndex = 2
            Me.lblSubtitle.Text = "Completed sales today"
            '
            'SummaryCard
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0F, 96.0F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.Controls.Add(Me.lblSubtitle)
            Me.Controls.Add(Me.lblValue)
            Me.Controls.Add(Me.lblTitle)
            Me.Name = "SummaryCard"
            Me.Size = New System.Drawing.Size(260, 114)
            Me.ResumeLayout(False)
        End Sub

        Friend WithEvents lblTitle As System.Windows.Forms.Label
        Friend WithEvents lblValue As System.Windows.Forms.Label
        Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    End Class
End Namespace
