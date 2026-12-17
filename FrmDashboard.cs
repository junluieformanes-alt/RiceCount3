using MySql.Data.MySqlClient;
namespace RiceCount;

class FrmDashboard : Form
{
    readonly string userRole = Session.Role;
    string roleFilter = "";
    DataGridView dgvMain;
    TextBox txtUsername, txtPassword, txtMinStock, txtSearch;
    ComboBox cboRole;
    Button btnDeactivate;
    Label lblInfo;
    int selectedId = 0; string selectedRole = "";

    public FrmDashboard()
    {
        int formWidth = userRole == "Superadmin" ? 960 : userRole == "Admin" ? 760 : 820;
        int formHeight = userRole == "Superadmin" ? 560 : userRole == "Admin" ? 440 : 560;
        var headerPanel = Theme.Setup(this, userRole + " Dashboard", formWidth, formHeight);
        Theme.Btn(headerPanel, "Logout", formWidth - 116, 12, 100, false).Click += (sender, e) => Close();

        if (userRole == "User") BuildUser(formWidth);
        else { BuildModules(formWidth); if (userRole == "Superadmin") BuildSuper(formWidth); else BuildLow(formWidth); }
    }

    void BuildModules(int formWidth)
    {
        var groupBox = Theme.Grp(this, "System Modules", 16, 70, formWidth - 32, 70);
        string[] moduleNames = { "Inventory Management", "Stock-In", "Stock-Out", "Reports" };
        int buttonWidth = (formWidth - 32 - 5 * 12) / 4;
        for (int i = 0; i < 4; i++)
        {
            int moduleIndex = i;
            Theme.Btn(groupBox, moduleNames[i], 12 + i * (buttonWidth + 12), 26, buttonWidth, true, 34).Click += (sender, e) => OpenModule(moduleIndex);
        }
    }

    void OpenModule(int moduleIndex)
    {
        Form moduleForm = moduleIndex switch
        {
            0 => new FrmInventory(false),
            1 => new FrmStockTransaction("Stock-In"),
            2 => new FrmStockTransaction("Stock-Out"),
            _ => new FrmInventoryReport()
        };
        Hide(); moduleForm.ShowDialog(); moduleForm.Dispose(); Show();
        if (userRole == "Admin") LoadLow();
    }

    void BuildLow(int formWidth)
    {
        var groupBox = Theme.Grp(this, "Low-Stock Products (at or below minimum level)", 16, 150, formWidth - 32, 270);
        dgvMain = Theme.Grid(groupBox, 12, 26, formWidth - 56, 232);
        LoadLow();
    }
    void LoadLow() => dgvMain.DataSource = Db.Query(
        "SELECT product_code AS `Product ID`, name AS `Rice Product Name`, category AS `Category`, quantity AS `Available Qty` " +
        "FROM products WHERE quantity<=@m ORDER BY quantity", ("@m", Db.MinStock()));

    void BuildUser(int formWidth)
    {
        Theme.Lbl(this, "Search", 16, 78, true);
        txtSearch = Theme.Txt(this, 80, 74, 300);
        var btnSearch = Theme.Btn(this, "Search", 390, 72, 90, true, 28);
        btnSearch.Click += (sender, e) => LoadUser(); AcceptButton = btnSearch;
        dgvMain = Theme.Grid(this, 16, 110, formWidth - 32, 330);
        lblInfo = new Label
        {
            Location = new Point(16, 452),
            Size = new Size(formWidth - 32, 90),
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = Theme.Dark,
            BackColor = Theme.Pale,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(10),
            Text = "Select a rice product to view its price and available stock."
        };
        Controls.Add(lblInfo);
        dgvMain.SelectionChanged += (sender, e) =>
        {
            var row = dgvMain.CurrentRow; if (row == null || dgvMain.SelectedRows.Count == 0) return;
            int quantity = Convert.ToInt32(row.Cells["Available Qty"].Value);
            lblInfo.Text = $"{row.Cells["Rice Product Name"].Value}  ({row.Cells["Category"].Value})\n" +
                           $"Price: ₱{Convert.ToDecimal(row.Cells["Price (₱)"].Value):N2} per sack     Available stock: {quantity} sacks" +
                           (quantity <= Db.MinStock() ? "     ⚠ Low stock" : "");
        };
        LoadUser();
    }
    void LoadUser()
    {
        dgvMain.DataSource = Db.Products(txtSearch.Text.Trim());
        dgvMain.Columns["Price (₱)"].DefaultCellStyle.Format = "N2";
        Theme.MarkLow(dgvMain, "Available Qty");
    }

