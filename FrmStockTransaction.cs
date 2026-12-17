using MySql.Data.MySqlClient;
namespace RiceCount;

class FrmStockTransaction : Form
{
    TextBox txtTransactionID, txtQuantity;
    ComboBox cboProduct, cboType;
    DateTimePicker dtpTransactionDate;
    DataGridView dgvTransactions;
    readonly string initialType;

    public FrmStockTransaction(string type)
    {
        initialType = type;
        Theme.Setup(this, "Stock Transaction (Stock-In / Stock-Out)", 900, 600);
        var groupBox = Theme.Grp(this, "Transaction Details", 16, 70, 868, 150);
        Theme.Lbl(groupBox, "Transaction ID", 12, 26, true); txtTransactionID = Theme.Txt(groupBox, 12, 46, 110); txtTransactionID.ReadOnly = true;
        Theme.Lbl(groupBox, "Rice Product", 140, 26, true);
        cboProduct = Theme.Cbo(groupBox, 140, 46, 280);
        cboProduct.DataSource = Db.Query("SELECT id, name FROM products ORDER BY name");
        cboProduct.DisplayMember = "name"; cboProduct.ValueMember = "id";
        Theme.Lbl(groupBox, "Transaction Type", 440, 26, true); cboType = Theme.Cbo(groupBox, 440, 46, 160, "Stock-In", "Stock-Out");
        Theme.Lbl(groupBox, "Quantity (sacks)", 12, 84, true); txtQuantity = Theme.Txt(groupBox, 12, 106, 110);
        Theme.Lbl(groupBox, "Transaction Date", 140, 84, true); dtpTransactionDate = Theme.Dtp(groupBox, 140, 106, 200);
        var btnSave = Theme.Btn(groupBox, "Save", 700, 40, 150);
        var btnClear = Theme.Btn(groupBox, "Clear", 700, 90, 150, false);
        btnSave.Click += (sender, e) => Save();
        btnClear.Click += (sender, e) => ClearForm();

        var groupHistory = Theme.Grp(this, "Transaction History", 16, 235, 868, 290);
        dgvTransactions = Theme.Grid(groupHistory, 12, 26, 844, 252);
        Theme.Btn(this, "Back", 16, 536, 110, false).Click += (sender, e) => Close();
        ClearForm(); LoadHistory();
    }

    void ClearForm()
    {
        cboProduct.SelectedIndex = -1; cboType.SelectedItem = initialType; txtQuantity.Clear();
        dtpTransactionDate.Value = DateTime.Today;
        txtTransactionID.Text = "T-" + Convert.ToInt32(Db.Scalar("SELECT IFNULL(MAX(id),0)+1 FROM transactions")).ToString("0000");
    }

    void LoadHistory() => dgvTransactions.DataSource = Db.Query(
        "SELECT CONCAT('T-',LPAD(t.id,4,'0')) AS `Transaction ID`, DATE_FORMAT(t.txn_date,'%m/%d/%Y') AS `Date`, " +
        "p.name AS `Rice Product`, t.type AS `Type`, t.quantity AS `Quantity` " +
        "FROM transactions t JOIN products p ON p.id=t.product_id ORDER BY t.id DESC LIMIT 200");

    void Save()
    {
        if (cboProduct.SelectedValue == null || cboType.SelectedIndex < 0) { Theme.Warn("Select a rice product and transaction type."); return; }
        if (!int.TryParse(txtQuantity.Text, out var quantity) || quantity <= 0) { Theme.Warn("Enter a valid quantity greater than zero."); return; }
        int productId = Convert.ToInt32(cboProduct.SelectedValue); string type = cboType.Text; int newQuantity;

        using (var connection = Db.Open())
        {
            using var sqlTransaction = connection.BeginTransaction();
            int currentQuantity;
            using (var command = new MySqlCommand("SELECT quantity FROM products WHERE id=@i FOR UPDATE", connection, sqlTransaction))
            { command.Parameters.AddWithValue("@i", productId); currentQuantity = Convert.ToInt32(command.ExecuteScalar()); }

            if (type == "Stock-Out" && quantity > currentQuantity)
            {
                sqlTransaction.Rollback();
                Theme.Warn($"Stock-Out quantity exceeds the available stock ({currentQuantity} sacks).");
                return;
            }
            newQuantity = type == "Stock-In" ? currentQuantity + quantity : currentQuantity - quantity;

            using (var command = new MySqlCommand("UPDATE products SET quantity=@n WHERE id=@i", connection, sqlTransaction))
            { command.Parameters.AddWithValue("@n", newQuantity); command.Parameters.AddWithValue("@i", productId); command.ExecuteNonQuery(); }
            using (var command = new MySqlCommand(
                "INSERT INTO transactions(product_id,type,quantity,txn_date,created_by) VALUES(@p,@t,@q,@d,@u)", connection, sqlTransaction))
            {
                command.Parameters.AddWithValue("@p", productId); command.Parameters.AddWithValue("@t", type);
                command.Parameters.AddWithValue("@q", quantity); command.Parameters.AddWithValue("@d", dtpTransactionDate.Value.Date);
                command.Parameters.AddWithValue("@u", Session.Username); command.ExecuteNonQuery();
            }
            sqlTransaction.Commit();
        }
        Theme.Info($"Transaction saved. Remaining stock: {newQuantity} sacks.");
        if (newQuantity <= Db.MinStock())
            Theme.Warn($"Low stock! {cboProduct.Text} has reached the minimum stock level ({newQuantity} sacks left).");
        ClearForm(); LoadHistory();
    }
}
