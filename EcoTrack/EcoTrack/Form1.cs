namespace EcoTrack;

public partial class Form1 : Form
{
    private sealed class DemoUser(string firstName, string lastName, string email, string password, bool isAdmin = false)
    {
        public string FirstName { get; } = firstName;
        public string LastName { get; } = lastName;
        public string Email { get; } = email;
        public string Password { get; } = password;
        public bool IsAdmin { get; } = isAdmin;
        public string FullName => $"{FirstName} {LastName}";
    }

    private sealed class WasteCategory(string name, string unit, int pointsPerUnit)
    {
        public string Name { get; } = name;
        public string Unit { get; } = unit;
        public int PointsPerUnit { get; } = pointsPerUnit;
    }

    private sealed class RecyclingRequest(string id, DemoUser user, string category, decimal quantity,
        string unit, string address, string pickupTime, string note, DateTime createdAt, string status, int points)
    {
        public string Id { get; } = id;
        public DemoUser User { get; } = user;
        public string Category { get; } = category;
        public decimal Quantity { get; } = quantity;
        public string Unit { get; } = unit;
        public string Address { get; } = address;
        public string PickupTime { get; } = pickupTime;
        public string Note { get; } = note;
        public DateTime CreatedAt { get; } = createdAt;
        public string Status { get; set; } = status;
        public int Points { get; set; } = points;
    }

    private readonly List<DemoUser> _users = [];
    private readonly List<WasteCategory> _categories = [];
    private readonly List<RecyclingRequest> _requests = [];
    private DemoUser? _currentUser;
    private bool _adminSelected;

    public Form1()
    {
        InitializeComponent();
        StartPosition = FormStartPosition.CenterScreen;
        SeedDemoData();
        btnFilterRequests.Click += (_, _) => RefreshAdminRequests();
        requestsGrid.SelectionChanged += (_, _) => ShowSelectedRequest();
        RefreshAllScreens();
        ShowDemoLoginInfo();
    }

    private void SeedDemoData()
    {
        var user = new DemoUser("Ayşe", "Yılmaz", "ayse.yilmaz@ogrenci.edu.tr", "1234");
        var admin = new DemoUser("Emre", "Demir", "admin@ecotrack.local", "1234", true);
        _users.AddRange([user, admin]);
        _categories.AddRange([
            new("Plastik", "kg", 10), new("Kâğıt", "kg", 5), new("Cam", "kg", 8),
            new("Metal", "kg", 12), new("Elektronik", "adet", 25)
        ]);
        _requests.AddRange([
            new("TLP-0128", user, "Plastik", 2.4m, "kg", "Örnek Mahallesi, No: 12", "Hafta içi 09.00–17.00", "Şişeler temizlendi.", DateTime.Today, "Bekliyor", 0),
            new("TLP-0127", user, "Kâğıt", 5m, "kg", "Örnek Mahallesi, No: 12", "Hafta içi 09.00–17.00", "Gazete ve karton.", DateTime.Today.AddDays(-2), "Onaylandı", 25),
            new("TLP-0126", user, "Elektronik", 1m, "adet", "Örnek Mahallesi, No: 12", "Cumartesi", "Eski küçük ev aleti.", DateTime.Today.AddDays(-5), "Reddedildi", 0)
        ]);
    }

    private void ShowDemoLoginInfo()
    {
        loginInfoText.Text = "Demo kullanıcı: ayse.yilmaz@ogrenci.edu.tr / 1234\nDemo yönetici: admin@ecotrack.local / 1234";
        txtPassword.Text = "1234";
    }

    private void roleUser_Click(object? sender, EventArgs e)
    {
        _adminSelected = false;
        roleUser.BackColor = Color.FromArgb(234, 243, 235);
        roleUser.ForeColor = Color.FromArgb(46, 125, 50);
        roleAdmin.BackColor = Color.White;
        roleAdmin.ForeColor = Color.FromArgb(101, 117, 109);
    }

