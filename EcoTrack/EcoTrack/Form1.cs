namespace EcoTrack;

using EcoTrack.Models;

public partial class Form1 : Form
{
    private readonly List<Kullanici> _users = [];
    private readonly List<AtikKategorisi> _categories = [];
    private readonly List<GeriDonusumTalebi> _requests = [];
    private Kullanici? _currentUser;
    private bool _adminSelected;

    private static string FullName(Kullanici user) => $"{user.isim} {user.soyisim}";
    private static string RequestId(GeriDonusumTalebi request) => $"TLP-{request.TalepId:0000}";
    private static string Status(GeriDonusumTalebi request) => request._TalepDurunu switch
    {
        GeriDonusumTalebi.TalepDurumu.Beklemede => "Bekliyor",
        GeriDonusumTalebi.TalepDurumu.Onaylandi => "Onaylandı",
        _ => "Reddedildi"
    };

    public Form1()
    {
        InitializeComponent();
        StartPosition = FormStartPosition.CenterScreen;
        screenTabs.Selecting += (_, e) =>
        {
            var adminPage = e.TabPage == pageAdminDashboard || e.TabPage == pageRequests || e.TabPage == pageCategories;
            var userPage = e.TabPage == pageUserDashboard || e.TabPage == pageNewRequest || e.TabPage == pageHistory;
            if ((adminPage && _currentUser is not Yoneteci) ||
                (userPage && (_currentUser is null || _currentUser is Yoneteci)))
                e.Cancel = true;
        };
        SeedDemoData();
        cmbCategory.SelectedIndexChanged += (_, _) => cmbUnit.SelectedItem = (cmbCategory.SelectedItem as AtikKategorisi)?._Birim ?? "kg";
        btnFilterRequests.Click += (_, _) => RefreshAdminRequests();
        requestsGrid.SelectionChanged += (_, _) => ShowSelectedRequest();
        RefreshAllScreens();
        ShowDemoLoginInfo();
    }

    private void SeedDemoData()
    {
        var user = new Kullanici("Ayşe", "Yılmaz", "ayse.yilmaz@ogrenci.edu.tr", "Abc12345");
        var admin = new Yoneteci("Emre", "Demir", "admin@ecotrack.local", "Abc12345");
        _users.AddRange([user, admin]);
        _categories.AddRange([
            new("Plastik", "kg", 10), new("Kâğıt", "kg", 5), new("Cam", "kg", 8),
            new("Metal", "kg", 12), new("Elektronik", "adet", 25)
        ]);
        _requests.Add(new GeriDonusumTalebi(user, _categories[0], 2.4f, "kg", "Örnek Mahallesi, No: 12", "Hafta içi 09.00–17.00", "Şişeler temizlendi."));
        var approved = new GeriDonusumTalebi(user, _categories[1], 5f, "kg", "Örnek Mahallesi, No: 12", "Hafta içi 09.00–17.00", "Gazete ve karton.");
        admin.TalepOnayla(approved);
        _requests.Add(approved);
        var rejected = new GeriDonusumTalebi(user, _categories[4], 1f, "adet", "Örnek Mahallesi, No: 12", "Cumartesi", "Eski küçük ev aleti.");
        admin.TalepReddet(rejected);
        _requests.Add(rejected);
    }

