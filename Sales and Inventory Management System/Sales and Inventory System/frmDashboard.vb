Imports System.Data.SqlClient
Imports System.Windows.Forms.DataVisualization.Charting

Public Class frmDashboard
    Private Sub frmDashboard_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        LoadDashboardData()
    End Sub

    Private Sub LoadDashboardData()
        Try
            con = New SqlConnection(cs)
            con.Open()

            ' Total Sales
            Dim salesQuery As String = "SELECT ISNULL(SUM(TotalAmount), 0) FROM Invoice_Billing"
            cmd = New SqlCommand(salesQuery, con)
            lblTotalSales.Text = "Total Sales: " & Format(cmd.ExecuteScalar(), "C")

            ' Total Purchase
            Dim purchaseQuery As String = "SELECT ISNULL(SUM(TotalAmount), 0) FROM Purchase"
            cmd = New SqlCommand(purchaseQuery, con)
            lblTotalPurchase.Text = "Total Purchase: " & Format(cmd.ExecuteScalar(), "C")

            ' Stock Value
            Dim stockQuery As String = "SELECT ISNULL(SUM(Quantity * SellingPrice), 0) FROM Product"
            cmd = New SqlCommand(stockQuery, con)
            lblStockValue.Text = "Stock Value: " & Format(cmd.ExecuteScalar(), "C")

            ' Profit (Sales - Purchase)
            Dim profit As Decimal = CDec(lblTotalSales.Text.Replace("Total Sales: ", "").Replace("$", "").Replace(",", "")) - CDec(lblTotalPurchase.Text.Replace("Total Purchase: ", "").Replace("$", "").Replace(",", ""))
            lblProfit.Text = "Profit: " & Format(profit, "C")

            ' Load Chart Data
            LoadChartData()

            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadChartData()
        Try
            con = New SqlConnection(cs)
            con.Open()

            ' Monthly Sales Chart
            Dim chartQuery As String = "SELECT MONTH(InvoiceDate) AS Month, SUM(TotalAmount) AS Amount FROM Invoice_Billing GROUP BY MONTH(InvoiceDate) ORDER BY Month"
            cmd = New SqlCommand(chartQuery, con)
            rdr = cmd.ExecuteReader()

            Chart1.Series("Series1").Points.Clear()
            While rdr.Read()
                Chart1.Series("Series1").Points.AddXY("Month " & rdr("Month"), rdr("Amount"))
            End While
            rdr.Close()

            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class