    private void roleAdmin_Click(object? sender, EventArgs e)
    {
        _adminSelected = true;
        roleAdmin.BackColor = Color.FromArgb(234, 243, 235);
        roleAdmin.ForeColor = Color.FromArgb(46, 125, 50);
        roleUser.BackColor = Color.White;
        roleUser.ForeColor = Color.FromArgb(101, 117, 109);
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        var user = _users.FirstOrDefault(x => x.Email.Equals(txtEmail.Text.Trim(), StringComparison.OrdinalIgnoreCase)
            && x.Password == txtPassword.Text && x.IsAdmin == _adminSelected);
        if (user is null)
        {
            MessageBox.Show("E-posta, şifre veya hesap türü hatalı. Giriş ekranındaki demo hesaplarını kullanabilirsiniz.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _currentUser = user;
        RefreshAllScreens();
        screenTabs.SelectedTab = user.IsAdmin ? pageAdminDashboard : pageUserDashboard;
    }

    private void linkRegister_Click(object? sender, EventArgs e) => screenTabs.SelectedTab = pageRegister;
    private void linkLogin_Click(object? sender, EventArgs e) => screenTabs.SelectedTab = pageLogin;
    private void userDashboardNav_Click(object? sender, EventArgs e) { RefreshAllScreens(); screenTabs.SelectedTab = pageUserDashboard; }
    private void userRequestNav_Click(object? sender, EventArgs e) { RefreshCategoryChoices(); screenTabs.SelectedTab = pageNewRequest; }
    private void userHistoryNav_Click(object? sender, EventArgs e) { RefreshUserViews(); screenTabs.SelectedTab = pageHistory; }
    private void adminDashboardNav_Click(object? sender, EventArgs e) { RefreshAdminViews(); screenTabs.SelectedTab = pageAdminDashboard; }
    private void adminRequestsNav_Click(object? sender, EventArgs e) { RefreshAdminRequests(); screenTabs.SelectedTab = pageRequests; }
    private void adminCategoriesNav_Click(object? sender, EventArgs e) { RefreshCategories(); screenTabs.SelectedTab = pageCategories; }

    private void logout_Click(object? sender, EventArgs e)
    {
        _currentUser = null;
        screenTabs.SelectedTab = pageLogin;
    }

    private void btnCreateAccount_Click(object? sender, EventArgs e)
    {
        var firstName = txtFirstName.Text.Trim();
        var lastName = txtLastName.Text.Trim();
        var email = txtRegisterEmail.Text.Trim();
        var password = txtRegisterPassword.Text;
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(email)
            || string.IsNullOrWhiteSpace(password) || password != txtRepeatPassword.Text)
        {
            MessageBox.Show("Lütfen zorunlu alanları doldurun ve şifrelerin eşleştiğini kontrol edin.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_users.Any(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show("Bu e-posta ile bu oturumda zaten bir hesap oluşturulmuş.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _currentUser = new DemoUser(firstName, lastName, email, password);
        _users.Add(_currentUser);
        RefreshAllScreens();
        screenTabs.SelectedTab = pageUserDashboard;
        MessageBox.Show("Demo hesabınız oluşturuldu. Hesap yalnızca uygulama açık olduğu sürece saklanır.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnSubmitRequest_Click(object? sender, EventArgs e)
    {
        if (_currentUser is null || _currentUser.IsAdmin)
        {
            MessageBox.Show("Önce kullanıcı hesabıyla giriş yapın.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (cmbCategory.SelectedItem is not WasteCategory category || !decimal.TryParse(txtQuantity.Text.Trim(), out var quantity)
            || quantity <= 0 || string.IsNullOrWhiteSpace(txtAddress.Text))
        {
            MessageBox.Show("Kategori seçin; geçerli, sıfırdan büyük miktar ve toplama adresi girin.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var idNumber = _requests.Count == 0 ? 1 : _requests.Max(x => int.Parse(x.Id.AsSpan(4))) + 1;
        _requests.Insert(0, new RecyclingRequest($"TLP-{idNumber:0000}", _currentUser, category.Name, quantity,
            cmbUnit.Text, txtAddress.Text.Trim(), txtTime.Text.Trim(), txtRequestNote.Text.Trim(), DateTime.Now, "Bekliyor", 0));
        txtQuantity.Clear();
        txtAddress.Clear();
        txtRequestNote.Clear();
        RefreshAllScreens();
        screenTabs.SelectedTab = pageHistory;
        MessageBox.Show("Talebiniz demo oturumuna eklendi. Yönetici hesabıyla giriş yaparak inceleyebilirsiniz.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnApprove_Click(object? sender, EventArgs e) => UpdateSelectedRequest("Onaylandı");
    private void btnReject_Click(object? sender, EventArgs e) => UpdateSelectedRequest("Reddedildi");

    private void UpdateSelectedRequest(string status)
    {
        if (requestsGrid.CurrentRow?.Tag is not RecyclingRequest request)
        {
            MessageBox.Show("Önce listeden bir talep seçin.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (request.Status != "Bekliyor")
        {
            MessageBox.Show("Yalnızca bekleyen talepler güncellenebilir.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        request.Status = status;
        request.Points = status == "Onaylandı"
            ? (int)Math.Round(request.Quantity * (_categories.FirstOrDefault(x => x.Name == request.Category)?.PointsPerUnit ?? 0), MidpointRounding.AwayFromZero)
            : 0;
        RefreshAllScreens();
    }

    private void btnNewCategory_Click(object? sender, EventArgs e)
    {
        var name = Prompt("Yeni kategori adı:", "Kategori ekle");
        if (string.IsNullOrWhiteSpace(name)) return;
        if (_categories.Any(x => x.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show("Bu kategori zaten mevcut.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var unit = Prompt("Birim (kg/adet):", "Kategori birimi");
        if (string.IsNullOrWhiteSpace(unit)) return;
        var pointsText = Prompt("Birim başına puan:", "Kategori puanı");
        if (!int.TryParse(pointsText, out var points) || points < 0)
        {
            MessageBox.Show("Puan sıfır veya daha büyük bir tam sayı olmalı.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _categories.Add(new WasteCategory(name.Trim(), unit.Trim(), points));
        RefreshAllScreens();
    }

    private static string? Prompt(string message, string title)
    {
        using var dialog = new Form { Text = title, FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false, Width = 390, Height = 155 };
        var label = new Label { Text = message, Left = 12, Top = 12, Width = 350 };
        var input = new TextBox { Left = 12, Top = 40, Width = 350 };
        var ok = new Button { Text = "Tamam", DialogResult = DialogResult.OK, Left = 202, Top = 75, Width = 75 };
        var cancel = new Button { Text = "İptal", DialogResult = DialogResult.Cancel, Left = 287, Top = 75, Width = 75 };
        dialog.Controls.AddRange([label, input, ok, cancel]);
        dialog.AcceptButton = ok;
        dialog.CancelButton = cancel;
        return dialog.ShowDialog() == DialogResult.OK ? input.Text : null;
    }

    private void RefreshAllScreens()
    {
        RefreshCategoryChoices();
        RefreshUserViews();
        RefreshAdminViews();
        RefreshAdminRequests();
        RefreshCategories();
    }

    private void RefreshCategoryChoices()
    {
        var selected = (cmbCategory.SelectedItem as WasteCategory)?.Name;
        cmbCategory.Items.Clear();
        foreach (var category in _categories) cmbCategory.Items.Add(category);
        cmbCategory.DisplayMember = nameof(WasteCategory.Name);
        cmbCategory.SelectedItem = _categories.FirstOrDefault(x => x.Name == selected) ?? _categories.FirstOrDefault();
        cmbFilterCategory.Items.Clear();
        cmbFilterCategory.Items.Add("Tüm kategoriler");
        cmbFilterCategory.Items.AddRange(_categories.Select(x => (object)x.Name).ToArray());
        if (cmbFilterCategory.Items.Count > 0) cmbFilterCategory.SelectedIndex = 0;
        cmbUnit.SelectedItem ??= "kg";
    }

    private void RefreshUserViews()
    {
        var user = _currentUser;
        if (user is null || user.IsAdmin) return;
        var mine = _requests.Where(x => x.User == user).OrderByDescending(x => x.CreatedAt).ToList();
        var approved = mine.Where(x => x.Status == "Onaylandı").ToList();
        var points = approved.Sum(x => x.Points);
        var weight = approved.Where(x => x.Unit == "kg").Sum(x => x.Quantity);
        userGreeting.Text = $"Merhaba, {user.FirstName}!";
        userGreetingSub.Text = "Geri dönüşüm katkınızı ve taleplerinizi buradan takip edin.";
        foreach (var profile in new[] { udProfile, nrProfile, uhProfile }) profile.Text = $"{user.FullName}\nNormal Kullanıcı";
        pointsValue.Text = points.ToString("N0");
        approvedValue.Text = approved.Count.ToString();
        pendingValue.Text = mine.Count(x => x.Status == "Bekliyor").ToString();
        weightValue.Text = $"{weight:N1} kg";
        pointsFoot.Text = "Onaylanan taleplerden";
        approvedFoot.Text = "Onaylanan talepler";
        pendingFoot.Text = "Yönetici incelemesi bekliyor";
        weightFoot.Text = $"{approved.Select(x => x.Category).Distinct().Count()} farklı atık kategorisi";
        userRecentText.Text = mine.Count == 0 ? "Henüz talebiniz yok." : string.Join("\n", mine.Take(3).Select(x => $"{x.Id} • {x.Category} • {x.Quantity:N1} {x.Unit} • {x.Status}"));
        historyMetricValue.Text = points.ToString("N0");
        historyMetricFoot.Text = "Onaylanan taleplerden";
        historyGrid.Rows.Clear();
        foreach (var request in mine)
            historyGrid.Rows.Add(request.Id, request.CreatedAt.ToString("dd MMM yyyy"), request.Category,
                $"{request.Quantity:N1} {request.Unit}", request.Status, request.Points);
    }

    private void RefreshAdminViews()
    {
        adminTotalValue.Text = _requests.Count.ToString();
        adminTotalFoot.Text = $"{_requests.Count(x => x.Status == "Onaylandı")} onaylı • {_requests.Count(x => x.Status == "Bekliyor")} bekleyen • {_requests.Count(x => x.Status == "Reddedildi")} reddedilmiş";
        var approved = _requests.Where(x => x.Status == "Onaylandı").ToList();
        adminWeightValue.Text = $"{approved.Where(x => x.Unit == "kg").Sum(x => x.Quantity):N1} kg";
        adminWeightFoot.Text = $"Elektronik atık: {approved.Where(x => x.Category == "Elektronik").Sum(x => x.Quantity):N0} adet";
        adminPointsValue.Text = approved.Sum(x => x.Points).ToString("N0");
        adminUsersValue.Text = _users.Count(x => !x.IsAdmin).ToString();
        adminUsersFoot.Text = "Demo kullanıcı hesapları";
        dashboardReviewRequests.Text = $"Talepleri incele ({_requests.Count(x => x.Status == "Bekliyor")})";
        adminRecentText.Text = _requests.Count == 0 ? "Henüz talep yok." : string.Join("\n", _requests.OrderByDescending(x => x.CreatedAt).Take(3).Select(x => $"{x.Id} • {x.Category} • {x.Quantity:N1} {x.Unit} • {x.Status}"));
        adminSummaryText.Text = $"Bekleyen talepler: {_requests.Count(x => x.Status == "Bekliyor")}\nAktif kategoriler: {_categories.Count}\nOturum içi demo verileri";
        foreach (var profile in new[] { adProfile, arProfile, acProfile }) profile.Text = _currentUser?.IsAdmin == true ? $"{_currentUser.FullName}\nYönetici" : "Emre Demir\nYönetici";
    }

    private void RefreshAdminRequests()
    {
        var search = txtFilterSearch.Text.Trim();
        var status = cmbFilterStatus.SelectedItem?.ToString() ?? "Tüm durumlar";
        var category = cmbFilterCategory.SelectedItem?.ToString() ?? "Tüm kategoriler";
        var filtered = _requests.Where(x =>
            (string.IsNullOrWhiteSpace(search) || x.Id.Contains(search, StringComparison.OrdinalIgnoreCase) || x.User.FullName.Contains(search, StringComparison.OrdinalIgnoreCase))
            && (status == "Tüm durumlar" || x.Status == status)
            && (category == "Tüm kategoriler" || x.Category == category)).ToList();
        requestsGrid.Rows.Clear();
        foreach (var request in filtered)
        {
            var index = requestsGrid.Rows.Add(request.Id, request.User.FullName, request.Category,
                $"{request.Quantity:N1} {request.Unit}", request.CreatedAt.ToString("dd MMM yyyy"), request.Status);
            requestsGrid.Rows[index].Tag = request;
        }
        if (requestsGrid.Rows.Count > 0) requestsGrid.Rows[0].Selected = true;
        ShowSelectedRequest();
    }

    private void ShowSelectedRequest()
    {
        if (requestsGrid.CurrentRow?.Tag is not RecyclingRequest request) return;
        selectedRequestTitle.Text = $"Seçili talep • {request.Id}";
        selectedRequestText.Text = $"{request.User.FullName}\n{request.Category} • {request.Quantity:N1} {request.Unit}\n{request.CreatedAt:dd MMMM yyyy}\n\nAdres: {request.Address}\nAlım zamanı: {request.PickupTime}\nNot: {(string.IsNullOrWhiteSpace(request.Note) ? "Yok" : request.Note)}\nDurum: {request.Status}";
    }

    private void RefreshCategories()
    {
        categoriesGrid.Rows.Clear();
        foreach (var category in _categories)
            categoriesGrid.Rows.Add(category.Name, category.Unit, category.PointsPerUnit, "Aktif");
    }
}