    private void ShowDemoLoginInfo()
    {
        loginInfoText.Text = "Demo kullanıcı: ayse.yilmaz@ogrenci.edu.tr / Abc12345\nDemo yönetici: admin@ecotrack.local / Abc12345";
        txtPassword.Text = "Abc12345";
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
        var user = _users.FirstOrDefault(x => x.eposta.Equals(txtEmail.Text.Trim(), StringComparison.OrdinalIgnoreCase)
            && x.SifreDogrula(txtPassword.Text) && (x is Yoneteci) == _adminSelected);
        if (user is null)
        {
            MessageBox.Show("E-posta, şifre veya hesap türü hatalı. Giriş ekranındaki demo hesaplarını kullanabilirsiniz.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _currentUser = user;
        RefreshAllScreens();
        screenTabs.SelectedTab = user is Yoneteci ? pageAdminDashboard : pageUserDashboard;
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
        if (_users.Any(x => x.eposta.Equals(email, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show("Bu e-posta ile bu oturumda zaten bir hesap oluşturulmuş.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _currentUser = new Kullanici(firstName, lastName, email, password, txtPhone.Text);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _users.Add(_currentUser);
        RefreshAllScreens();
        screenTabs.SelectedTab = pageUserDashboard;
        MessageBox.Show("Demo hesabınız oluşturuldu. Hesap yalnızca uygulama açık olduğu sürece saklanır.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnSubmitRequest_Click(object? sender, EventArgs e)
    {
        if (_currentUser is null || _currentUser is Yoneteci)
        {
            MessageBox.Show("Önce kullanıcı hesabıyla giriş yapın.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (cmbCategory.SelectedItem is not AtikKategorisi category || !float.TryParse(txtQuantity.Text.Trim(), out var quantity)
            || quantity <= 0 || string.IsNullOrWhiteSpace(txtAddress.Text))
        {
            MessageBox.Show("Kategori seçin; geçerli, sıfırdan büyük miktar ve toplama adresi girin.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _requests.Insert(0, new GeriDonusumTalebi(_currentUser, category, quantity,
                cmbUnit.Text, txtAddress.Text, txtTime.Text, txtRequestNote.Text));
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        txtQuantity.Clear();
        txtAddress.Clear();
        txtRequestNote.Clear();
        RefreshAllScreens();
        screenTabs.SelectedTab = pageHistory;
        MessageBox.Show("Talebiniz eklendi. Yönetici hesabıyla giriş yaparak inceleyebilirsiniz.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnApprove_Click(object? sender, EventArgs e) => UpdateSelectedRequest("Onaylandı");
    private void btnReject_Click(object? sender, EventArgs e) => UpdateSelectedRequest("Reddedildi");

    private void UpdateSelectedRequest(string status)
    {
        if (SelectedRequest() is not GeriDonusumTalebi request || _currentUser is not Yoneteci admin)
        {
            MessageBox.Show("Önce listeden bir talep seçin.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (request._TalepDurunu != GeriDonusumTalebi.TalepDurumu.Beklemede)
        {
            MessageBox.Show("Yalnızca bekleyen talepler güncellenebilir.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            if (status == "Onaylandı") admin.TalepOnayla(request);
            else admin.TalepReddet(request);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        RefreshAllScreens();
    }

    private void btnNewCategory_Click(object? sender, EventArgs e)
    {
        if (_currentUser is not Yoneteci)
        {
            MessageBox.Show("Bu işlem için yönetici hesabıyla giriş yapın.", "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var name = Prompt("Yeni kategori adı:", "Kategori ekle");
        if (string.IsNullOrWhiteSpace(name)) return;
        if (_categories.Any(x => x.isim.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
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
        try
        {
            _categories.Add(new AtikKategorisi(name, unit, points));
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "EcoTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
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
        var selected = (cmbCategory.SelectedItem as AtikKategorisi)?.isim;
        cmbCategory.Items.Clear();
        foreach (var category in _categories) cmbCategory.Items.Add(category);
        cmbCategory.DisplayMember = nameof(AtikKategorisi.isim);
        cmbCategory.SelectedItem = _categories.FirstOrDefault(x => x.isim == selected) ?? _categories.FirstOrDefault();
        cmbFilterCategory.Items.Clear();
        cmbFilterCategory.Items.Add("Tüm kategoriler");
        cmbFilterCategory.Items.AddRange(_categories.Select(x => (object)x.isim).ToArray());
        if (cmbFilterCategory.Items.Count > 0) cmbFilterCategory.SelectedIndex = 0;
        cmbUnit.SelectedItem = (cmbCategory.SelectedItem as AtikKategorisi)?._Birim ?? "kg";
    }

    private void RefreshUserViews()
    {
        var user = _currentUser;
        if (user is null || user is Yoneteci) return;
        var mine = _requests.Where(x => x.TalepSahibi == user).OrderByDescending(x => x.TalepTarihi).ToList();
        var approved = mine.Where(x => x._TalepDurunu == GeriDonusumTalebi.TalepDurumu.Onaylandi).ToList();
        var points = user.kullanciPuani;
        var weight = approved.Where(x => x.TalepBirimi == "kg").Sum(x => x.TalepMiktari);
        userGreeting.Text = $"Merhaba, {user.isim}!";
        userGreetingSub.Text = "Geri dönüşüm katkınızı ve taleplerinizi buradan takip edin.";
        foreach (var profile in new[] { udProfile, nrProfile, uhProfile }) profile.Text = $"{FullName(user)}\nNormal Kullanıcı";
        pointsValue.Text = points.ToString("N0");
        approvedValue.Text = approved.Count.ToString();
        pendingValue.Text = mine.Count(x => x._TalepDurunu == GeriDonusumTalebi.TalepDurumu.Beklemede).ToString();
        weightValue.Text = $"{weight:N1} kg";
        var monthWeight = approved.Where(x => x.TalepBirimi == "kg" &&
            x.TalepTarihi.Month == DateTime.Today.Month && x.TalepTarihi.Year == DateTime.Today.Year)
            .Sum(x => x.TalepMiktari);
        userGoalText.Text = $"Bu ay {monthWeight:N1} kg geri dönüştürdünüz.\n\n50 kg hedefin %{Math.Min(100, monthWeight / 50f * 100f):N0}'i tamamlandı.";
        pointsFoot.Text = "Onaylanan taleplerden";
        approvedFoot.Text = "Onaylanan talepler";
        pendingFoot.Text = "Yönetici incelemesi bekliyor";
        weightFoot.Text = $"{approved.Select(x => x.TalepAtikKategorisi).Distinct().Count()} farklı atık kategorisi";
        userRecentText.Text = mine.Count == 0 ? "Henüz talebiniz yok." : string.Join("\n", mine.Take(3).Select(x => $"{RequestId(x)} • {x.TalepAtikKategorisi.isim} • {x.TalepMiktari:N1} {x.TalepBirimi} • {Status(x)}"));
        historyMetricValue.Text = points.ToString("N0");
        historyMetricFoot.Text = "Onaylanan taleplerden";
        historyGrid.Rows.Clear();
        foreach (var request in mine)
            historyGrid.Rows.Add(RequestId(request), request.TalepTarihi.ToString("dd MMM yyyy"), request.TalepAtikKategorisi.isim,
                $"{request.TalepMiktari:N1} {request.TalepBirimi}", Status(request), request.KazanilanPuan);
    }

    private void RefreshAdminViews()
    {
        adminTotalValue.Text = _requests.Count.ToString();
        adminTotalFoot.Text = $"{_requests.Count(x => x._TalepDurunu == GeriDonusumTalebi.TalepDurumu.Onaylandi)} onaylı • {_requests.Count(x => x._TalepDurunu == GeriDonusumTalebi.TalepDurumu.Beklemede)} bekleyen • {_requests.Count(x => x._TalepDurunu == GeriDonusumTalebi.TalepDurumu.Reddedildi)} reddedilmiş";
        var approved = _requests.Where(x => x._TalepDurunu == GeriDonusumTalebi.TalepDurumu.Onaylandi).ToList();
        adminWeightValue.Text = $"{approved.Where(x => x.TalepBirimi == "kg").Sum(x => x.TalepMiktari):N1} kg";
        adminWeightFoot.Text = $"Elektronik atık: {approved.Where(x => x.TalepAtikKategorisi.isim == "Elektronik").Sum(x => x.TalepMiktari):N0} adet";
        adminPointsValue.Text = approved.Sum(x => x.KazanilanPuan).ToString("N0");
        adminUsersValue.Text = _users.Count(x => x is not Yoneteci).ToString();
        adminUsersFoot.Text = "Kullanıcı hesapları";
        dashboardReviewRequests.Text = $"Talepleri incele ({_requests.Count(x => x._TalepDurunu == GeriDonusumTalebi.TalepDurumu.Beklemede)})";
        adminRecentText.Text = _requests.Count == 0 ? "Henüz talep yok." : string.Join("\n", _requests.OrderByDescending(x => x.TalepTarihi).Take(3).Select(x => $"{RequestId(x)} • {x.TalepAtikKategorisi.isim} • {x.TalepMiktari:N1} {x.TalepBirimi} • {Status(x)}"));
        adminSummaryText.Text = $"Bekleyen talepler: {_requests.Count(x => x._TalepDurunu == GeriDonusumTalebi.TalepDurumu.Beklemede)}\nAktif kategoriler: {_categories.Count}\nOturum içi veriler";
        foreach (var profile in new[] { adProfile, arProfile, acProfile }) profile.Text = _currentUser is Yoneteci ? $"{FullName(_currentUser)}\nYönetici" : "Emre Demir\nYönetici";
    }

    private void RefreshAdminRequests()
    {
        var search = txtFilterSearch.Text.Trim();
        var status = cmbFilterStatus.SelectedItem?.ToString() ?? "Tüm durumlar";
        var category = cmbFilterCategory.SelectedItem?.ToString() ?? "Tüm kategoriler";
        var filtered = _requests.Where(x =>
            (string.IsNullOrWhiteSpace(search) || RequestId(x).Contains(search, StringComparison.OrdinalIgnoreCase) || FullName(x.TalepSahibi).Contains(search, StringComparison.OrdinalIgnoreCase))
            && (status == "Tüm durumlar" || Status(x) == status)
            && (category == "Tüm kategoriler" || x.TalepAtikKategorisi.isim == category)).ToList();
        requestsGrid.Rows.Clear();
        foreach (var request in filtered)
        {
            var index = requestsGrid.Rows.Add(RequestId(request), FullName(request.TalepSahibi), request.TalepAtikKategorisi.isim,
                $"{request.TalepMiktari:N1} {request.TalepBirimi}", request.TalepTarihi.ToString("dd MMM yyyy"), Status(request));
            requestsGrid.Rows[index].Tag = request;
        }
        if (requestsGrid.Rows.Count > 0)
        {
            requestsGrid.CurrentCell = requestsGrid.Rows[0].Cells[0];
            requestsGrid.Rows[0].Selected = true;
        }
        ShowSelectedRequest();
    }

    private GeriDonusumTalebi? SelectedRequest() =>
        (requestsGrid.SelectedRows.Cast<DataGridViewRow>().FirstOrDefault()?.Tag ?? requestsGrid.CurrentRow?.Tag)
        as GeriDonusumTalebi;

    private void ShowSelectedRequest()
    {
        if (SelectedRequest() is not GeriDonusumTalebi request)
        {
            selectedRequestTitle.Text = "Talep seçin";
            selectedRequestText.Text = "";
            return;
        }
        selectedRequestTitle.Text = $"Seçili talep • {RequestId(request)}";
        selectedRequestText.Text = $"{FullName(request.TalepSahibi)}\n{request.TalepAtikKategorisi.isim} • {request.TalepMiktari:N1} {request.TalepBirimi}\n{request.TalepTarihi:dd MMMM yyyy}\n\nAdres: {request.TalepAdresi}\nAlım zamanı: {request.TalepAlimZamani}\nNot: {(string.IsNullOrWhiteSpace(request.TalepNotu) ? "Yok" : request.TalepNotu)}\nDurum: {Status(request)}";
    }

    private void RefreshCategories()
    {
        categoriesGrid.Rows.Clear();
        foreach (var category in _categories)
            categoriesGrid.Rows.Add(category.isim, category._Birim, category._BirimBaınaPuan, "Aktif");
    }
}
