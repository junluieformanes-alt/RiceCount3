using System.Data;
namespace RiceCount;

class FrmInventoryReport : Form
{
    DateTimePicker dtpFrom, dtpTo;
    DataGridView dgvInventorySummary, dgvStockIn, dgvStockOut;
    Label lblTotalStock;
    DataTable summary;

    public FrmInventoryReport()
    {
        Theme.Setup(this, "Inventory Report", 900, 600);
        var groupBox = Theme.Grp(this, "Report Date Range", 16, 70, 868, 66);
        Theme.Lbl(groupBox, "From", 12, 31, true); dtpFrom = Theme.Dtp(groupBox, 56, 27, 150);
        Theme.Lbl(groupBox, "To", 230, 31, true); dtpTo = Theme.Dtp(groupBox, 258, 27, 150);
        dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); dtpTo.Value = DateTime.Today;
        var btnGenerate = Theme.Btn(groupBox, "Generate Report", 600, 22, 140);
        var btnPrint = Theme.Btn(groupBox, "Print", 752, 22, 100, false);
        btnGenerate.Click += (sender, e) => Generate();
        btnPrint.Click += (sender, e) => DoPrint();

        Theme.Lbl(this, "Inventory Summary", 16, 146, true);
        lblTotalStock = new Label { AutoSize = false, Size = new Size(400, 22), Location = new Point(484, 146), TextAlign = ContentAlignment.MiddleRight,
            Font = Theme.Bold, ForeColor = Theme.Dark, Text = "Total Available Stock: 0 sacks" };
        Controls.Add(lblTotalStock);
        dgvInventorySummary = Theme.Grid(this, 16, 172, 868, 175);

        var groupStockIn = Theme.Grp(this, "Stock-In Records", 16, 355, 424, 172);
        dgvStockIn = Theme.Grid(groupStockIn, 10, 24, 404, 138);
        var groupStockOut = Theme.Grp(this, "Stock-Out Records", 460, 355, 424, 172);
        dgvStockOut = Theme.Grid(groupStockOut, 10, 24, 404, 138);
        Theme.Btn(this, "Back", 16, 536, 110, false).Click += (sender, e) => Close();
        Generate();
    }

    void Generate()
    {
        var fromDate = dtpFrom.Value.Date; var toDate = dtpTo.Value.Date;
        if (fromDate > toDate) { Theme.Warn("The 'From' date must not be later than the 'To' date."); return; }

        summary = Db.Query(
            "SELECT p.name AS `Rice Product`, p.category AS `Category`, " +
            "p.quantity - IFNULL(SUM(CASE WHEN t.txn_date>=@f THEN IF(t.type='Stock-In',t.quantity,-t.quantity) END),0) AS `Opening Stock`, " +
            "IFNULL(SUM(CASE WHEN t.txn_date BETWEEN @f AND @t AND t.type='Stock-In' THEN t.quantity END),0) AS `Total Stock-In`, " +
            "IFNULL(SUM(CASE WHEN t.txn_date BETWEEN @f AND @t AND t.type='Stock-Out' THEN t.quantity END),0) AS `Total Stock-Out`, " +
            "p.quantity - IFNULL(SUM(CASE WHEN t.txn_date>@t THEN IF(t.type='Stock-In',t.quantity,-t.quantity) END),0) AS `Available Stock` " +
            "FROM products p LEFT JOIN transactions t ON t.product_id=p.id " +
            "GROUP BY p.id,p.name,p.category,p.quantity ORDER BY p.product_code", ("@f", fromDate), ("@t", toDate));
        dgvInventorySummary.DataSource = summary;

        long total = 0; foreach (DataRow row in summary.Rows) total += Convert.ToInt64(row["Available Stock"]);
        lblTotalStock.Text = $"Total Available Stock: {total} sacks";

        string sql = "SELECT DATE_FORMAT(t.txn_date,'%m/%d/%Y') AS `Date`, p.name AS `Product`, t.quantity AS `Qty` " +
                     "FROM transactions t JOIN products p ON p.id=t.product_id " +
                     "WHERE t.type=@ty AND t.txn_date BETWEEN @f AND @t ORDER BY t.txn_date DESC, t.id DESC";
        dgvStockIn.DataSource = Db.Query(sql, ("@ty", "Stock-In"), ("@f", fromDate), ("@t", toDate));
        dgvStockOut.DataSource = Db.Query(sql, ("@ty", "Stock-Out"), ("@f", fromDate), ("@t", toDate));
    }

    void DoPrint()
    {
        if (summary == null) { Theme.Warn("Generate the report first."); return; }
        var printDocument = new System.Drawing.Printing.PrintDocument();
        printDocument.PrintPage += (sender, e) =>
        {
            var graphics = e.Graphics;
            using var headerFont = new Font("Segoe UI", 14, FontStyle.Bold);
            using var boldFont = new Font("Segoe UI", 9, FontStyle.Bold);
            using var normalFont = new Font("Segoe UI", 9);
            float y = 40;
            graphics.DrawString("RICECOUNT - INVENTORY REPORT", headerFont, Brushes.DarkGreen, 40, y); y += 32;
            graphics.DrawString($"Period: {dtpFrom.Value:MM/dd/yyyy} to {dtpTo.Value:MM/dd/yyyy}", normalFont, Brushes.Black, 40, y); y += 28;
            int[] columnWidths = { 170, 90, 90, 90, 90, 90 };
            float x = 40;
            for (int i = 0; i < summary.Columns.Count; i++) { graphics.DrawString(summary.Columns[i].ColumnName, boldFont, Brushes.Black, x, y); x += columnWidths[i]; }
            y += 22;
            foreach (DataRow row in summary.Rows)
            {
                x = 40;
                for (int i = 0; i < summary.Columns.Count; i++) { graphics.DrawString(Convert.ToString(row[i]), normalFont, Brushes.Black, x, y); x += columnWidths[i]; }
                y += 20;
            }
            y += 10; graphics.DrawString(lblTotalStock.Text, boldFont, Brushes.Black, 40, y);
        };
        using var previewDialog = new PrintPreviewDialog { Document = printDocument, Width = 900, Height = 700 };
        previewDialog.ShowDialog();
    }
}
