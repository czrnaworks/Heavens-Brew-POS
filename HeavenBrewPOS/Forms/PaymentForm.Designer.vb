Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Public Class PaymentForm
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
            Me.lblTitle = New System.Windows.Forms.Label()
            Me.lblOrderMeta = New System.Windows.Forms.Label()
            Me.pnlAmountDue = New System.Windows.Forms.Panel()
            Me.lblDueCaption = New System.Windows.Forms.Label()
            Me.lblTotalDue = New System.Windows.Forms.Label()
            Me.lblPaymentMethod = New System.Windows.Forms.Label()
            Me.lblCashCaption = New System.Windows.Forms.Label()
            Me.pnlCashFrame = New System.Windows.Forms.Panel()
            Me.txtCashReceived = New System.Windows.Forms.TextBox()
            Me.flpQuickCash = New System.Windows.Forms.FlowLayoutPanel()
            Me.btnQuickExact = New System.Windows.Forms.Button()
            Me.btnQuick100 = New System.Windows.Forms.Button()
            Me.btnQuick200 = New System.Windows.Forms.Button()
            Me.btnQuick500 = New System.Windows.Forms.Button()
            Me.btnQuick1000 = New System.Windows.Forms.Button()
            Me.pnlChange = New System.Windows.Forms.Panel()
            Me.lblChangeCaption = New System.Windows.Forms.Label()
            Me.lblChangeValue = New System.Windows.Forms.Label()
            Me.lblValidationError = New System.Windows.Forms.Label()
            Me.btnCancel = New System.Windows.Forms.Button()
            Me.btnCompletePayment = New System.Windows.Forms.Button()
            Me.pnlAmountDue.SuspendLayout()
            Me.pnlCashFrame.SuspendLayout()
            Me.flpQuickCash.SuspendLayout()
            Me.pnlChange.SuspendLayout()
            Me.SuspendLayout()
            '
            'lblTitle
            '
            Me.lblTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblTitle.Location = New System.Drawing.Point(24, 20)
            Me.lblTitle.Name = "lblTitle"
            Me.lblTitle.Size = New System.Drawing.Size(260, 28)
            Me.lblTitle.TabIndex = 0
            Me.lblTitle.Text = "Cash Payment"
            '
            'lblOrderMeta
            '
            Me.lblOrderMeta.Font = New System.Drawing.Font("Segoe UI", 9.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblOrderMeta.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblOrderMeta.Location = New System.Drawing.Point(24, 50)
            Me.lblOrderMeta.Name = "lblOrderMeta"
            Me.lblOrderMeta.Size = New System.Drawing.Size(404, 18)
            Me.lblOrderMeta.TabIndex = 1
            Me.lblOrderMeta.Text = "Dine-in  ·  0 items"
            '
            'pnlAmountDue
            '
            Me.pnlAmountDue.BackColor = System.Drawing.Color.FromArgb(247, 247, 247)
            Me.pnlAmountDue.Controls.Add(Me.lblPaymentMethod)
            Me.pnlAmountDue.Controls.Add(Me.lblTotalDue)
            Me.pnlAmountDue.Controls.Add(Me.lblDueCaption)
            Me.pnlAmountDue.Location = New System.Drawing.Point(24, 80)
            Me.pnlAmountDue.Name = "pnlAmountDue"
            Me.pnlAmountDue.Size = New System.Drawing.Size(404, 88)
            Me.pnlAmountDue.TabIndex = 2
            '
            'lblDueCaption
            '
            Me.lblDueCaption.Font = New System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblDueCaption.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblDueCaption.Location = New System.Drawing.Point(16, 14)
            Me.lblDueCaption.Name = "lblDueCaption"
            Me.lblDueCaption.Size = New System.Drawing.Size(180, 16)
            Me.lblDueCaption.TabIndex = 0
            Me.lblDueCaption.Text = "Total Amount Due"
            '
            'lblTotalDue
            '
            Me.lblTotalDue.Font = New System.Drawing.Font("Segoe UI", 22.0F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.lblTotalDue.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblTotalDue.Location = New System.Drawing.Point(14, 34)
            Me.lblTotalDue.Name = "lblTotalDue"
            Me.lblTotalDue.Size = New System.Drawing.Size(260, 42)
            Me.lblTotalDue.TabIndex = 1
            Me.lblTotalDue.Text = "₱0.00"
            '
            'lblPaymentMethod
            '
            Me.lblPaymentMethod.Font = New System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblPaymentMethod.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblPaymentMethod.Location = New System.Drawing.Point(272, 14)
            Me.lblPaymentMethod.Name = "lblPaymentMethod"
            Me.lblPaymentMethod.Size = New System.Drawing.Size(116, 18)
            Me.lblPaymentMethod.TabIndex = 2
            Me.lblPaymentMethod.Text = "Cash only"
            Me.lblPaymentMethod.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'lblCashCaption
            '
            Me.lblCashCaption.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblCashCaption.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblCashCaption.Location = New System.Drawing.Point(24, 184)
            Me.lblCashCaption.Name = "lblCashCaption"
            Me.lblCashCaption.Size = New System.Drawing.Size(200, 18)
            Me.lblCashCaption.TabIndex = 3
            Me.lblCashCaption.Text = "Cash Received (PHP)"
            '
            'pnlCashFrame
            '
            Me.pnlCashFrame.BackColor = System.Drawing.Color.White
            Me.pnlCashFrame.Controls.Add(Me.txtCashReceived)
            Me.pnlCashFrame.Location = New System.Drawing.Point(24, 208)
            Me.pnlCashFrame.Name = "pnlCashFrame"
            Me.pnlCashFrame.Padding = New System.Windows.Forms.Padding(12, 8, 12, 6)
            Me.pnlCashFrame.Size = New System.Drawing.Size(404, 42)
            Me.pnlCashFrame.TabIndex = 4
            '
            'txtCashReceived
            '
            Me.txtCashReceived.BackColor = System.Drawing.Color.White
            Me.txtCashReceived.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtCashReceived.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtCashReceived.Font = New System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.txtCashReceived.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.txtCashReceived.Location = New System.Drawing.Point(12, 8)
            Me.txtCashReceived.Name = "txtCashReceived"
            Me.txtCashReceived.Size = New System.Drawing.Size(380, 24)
            Me.txtCashReceived.TabIndex = 0
            '
            'flpQuickCash
            '
            Me.flpQuickCash.Controls.Add(Me.btnQuickExact)
            Me.flpQuickCash.Controls.Add(Me.btnQuick100)
            Me.flpQuickCash.Controls.Add(Me.btnQuick200)
            Me.flpQuickCash.Controls.Add(Me.btnQuick500)
            Me.flpQuickCash.Controls.Add(Me.btnQuick1000)
            Me.flpQuickCash.Location = New System.Drawing.Point(24, 260)
            Me.flpQuickCash.Name = "flpQuickCash"
            Me.flpQuickCash.Size = New System.Drawing.Size(412, 36)
            Me.flpQuickCash.TabIndex = 5
            '
            'btnQuickExact
            '
            Me.btnQuickExact.Location = New System.Drawing.Point(0, 0)
            Me.btnQuickExact.Margin = New System.Windows.Forms.Padding(0, 0, 6, 0)
            Me.btnQuickExact.Name = "btnQuickExact"
            Me.btnQuickExact.Size = New System.Drawing.Size(76, 32)
            Me.btnQuickExact.TabIndex = 0
            Me.btnQuickExact.Text = "Exact"
            '
            'btnQuick100
            '
            Me.btnQuick100.Location = New System.Drawing.Point(82, 0)
            Me.btnQuick100.Margin = New System.Windows.Forms.Padding(0, 0, 6, 0)
            Me.btnQuick100.Name = "btnQuick100"
            Me.btnQuick100.Size = New System.Drawing.Size(74, 32)
            Me.btnQuick100.TabIndex = 1
            Me.btnQuick100.Text = "₱100"
            '
            'btnQuick200
            '
            Me.btnQuick200.Location = New System.Drawing.Point(162, 0)
            Me.btnQuick200.Margin = New System.Windows.Forms.Padding(0, 0, 6, 0)
            Me.btnQuick200.Name = "btnQuick200"
            Me.btnQuick200.Size = New System.Drawing.Size(74, 32)
            Me.btnQuick200.TabIndex = 2
            Me.btnQuick200.Text = "₱200"
            '
            'btnQuick500
            '
            Me.btnQuick500.Location = New System.Drawing.Point(242, 0)
            Me.btnQuick500.Margin = New System.Windows.Forms.Padding(0, 0, 6, 0)
            Me.btnQuick500.Name = "btnQuick500"
            Me.btnQuick500.Size = New System.Drawing.Size(74, 32)
            Me.btnQuick500.TabIndex = 3
            Me.btnQuick500.Text = "₱500"
            '
            'btnQuick1000
            '
            Me.btnQuick1000.Location = New System.Drawing.Point(322, 0)
            Me.btnQuick1000.Margin = New System.Windows.Forms.Padding(0)
            Me.btnQuick1000.Name = "btnQuick1000"
            Me.btnQuick1000.Size = New System.Drawing.Size(82, 32)
            Me.btnQuick1000.TabIndex = 4
            Me.btnQuick1000.Text = "₱1,000"
            '
            'pnlChange
            '
            Me.pnlChange.BackColor = System.Drawing.Color.White
            Me.pnlChange.Controls.Add(Me.lblChangeValue)
            Me.pnlChange.Controls.Add(Me.lblChangeCaption)
            Me.pnlChange.Location = New System.Drawing.Point(24, 312)
            Me.pnlChange.Name = "pnlChange"
            Me.pnlChange.Size = New System.Drawing.Size(404, 58)
            Me.pnlChange.TabIndex = 6
            '
            'lblChangeCaption
            '
            Me.lblChangeCaption.Font = New System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblChangeCaption.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblChangeCaption.Location = New System.Drawing.Point(4, 17)
            Me.lblChangeCaption.Name = "lblChangeCaption"
            Me.lblChangeCaption.Size = New System.Drawing.Size(120, 24)
            Me.lblChangeCaption.TabIndex = 0
            Me.lblChangeCaption.Text = "Change"
            '
            'lblChangeValue
            '
            Me.lblChangeValue.Font = New System.Drawing.Font("Segoe UI", 16.0F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.lblChangeValue.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblChangeValue.Location = New System.Drawing.Point(140, 12)
            Me.lblChangeValue.Name = "lblChangeValue"
            Me.lblChangeValue.Size = New System.Drawing.Size(260, 34)
            Me.lblChangeValue.TabIndex = 1
            Me.lblChangeValue.Text = "₱0.00"
            Me.lblChangeValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'lblValidationError
            '
            Me.lblValidationError.BackColor = System.Drawing.Color.FromArgb(255, 242, 244)
            Me.lblValidationError.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblValidationError.ForeColor = System.Drawing.Color.FromArgb(254, 46, 75)
            Me.lblValidationError.Location = New System.Drawing.Point(24, 382)
            Me.lblValidationError.Name = "lblValidationError"
            Me.lblValidationError.Padding = New System.Windows.Forms.Padding(10, 6, 10, 6)
            Me.lblValidationError.Size = New System.Drawing.Size(404, 42)
            Me.lblValidationError.TabIndex = 7
            Me.lblValidationError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblValidationError.Visible = False
            '
            'btnCancel
            '
            Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.btnCancel.Location = New System.Drawing.Point(24, 440)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(124, 42)
            Me.btnCancel.TabIndex = 8
            Me.btnCancel.Text = "Cancel"
            '
            'btnCompletePayment
            '
            Me.btnCompletePayment.Location = New System.Drawing.Point(158, 440)
            Me.btnCompletePayment.Name = "btnCompletePayment"
            Me.btnCompletePayment.Size = New System.Drawing.Size(270, 42)
            Me.btnCompletePayment.TabIndex = 9
            Me.btnCompletePayment.Text = "Complete Payment"
            '
            'PaymentForm
            '
            Me.AcceptButton = Me.btnCompletePayment
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0F, 96.0F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.CancelButton = Me.btnCancel
            Me.ClientSize = New System.Drawing.Size(452, 506)
            Me.Controls.Add(Me.btnCompletePayment)
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.lblValidationError)
            Me.Controls.Add(Me.pnlChange)
            Me.Controls.Add(Me.flpQuickCash)
            Me.Controls.Add(Me.pnlCashFrame)
            Me.Controls.Add(Me.lblCashCaption)
            Me.Controls.Add(Me.pnlAmountDue)
            Me.Controls.Add(Me.lblOrderMeta)
            Me.Controls.Add(Me.lblTitle)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "PaymentForm"
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Heaven's Brew — Payment"
            Me.pnlAmountDue.ResumeLayout(False)
            Me.pnlCashFrame.ResumeLayout(False)
            Me.pnlCashFrame.PerformLayout()
            Me.flpQuickCash.ResumeLayout(False)
            Me.pnlChange.ResumeLayout(False)
            Me.ResumeLayout(False)
        End Sub

        Friend WithEvents lblTitle As System.Windows.Forms.Label
        Friend WithEvents lblOrderMeta As System.Windows.Forms.Label
        Friend WithEvents pnlAmountDue As System.Windows.Forms.Panel
        Friend WithEvents lblDueCaption As System.Windows.Forms.Label
        Friend WithEvents lblTotalDue As System.Windows.Forms.Label
        Friend WithEvents lblPaymentMethod As System.Windows.Forms.Label
        Friend WithEvents lblCashCaption As System.Windows.Forms.Label
        Friend WithEvents pnlCashFrame As System.Windows.Forms.Panel
        Friend WithEvents txtCashReceived As System.Windows.Forms.TextBox
        Friend WithEvents flpQuickCash As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents btnQuickExact As System.Windows.Forms.Button
        Friend WithEvents btnQuick100 As System.Windows.Forms.Button
        Friend WithEvents btnQuick200 As System.Windows.Forms.Button
        Friend WithEvents btnQuick500 As System.Windows.Forms.Button
        Friend WithEvents btnQuick1000 As System.Windows.Forms.Button
        Friend WithEvents pnlChange As System.Windows.Forms.Panel
        Friend WithEvents lblChangeCaption As System.Windows.Forms.Label
        Friend WithEvents lblChangeValue As System.Windows.Forms.Label
        Friend WithEvents lblValidationError As System.Windows.Forms.Label
        Friend WithEvents btnCancel As System.Windows.Forms.Button
        Friend WithEvents btnCompletePayment As System.Windows.Forms.Button
    End Class
End Namespace
