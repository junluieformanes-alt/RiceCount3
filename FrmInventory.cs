using MySql.Data.MySqlClient;
namespace RiceCount;

class FrmInventory : Form
{
    TextBox txtProductID, txtProductName, txtPrice, txtQuantity, txtSearch;
    ComboBox cboCategory;
    DataGridView dgvInventory;
    string selectedCode = null;
    readonly bool isReadOnly;

    public FrmInventory(bool readOnly)
    {
        isReadOnly = readOnly;
        Theme.Setup(this, "Inventory Management", 900, 600);
        int searchTop = 74;
        if (!isReadOnly)
        {
            var groupBox = Theme.Grp(this, "Product Information", 16, 70, 868, 150);
            Theme.Lbl(groupBox, "Product ID", 12, 26, true); txtProductID = Theme.Txt(groupBox, 12, 46, 110);
            Theme.Lbl(groupBox, "Rice Product Name", 140, 26, true); txtProductName = Theme.Txt(groupBox, 140, 46, 280);
            Theme.Lbl(groupBox, "Rice Category", 440, 26, true); cboCategory = Theme.Cbo(groupBox, 440, 46, 160, "Premium", "Regular", "Specialty");
            Theme.Lbl(groupBox, "Price (₱)", 620, 26, true); txtPrice = Theme.Txt(groupBox, 620, 46, 120);
            Theme.Lbl(groupBox, "Available Quantity (sacks)", 12, 84, true); txtQuantity = Theme.Txt(groupBox, 12, 106, 130);
            var btnAdd = Theme.Btn(groupBox, "Add", 170, 102, 110);
            var btnUpdate = Theme.Btn(groupBox, "Update", 292, 102, 110);
            var btnDelete = Theme.Btn(groupBox, "Delete", 414, 102, 110);
            var btnClear = Theme.Btn(groupBox, "Clear", 536, 102, 110, false);
            btnAdd.Click += (sender, e) => AddProduct();
            btnUpdate.Click += (sender, e) => UpdateProduct();
            btnDelete.Click += (sender, e) => DeleteProduct();
            btnClear.Click += (sender, e) => ClearFields();
            searchTop = 236;
        }

        Theme.Lbl(this, "Search", 16, searchTop + 4, true);
        txtSearch = Theme.Txt(this, 80, searchTop, 300);
        var btnSearch = Theme.Btn(this, "Search", 390, searchTop - 2, 90, true, 28);
        btnSearch.Click += (sender, e) => Reload(); AcceptButton = btnSearch;

        dgvInventory = Theme.Grid(this, 16, searchTop + 36, 868, 520 - (searchTop + 36));
        Theme.Btn(this, "Back", 16, 536, 110, false).Click += (sender, e) => Close();

        dgvInventory.SelectionChanged += (sender, e) =>
        {
            if (isReadOnly || dgvInventory.CurrentRow == null || dgvInventory.SelectedRows.Count == 0) return;
            var row = dgvInventory.CurrentRow;
            selectedCode = row.Cells["Product ID"].Value.ToString();
            txtProductID.Text = selectedCode;
            txtProductName.Text = row.Cells["Rice Product Name"].Value.ToString();
            cboCategory.SelectedItem = row.Cells["Category"].Value.ToString();
            txtPrice.Text = Convert.ToDecimal(row.Cells["Price (₱)"].Value).ToString("0.00");
            txtQuantity.Text = row.Cells["Available Qty"].Value.ToString();
        };
        Reload();
        if (!isReadOnly) ClearFields();
    }

    void Reload()
    {
        dgvInventory.DataSource = Db.Products(txtSearch.Text.Trim());
        dgvInventory.Columns["Price (₱)"].DefaultCellStyle.Format = "N2";
        Theme.MarkLow(dgvInventory, "Available Qty");
    }

    void ClearFields()
    {
        selectedCode = null;
        txtProductName.Clear(); txtPrice.Clear(); txtQuantity.Clear(); cboCategory.SelectedIndex = -1;
        txtProductID.Text = "P-" + Convert.ToInt32(Db.Scalar("SELECT IFNULL(MAX(id),0)+1 FROM products")).ToString("000");
        dgvInventory.ClearSelection();
    }

    bool Valid(out decimal price, out int qty)
    {
        price = 0; qty = 0;
        if (txtProductID.Text.Trim() == "" || txtProductName.Text.Trim() == "" || cboCategory.SelectedIndex < 0)
        { Theme.Warn("Please fill in the Product ID, product name and category."); return false; }
        if (!decimal.TryParse(txtPrice.Text, out price) || price < 0) { Theme.Warn("Enter a valid price."); return false; }
        if (!int.TryParse(txtQuantity.Text, out qty) || qty < 0) { Theme.Warn("Enter a valid quantity."); return false; }
        return true;
    }

    void AddProduct()
    {
        if (!Valid(out var price, out var qty)) return;
        try
        {
            Db.Exec("INSERT INTO products(product_code,name,category,price,quantity) VALUES(@c,@n,@g,@p,@q)",
                ("@c", txtProductID.Text.Trim()), ("@n", txtProductName.Text.Trim()), ("@g", cboCategory.Text), ("@p", price), ("@q", qty));
        }
        catch (MySqlException ex) when (ex.Number == 1062) { Theme.Warn("That Product ID already exists."); return; }
        Theme.Info("Product added."); Reload(); ClearFields();
    }

    void UpdateProduct()
    {
        if (selectedCode == null) { Theme.Warn("Select a product from the table first."); return; }
        if (!Valid(out var price, out var qty)) return;
        try
        {
            Db.Exec("UPDATE products SET product_code=@c,name=@n,category=@g,price=@p,quantity=@q WHERE product_code=@o",
                ("@c", txtProductID.Text.Trim()), ("@n", txtProductName.Text.Trim()), ("@g", cboCategory.Text),
                ("@p", price), ("@q", qty), ("@o", selectedCode));
        }
        catch (MySqlException ex) when (ex.Number == 1062) { Theme.Warn("That Product ID already exists."); return; }
        Theme.Info("Product updated."); Reload(); ClearFields();
    }

    void DeleteProduct()
    {
        if (selectedCode == null) { Theme.Warn("Select a product from the table first."); return; }
        if (MessageBox.Show("Delete product " + selectedCode + "?", "RiceCount", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try { Db.Exec("DELETE FROM products WHERE product_code=@c", ("@c", selectedCode)); }
        catch (MySqlException ex) when (ex.Number == 1451) { Theme.Warn("This product has transaction records and cannot be deleted."); return; }
        Theme.Info("Product deleted."); Reload(); ClearFields();
    }
}
