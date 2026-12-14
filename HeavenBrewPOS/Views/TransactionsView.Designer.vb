Namespace Views
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Public Class TransactionsView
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
            Me.pnlTopBar = New System.Windows.Forms.Panel()
            Me.lblTitle = New System.Windows.Forms.Label()
            Me.lblSearchCaption = New System.Windows.Forms.Label()
            Me.txtSearchId = New System.Windows.Forms.TextBox()
            Me.chkFilterDate = New System.Windows.Forms.CheckBox()
            Me.dtpFilterDate = New System.Windows.Forms.DateTimePicker()
            Me.btnClearFilters = New System.Windows.Forms.Button()
            Me.btnViewReceipt = New System.Windows.Forms.Button()
            Me.btnSaveReceipt = New System.Windows.Forms.Button()
            Me.pnlGridContainer = New System.Windows.Forms.Panel()
            Me.pnlGridCard = New System.Windows.Forms.Panel()
            Me.lblEmptyState = New System.Windows.Forms.Label()
            Me.dgvTransactions = New System.Windows.Forms.DataGridView()
            Me.pnlTopBar.SuspendLayout()
            Me.pnlGridContainer.SuspendLayout()
            Me.pnlGridCard.SuspendLayout()
            CType(Me.dgvTransactions, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'pnlTopBar
            '
            Me.pnlTopBar.BackColor = System.Drawing.Color.White
            Me.pnlTopBar.Controls.Add(Me.btnSaveReceipt)
            Me.pnlTopBar.Controls.Add(Me.btnViewReceipt)
            Me.pnlTopBar.Controls.Add(Me.btnClearFilters)
            Me.pnlTopBar.Controls.Add(Me.dtpFilterDate)
            Me.pnlTopBar.Controls.Add(Me.chkFilterDate)
            Me.pnlTopBar.Controls.Add(Me.txtSearchId)
            Me.pnlTopBar.Controls.Add(Me.lblSearchCaption)
            Me.pnlTopBar.Controls.Add(Me.lblTitle)
            Me.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlTopBar.Location = New System.Drawing.Point(0, 0)
            Me.pnlTopBar.Name = "pnlTopBar"
            Me.pnlTopBar.Size = New System.Drawing.Size(1360, 62)
            Me.pnlTopBar.TabIndex = 0
            '
            'lblTitle
            '
            Me.lblTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblTitle.Location = New System.Drawing.Point(24, 15)
            Me.lblTitle.Name = "lblTitle"
            Me.lblTitle.Size = New System.Drawing.Size(156, 32)
            Me.lblTitle.TabIndex = 0
            Me.lblTitle.Text = "Transactions"
            '
            'lblSearchCaption
            '
            Me.lblSearchCaption.Font = New System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblSearchCaption.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblSearchCaption.Location = New System.Drawing.Point(188, 22)
            Me.lblSearchCaption.Name = "lblSearchCaption"
            Me.lblSearchCaption.Size = New System.Drawing.Size(22, 18)
            Me.lblSearchCaption.TabIndex = 1
            Me.lblSearchCaption.Text = "ID"
            '
            'txtSearchId
            '
            Me.txtSearchId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.txtSearchId.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.txtSearchId.Location = New System.Drawing.Point(218, 20)
            Me.txtSearchId.Name = "txtSearchId"
            Me.txtSearchId.Size = New System.Drawing.Size(176, 22)
            Me.txtSearchId.TabIndex = 2
            '
            'chkFilterDate
            '
            Me.chkFilterDate.AutoSize = True
            Me.chkFilterDate.Font = New System.Drawing.Font("Segoe UI", 9.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.chkFilterDate.ForeColor = System.Drawing.Color.FromArgb(75, 74, 75)
            Me.chkFilterDate.Location = New System.Drawing.Point(412, 21)
            Me.chkFilterDate.Name = "chkFilterDate"
            Me.chkFilterDate.Size = New System.Drawing.Size(58, 21)
            Me.chkFilterDate.TabIndex = 3
            Me.chkFilterDate.Text = "Date"
            Me.chkFilterDate.UseVisualStyleBackColor = True
            '
            'dtpFilterDate
            '
            Me.dtpFilterDate.Enabled = False
            Me.dtpFilterDate.Font = New System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.dtpFilterDate.Format = System.Windows.Forms.DateTimePickerFormat.Short
            Me.dtpFilterDate.Location = New System.Drawing.Point(472, 17)
            Me.dtpFilterDate.Name = "dtpFilterDate"
            Me.dtpFilterDate.Size = New System.Drawing.Size(124, 28)
            Me.dtpFilterDate.TabIndex = 4
            '
            'btnClearFilters
            '
            Me.btnClearFilters.Location = New System.Drawing.Point(604, 15)
            Me.btnClearFilters.Name = "btnClearFilters"
            Me.btnClearFilters.Size = New System.Drawing.Size(92, 32)
            Me.btnClearFilters.TabIndex = 5
            Me.btnClearFilters.Text = "Clear Filters"
            '
            'btnViewReceipt
            '
            Me.btnViewReceipt.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnViewReceipt.Location = New System.Drawing.Point(1086, 15)
            Me.btnViewReceipt.Name = "btnViewReceipt"
            Me.btnViewReceipt.Size = New System.Drawing.Size(120, 32)
            Me.btnViewReceipt.TabIndex = 6
            Me.btnViewReceipt.Text = "View Receipt"
            '
            'btnSaveReceipt
            '
            Me.btnSaveReceipt.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnSaveReceipt.Location = New System.Drawing.Point(1214, 15)
            Me.btnSaveReceipt.Name = "btnSaveReceipt"
            Me.btnSaveReceipt.Size = New System.Drawing.Size(120, 32)
            Me.btnSaveReceipt.TabIndex = 7
            Me.btnSaveReceipt.Text = "Save Receipt"
            '
            'pnlGridContainer
            '
            Me.pnlGridContainer.BackColor = System.Drawing.Color.White
            Me.pnlGridContainer.Controls.Add(Me.pnlGridCard)
            Me.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlGridContainer.Location = New System.Drawing.Point(0, 62)
            Me.pnlGridContainer.Name = "pnlGridContainer"
            Me.pnlGridContainer.Padding = New System.Windows.Forms.Padding(20, 8, 20, 20)
            Me.pnlGridContainer.Size = New System.Drawing.Size(1360, 718)
            Me.pnlGridContainer.TabIndex = 1
            '
            'pnlGridCard
            '
            Me.pnlGridCard.BackColor = System.Drawing.Color.White
            Me.pnlGridCard.Controls.Add(Me.lblEmptyState)
            Me.pnlGridCard.Controls.Add(Me.dgvTransactions)
            Me.pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlGridCard.Location = New System.Drawing.Point(20, 8)
            Me.pnlGridCard.Name = "pnlGridCard"
            Me.pnlGridCard.Size = New System.Drawing.Size(1320, 690)
            Me.pnlGridCard.TabIndex = 0
            '
            'dgvTransactions
            '
            Me.dgvTransactions.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dgvTransactions.Location = New System.Drawing.Point(0, 0)
            Me.dgvTransactions.Name = "dgvTransactions"
            Me.dgvTransactions.Size = New System.Drawing.Size(1320, 690)
            Me.dgvTransactions.TabIndex = 0
            '
            'lblEmptyState
            '
            Me.lblEmptyState.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblEmptyState.BackColor = System.Drawing.Color.White
            Me.lblEmptyState.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblEmptyState.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblEmptyState.Location = New System.Drawing.Point(24, 140)
            Me.lblEmptyState.Name = "lblEmptyState"
            Me.lblEmptyState.Size = New System.Drawing.Size(1272, 48)
            Me.lblEmptyState.TabIndex = 1
            Me.lblEmptyState.Text = "No completed transactions found. Complete an order in Point of Sale to record sales."
            Me.lblEmptyState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.lblEmptyState.Visible = False
            '
            'TransactionsView
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0F, 96.0F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.Controls.Add(Me.pnlGridContainer)
            Me.Controls.Add(Me.pnlTopBar)
            Me.Name = "TransactionsView"
            Me.Size = New System.Drawing.Size(1360, 780)
            Me.pnlTopBar.ResumeLayout(False)
            Me.pnlTopBar.PerformLayout()
            Me.pnlGridContainer.ResumeLayout(False)
            Me.pnlGridCard.ResumeLayout(False)
            CType(Me.dgvTransactions, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
        End Sub

        Friend WithEvents pnlTopBar As System.Windows.Forms.Panel
        Friend WithEvents lblTitle As System.Windows.Forms.Label
        Friend WithEvents lblSearchCaption As System.Windows.Forms.Label
        Friend WithEvents txtSearchId As System.Windows.Forms.TextBox
        Friend WithEvents chkFilterDate As System.Windows.Forms.CheckBox
        Friend WithEvents dtpFilterDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents btnClearFilters As System.Windows.Forms.Button
        Friend WithEvents btnViewReceipt As System.Windows.Forms.Button
        Friend WithEvents btnSaveReceipt As System.Windows.Forms.Button
        Friend WithEvents pnlGridContainer As System.Windows.Forms.Panel
        Friend WithEvents pnlGridCard As System.Windows.Forms.Panel
        Friend WithEvents dgvTransactions As System.Windows.Forms.DataGridView
        Friend WithEvents lblEmptyState As System.Windows.Forms.Label
    End Class
End Namespace
