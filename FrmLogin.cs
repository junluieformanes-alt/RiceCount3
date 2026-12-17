namespace RiceCount;

class FrmLogin : Form
{
    TextBox txtUsername, txtPassword;

    public FrmLogin()
    {
        Theme.Setup(this, "Login", 460, 430);
        var logo = new Label { Text = "🌾", Font = new Font("Segoe UI Emoji", 34f), ForeColor = Theme.Gold, BackColor = Theme.Dark,
            TextAlign = ContentAlignment.MiddleCenter, Size = new Size(90, 90), Location = new Point(185, 70) };
        var logoPath = new System.Drawing.Drawing2D.GraphicsPath(); logoPath.AddEllipse(0, 0, 90, 90); logo.Region = new Region(logoPath);
        Controls.Add(logo);
        Controls.Add(new Label { Text = "RICECOUNT", Font = new Font("Segoe UI", 16f, FontStyle.Bold), ForeColor = Theme.Dark,
            AutoSize = false, Size = new Size(460, 30), Location = new Point(0, 166), TextAlign = ContentAlignment.MiddleCenter });
        Controls.Add(new Label { Text = "Rice Inventory Management System", ForeColor = Color.DimGray,
            AutoSize = false, Size = new Size(460, 20), Location = new Point(0, 196), TextAlign = ContentAlignment.MiddleCenter });

        var groupBox = Theme.Grp(this, "Account Login", 50, 228, 360, 130);
        Theme.Lbl(groupBox, "Username", 12, 24, true); txtUsername = Theme.Txt(groupBox, 12, 44, 336);
        Theme.Lbl(groupBox, "Password", 12, 74, true); txtPassword = Theme.Txt(groupBox, 12, 94, 336); txtPassword.UseSystemPasswordChar = true;

        var btnLogin = Theme.Btn(this, "Login", 50, 376, 105);
        var btnClear = Theme.Btn(this, "Clear", 177, 376, 105, false);
        var btnExit = Theme.Btn(this, "Exit", 304, 376, 106, false);
        AcceptButton = btnLogin;
        btnLogin.Click += (sender, e) => DoLogin();
        btnClear.Click += (sender, e) => { txtUsername.Clear(); txtPassword.Clear(); txtUsername.Focus(); };
        btnExit.Click += (sender, e) => Application.Exit();
    }

    void DoLogin()
    {
        var userName = txtUsername.Text.Trim(); var password = txtPassword.Text;
        if (userName == "" || password == "") { Theme.Warn("Please enter your username and password."); return; }
        System.Data.DataTable resultTable;
        try { resultTable = Db.Query("SELECT role,status FROM users WHERE username=@u AND password_hash=@p", ("@u", userName), ("@p", Theme.Hash(password))); }
        catch (Exception ex)
        {
            Theme.Warn("Cannot connect to the database.\nMake sure XAMPP MySQL is running and ricecount.sql is imported.\n\n" + ex.Message);
            return;
        }
        if (resultTable.Rows.Count == 0) { Theme.Warn("Invalid username or password."); return; }
        if ((string)resultTable.Rows[0]["status"] != "Active") { Theme.Warn("This account is inactive. Please contact the Superadmin."); return; }

        Session.Username = userName; Session.Role = (string)resultTable.Rows[0]["role"];
        Hide();
        var dashboard = new FrmDashboard();
        dashboard.FormClosed += (sender, e) => { txtPassword.Clear(); Show(); };
        dashboard.Show();
    }
}
