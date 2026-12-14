Option Strict On
Option Explicit On

Imports System.Drawing
Imports System.Windows.Forms
Imports HeavenBrewPOS.Helpers

Namespace Controls
    ''' <summary>
    ''' Editorial borderless KPI metric cell separated by hairline rules inside the dashboard strip.
    ''' </summary>
    Public Class SummaryCard
        Public Property ShowRightDivider As Boolean = True

        Public Sub New()
            InitializeComponent()
            SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint, True)
            If Not Me.DesignMode Then
                Me.BackColor = ThemeHelper.White
                lblTitle.Font = ThemeHelper.CreateWeightFont(8.5F, EditorialFontWeight.Regular)
                lblTitle.ForeColor = ThemeHelper.MutedText
                lblValue.Font = ThemeHelper.CreateSummaryValueFont()
                lblSubtitle.Font = ThemeHelper.CreateWeightFont(8.0F, EditorialFontWeight.Regular)
                lblSubtitle.ForeColor = ThemeHelper.MutedText
            End If
        End Sub

        Public Sub SetMetric(
            title As String,
            valueText As String,
            subtitle As String,
            Optional highlightRed As Boolean = False,
            Optional isLeadMetric As Boolean = False)

            lblTitle.Text = title
            lblValue.Text = valueText
            lblSubtitle.Text = subtitle
            lblValue.Font = If(isLeadMetric, ThemeHelper.CreateLeadMetricFont(), ThemeHelper.CreateSummaryValueFont())
            lblValue.ForeColor = If(highlightRed, ThemeHelper.AccentRed, ThemeHelper.PrimaryBlack)
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            If ShowRightDivider Then
                Using pen As New Pen(ThemeHelper.RowRuleGray, 1.0F)
                    e.Graphics.DrawLine(pen, Me.Width - 1, 18, Me.Width - 1, Me.Height - 18)
                End Using
            End If
        End Sub
    End Class
End Namespace