    void BuildSuper(int formWidth)
    {
        var groupAccounts = Theme.Grp(this, "Account Management", 16, 150, 600, 390);
        dgvMain = Theme.Grid(groupAccounts, 12, 26, 576, 220);
        Theme.Lbl(groupAccounts, "Username", 12, 262, true); txtUsername = Theme.Txt(groupAccounts, 12, 284, 170);
        Theme.Lbl(groupAccounts, "Password", 196, 262, true); txtPassword = Theme.Txt(groupAccounts, 196, 284, 170); txtPassword.UseSystemPasswordChar = true;
        Theme.Lbl(groupAccounts, "Role", 380, 262, true); cboRole = Theme.Cbo(groupAccounts, 380, 284, 208, "Admin", "User");
        var btnCreate = Theme.Btn(groupAccounts, "Create", 12, 330, 120);
        var btnUpdate = Theme.Btn(groupAccounts, "Update", 144, 330, 120);
        btnDeactivate = Theme.Btn(groupAccounts, "Deactivate", 276, 330, 130, false);
        Theme.Lbl(groupAccounts, "Leave Password blank to keep the current password when updating.", 12, 368).Font = new Font("Segoe UI", 8f);

        var groupEmployees = Theme.Grp(this, "Employee Management", 632, 150, formWidth - 648, 130);
        int buttonWidth = formWidth - 648 - 24;
        var btnEmployees = Theme.Btn(groupEmployees, "Manage Employees", 12, 26, buttonWidth, true, 28);
        var btnAdmins = Theme.Btn(groupEmployees, "Manage Admins", 12, 60, buttonWidth, true, 28);
        var btnShowAll = Theme.Btn(groupEmployees, "Show All Accounts", 12, 94, buttonWidth, false, 28);

        var groupSettings = Theme.Grp(this, "System Settings", 632, 290, formWidth - 648, 150);
        Theme.Lbl(groupSettings, "Minimum stock level (sacks)", 12, 28, true);
        txtMinStock = Theme.Txt(groupSettings, 12, 52, 120);
        var btnSave = Theme.Btn(groupSettings, "Save Settings", 12, 96, 135);
        var btnReset = Theme.Btn(groupSettings, "Reset", 157, 96, 135, false);

        dgvMain.SelectionChanged += (sender, e) =>
        {
            var row = dgvMain.CurrentRow; if (row == null || dgvMain.SelectedRows.Count == 0) return;
            selectedId = Convert.ToInt32(row.Cells["ID"].Value);
            txtUsername.Text = row.Cells["Username"].Value.ToString();
            selectedRole = row.Cells["Role"].Value.ToString();
            cboRole.SelectedItem = selectedRole == "Superadmin" ? null : selectedRole;
            txtPassword.Clear();
            btnDeactivate.Text = row.Cells["Status"].Value.ToString() == "Active" ? "Deactivate" : "Activate";
        };

        btnCreate.Click += (sender, e) => CreateAccount();
        btnUpdate.Click += (sender, e) => UpdateAccount();
        btnDeactivate.Click += (sender, e) => ToggleAccount();
        btnEmployees.Click += (sender, e) => { roleFilter = "User"; RefreshAccounts(); };
        btnAdmins.Click += (sender, e) => { roleFilter = "Admin"; RefreshAccounts(); };
        btnShowAll.Click += (sender, e) => { roleFilter = ""; RefreshAccounts(); };
        btnSave.Click += (sender, e) => SaveMin(txtMinStock.Text);
        btnReset.Click += (sender, e) => SaveMin("20");

        txtMinStock.Text = Db.MinStock().ToString();
        RefreshAccounts();
    }

    void RefreshAccounts()
    {
        dgvMain.DataSource = Db.Query("SELECT id AS ID, username AS Username, role AS Role, status AS Status FROM users " +
                                  "WHERE (@r='' OR role=@r) ORDER BY id", ("@r", roleFilter));
        selectedId = 0; selectedRole = ""; txtUsername.Clear(); txtPassword.Clear(); cboRole.SelectedIndex = -1;
        btnDeactivate.Text = "Deactivate"; dgvMain.ClearSelection();
    }

    void CreateAccount()
    {
        var userName = txtUsername.Text.Trim();
        if (userName == "" || txtPassword.Text == "" || cboRole.SelectedIndex < 0) { Theme.Warn("Enter a username, password and role."); return; }
        try
        {
            Db.Exec("INSERT INTO users(username,password_hash,role,status) VALUES(@u,@p,@r,'Active')",
                ("@u", userName), ("@p", Theme.Hash(txtPassword.Text)), ("@r", cboRole.Text));
        }
        catch (MySqlException ex) when (ex.Number == 1062) { Theme.Warn("That username already exists."); return; }
        Theme.Info("Account created."); RefreshAccounts();
    }

    void UpdateAccount()
    {
        if (selectedId == 0 || selectedRole == "Superadmin") { Theme.Warn("Select an Admin or User account first."); return; }
        var userName = txtUsername.Text.Trim();
        if (userName == "" || cboRole.SelectedIndex < 0) { Theme.Warn("Enter a username and role."); return; }
        try
        {
            Db.Exec("UPDATE users SET username=@u, role=@r WHERE id=@i", ("@u", userName), ("@r", cboRole.Text), ("@i", selectedId));
            if (txtPassword.Text != "")
                Db.Exec("UPDATE users SET password_hash=@p WHERE id=@i", ("@p", Theme.Hash(txtPassword.Text)), ("@i", selectedId));
        }
        catch (MySqlException ex) when (ex.Number == 1062) { Theme.Warn("That username already exists."); return; }
        Theme.Info("Account updated."); RefreshAccounts();
    }

    void ToggleAccount()
    {
        if (selectedId == 0 || selectedRole == "Superadmin") { Theme.Warn("Select an Admin or User account first."); return; }
        string status = btnDeactivate.Text == "Deactivate" ? "Inactive" : "Active";
        Db.Exec("UPDATE users SET status=@s WHERE id=@i", ("@s", status), ("@i", selectedId));
        Theme.Info("Account is now " + status + "."); RefreshAccounts();
    }

    private void InitializeComponent()
    {

    }

    void SaveMin(string text)
    {
        if (!int.TryParse(text, out var minValue) || minValue < 0) { Theme.Warn("Enter a valid minimum stock level."); return; }
        Db.Exec("UPDATE settings SET setting_value=@v WHERE name='min_stock'", ("@v", minValue.ToString()));
        txtMinStock.Text = minValue.ToString(); Theme.Info("Settings saved.");
    }
}
