namespace EcoTrack;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;
    private System.Windows.Forms.TabControl screenTabs;
    private System.Windows.Forms.TabPage pageLogin;
    private System.Windows.Forms.TabPage pageRegister;
    private System.Windows.Forms.TabPage pageUserDashboard;
    private System.Windows.Forms.TabPage pageNewRequest;
    private System.Windows.Forms.TabPage pageHistory;
    private System.Windows.Forms.TabPage pageAdminDashboard;
    private System.Windows.Forms.TabPage pageRequests;
    private System.Windows.Forms.TabPage pageCategories;
    private System.Windows.Forms.Panel loginPromo;
    private System.Windows.Forms.Label loginBrand;
    private System.Windows.Forms.Label loginHeadline;
    private System.Windows.Forms.Label loginIntro;
    private System.Windows.Forms.Label loginSteps;
    private System.Windows.Forms.Label loginFormTitle;
    private System.Windows.Forms.Label loginSubtitle;
    private System.Windows.Forms.Label loginRoleCaption;
    private System.Windows.Forms.Button roleUser;
    private System.Windows.Forms.Button roleAdmin;
    private System.Windows.Forms.Label emailLabel;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.Label passwordLabel;
    private System.Windows.Forms.TextBox txtPassword;
    private System.Windows.Forms.Panel loginInfo;
    private System.Windows.Forms.Label loginInfoText;
    private System.Windows.Forms.Button btnLogin;
    private System.Windows.Forms.Button linkRegister;
    private System.Windows.Forms.Label registerTitle;
    private System.Windows.Forms.Label registerSubtitle;
    private System.Windows.Forms.Panel registerInfo;
    private System.Windows.Forms.Label registerInfoText;
    private System.Windows.Forms.Label firstNameLabel;
    private System.Windows.Forms.TextBox txtFirstName;
    private System.Windows.Forms.Label lastNameLabel;
    private System.Windows.Forms.TextBox txtLastName;
    private System.Windows.Forms.Label registerEmailLabel;
    private System.Windows.Forms.TextBox txtRegisterEmail;
    private System.Windows.Forms.Label phoneLabel;
    private System.Windows.Forms.TextBox txtPhone;
    private System.Windows.Forms.Label registerPasswordLabel;
    private System.Windows.Forms.TextBox txtRegisterPassword;
    private System.Windows.Forms.Label repeatPasswordLabel;
    private System.Windows.Forms.TextBox txtRepeatPassword;
    private System.Windows.Forms.Label registerFootnote;
    private System.Windows.Forms.Button btnCreateAccount;
    private System.Windows.Forms.Button linkLogin;
    private System.Windows.Forms.Panel udSidebar;
    private System.Windows.Forms.Label udBrand;
    private System.Windows.Forms.Label udSection;
    private System.Windows.Forms.Button udDashboardNav;
    private System.Windows.Forms.Button udRequestNav;
    private System.Windows.Forms.Button udHistoryNav;
    private System.Windows.Forms.Label udProfile;
    private System.Windows.Forms.Button udLogout;
    private System.Windows.Forms.Label udWindowTitle;
    private System.Windows.Forms.Label udStatus;
    private System.Windows.Forms.Label userGreeting;
    private System.Windows.Forms.Label userGreetingSub;
    private System.Windows.Forms.Button dashboardNewRequest;
    private System.Windows.Forms.Panel userMetricRow;
    private System.Windows.Forms.Panel pointsCard;
    private System.Windows.Forms.Label pointsTitle;
    private System.Windows.Forms.Label pointsValue;
    private System.Windows.Forms.Label pointsFoot;
    private System.Windows.Forms.Panel weightCard;
    private System.Windows.Forms.Label weightTitle;
    private System.Windows.Forms.Label weightValue;
    private System.Windows.Forms.Label weightFoot;
    private System.Windows.Forms.Panel approvedCard;
    private System.Windows.Forms.Label approvedTitle;
    private System.Windows.Forms.Label approvedValue;
    private System.Windows.Forms.Label approvedFoot;
    private System.Windows.Forms.Panel pendingCard;
    private System.Windows.Forms.Label pendingTitle;
    private System.Windows.Forms.Label pendingValue;
    private System.Windows.Forms.Label pendingFoot;
    private System.Windows.Forms.Panel userGoalCard;
    private System.Windows.Forms.Label userGoalTitle;
    private System.Windows.Forms.Label userGoalText;
    private System.Windows.Forms.Panel userRecentCard;
    private System.Windows.Forms.Label userRecentTitle;
    private System.Windows.Forms.Label userRecentText;
    private System.Windows.Forms.Panel nrSidebar;
    private System.Windows.Forms.Label nrBrand;
    private System.Windows.Forms.Label nrSection;
    private System.Windows.Forms.Button nrDashboardNav;
    private System.Windows.Forms.Button nrRequestNav;
    private System.Windows.Forms.Button nrHistoryNav;
    private System.Windows.Forms.Label nrProfile;
    private System.Windows.Forms.Button nrLogout;
    private System.Windows.Forms.Label nrWindowTitle;
    private System.Windows.Forms.Label nrStatus;
    private System.Windows.Forms.Label requestTitle;
    private System.Windows.Forms.Label requestSubtitle;
    private System.Windows.Forms.Panel requestCard;
    private System.Windows.Forms.Label requestCardTitle;
    private System.Windows.Forms.Label requestCardSub;
    private System.Windows.Forms.Label categoryLabel;
    private System.Windows.Forms.ComboBox cmbCategory;
    private System.Windows.Forms.Label quantityLabel;
    private System.Windows.Forms.TextBox txtQuantity;
    private System.Windows.Forms.Label unitLabel;
    private System.Windows.Forms.ComboBox cmbUnit;
    private System.Windows.Forms.Label addressLabel;
    private System.Windows.Forms.TextBox txtAddress;
    private System.Windows.Forms.Label timeLabel;
    private System.Windows.Forms.TextBox txtTime;
    private System.Windows.Forms.Label noteLabel;
    private System.Windows.Forms.TextBox txtRequestNote;
    private System.Windows.Forms.Button btnCancelRequest;
    private System.Windows.Forms.Button btnSubmitRequest;
    private System.Windows.Forms.Panel uhSidebar;
    private System.Windows.Forms.Label uhBrand;
    private System.Windows.Forms.Label uhSection;
    private System.Windows.Forms.Button uhDashboardNav;
    private System.Windows.Forms.Button uhRequestNav;
    private System.Windows.Forms.Button uhHistoryNav;
    private System.Windows.Forms.Label uhProfile;
    private System.Windows.Forms.Button uhLogout;
    private System.Windows.Forms.Label uhWindowTitle;
    private System.Windows.Forms.Label uhStatus;
    private System.Windows.Forms.Label historyTitle;
    private System.Windows.Forms.Label historySubtitle;
    private System.Windows.Forms.Panel historyMetric;
    private System.Windows.Forms.Label historyMetricTitle;
    private System.Windows.Forms.Label historyMetricValue;
    private System.Windows.Forms.Label historyMetricFoot;
    private System.Windows.Forms.DataGridView historyGrid;
    private System.Windows.Forms.DataGridViewTextBoxColumn historyGridColumn0;
    private System.Windows.Forms.DataGridViewTextBoxColumn historyGridColumn1;
    private System.Windows.Forms.DataGridViewTextBoxColumn historyGridColumn2;
    private System.Windows.Forms.DataGridViewTextBoxColumn historyGridColumn3;
    private System.Windows.Forms.DataGridViewTextBoxColumn historyGridColumn4;
    private System.Windows.Forms.DataGridViewTextBoxColumn historyGridColumn5;
    private System.Windows.Forms.Panel adSidebar;
    private System.Windows.Forms.Label adBrand;
    private System.Windows.Forms.Label adSection;
    private System.Windows.Forms.Button adDashboardNav;
    private System.Windows.Forms.Button adRequestsNav;
    private System.Windows.Forms.Button adCategoriesNav;
    private System.Windows.Forms.Label adProfile;
    private System.Windows.Forms.Button adLogout;
    private System.Windows.Forms.Label adWindowTitle;
    private System.Windows.Forms.Label adStatus;
    private System.Windows.Forms.Label adminDashboardTitle;
    private System.Windows.Forms.Label adminDashboardSub;
    private System.Windows.Forms.Button dashboardReviewRequests;
    private System.Windows.Forms.Panel adminMetricRow;
    private System.Windows.Forms.Panel adminTotalCard;
    private System.Windows.Forms.Label adminTotalTitle;
    private System.Windows.Forms.Label adminTotalValue;
    private System.Windows.Forms.Label adminTotalFoot;
    private System.Windows.Forms.Panel adminWeightCard;
    private System.Windows.Forms.Label adminWeightTitle;
    private System.Windows.Forms.Label adminWeightValue;
    private System.Windows.Forms.Label adminWeightFoot;
    private System.Windows.Forms.Panel adminPointsCard;
    private System.Windows.Forms.Label adminPointsTitle;
    private System.Windows.Forms.Label adminPointsValue;
    private System.Windows.Forms.Label adminPointsFoot;
    private System.Windows.Forms.Panel adminUsersCard;
    private System.Windows.Forms.Label adminUsersTitle;
    private System.Windows.Forms.Label adminUsersValue;
    private System.Windows.Forms.Label adminUsersFoot;
    private System.Windows.Forms.Panel adminRecentCard;
    private System.Windows.Forms.Label adminRecentTitle;
    private System.Windows.Forms.Label adminRecentText;
    private System.Windows.Forms.Panel adminSummaryCard;
    private System.Windows.Forms.Label adminSummaryTitle;
    private System.Windows.Forms.Label adminSummaryText;
    private System.Windows.Forms.Panel arSidebar;
    private System.Windows.Forms.Label arBrand;
    private System.Windows.Forms.Label arSection;
    private System.Windows.Forms.Button arDashboardNav;
    private System.Windows.Forms.Button arRequestsNav;
    private System.Windows.Forms.Button arCategoriesNav;
    private System.Windows.Forms.Label arProfile;
    private System.Windows.Forms.Button arLogout;
    private System.Windows.Forms.Label arWindowTitle;
    private System.Windows.Forms.Label arStatus;
    private System.Windows.Forms.Label requestsTitle;
    private System.Windows.Forms.Label requestsSubtitle;
    private System.Windows.Forms.Panel requestsFilterCard;
    private System.Windows.Forms.Label filterSearchLabel;
    private System.Windows.Forms.TextBox txtFilterSearch;
    private System.Windows.Forms.Label filterStatusLabel;
    private System.Windows.Forms.ComboBox cmbFilterStatus;
    private System.Windows.Forms.Label filterCategoryLabel;
    private System.Windows.Forms.ComboBox cmbFilterCategory;
    private System.Windows.Forms.Button btnFilterRequests;
    private System.Windows.Forms.DataGridView requestsGrid;
    private System.Windows.Forms.DataGridViewTextBoxColumn requestsGridColumn0;
    private System.Windows.Forms.DataGridViewTextBoxColumn requestsGridColumn1;
    private System.Windows.Forms.DataGridViewTextBoxColumn requestsGridColumn2;
    private System.Windows.Forms.DataGridViewTextBoxColumn requestsGridColumn3;
    private System.Windows.Forms.DataGridViewTextBoxColumn requestsGridColumn4;
    private System.Windows.Forms.DataGridViewTextBoxColumn requestsGridColumn5;
    private System.Windows.Forms.Panel requestDetailCard;
    private System.Windows.Forms.Label selectedRequestTitle;
    private System.Windows.Forms.Label selectedRequestText;
    private System.Windows.Forms.Button btnApprove;
    private System.Windows.Forms.Button btnReject;
    private System.Windows.Forms.Panel acSidebar;
    private System.Windows.Forms.Label acBrand;
    private System.Windows.Forms.Label acSection;
    private System.Windows.Forms.Button acDashboardNav;
    private System.Windows.Forms.Button acRequestsNav;
    private System.Windows.Forms.Button acCategoriesNav;
    private System.Windows.Forms.Label acProfile;
    private System.Windows.Forms.Button acLogout;
    private System.Windows.Forms.Label acWindowTitle;
    private System.Windows.Forms.Label acStatus;
    private System.Windows.Forms.Label categoriesTitle;
    private System.Windows.Forms.Label categoriesSubtitle;
    private System.Windows.Forms.Button btnNewCategory;
    private System.Windows.Forms.Panel categoriesInfo;
    private System.Windows.Forms.Label categoriesInfoText;
    private System.Windows.Forms.DataGridView categoriesGrid;
    private System.Windows.Forms.DataGridViewTextBoxColumn categoriesGridColumn0;
    private System.Windows.Forms.DataGridViewTextBoxColumn categoriesGridColumn1;
    private System.Windows.Forms.DataGridViewTextBoxColumn categoriesGridColumn2;
    private System.Windows.Forms.DataGridViewTextBoxColumn categoriesGridColumn3;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        screenTabs = new TabControl();
        pageLogin = new TabPage();
        loginPromo = new Panel();
        loginBrand = new Label();
        loginHeadline = new Label();
        loginIntro = new Label();
        loginSteps = new Label();
        loginFormTitle = new Label();
        loginSubtitle = new Label();
        loginRoleCaption = new Label();
        roleUser = new Button();
        roleAdmin = new Button();
        emailLabel = new Label();
        txtEmail = new TextBox();
        passwordLabel = new Label();
        txtPassword = new TextBox();
        loginInfo = new Panel();
        loginInfoText = new Label();
        btnLogin = new Button();
        linkRegister = new Button();
        pageRegister = new TabPage();
        registerTitle = new Label();
        registerSubtitle = new Label();
        registerInfo = new Panel();
        registerInfoText = new Label();
        firstNameLabel = new Label();
        txtFirstName = new TextBox();
        lastNameLabel = new Label();
        txtLastName = new TextBox();
        registerEmailLabel = new Label();
        txtRegisterEmail = new TextBox();
        phoneLabel = new Label();
        txtPhone = new TextBox();
        registerPasswordLabel = new Label();
        txtRegisterPassword = new TextBox();
        repeatPasswordLabel = new Label();
        txtRepeatPassword = new TextBox();
        registerFootnote = new Label();
        btnCreateAccount = new Button();
        linkLogin = new Button();
        pageUserDashboard = new TabPage();
        udSidebar = new Panel();
        udBrand = new Label();
        udSection = new Label();
        udDashboardNav = new Button();
        udRequestNav = new Button();
        udHistoryNav = new Button();
        udProfile = new Label();
        udLogout = new Button();
        udWindowTitle = new Label();
        udStatus = new Label();
        userGreeting = new Label();
        userGreetingSub = new Label();
        dashboardNewRequest = new Button();
        userMetricRow = new Panel();
        pointsCard = new Panel();
        pointsTitle = new Label();
        pointsValue = new Label();
        pointsFoot = new Label();
        weightCard = new Panel();
        weightTitle = new Label();
        weightValue = new Label();
        weightFoot = new Label();
        approvedCard = new Panel();
        approvedTitle = new Label();
        approvedValue = new Label();
        approvedFoot = new Label();
        pendingCard = new Panel();
        pendingTitle = new Label();
        pendingValue = new Label();
        pendingFoot = new Label();
        userGoalCard = new Panel();
        userGoalTitle = new Label();
        userGoalText = new Label();
        userRecentCard = new Panel();
        userRecentTitle = new Label();
        userRecentText = new Label();
        pageNewRequest = new TabPage();
        nrSidebar = new Panel();
        nrBrand = new Label();
        nrSection = new Label();
        nrDashboardNav = new Button();
        nrRequestNav = new Button();
        nrHistoryNav = new Button();
        nrProfile = new Label();
        nrLogout = new Button();
        nrWindowTitle = new Label();
        nrStatus = new Label();
        requestTitle = new Label();
        requestSubtitle = new Label();
        requestCard = new Panel();
        requestCardTitle = new Label();
        requestCardSub = new Label();
        categoryLabel = new Label();
        cmbCategory = new ComboBox();
        quantityLabel = new Label();
        txtQuantity = new TextBox();
        unitLabel = new Label();
        cmbUnit = new ComboBox();
        addressLabel = new Label();
        txtAddress = new TextBox();
        timeLabel = new Label();
        txtTime = new TextBox();
        noteLabel = new Label();
        txtRequestNote = new TextBox();
        btnCancelRequest = new Button();
        btnSubmitRequest = new Button();
        pageHistory = new TabPage();
        uhSidebar = new Panel();
        uhBrand = new Label();
        uhSection = new Label();
        uhDashboardNav = new Button();
        uhRequestNav = new Button();
        uhHistoryNav = new Button();
        uhProfile = new Label();
        uhLogout = new Button();
        uhWindowTitle = new Label();
        uhStatus = new Label();
        historyTitle = new Label();
        historySubtitle = new Label();
        historyMetric = new Panel();
        historyMetricTitle = new Label();
        historyMetricValue = new Label();
        historyMetricFoot = new Label();
        historyGrid = new DataGridView();
        historyGridColumn0 = new DataGridViewTextBoxColumn();
        historyGridColumn1 = new DataGridViewTextBoxColumn();
        historyGridColumn2 = new DataGridViewTextBoxColumn();
        historyGridColumn3 = new DataGridViewTextBoxColumn();
        historyGridColumn4 = new DataGridViewTextBoxColumn();
        historyGridColumn5 = new DataGridViewTextBoxColumn();
        pageAdminDashboard = new TabPage();
        adSidebar = new Panel();
        adBrand = new Label();
        adSection = new Label();
        adDashboardNav = new Button();
        adRequestsNav = new Button();
        adCategoriesNav = new Button();
        adProfile = new Label();
        adLogout = new Button();
        adWindowTitle = new Label();
        adStatus = new Label();
        adminDashboardTitle = new Label();
        adminDashboardSub = new Label();
        dashboardReviewRequests = new Button();
        adminMetricRow = new Panel();
        adminTotalCard = new Panel();
        adminTotalTitle = new Label();
        adminTotalValue = new Label();
        adminTotalFoot = new Label();
        adminWeightCard = new Panel();
        adminWeightTitle = new Label();
        adminWeightValue = new Label();
        adminWeightFoot = new Label();
        adminPointsCard = new Panel();
        adminPointsTitle = new Label();
        adminPointsValue = new Label();
        adminPointsFoot = new Label();
        adminUsersCard = new Panel();
        adminUsersTitle = new Label();
        adminUsersValue = new Label();
        adminUsersFoot = new Label();
        adminRecentCard = new Panel();
        adminRecentTitle = new Label();
        adminRecentText = new Label();
        adminSummaryCard = new Panel();
        adminSummaryTitle = new Label();
        adminSummaryText = new Label();
        pageRequests = new TabPage();
        arSidebar = new Panel();
        arBrand = new Label();
        arSection = new Label();
        arDashboardNav = new Button();
        arRequestsNav = new Button();
        arCategoriesNav = new Button();
        arProfile = new Label();
        arLogout = new Button();
        arWindowTitle = new Label();
        arStatus = new Label();
        requestsTitle = new Label();
        requestsSubtitle = new Label();
        requestsFilterCard = new Panel();
        filterSearchLabel = new Label();
        txtFilterSearch = new TextBox();
        filterStatusLabel = new Label();
        cmbFilterStatus = new ComboBox();
        filterCategoryLabel = new Label();
        cmbFilterCategory = new ComboBox();
        btnFilterRequests = new Button();
        requestsGrid = new DataGridView();
        requestsGridColumn0 = new DataGridViewTextBoxColumn();
        requestsGridColumn1 = new DataGridViewTextBoxColumn();
        requestsGridColumn2 = new DataGridViewTextBoxColumn();
        requestsGridColumn3 = new DataGridViewTextBoxColumn();
        requestsGridColumn4 = new DataGridViewTextBoxColumn();
        requestsGridColumn5 = new DataGridViewTextBoxColumn();
        requestDetailCard = new Panel();
        selectedRequestTitle = new Label();
        selectedRequestText = new Label();
        btnApprove = new Button();
        btnReject = new Button();
        pageCategories = new TabPage();
        acSidebar = new Panel();
        acBrand = new Label();
        acSection = new Label();
        acDashboardNav = new Button();
        acRequestsNav = new Button();
        acCategoriesNav = new Button();
        acProfile = new Label();
        acLogout = new Button();
        acWindowTitle = new Label();
        acStatus = new Label();
        categoriesTitle = new Label();
        categoriesSubtitle = new Label();
        btnNewCategory = new Button();
        categoriesInfo = new Panel();
        categoriesInfoText = new Label();
        categoriesGrid = new DataGridView();
        categoriesGridColumn0 = new DataGridViewTextBoxColumn();
        categoriesGridColumn1 = new DataGridViewTextBoxColumn();
        categoriesGridColumn2 = new DataGridViewTextBoxColumn();
        categoriesGridColumn3 = new DataGridViewTextBoxColumn();
        screenTabs.SuspendLayout();
        pageLogin.SuspendLayout();
        loginPromo.SuspendLayout();
        loginInfo.SuspendLayout();
        pageRegister.SuspendLayout();
        registerInfo.SuspendLayout();
        pageUserDashboard.SuspendLayout();
        udSidebar.SuspendLayout();
        userMetricRow.SuspendLayout();
        pointsCard.SuspendLayout();
        weightCard.SuspendLayout();
        approvedCard.SuspendLayout();
        pendingCard.SuspendLayout();
        userGoalCard.SuspendLayout();
        userRecentCard.SuspendLayout();
        pageNewRequest.SuspendLayout();
        nrSidebar.SuspendLayout();
        requestCard.SuspendLayout();
        pageHistory.SuspendLayout();
        uhSidebar.SuspendLayout();
        historyMetric.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)historyGrid).BeginInit();
        pageAdminDashboard.SuspendLayout();
        adSidebar.SuspendLayout();
        adminMetricRow.SuspendLayout();
        adminTotalCard.SuspendLayout();
        adminWeightCard.SuspendLayout();
        adminPointsCard.SuspendLayout();
        adminUsersCard.SuspendLayout();
        adminRecentCard.SuspendLayout();
        adminSummaryCard.SuspendLayout();
        pageRequests.SuspendLayout();
        arSidebar.SuspendLayout();
        requestsFilterCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)requestsGrid).BeginInit();
        requestDetailCard.SuspendLayout();
        pageCategories.SuspendLayout();
        acSidebar.SuspendLayout();
        categoriesInfo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)categoriesGrid).BeginInit();
        SuspendLayout();
        // 
        // screenTabs
        // 
        screenTabs.Controls.Add(pageLogin);
        screenTabs.Controls.Add(pageRegister);
        screenTabs.Controls.Add(pageUserDashboard);
        screenTabs.Controls.Add(pageNewRequest);
        screenTabs.Controls.Add(pageHistory);
        screenTabs.Controls.Add(pageAdminDashboard);
        screenTabs.Controls.Add(pageRequests);
        screenTabs.Controls.Add(pageCategories);
        screenTabs.Dock = DockStyle.Fill;
        screenTabs.Location = new Point(0, 0);
        screenTabs.Margin = new Padding(3, 4, 3, 4);
        screenTabs.Name = "screenTabs";
        screenTabs.SelectedIndex = 0;
        screenTabs.Size = new Size(1371, 1000);
        screenTabs.TabIndex = 0;
        // 
        // pageLogin
        // 
        pageLogin.BackColor = Color.FromArgb(245, 247, 246);
        pageLogin.Controls.Add(loginPromo);
        pageLogin.Controls.Add(loginFormTitle);
        pageLogin.Controls.Add(loginSubtitle);
        pageLogin.Controls.Add(loginRoleCaption);
        pageLogin.Controls.Add(roleUser);
        pageLogin.Controls.Add(roleAdmin);
        pageLogin.Controls.Add(emailLabel);
        pageLogin.Controls.Add(txtEmail);
        pageLogin.Controls.Add(passwordLabel);
        pageLogin.Controls.Add(txtPassword);
        pageLogin.Controls.Add(loginInfo);
        pageLogin.Controls.Add(btnLogin);
        pageLogin.Controls.Add(linkRegister);
        pageLogin.Location = new Point(4, 29);
        pageLogin.Margin = new Padding(3, 4, 3, 4);
        pageLogin.Name = "pageLogin";
        pageLogin.Size = new Size(1363, 967);
        pageLogin.TabIndex = 0;
        pageLogin.Text = "01 · Giriş Yap";
        // 
        // loginPromo
        // 
        loginPromo.BackColor = Color.FromArgb(23, 61, 42);
        loginPromo.Controls.Add(loginBrand);
        loginPromo.Controls.Add(loginHeadline);
        loginPromo.Controls.Add(loginIntro);
        loginPromo.Controls.Add(loginSteps);
        loginPromo.Location = new Point(0, 0);
        loginPromo.Margin = new Padding(3, 4, 3, 4);
        loginPromo.Name = "loginPromo";
        loginPromo.Size = new Size(503, 955);
        loginPromo.TabIndex = 0;
        // 
        // loginBrand
        // 
        loginBrand.AutoEllipsis = true;
        loginBrand.BackColor = Color.Transparent;
        loginBrand.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        loginBrand.ForeColor = Color.White;
        loginBrand.Location = new Point(46, 48);
        loginBrand.Name = "loginBrand";
        loginBrand.Size = new Size(389, 59);
        loginBrand.TabIndex = 0;
        loginBrand.Text = "♻  EcoTrack";
        loginBrand.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // loginHeadline
        // 
        loginHeadline.AutoEllipsis = true;
        loginHeadline.BackColor = Color.Transparent;
        loginHeadline.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
        loginHeadline.ForeColor = Color.White;
        loginHeadline.Location = new Point(28, 187);
        loginHeadline.Name = "loginHeadline";
        loginHeadline.Size = new Size(429, 229);
        loginHeadline.TabIndex = 1;
        loginHeadline.Text = "Küçük adımlar,\ndaha yeşil\nbir gelecek.";
        loginHeadline.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // loginIntro
        // 
        loginIntro.AutoEllipsis = true;
        loginIntro.BackColor = Color.Transparent;
        loginIntro.Font = new Font("Segoe UI", 15F);
        loginIntro.ForeColor = Color.FromArgb(194, 212, 199);
        loginIntro.Location = new Point(46, 435);
        loginIntro.Name = "loginIntro";
        loginIntro.Size = new Size(400, 83);
        loginIntro.TabIndex = 2;
        loginIntro.Text = "Atığını ayır, geri dönüşüm talebi oluştur ve çevreye katkını gör.";
        loginIntro.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // loginSteps
        // 
        loginSteps.AutoEllipsis = true;
        loginSteps.BackColor = Color.Transparent;
        loginSteps.Font = new Font("Segoe UI", 13F);
        loginSteps.ForeColor = Color.White;
        loginSteps.Location = new Point(46, 560);
        loginSteps.Name = "loginSteps";
        loginSteps.Size = new Size(411, 200);
        loginSteps.TabIndex = 3;
        loginSteps.Text = "♻   Atığını kategorisine göre ayır\n\n▤   Toplama talebini kolayca ilet\n\n★   Onaylanan taleplerden puan kazan";
        loginSteps.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // loginFormTitle
        // 
        loginFormTitle.AutoEllipsis = true;
        loginFormTitle.BackColor = Color.Transparent;
        loginFormTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
        loginFormTitle.ForeColor = Color.FromArgb(38, 50, 56);
        loginFormTitle.Location = new Point(583, 187);
        loginFormTitle.Name = "loginFormTitle";
        loginFormTitle.Size = new Size(606, 64);
        loginFormTitle.TabIndex = 1;
        loginFormTitle.Text = "Tekrar hoş geldiniz";
        loginFormTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // loginSubtitle
        // 
        loginSubtitle.AutoEllipsis = true;
        loginSubtitle.BackColor = Color.Transparent;
        loginSubtitle.Font = new Font("Segoe UI", 12F);
        loginSubtitle.ForeColor = Color.FromArgb(101, 117, 109);
        loginSubtitle.Location = new Point(583, 253);
        loginSubtitle.Name = "loginSubtitle";
        loginSubtitle.Size = new Size(629, 37);
        loginSubtitle.TabIndex = 2;
        loginSubtitle.Text = "Devam etmek için hesap türünüzü seçin ve giriş yapın.";
        loginSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // loginRoleCaption
        // 
        loginRoleCaption.AutoEllipsis = true;
        loginRoleCaption.BackColor = Color.Transparent;
        loginRoleCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        loginRoleCaption.ForeColor = Color.FromArgb(38, 50, 56);
        loginRoleCaption.Location = new Point(583, 320);
        loginRoleCaption.Name = "loginRoleCaption";
        loginRoleCaption.Size = new Size(457, 29);
        loginRoleCaption.TabIndex = 3;
        loginRoleCaption.Text = "Hesap türü";
        loginRoleCaption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // roleUser
        // 
        roleUser.BackColor = Color.FromArgb(234, 243, 235);
        roleUser.FlatAppearance.BorderSize = 0;
        roleUser.FlatStyle = FlatStyle.Flat;
        roleUser.Font = new Font("Segoe UI", 9F);
        roleUser.ForeColor = Color.FromArgb(46, 125, 50);
        roleUser.Location = new Point(583, 355);
        roleUser.Margin = new Padding(3, 4, 3, 4);
        roleUser.Name = "roleUser";
        roleUser.Size = new Size(247, 53);
        roleUser.TabIndex = 4;
        roleUser.Text = "Normal Kullanıcı";
        roleUser.UseVisualStyleBackColor = false;
        roleUser.Click += roleUser_Click;
        // 
        // roleAdmin
        // 
        roleAdmin.BackColor = Color.White;
        roleAdmin.FlatAppearance.BorderSize = 0;
        roleAdmin.FlatStyle = FlatStyle.Flat;
        roleAdmin.Font = new Font("Segoe UI", 9F);
        roleAdmin.ForeColor = Color.FromArgb(101, 117, 109);
        roleAdmin.Location = new Point(839, 355);
        roleAdmin.Margin = new Padding(3, 4, 3, 4);
        roleAdmin.Name = "roleAdmin";
        roleAdmin.Size = new Size(247, 53);
        roleAdmin.TabIndex = 5;
        roleAdmin.Text = "Yönetici";
        roleAdmin.UseVisualStyleBackColor = false;
        roleAdmin.Click += roleAdmin_Click;
        // 
        // emailLabel
        // 
        emailLabel.AutoEllipsis = true;
        emailLabel.BackColor = Color.Transparent;
        emailLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        emailLabel.ForeColor = Color.FromArgb(38, 50, 56);
        emailLabel.Location = new Point(583, 440);
        emailLabel.Name = "emailLabel";
        emailLabel.Size = new Size(457, 27);
        emailLabel.TabIndex = 6;
        emailLabel.Text = "E-posta adresi";
        emailLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtEmail
        // 
        txtEmail.BorderStyle = BorderStyle.FixedSingle;
        txtEmail.Font = new Font("Segoe UI", 10F);
        txtEmail.Location = new Point(583, 472);
        txtEmail.Margin = new Padding(3, 4, 3, 4);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(503, 30);
        txtEmail.TabIndex = 7;
        txtEmail.Text = "ayse.yilmaz@ogrenci.edu.tr";
        // 
        // passwordLabel
        // 
        passwordLabel.AutoEllipsis = true;
        passwordLabel.BackColor = Color.Transparent;
        passwordLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        passwordLabel.ForeColor = Color.FromArgb(38, 50, 56);
        passwordLabel.Location = new Point(583, 547);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Size = new Size(457, 27);
        passwordLabel.TabIndex = 8;
        passwordLabel.Text = "Şifre";
        passwordLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtPassword
        // 
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.Location = new Point(583, 579);
        txtPassword.Margin = new Padding(3, 4, 3, 4);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(503, 30);
        txtPassword.TabIndex = 9;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // loginInfo
        // 
        loginInfo.BackColor = Color.FromArgb(234, 243, 235);
        loginInfo.Controls.Add(loginInfoText);
        loginInfo.Location = new Point(583, 651);
        loginInfo.Margin = new Padding(3, 4, 3, 4);
        loginInfo.Name = "loginInfo";
        loginInfo.Size = new Size(503, 72);
        loginInfo.TabIndex = 10;
        // 
        // loginInfoText
        // 
        loginInfoText.AutoEllipsis = true;
        loginInfoText.BackColor = Color.Transparent;
        loginInfoText.Font = new Font("Segoe UI", 9F);
        loginInfoText.ForeColor = Color.FromArgb(46, 125, 50);
        loginInfoText.Location = new Point(14, 11);
        loginInfoText.Name = "loginInfoText";
        loginInfoText.Size = new Size(475, 51);
        loginInfoText.TabIndex = 0;
        loginInfoText.Text = "Yönetici hesabı kurum tarafından tanımlanır. Seçim tek başına erişim sağlamaz.";
        loginInfoText.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(46, 125, 50);
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 9F);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(583, 744);
        btnLogin.Margin = new Padding(3, 4, 3, 4);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(503, 51);
        btnLogin.TabIndex = 11;
        btnLogin.Text = "Giriş yap";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;
        // 
        // linkRegister
        // 
        linkRegister.BackColor = Color.FromArgb(245, 247, 246);
        linkRegister.FlatAppearance.BorderSize = 0;
        linkRegister.FlatStyle = FlatStyle.Flat;
        linkRegister.Font = new Font("Segoe UI", 9F);
        linkRegister.ForeColor = Color.FromArgb(46, 125, 50);
        linkRegister.Location = new Point(583, 816);
        linkRegister.Margin = new Padding(3, 4, 3, 4);
        linkRegister.Name = "linkRegister";
        linkRegister.Size = new Size(503, 40);
        linkRegister.TabIndex = 12;
        linkRegister.Text = "Henüz hesabınız yok mu?   Kayıt ol";
        linkRegister.UseVisualStyleBackColor = false;
        linkRegister.Click += linkRegister_Click;
        // 
        // pageRegister
        // 
        pageRegister.BackColor = Color.FromArgb(245, 247, 246);
        pageRegister.Controls.Add(registerTitle);
        pageRegister.Controls.Add(registerSubtitle);
        pageRegister.Controls.Add(registerInfo);
        pageRegister.Controls.Add(firstNameLabel);
        pageRegister.Controls.Add(txtFirstName);
        pageRegister.Controls.Add(lastNameLabel);
        pageRegister.Controls.Add(txtLastName);
        pageRegister.Controls.Add(registerEmailLabel);
        pageRegister.Controls.Add(txtRegisterEmail);
        pageRegister.Controls.Add(phoneLabel);
        pageRegister.Controls.Add(txtPhone);
        pageRegister.Controls.Add(registerPasswordLabel);
        pageRegister.Controls.Add(txtRegisterPassword);
        pageRegister.Controls.Add(repeatPasswordLabel);
        pageRegister.Controls.Add(txtRepeatPassword);
        pageRegister.Controls.Add(registerFootnote);
        pageRegister.Controls.Add(btnCreateAccount);
        pageRegister.Controls.Add(linkLogin);
        pageRegister.Location = new Point(4, 29);
        pageRegister.Margin = new Padding(3, 4, 3, 4);
        pageRegister.Name = "pageRegister";
        pageRegister.Size = new Size(221, 100);
        pageRegister.TabIndex = 1;
        pageRegister.Text = "02 · Kayıt Ol";
        // 
        // registerTitle
        // 
        registerTitle.AutoEllipsis = true;
        registerTitle.BackColor = Color.Transparent;
        registerTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
        registerTitle.ForeColor = Color.FromArgb(38, 50, 56);
        registerTitle.Location = new Point(343, 56);
        registerTitle.Name = "registerTitle";
        registerTitle.Size = new Size(686, 59);
        registerTitle.TabIndex = 0;
        registerTitle.Text = "EcoTrack’e katılın";
        registerTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // registerSubtitle
        // 
        registerSubtitle.AutoEllipsis = true;
        registerSubtitle.BackColor = Color.Transparent;
        registerSubtitle.Font = new Font("Segoe UI", 12F);
        registerSubtitle.ForeColor = Color.FromArgb(101, 117, 109);
        registerSubtitle.Location = new Point(343, 117);
        registerSubtitle.Name = "registerSubtitle";
        registerSubtitle.Size = new Size(686, 32);
        registerSubtitle.TabIndex = 1;
        registerSubtitle.Text = "Kişisel hesabınızı oluşturun, katkınızı görün.";
        registerSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // registerInfo
        // 
        registerInfo.BackColor = Color.FromArgb(234, 243, 235);
        registerInfo.Controls.Add(registerInfoText);
        registerInfo.Location = new Point(343, 165);
        registerInfo.Margin = new Padding(3, 4, 3, 4);
        registerInfo.Name = "registerInfo";
        registerInfo.Size = new Size(686, 56);
        registerInfo.TabIndex = 2;
        // 
        // registerInfoText
        // 
        registerInfoText.AutoEllipsis = true;
        registerInfoText.BackColor = Color.Transparent;
        registerInfoText.Font = new Font("Segoe UI", 9F);
        registerInfoText.ForeColor = Color.FromArgb(46, 125, 50);
        registerInfoText.Location = new Point(14, 11);
        registerInfoText.Name = "registerInfoText";
        registerInfoText.Size = new Size(651, 37);
        registerInfoText.TabIndex = 0;
        registerInfoText.Text = "Yeni hesaplar yalnızca Normal Kullanıcı rolüyle oluşturulur.";
        registerInfoText.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // firstNameLabel
        // 
        firstNameLabel.AutoEllipsis = true;
        firstNameLabel.BackColor = Color.Transparent;
        firstNameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        firstNameLabel.ForeColor = Color.FromArgb(38, 50, 56);
        firstNameLabel.Location = new Point(343, 245);
        firstNameLabel.Name = "firstNameLabel";
        firstNameLabel.Size = new Size(320, 27);
        firstNameLabel.TabIndex = 3;
        firstNameLabel.Text = "Ad *";
        firstNameLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtFirstName
        // 
        txtFirstName.BorderStyle = BorderStyle.FixedSingle;
        txtFirstName.Font = new Font("Segoe UI", 10F);
        txtFirstName.Location = new Point(343, 277);
        txtFirstName.Margin = new Padding(3, 4, 3, 4);
        txtFirstName.Name = "txtFirstName";
        txtFirstName.Size = new Size(325, 30);
        txtFirstName.TabIndex = 4;
        txtFirstName.Text = "Ayşe";
        // 
        // lastNameLabel
        // 
        lastNameLabel.AutoEllipsis = true;
        lastNameLabel.BackColor = Color.Transparent;
        lastNameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lastNameLabel.ForeColor = Color.FromArgb(38, 50, 56);
        lastNameLabel.Location = new Point(697, 245);
        lastNameLabel.Name = "lastNameLabel";
        lastNameLabel.Size = new Size(320, 27);
        lastNameLabel.TabIndex = 5;
        lastNameLabel.Text = "Soyad *";
        lastNameLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtLastName
        // 
        txtLastName.BorderStyle = BorderStyle.FixedSingle;
        txtLastName.Font = new Font("Segoe UI", 10F);
        txtLastName.Location = new Point(697, 277);
        txtLastName.Margin = new Padding(3, 4, 3, 4);
        txtLastName.Name = "txtLastName";
        txtLastName.Size = new Size(325, 30);
        txtLastName.TabIndex = 6;
        txtLastName.Text = "Yılmaz";
        // 
        // registerEmailLabel
        // 
        registerEmailLabel.AutoEllipsis = true;
        registerEmailLabel.BackColor = Color.Transparent;
        registerEmailLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        registerEmailLabel.ForeColor = Color.FromArgb(38, 50, 56);
        registerEmailLabel.Location = new Point(343, 344);
        registerEmailLabel.Name = "registerEmailLabel";
        registerEmailLabel.Size = new Size(674, 27);
        registerEmailLabel.TabIndex = 7;
        registerEmailLabel.Text = "E-posta adresi *";
        registerEmailLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtRegisterEmail
        // 
        txtRegisterEmail.BorderStyle = BorderStyle.FixedSingle;
        txtRegisterEmail.Font = new Font("Segoe UI", 10F);
        txtRegisterEmail.Location = new Point(343, 376);
        txtRegisterEmail.Margin = new Padding(3, 4, 3, 4);
        txtRegisterEmail.Name = "txtRegisterEmail";
        txtRegisterEmail.Size = new Size(680, 30);
        txtRegisterEmail.TabIndex = 8;
        // 
        // phoneLabel
        // 
        phoneLabel.AutoEllipsis = true;
        phoneLabel.BackColor = Color.Transparent;
        phoneLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        phoneLabel.ForeColor = Color.FromArgb(38, 50, 56);
        phoneLabel.Location = new Point(343, 443);
        phoneLabel.Name = "phoneLabel";
        phoneLabel.Size = new Size(674, 27);
        phoneLabel.TabIndex = 9;
        phoneLabel.Text = "Telefon *";
        phoneLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtPhone
        // 
        txtPhone.BorderStyle = BorderStyle.FixedSingle;
        txtPhone.Font = new Font("Segoe UI", 10F);
        txtPhone.Location = new Point(343, 475);
        txtPhone.Margin = new Padding(3, 4, 3, 4);
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(680, 30);
        txtPhone.TabIndex = 10;
        // 
        // registerPasswordLabel
        // 
        registerPasswordLabel.AutoEllipsis = true;
        registerPasswordLabel.BackColor = Color.Transparent;
        registerPasswordLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        registerPasswordLabel.ForeColor = Color.FromArgb(38, 50, 56);
        registerPasswordLabel.Location = new Point(343, 541);
        registerPasswordLabel.Name = "registerPasswordLabel";
        registerPasswordLabel.Size = new Size(320, 27);
        registerPasswordLabel.TabIndex = 11;
        registerPasswordLabel.Text = "Şifre *";
        registerPasswordLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtRegisterPassword
        // 
        txtRegisterPassword.BorderStyle = BorderStyle.FixedSingle;
        txtRegisterPassword.Font = new Font("Segoe UI", 10F);
        txtRegisterPassword.Location = new Point(343, 573);
        txtRegisterPassword.Margin = new Padding(3, 4, 3, 4);
        txtRegisterPassword.Name = "txtRegisterPassword";
        txtRegisterPassword.Size = new Size(325, 30);
        txtRegisterPassword.TabIndex = 12;
        txtRegisterPassword.UseSystemPasswordChar = true;
        // 
        // repeatPasswordLabel
        // 
        repeatPasswordLabel.AutoEllipsis = true;
        repeatPasswordLabel.BackColor = Color.Transparent;
        repeatPasswordLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        repeatPasswordLabel.ForeColor = Color.FromArgb(38, 50, 56);
        repeatPasswordLabel.Location = new Point(697, 541);
        repeatPasswordLabel.Name = "repeatPasswordLabel";
        repeatPasswordLabel.Size = new Size(320, 27);
        repeatPasswordLabel.TabIndex = 13;
        repeatPasswordLabel.Text = "Şifre tekrar *";
        repeatPasswordLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtRepeatPassword
        // 
        txtRepeatPassword.BorderStyle = BorderStyle.FixedSingle;
        txtRepeatPassword.Font = new Font("Segoe UI", 10F);
        txtRepeatPassword.Location = new Point(697, 573);
        txtRepeatPassword.Margin = new Padding(3, 4, 3, 4);
        txtRepeatPassword.Name = "txtRepeatPassword";
        txtRepeatPassword.Size = new Size(325, 30);
        txtRepeatPassword.TabIndex = 14;
        txtRepeatPassword.UseSystemPasswordChar = true;
        // 
        // registerFootnote
        // 
        registerFootnote.AutoEllipsis = true;
        registerFootnote.BackColor = Color.Transparent;
        registerFootnote.Font = new Font("Segoe UI", 9F);
        registerFootnote.ForeColor = Color.FromArgb(101, 117, 109);
        registerFootnote.Location = new Point(343, 637);
        registerFootnote.Name = "registerFootnote";
        registerFootnote.Size = new Size(674, 32);
        registerFootnote.TabIndex = 15;
        registerFootnote.Text = "Şifre en az 8 karakter olmalı; en az bir harf ve bir rakam içermelidir.  * Zorunlu alan";
        registerFootnote.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnCreateAccount
        // 
        btnCreateAccount.BackColor = Color.FromArgb(46, 125, 50);
        btnCreateAccount.FlatAppearance.BorderSize = 0;
        btnCreateAccount.FlatStyle = FlatStyle.Flat;
        btnCreateAccount.Font = new Font("Segoe UI", 9F);
        btnCreateAccount.ForeColor = Color.White;
        btnCreateAccount.Location = new Point(343, 699);
        btnCreateAccount.Margin = new Padding(3, 4, 3, 4);
        btnCreateAccount.Name = "btnCreateAccount";
        btnCreateAccount.Size = new Size(680, 51);
        btnCreateAccount.TabIndex = 16;
        btnCreateAccount.Text = "Hesap oluştur";
        btnCreateAccount.UseVisualStyleBackColor = false;
        btnCreateAccount.Click += btnCreateAccount_Click;
        // 
        // linkLogin
        // 
        linkLogin.BackColor = Color.FromArgb(245, 247, 246);
        linkLogin.FlatAppearance.BorderSize = 0;
        linkLogin.FlatStyle = FlatStyle.Flat;
        linkLogin.Font = new Font("Segoe UI", 9F);
        linkLogin.ForeColor = Color.FromArgb(46, 125, 50);
        linkLogin.Location = new Point(343, 768);
        linkLogin.Margin = new Padding(3, 4, 3, 4);
        linkLogin.Name = "linkLogin";
        linkLogin.Size = new Size(680, 40);
        linkLogin.TabIndex = 17;
        linkLogin.Text = "Zaten bir hesabınız var mı?   Girişe dön";
        linkLogin.UseVisualStyleBackColor = false;
        linkLogin.Click += linkLogin_Click;
        // 
        // pageUserDashboard
        // 
        pageUserDashboard.BackColor = Color.FromArgb(245, 247, 246);
        pageUserDashboard.Controls.Add(udSidebar);
        pageUserDashboard.Controls.Add(udWindowTitle);
        pageUserDashboard.Controls.Add(udStatus);
        pageUserDashboard.Controls.Add(userGreeting);
        pageUserDashboard.Controls.Add(userGreetingSub);
        pageUserDashboard.Controls.Add(dashboardNewRequest);
        pageUserDashboard.Controls.Add(userMetricRow);
        pageUserDashboard.Controls.Add(userGoalCard);
        pageUserDashboard.Controls.Add(userRecentCard);
        pageUserDashboard.Location = new Point(4, 29);
        pageUserDashboard.Margin = new Padding(3, 4, 3, 4);
        pageUserDashboard.Name = "pageUserDashboard";
        pageUserDashboard.Size = new Size(221, 100);
        pageUserDashboard.TabIndex = 2;
        pageUserDashboard.Text = "03 · Kullanıcı Paneli";
        // 
        // udSidebar
        // 
        udSidebar.BackColor = Color.FromArgb(23, 61, 42);
        udSidebar.Controls.Add(udBrand);
        udSidebar.Controls.Add(udSection);
        udSidebar.Controls.Add(udDashboardNav);
        udSidebar.Controls.Add(udRequestNav);
        udSidebar.Controls.Add(udHistoryNav);
        udSidebar.Controls.Add(udProfile);
        udSidebar.Controls.Add(udLogout);
        udSidebar.Location = new Point(0, 0);
        udSidebar.Margin = new Padding(3, 4, 3, 4);
        udSidebar.Name = "udSidebar";
        udSidebar.Size = new Size(238, 955);
        udSidebar.TabIndex = 0;
        // 
        // udBrand
        // 
        udBrand.AutoEllipsis = true;
        udBrand.BackColor = Color.Transparent;
        udBrand.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        udBrand.ForeColor = Color.White;
        udBrand.Location = new Point(18, 24);
        udBrand.Name = "udBrand";
        udBrand.Size = new Size(200, 51);
        udBrand.TabIndex = 0;
        udBrand.Text = "♻  EcoTrack";
        udBrand.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // udSection
        // 
        udSection.AutoEllipsis = true;
        udSection.BackColor = Color.Transparent;
        udSection.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        udSection.ForeColor = Color.FromArgb(194, 212, 199);
        udSection.Location = new Point(18, 104);
        udSection.Name = "udSection";
        udSection.Size = new Size(200, 29);
        udSection.TabIndex = 1;
        udSection.Text = "KİŞİSEL ALAN";
        udSection.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // udDashboardNav
        // 
        udDashboardNav.BackColor = Color.FromArgb(43, 88, 61);
        udDashboardNav.FlatAppearance.BorderSize = 0;
        udDashboardNav.FlatStyle = FlatStyle.Flat;
        udDashboardNav.Font = new Font("Segoe UI", 9F);
        udDashboardNav.ForeColor = Color.White;
        udDashboardNav.Location = new Point(14, 147);
        udDashboardNav.Margin = new Padding(3, 4, 3, 4);
        udDashboardNav.Name = "udDashboardNav";
        udDashboardNav.Size = new Size(210, 56);
        udDashboardNav.TabIndex = 2;
        udDashboardNav.Text = "Kullanıcı Paneli";
        udDashboardNav.UseVisualStyleBackColor = false;
        udDashboardNav.Click += userDashboardNav_Click;
        // 
        // udRequestNav
        // 
        udRequestNav.BackColor = Color.FromArgb(23, 61, 42);
        udRequestNav.FlatAppearance.BorderSize = 0;
        udRequestNav.FlatStyle = FlatStyle.Flat;
        udRequestNav.Font = new Font("Segoe UI", 9F);
        udRequestNav.ForeColor = Color.FromArgb(194, 212, 199);
        udRequestNav.Location = new Point(14, 211);
        udRequestNav.Margin = new Padding(3, 4, 3, 4);
        udRequestNav.Name = "udRequestNav";
        udRequestNav.Size = new Size(210, 56);
        udRequestNav.TabIndex = 3;
        udRequestNav.Text = "Yeni Talep";
        udRequestNav.UseVisualStyleBackColor = false;
        udRequestNav.Click += userRequestNav_Click;
        // 
        // udHistoryNav
        // 
        udHistoryNav.BackColor = Color.FromArgb(23, 61, 42);
        udHistoryNav.FlatAppearance.BorderSize = 0;
        udHistoryNav.FlatStyle = FlatStyle.Flat;
        udHistoryNav.Font = new Font("Segoe UI", 9F);
        udHistoryNav.ForeColor = Color.FromArgb(194, 212, 199);
        udHistoryNav.Location = new Point(14, 275);
        udHistoryNav.Margin = new Padding(3, 4, 3, 4);
        udHistoryNav.Name = "udHistoryNav";
        udHistoryNav.Size = new Size(210, 56);
        udHistoryNav.TabIndex = 4;
        udHistoryNav.Text = "Geçmişim ve Puanlarım";
        udHistoryNav.UseVisualStyleBackColor = false;
        udHistoryNav.Click += userHistoryNav_Click;
        // 
        // udProfile
        // 
        udProfile.AutoEllipsis = true;
        udProfile.BackColor = Color.Transparent;
        udProfile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        udProfile.ForeColor = Color.White;
        udProfile.Location = new Point(18, 807);
        udProfile.Name = "udProfile";
        udProfile.Size = new Size(201, 60);
        udProfile.TabIndex = 5;
        udProfile.Text = "Ayşe Yılmaz\nNormal Kullanıcı";
        udProfile.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // udLogout
        // 
        udLogout.BackColor = Color.FromArgb(23, 61, 42);
        udLogout.FlatAppearance.BorderSize = 0;
        udLogout.FlatStyle = FlatStyle.Flat;
        udLogout.Font = new Font("Segoe UI", 9F);
        udLogout.ForeColor = Color.FromArgb(194, 212, 199);
        udLogout.Location = new Point(14, 883);
        udLogout.Margin = new Padding(3, 4, 3, 4);
        udLogout.Name = "udLogout";
        udLogout.Size = new Size(210, 43);
        udLogout.TabIndex = 6;
        udLogout.Text = "Oturumu kapat";
        udLogout.UseVisualStyleBackColor = false;
        udLogout.Click += logout_Click;
        // 
        // udWindowTitle
        // 
        udWindowTitle.AutoEllipsis = true;
        udWindowTitle.BackColor = Color.Transparent;
        udWindowTitle.Font = new Font("Segoe UI", 10F);
        udWindowTitle.ForeColor = Color.FromArgb(38, 50, 56);
        udWindowTitle.Location = new Point(258, 11);
        udWindowTitle.Name = "udWindowTitle";
        udWindowTitle.Size = new Size(800, 32);
        udWindowTitle.TabIndex = 1;
        udWindowTitle.Text = "EcoTrack – Akıllı Geri Dönüşüm ve Atık Yönetim Sistemi";
        udWindowTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // udStatus
        // 
        udStatus.AutoEllipsis = true;
        udStatus.BackColor = Color.Transparent;
        udStatus.Font = new Font("Segoe UI", 9F);
        udStatus.ForeColor = Color.FromArgb(101, 117, 109);
        udStatus.Location = new Point(258, 912);
        udStatus.Name = "udStatus";
        udStatus.Size = new Size(549, 27);
        udStatus.TabIndex = 2;
        udStatus.Text = "Güvenli oturum • Yetkilendirilmiş erişim";
        udStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // userGreeting
        // 
        userGreeting.AutoEllipsis = true;
        userGreeting.BackColor = Color.Transparent;
        userGreeting.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
        userGreeting.ForeColor = Color.FromArgb(38, 50, 56);
        userGreeting.Location = new Point(274, 64);
        userGreeting.Name = "userGreeting";
        userGreeting.Size = new Size(571, 53);
        userGreeting.TabIndex = 3;
        userGreeting.Text = "Merhaba, Ayşe";
        userGreeting.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // userGreetingSub
        // 
        userGreetingSub.AutoEllipsis = true;
        userGreetingSub.BackColor = Color.Transparent;
        userGreetingSub.Font = new Font("Segoe UI", 10F);
        userGreetingSub.ForeColor = Color.FromArgb(101, 117, 109);
        userGreetingSub.Location = new Point(274, 117);
        userGreetingSub.Name = "userGreetingSub";
        userGreetingSub.Size = new Size(743, 32);
        userGreetingSub.TabIndex = 4;
        userGreetingSub.Text = "Geri dönüşüm yolculuğunuzun özeti • 16 Ekim 2026, Cuma";
        userGreetingSub.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dashboardNewRequest
        // 
        dashboardNewRequest.BackColor = Color.FromArgb(46, 125, 50);
        dashboardNewRequest.FlatAppearance.BorderSize = 0;
        dashboardNewRequest.FlatStyle = FlatStyle.Flat;
        dashboardNewRequest.Font = new Font("Segoe UI", 9F);
        dashboardNewRequest.ForeColor = Color.White;
        dashboardNewRequest.Location = new Point(914, 64);
        dashboardNewRequest.Margin = new Padding(3, 4, 3, 4);
        dashboardNewRequest.Name = "dashboardNewRequest";
        dashboardNewRequest.Size = new Size(194, 51);
        dashboardNewRequest.TabIndex = 5;
        dashboardNewRequest.Text = "Yeni talep oluştur";
        dashboardNewRequest.UseVisualStyleBackColor = false;
        dashboardNewRequest.Click += userRequestNav_Click;
        // 
        // userMetricRow
        // 
        userMetricRow.BackColor = Color.FromArgb(245, 247, 246);
        userMetricRow.Controls.Add(pointsCard);
        userMetricRow.Controls.Add(weightCard);
        userMetricRow.Controls.Add(approvedCard);
        userMetricRow.Controls.Add(pendingCard);
        userMetricRow.Location = new Point(274, 176);
        userMetricRow.Margin = new Padding(3, 4, 3, 4);
        userMetricRow.Name = "userMetricRow";
        userMetricRow.Size = new Size(1029, 165);
        userMetricRow.TabIndex = 6;
        // 
        // pointsCard
        // 
        pointsCard.BackColor = Color.White;
        pointsCard.BorderStyle = BorderStyle.FixedSingle;
        pointsCard.Controls.Add(pointsTitle);
        pointsCard.Controls.Add(pointsValue);
        pointsCard.Controls.Add(pointsFoot);
        pointsCard.Location = new Point(0, 0);
        pointsCard.Margin = new Padding(3, 4, 3, 4);
        pointsCard.Name = "pointsCard";
        pointsCard.Size = new Size(217, 149);
        pointsCard.TabIndex = 0;
        // 
        // pointsTitle
        // 
        pointsTitle.AutoEllipsis = true;
        pointsTitle.BackColor = Color.Transparent;
        pointsTitle.Font = new Font("Segoe UI", 10F);
        pointsTitle.ForeColor = Color.FromArgb(101, 117, 109);
        pointsTitle.Location = new Point(16, 13);
        pointsTitle.Name = "pointsTitle";
        pointsTitle.Size = new Size(189, 27);
        pointsTitle.TabIndex = 0;
        pointsTitle.Text = "Kazanılan puan";
        pointsTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pointsValue
        // 
        pointsValue.AutoEllipsis = true;
        pointsValue.BackColor = Color.Transparent;
        pointsValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        pointsValue.ForeColor = Color.FromArgb(38, 50, 56);
        pointsValue.Location = new Point(16, 45);
        pointsValue.Name = "pointsValue";
        pointsValue.Size = new Size(189, 53);
        pointsValue.TabIndex = 1;
        pointsValue.Text = "260";
        pointsValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pointsFoot
        // 
        pointsFoot.AutoEllipsis = true;
        pointsFoot.BackColor = Color.Transparent;
        pointsFoot.Font = new Font("Segoe UI", 8F);
        pointsFoot.ForeColor = Color.FromArgb(101, 117, 109);
        pointsFoot.Location = new Point(16, 109);
        pointsFoot.Name = "pointsFoot";
        pointsFoot.Size = new Size(189, 24);
        pointsFoot.TabIndex = 2;
        pointsFoot.Text = "Yalnızca onaylanan talepler";
        pointsFoot.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // weightCard
        // 
        weightCard.BackColor = Color.White;
        weightCard.BorderStyle = BorderStyle.FixedSingle;
        weightCard.Controls.Add(weightTitle);
        weightCard.Controls.Add(weightValue);
        weightCard.Controls.Add(weightFoot);
        weightCard.Location = new Point(231, 0);
        weightCard.Margin = new Padding(3, 4, 3, 4);
        weightCard.Name = "weightCard";
        weightCard.Size = new Size(217, 149);
        weightCard.TabIndex = 1;
        // 
        // weightTitle
        // 
        weightTitle.AutoEllipsis = true;
        weightTitle.BackColor = Color.Transparent;
        weightTitle.Font = new Font("Segoe UI", 10F);
        weightTitle.ForeColor = Color.FromArgb(101, 117, 109);
        weightTitle.Location = new Point(16, 13);
        weightTitle.Name = "weightTitle";
        weightTitle.Size = new Size(189, 27);
        weightTitle.TabIndex = 0;
        weightTitle.Text = "Geri dönüştürülen";
        weightTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // weightValue
        // 
        weightValue.AutoEllipsis = true;
        weightValue.BackColor = Color.Transparent;
        weightValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        weightValue.ForeColor = Color.FromArgb(38, 50, 56);
        weightValue.Location = new Point(16, 45);
        weightValue.Name = "weightValue";
        weightValue.Size = new Size(189, 53);
        weightValue.TabIndex = 1;
        weightValue.Text = "34 kg";
        weightValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // weightFoot
        // 
        weightFoot.AutoEllipsis = true;
        weightFoot.BackColor = Color.Transparent;
        weightFoot.Font = new Font("Segoe UI", 8F);
        weightFoot.ForeColor = Color.FromArgb(101, 117, 109);
        weightFoot.Location = new Point(16, 109);
        weightFoot.Name = "weightFoot";
        weightFoot.Size = new Size(189, 24);
        weightFoot.TabIndex = 2;
        weightFoot.Text = "4 farklı atık kategorisi";
        weightFoot.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // approvedCard
        // 
        approvedCard.BackColor = Color.White;
        approvedCard.BorderStyle = BorderStyle.FixedSingle;
        approvedCard.Controls.Add(approvedTitle);
        approvedCard.Controls.Add(approvedValue);
        approvedCard.Controls.Add(approvedFoot);
        approvedCard.Location = new Point(462, 0);
        approvedCard.Margin = new Padding(3, 4, 3, 4);
        approvedCard.Name = "approvedCard";
        approvedCard.Size = new Size(217, 149);
        approvedCard.TabIndex = 2;
        // 
        // approvedTitle
        // 
        approvedTitle.AutoEllipsis = true;
        approvedTitle.BackColor = Color.Transparent;
        approvedTitle.Font = new Font("Segoe UI", 10F);
        approvedTitle.ForeColor = Color.FromArgb(101, 117, 109);
        approvedTitle.Location = new Point(16, 13);
        approvedTitle.Name = "approvedTitle";
        approvedTitle.Size = new Size(189, 27);
        approvedTitle.TabIndex = 0;
        approvedTitle.Text = "Onaylanan talepler";
        approvedTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // approvedValue
        // 
        approvedValue.AutoEllipsis = true;
        approvedValue.BackColor = Color.Transparent;
        approvedValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        approvedValue.ForeColor = Color.FromArgb(38, 50, 56);
        approvedValue.Location = new Point(16, 45);
        approvedValue.Name = "approvedValue";
        approvedValue.Size = new Size(189, 53);
        approvedValue.TabIndex = 1;
        approvedValue.Text = "4";
        approvedValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // approvedFoot
        // 
        approvedFoot.AutoEllipsis = true;
        approvedFoot.BackColor = Color.Transparent;
        approvedFoot.Font = new Font("Segoe UI", 8F);
        approvedFoot.ForeColor = Color.FromArgb(101, 117, 109);
        approvedFoot.Location = new Point(16, 109);
        approvedFoot.Name = "approvedFoot";
        approvedFoot.Size = new Size(189, 24);
        approvedFoot.TabIndex = 2;
        approvedFoot.Text = "1 bekliyor • 1 reddedildi";
        approvedFoot.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pendingCard
        // 
        pendingCard.BackColor = Color.White;
        pendingCard.BorderStyle = BorderStyle.FixedSingle;
        pendingCard.Controls.Add(pendingTitle);
        pendingCard.Controls.Add(pendingValue);
        pendingCard.Controls.Add(pendingFoot);
        pendingCard.Location = new Point(693, 0);
        pendingCard.Margin = new Padding(3, 4, 3, 4);
        pendingCard.Name = "pendingCard";
        pendingCard.Size = new Size(217, 149);
        pendingCard.TabIndex = 3;
        // 
        // pendingTitle
        // 
        pendingTitle.AutoEllipsis = true;
        pendingTitle.BackColor = Color.Transparent;
        pendingTitle.Font = new Font("Segoe UI", 10F);
        pendingTitle.ForeColor = Color.FromArgb(101, 117, 109);
        pendingTitle.Location = new Point(16, 13);
        pendingTitle.Name = "pendingTitle";
        pendingTitle.Size = new Size(189, 27);
        pendingTitle.TabIndex = 0;
        pendingTitle.Text = "Bekleyen talep";
        pendingTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pendingValue
        // 
        pendingValue.AutoEllipsis = true;
        pendingValue.BackColor = Color.Transparent;
        pendingValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        pendingValue.ForeColor = Color.FromArgb(38, 50, 56);
        pendingValue.Location = new Point(16, 45);
        pendingValue.Name = "pendingValue";
        pendingValue.Size = new Size(189, 53);
        pendingValue.TabIndex = 1;
        pendingValue.Text = "1";
        pendingValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pendingFoot
        // 
        pendingFoot.AutoEllipsis = true;
        pendingFoot.BackColor = Color.Transparent;
        pendingFoot.Font = new Font("Segoe UI", 8F);
        pendingFoot.ForeColor = Color.FromArgb(101, 117, 109);
        pendingFoot.Location = new Point(16, 109);
        pendingFoot.Name = "pendingFoot";
        pendingFoot.Size = new Size(189, 24);
        pendingFoot.TabIndex = 2;
        pendingFoot.Text = "50 puan onay bekliyor";
        pendingFoot.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // userGoalCard
        // 
        userGoalCard.BackColor = Color.White;
        userGoalCard.BorderStyle = BorderStyle.FixedSingle;
        userGoalCard.Controls.Add(userGoalTitle);
        userGoalCard.Controls.Add(userGoalText);
        userGoalCard.Location = new Point(274, 373);
        userGoalCard.Margin = new Padding(3, 4, 3, 4);
        userGoalCard.Name = "userGoalCard";
        userGoalCard.Size = new Size(651, 226);
        userGoalCard.TabIndex = 7;
        // 
        // userGoalTitle
        // 
        userGoalTitle.AutoEllipsis = true;
        userGoalTitle.BackColor = Color.Transparent;
        userGoalTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        userGoalTitle.ForeColor = Color.FromArgb(38, 50, 56);
        userGoalTitle.Location = new Point(21, 21);
        userGoalTitle.Name = "userGoalTitle";
        userGoalTitle.Size = new Size(606, 37);
        userGoalTitle.TabIndex = 0;
        userGoalTitle.Text = "Aylık geri dönüşüm hedefi";
        userGoalTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // userGoalText
        // 
        userGoalText.AutoEllipsis = true;
        userGoalText.BackColor = Color.Transparent;
        userGoalText.Font = new Font("Segoe UI", 11F);
        userGoalText.ForeColor = Color.FromArgb(101, 117, 109);
        userGoalText.Location = new Point(21, 77);
        userGoalText.Name = "userGoalText";
        userGoalText.Size = new Size(606, 120);
        userGoalText.TabIndex = 1;
        userGoalText.Text = "Bu ay 34 kg geri dönüştürdünüz.\n\n50 kg hedefin %68'i tamamlandı.";
        userGoalText.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // userRecentCard
        // 
        userRecentCard.BackColor = Color.White;
        userRecentCard.BorderStyle = BorderStyle.FixedSingle;
        userRecentCard.Controls.Add(userRecentTitle);
        userRecentCard.Controls.Add(userRecentText);
        userRecentCard.Location = new Point(949, 373);
        userRecentCard.Margin = new Padding(3, 4, 3, 4);
        userRecentCard.Name = "userRecentCard";
        userRecentCard.Size = new Size(354, 319);
        userRecentCard.TabIndex = 8;
        // 
        // userRecentTitle
        // 
        userRecentTitle.AutoEllipsis = true;
        userRecentTitle.BackColor = Color.Transparent;
        userRecentTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        userRecentTitle.ForeColor = Color.FromArgb(38, 50, 56);
        userRecentTitle.Location = new Point(21, 21);
        userRecentTitle.Name = "userRecentTitle";
        userRecentTitle.Size = new Size(309, 37);
        userRecentTitle.TabIndex = 0;
        userRecentTitle.Text = "Son talepler";
        userRecentTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // userRecentText
        // 
        userRecentText.AutoEllipsis = true;
        userRecentText.BackColor = Color.Transparent;
        userRecentText.Font = new Font("Segoe UI", 10F);
        userRecentText.ForeColor = Color.FromArgb(101, 117, 109);
        userRecentText.Location = new Point(21, 77);
        userRecentText.Name = "userRecentText";
        userRecentText.Size = new Size(309, 187);
        userRecentText.TabIndex = 1;
        userRecentText.Text = "TLP-0128 • Plastik • Bekliyor\nTLP-0127 • Kâğıt • Onaylandı\nTLP-0124 • Cam • Onaylandı";
        userRecentText.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pageNewRequest
        // 
        pageNewRequest.BackColor = Color.FromArgb(245, 247, 246);
        pageNewRequest.Controls.Add(nrSidebar);
        pageNewRequest.Controls.Add(nrWindowTitle);
        pageNewRequest.Controls.Add(nrStatus);
        pageNewRequest.Controls.Add(requestTitle);
        pageNewRequest.Controls.Add(requestSubtitle);
        pageNewRequest.Controls.Add(requestCard);
        pageNewRequest.Location = new Point(4, 29);
        pageNewRequest.Margin = new Padding(3, 4, 3, 4);
        pageNewRequest.Name = "pageNewRequest";
        pageNewRequest.Size = new Size(221, 100);
        pageNewRequest.TabIndex = 3;
        pageNewRequest.Text = "04 · Yeni Geri Dönüşüm Talebi";
        // 
        // nrSidebar
        // 
        nrSidebar.BackColor = Color.FromArgb(23, 61, 42);
        nrSidebar.Controls.Add(nrBrand);
        nrSidebar.Controls.Add(nrSection);
        nrSidebar.Controls.Add(nrDashboardNav);
        nrSidebar.Controls.Add(nrRequestNav);
        nrSidebar.Controls.Add(nrHistoryNav);
        nrSidebar.Controls.Add(nrProfile);
        nrSidebar.Controls.Add(nrLogout);
        nrSidebar.Location = new Point(0, 0);
        nrSidebar.Margin = new Padding(3, 4, 3, 4);
        nrSidebar.Name = "nrSidebar";
        nrSidebar.Size = new Size(238, 955);
        nrSidebar.TabIndex = 0;
        // 
        // nrBrand
        // 
        nrBrand.AutoEllipsis = true;
        nrBrand.BackColor = Color.Transparent;
        nrBrand.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        nrBrand.ForeColor = Color.White;
        nrBrand.Location = new Point(18, 24);
        nrBrand.Name = "nrBrand";
        nrBrand.Size = new Size(200, 51);
        nrBrand.TabIndex = 0;
        nrBrand.Text = "♻  EcoTrack";
        nrBrand.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // nrSection
        // 
        nrSection.AutoEllipsis = true;
        nrSection.BackColor = Color.Transparent;
        nrSection.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        nrSection.ForeColor = Color.FromArgb(194, 212, 199);
        nrSection.Location = new Point(18, 104);
        nrSection.Name = "nrSection";
        nrSection.Size = new Size(200, 29);
        nrSection.TabIndex = 1;
        nrSection.Text = "KİŞİSEL ALAN";
        nrSection.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // nrDashboardNav
        // 
        nrDashboardNav.BackColor = Color.FromArgb(23, 61, 42);
        nrDashboardNav.FlatAppearance.BorderSize = 0;
        nrDashboardNav.FlatStyle = FlatStyle.Flat;
        nrDashboardNav.Font = new Font("Segoe UI", 9F);
        nrDashboardNav.ForeColor = Color.FromArgb(194, 212, 199);
        nrDashboardNav.Location = new Point(14, 147);
        nrDashboardNav.Margin = new Padding(3, 4, 3, 4);
        nrDashboardNav.Name = "nrDashboardNav";
        nrDashboardNav.Size = new Size(210, 56);
        nrDashboardNav.TabIndex = 2;
        nrDashboardNav.Text = "Kullanıcı Paneli";
        nrDashboardNav.UseVisualStyleBackColor = false;
        nrDashboardNav.Click += userDashboardNav_Click;
        // 
        // nrRequestNav
        // 
        nrRequestNav.BackColor = Color.FromArgb(43, 88, 61);
        nrRequestNav.FlatAppearance.BorderSize = 0;
        nrRequestNav.FlatStyle = FlatStyle.Flat;
        nrRequestNav.Font = new Font("Segoe UI", 9F);
        nrRequestNav.ForeColor = Color.White;
        nrRequestNav.Location = new Point(14, 211);
        nrRequestNav.Margin = new Padding(3, 4, 3, 4);
        nrRequestNav.Name = "nrRequestNav";
        nrRequestNav.Size = new Size(210, 56);
        nrRequestNav.TabIndex = 3;
        nrRequestNav.Text = "Yeni Talep";
        nrRequestNav.UseVisualStyleBackColor = false;
        nrRequestNav.Click += userRequestNav_Click;
        // 
        // nrHistoryNav
        // 
        nrHistoryNav.BackColor = Color.FromArgb(23, 61, 42);
        nrHistoryNav.FlatAppearance.BorderSize = 0;
        nrHistoryNav.FlatStyle = FlatStyle.Flat;
        nrHistoryNav.Font = new Font("Segoe UI", 9F);
        nrHistoryNav.ForeColor = Color.FromArgb(194, 212, 199);
        nrHistoryNav.Location = new Point(14, 275);
        nrHistoryNav.Margin = new Padding(3, 4, 3, 4);
        nrHistoryNav.Name = "nrHistoryNav";
        nrHistoryNav.Size = new Size(210, 56);
        nrHistoryNav.TabIndex = 4;
        nrHistoryNav.Text = "Geçmişim ve Puanlarım";
        nrHistoryNav.UseVisualStyleBackColor = false;
        nrHistoryNav.Click += userHistoryNav_Click;
        // 
        // nrProfile
        // 
        nrProfile.AutoEllipsis = true;
        nrProfile.BackColor = Color.Transparent;
        nrProfile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        nrProfile.ForeColor = Color.White;
        nrProfile.Location = new Point(18, 807);
        nrProfile.Name = "nrProfile";
        nrProfile.Size = new Size(201, 60);
        nrProfile.TabIndex = 5;
        nrProfile.Text = "Ayşe Yılmaz\nNormal Kullanıcı";
        nrProfile.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // nrLogout
        // 
        nrLogout.BackColor = Color.FromArgb(23, 61, 42);
        nrLogout.FlatAppearance.BorderSize = 0;
        nrLogout.FlatStyle = FlatStyle.Flat;
        nrLogout.Font = new Font("Segoe UI", 9F);
        nrLogout.ForeColor = Color.FromArgb(194, 212, 199);
        nrLogout.Location = new Point(14, 883);
        nrLogout.Margin = new Padding(3, 4, 3, 4);
        nrLogout.Name = "nrLogout";
        nrLogout.Size = new Size(210, 43);
        nrLogout.TabIndex = 6;
        nrLogout.Text = "Oturumu kapat";
        nrLogout.UseVisualStyleBackColor = false;
        nrLogout.Click += logout_Click;
        // 
        // nrWindowTitle
        // 
        nrWindowTitle.AutoEllipsis = true;
        nrWindowTitle.BackColor = Color.Transparent;
        nrWindowTitle.Font = new Font("Segoe UI", 10F);
        nrWindowTitle.ForeColor = Color.FromArgb(38, 50, 56);
        nrWindowTitle.Location = new Point(258, 11);
        nrWindowTitle.Name = "nrWindowTitle";
        nrWindowTitle.Size = new Size(800, 32);
        nrWindowTitle.TabIndex = 1;
        nrWindowTitle.Text = "EcoTrack – Akıllı Geri Dönüşüm ve Atık Yönetim Sistemi";
        nrWindowTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // nrStatus
        // 
        nrStatus.AutoEllipsis = true;
        nrStatus.BackColor = Color.Transparent;
        nrStatus.Font = new Font("Segoe UI", 9F);
        nrStatus.ForeColor = Color.FromArgb(101, 117, 109);
        nrStatus.Location = new Point(258, 912);
        nrStatus.Name = "nrStatus";
        nrStatus.Size = new Size(549, 27);
        nrStatus.TabIndex = 2;
        nrStatus.Text = "Güvenli oturum • Yetkilendirilmiş erişim";
        nrStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // requestTitle
        // 
        requestTitle.AutoEllipsis = true;
        requestTitle.BackColor = Color.Transparent;
        requestTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
        requestTitle.ForeColor = Color.FromArgb(38, 50, 56);
        requestTitle.Location = new Point(274, 64);
        requestTitle.Name = "requestTitle";
        requestTitle.Size = new Size(743, 53);
        requestTitle.TabIndex = 3;
        requestTitle.Text = "Yeni geri dönüşüm talebi";
        requestTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // requestSubtitle
        // 
        requestSubtitle.AutoEllipsis = true;
        requestSubtitle.BackColor = Color.Transparent;
        requestSubtitle.Font = new Font("Segoe UI", 10F);
        requestSubtitle.ForeColor = Color.FromArgb(101, 117, 109);
        requestSubtitle.Location = new Point(274, 117);
        requestSubtitle.Name = "requestSubtitle";
        requestSubtitle.Size = new Size(800, 32);
        requestSubtitle.TabIndex = 4;
        requestSubtitle.Text = "Atık bilgilerini ve atığın alınacağı adresi girin. * Zorunlu alan";
        requestSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // requestCard
        // 
        requestCard.BackColor = Color.White;
        requestCard.BorderStyle = BorderStyle.FixedSingle;
        requestCard.Controls.Add(requestCardTitle);
        requestCard.Controls.Add(requestCardSub);
        requestCard.Controls.Add(categoryLabel);
        requestCard.Controls.Add(cmbCategory);
        requestCard.Controls.Add(quantityLabel);
        requestCard.Controls.Add(txtQuantity);
        requestCard.Controls.Add(unitLabel);
        requestCard.Controls.Add(cmbUnit);
        requestCard.Controls.Add(addressLabel);
        requestCard.Controls.Add(txtAddress);
        requestCard.Controls.Add(timeLabel);
        requestCard.Controls.Add(txtTime);
        requestCard.Controls.Add(noteLabel);
        requestCard.Controls.Add(txtRequestNote);
        requestCard.Controls.Add(btnCancelRequest);
        requestCard.Controls.Add(btnSubmitRequest);
        requestCard.Location = new Point(274, 171);
        requestCard.Margin = new Padding(3, 4, 3, 4);
        requestCard.Name = "requestCard";
        requestCard.Size = new Size(868, 679);
        requestCard.TabIndex = 5;
        // 
        // requestCardTitle
        // 
        requestCardTitle.AutoEllipsis = true;
        requestCardTitle.BackColor = Color.Transparent;
        requestCardTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        requestCardTitle.ForeColor = Color.FromArgb(38, 50, 56);
        requestCardTitle.Location = new Point(25, 21);
        requestCardTitle.Name = "requestCardTitle";
        requestCardTitle.Size = new Size(789, 37);
        requestCardTitle.TabIndex = 0;
        requestCardTitle.Text = "Talep bilgileri";
        requestCardTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // requestCardSub
        // 
        requestCardSub.AutoEllipsis = true;
        requestCardSub.BackColor = Color.Transparent;
        requestCardSub.Font = new Font("Segoe UI", 9F);
        requestCardSub.ForeColor = Color.FromArgb(101, 117, 109);
        requestCardSub.Location = new Point(25, 59);
        requestCardSub.Name = "requestCardSub";
        requestCardSub.Size = new Size(789, 29);
        requestCardSub.TabIndex = 1;
        requestCardSub.Text = "Bilgilerinizi kontrol edin.";
        requestCardSub.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // categoryLabel
        // 
        categoryLabel.AutoEllipsis = true;
        categoryLabel.BackColor = Color.Transparent;
        categoryLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        categoryLabel.ForeColor = Color.FromArgb(38, 50, 56);
        categoryLabel.Location = new Point(25, 104);
        categoryLabel.Name = "categoryLabel";
        categoryLabel.Size = new Size(789, 24);
        categoryLabel.TabIndex = 2;
        categoryLabel.Text = "Atık kategorisi *";
        categoryLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cmbCategory
        // 
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.Font = new Font("Segoe UI", 10F);
        cmbCategory.Items.AddRange(new object[] { "Plastik", "Kâğıt", "Cam", "Metal", "Elektronik" });
        cmbCategory.Location = new Point(25, 133);
        cmbCategory.Margin = new Padding(3, 4, 3, 4);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(811, 31);
        cmbCategory.TabIndex = 3;
        // 
        // quantityLabel
        // 
        quantityLabel.AutoEllipsis = true;
        quantityLabel.BackColor = Color.Transparent;
        quantityLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        quantityLabel.ForeColor = Color.FromArgb(38, 50, 56);
        quantityLabel.Location = new Point(25, 197);
        quantityLabel.Name = "quantityLabel";
        quantityLabel.Size = new Size(389, 24);
        quantityLabel.TabIndex = 4;
        quantityLabel.Text = "Miktar *";
        quantityLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtQuantity
        // 
        txtQuantity.BorderStyle = BorderStyle.FixedSingle;
        txtQuantity.Font = new Font("Segoe UI", 10F);
        txtQuantity.Location = new Point(25, 227);
        txtQuantity.Margin = new Padding(3, 4, 3, 4);
        txtQuantity.Name = "txtQuantity";
        txtQuantity.Size = new Size(394, 30);
        txtQuantity.TabIndex = 5;
        // 
        // unitLabel
        // 
        unitLabel.AutoEllipsis = true;
        unitLabel.BackColor = Color.Transparent;
        unitLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        unitLabel.ForeColor = Color.FromArgb(38, 50, 56);
        unitLabel.Location = new Point(446, 197);
        unitLabel.Name = "unitLabel";
        unitLabel.Size = new Size(377, 24);
        unitLabel.TabIndex = 6;
        unitLabel.Text = "Birim";
        unitLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cmbUnit
        // 
        cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbUnit.Font = new Font("Segoe UI", 10F);
        cmbUnit.Items.AddRange(new object[] { "kg", "adet" });
        cmbUnit.Location = new Point(446, 227);
        cmbUnit.Margin = new Padding(3, 4, 3, 4);
        cmbUnit.Name = "cmbUnit";
        cmbUnit.Size = new Size(390, 31);
        cmbUnit.TabIndex = 7;
        // 
        // addressLabel
        // 
        addressLabel.AutoEllipsis = true;
        addressLabel.BackColor = Color.Transparent;
        addressLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        addressLabel.ForeColor = Color.FromArgb(38, 50, 56);
        addressLabel.Location = new Point(25, 293);
        addressLabel.Name = "addressLabel";
        addressLabel.Size = new Size(800, 24);
        addressLabel.TabIndex = 8;
        addressLabel.Text = "Toplama adresi *";
        addressLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtAddress
        // 
        txtAddress.BorderStyle = BorderStyle.FixedSingle;
        txtAddress.Font = new Font("Segoe UI", 10F);
        txtAddress.Location = new Point(25, 323);
        txtAddress.Margin = new Padding(3, 4, 3, 4);
        txtAddress.Name = "txtAddress";
        txtAddress.Size = new Size(811, 30);
        txtAddress.TabIndex = 9;
        // 
        // timeLabel
        // 
        timeLabel.AutoEllipsis = true;
        timeLabel.BackColor = Color.Transparent;
        timeLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        timeLabel.ForeColor = Color.FromArgb(38, 50, 56);
        timeLabel.Location = new Point(25, 389);
        timeLabel.Name = "timeLabel";
        timeLabel.Size = new Size(394, 24);
        timeLabel.TabIndex = 10;
        timeLabel.Text = "Uygun zaman aralığı";
        timeLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtTime
        // 
        txtTime.BorderStyle = BorderStyle.FixedSingle;
        txtTime.Font = new Font("Segoe UI", 10F);
        txtTime.Location = new Point(25, 419);
        txtTime.Margin = new Padding(3, 4, 3, 4);
        txtTime.Name = "txtTime";
        txtTime.Size = new Size(394, 30);
        txtTime.TabIndex = 11;
        txtTime.Text = "13.00–17.00";
        // 
        // noteLabel
        // 
        noteLabel.AutoEllipsis = true;
        noteLabel.BackColor = Color.Transparent;
        noteLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        noteLabel.ForeColor = Color.FromArgb(38, 50, 56);
        noteLabel.Location = new Point(25, 485);
        noteLabel.Name = "noteLabel";
        noteLabel.Size = new Size(800, 24);
        noteLabel.TabIndex = 12;
        noteLabel.Text = "Not (isteğe bağlı)";
        noteLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtRequestNote
        // 
        txtRequestNote.BorderStyle = BorderStyle.FixedSingle;
        txtRequestNote.Font = new Font("Segoe UI", 10F);
        txtRequestNote.Location = new Point(25, 515);
        txtRequestNote.Margin = new Padding(3, 4, 3, 4);
        txtRequestNote.Name = "txtRequestNote";
        txtRequestNote.Size = new Size(811, 30);
        txtRequestNote.TabIndex = 13;
        // 
        // btnCancelRequest
        // 
        btnCancelRequest.BackColor = Color.White;
        btnCancelRequest.FlatAppearance.BorderSize = 0;
        btnCancelRequest.FlatStyle = FlatStyle.Flat;
        btnCancelRequest.Font = new Font("Segoe UI", 9F);
        btnCancelRequest.ForeColor = Color.FromArgb(38, 50, 56);
        btnCancelRequest.Location = new Point(589, 611);
        btnCancelRequest.Margin = new Padding(3, 4, 3, 4);
        btnCancelRequest.Name = "btnCancelRequest";
        btnCancelRequest.Size = new Size(109, 48);
        btnCancelRequest.TabIndex = 14;
        btnCancelRequest.Text = "İptal";
        btnCancelRequest.UseVisualStyleBackColor = false;
        btnCancelRequest.Click += userDashboardNav_Click;
        // 
        // btnSubmitRequest
        // 
        btnSubmitRequest.BackColor = Color.FromArgb(46, 125, 50);
        btnSubmitRequest.FlatAppearance.BorderSize = 0;
        btnSubmitRequest.FlatStyle = FlatStyle.Flat;
        btnSubmitRequest.Font = new Font("Segoe UI", 9F);
        btnSubmitRequest.ForeColor = Color.White;
        btnSubmitRequest.Location = new Point(709, 611);
        btnSubmitRequest.Margin = new Padding(3, 4, 3, 4);
        btnSubmitRequest.Name = "btnSubmitRequest";
        btnSubmitRequest.Size = new Size(128, 48);
        btnSubmitRequest.TabIndex = 15;
        btnSubmitRequest.Text = "Talebi gönder";
        btnSubmitRequest.UseVisualStyleBackColor = false;
        btnSubmitRequest.Click += btnSubmitRequest_Click;
        // 
        // pageHistory
        // 
        pageHistory.BackColor = Color.FromArgb(245, 247, 246);
        pageHistory.Controls.Add(uhSidebar);
        pageHistory.Controls.Add(uhWindowTitle);
        pageHistory.Controls.Add(uhStatus);
        pageHistory.Controls.Add(historyTitle);
        pageHistory.Controls.Add(historySubtitle);
        pageHistory.Controls.Add(historyMetric);
        pageHistory.Controls.Add(historyGrid);
        pageHistory.Location = new Point(4, 29);
        pageHistory.Margin = new Padding(3, 4, 3, 4);
        pageHistory.Name = "pageHistory";
        pageHistory.Size = new Size(221, 100);
        pageHistory.TabIndex = 4;
        pageHistory.Text = "05 · Geçmişim ve Puanlarım";
        // 
        // uhSidebar
        // 
        uhSidebar.BackColor = Color.FromArgb(23, 61, 42);
        uhSidebar.Controls.Add(uhBrand);
        uhSidebar.Controls.Add(uhSection);
        uhSidebar.Controls.Add(uhDashboardNav);
        uhSidebar.Controls.Add(uhRequestNav);
        uhSidebar.Controls.Add(uhHistoryNav);
        uhSidebar.Controls.Add(uhProfile);
        uhSidebar.Controls.Add(uhLogout);
        uhSidebar.Location = new Point(0, 0);
        uhSidebar.Margin = new Padding(3, 4, 3, 4);
        uhSidebar.Name = "uhSidebar";
        uhSidebar.Size = new Size(238, 955);
        uhSidebar.TabIndex = 0;
        // 
        // uhBrand
        // 
        uhBrand.AutoEllipsis = true;
        uhBrand.BackColor = Color.Transparent;
        uhBrand.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        uhBrand.ForeColor = Color.White;
        uhBrand.Location = new Point(18, 24);
        uhBrand.Name = "uhBrand";
        uhBrand.Size = new Size(200, 51);
        uhBrand.TabIndex = 0;
        uhBrand.Text = "♻  EcoTrack";
        uhBrand.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // uhSection
        // 
        uhSection.AutoEllipsis = true;
        uhSection.BackColor = Color.Transparent;
        uhSection.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        uhSection.ForeColor = Color.FromArgb(194, 212, 199);
        uhSection.Location = new Point(18, 104);
        uhSection.Name = "uhSection";
        uhSection.Size = new Size(200, 29);
        uhSection.TabIndex = 1;
        uhSection.Text = "KİŞİSEL ALAN";
        uhSection.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // uhDashboardNav
        // 
        uhDashboardNav.BackColor = Color.FromArgb(23, 61, 42);
        uhDashboardNav.FlatAppearance.BorderSize = 0;
        uhDashboardNav.FlatStyle = FlatStyle.Flat;
        uhDashboardNav.Font = new Font("Segoe UI", 9F);
        uhDashboardNav.ForeColor = Color.FromArgb(194, 212, 199);
        uhDashboardNav.Location = new Point(14, 147);
        uhDashboardNav.Margin = new Padding(3, 4, 3, 4);
        uhDashboardNav.Name = "uhDashboardNav";
        uhDashboardNav.Size = new Size(210, 56);
        uhDashboardNav.TabIndex = 2;
        uhDashboardNav.Text = "Kullanıcı Paneli";
        uhDashboardNav.UseVisualStyleBackColor = false;
        uhDashboardNav.Click += userDashboardNav_Click;
        // 
        // uhRequestNav
        // 
        uhRequestNav.BackColor = Color.FromArgb(23, 61, 42);
        uhRequestNav.FlatAppearance.BorderSize = 0;
        uhRequestNav.FlatStyle = FlatStyle.Flat;
        uhRequestNav.Font = new Font("Segoe UI", 9F);
        uhRequestNav.ForeColor = Color.FromArgb(194, 212, 199);
        uhRequestNav.Location = new Point(14, 211);
        uhRequestNav.Margin = new Padding(3, 4, 3, 4);
        uhRequestNav.Name = "uhRequestNav";
        uhRequestNav.Size = new Size(210, 56);
        uhRequestNav.TabIndex = 3;
        uhRequestNav.Text = "Yeni Talep";
        uhRequestNav.UseVisualStyleBackColor = false;
        uhRequestNav.Click += userRequestNav_Click;
        // 
        // uhHistoryNav
        // 
        uhHistoryNav.BackColor = Color.FromArgb(43, 88, 61);
        uhHistoryNav.FlatAppearance.BorderSize = 0;
        uhHistoryNav.FlatStyle = FlatStyle.Flat;
        uhHistoryNav.Font = new Font("Segoe UI", 9F);
        uhHistoryNav.ForeColor = Color.White;
        uhHistoryNav.Location = new Point(14, 275);
        uhHistoryNav.Margin = new Padding(3, 4, 3, 4);
        uhHistoryNav.Name = "uhHistoryNav";
        uhHistoryNav.Size = new Size(210, 56);
        uhHistoryNav.TabIndex = 4;
        uhHistoryNav.Text = "Geçmişim ve Puanlarım";
        uhHistoryNav.UseVisualStyleBackColor = false;
        uhHistoryNav.Click += userHistoryNav_Click;
        // 
        // uhProfile
        // 
        uhProfile.AutoEllipsis = true;
        uhProfile.BackColor = Color.Transparent;
        uhProfile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        uhProfile.ForeColor = Color.White;
        uhProfile.Location = new Point(18, 807);
        uhProfile.Name = "uhProfile";
        uhProfile.Size = new Size(201, 60);
        uhProfile.TabIndex = 5;
        uhProfile.Text = "Ayşe Yılmaz\nNormal Kullanıcı";
        uhProfile.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // uhLogout
        // 
        uhLogout.BackColor = Color.FromArgb(23, 61, 42);
        uhLogout.FlatAppearance.BorderSize = 0;
        uhLogout.FlatStyle = FlatStyle.Flat;
        uhLogout.Font = new Font("Segoe UI", 9F);
        uhLogout.ForeColor = Color.FromArgb(194, 212, 199);
        uhLogout.Location = new Point(14, 883);
        uhLogout.Margin = new Padding(3, 4, 3, 4);
        uhLogout.Name = "uhLogout";
        uhLogout.Size = new Size(210, 43);
        uhLogout.TabIndex = 6;
        uhLogout.Text = "Oturumu kapat";
        uhLogout.UseVisualStyleBackColor = false;
        uhLogout.Click += logout_Click;
        // 
        // uhWindowTitle
        // 
        uhWindowTitle.AutoEllipsis = true;
        uhWindowTitle.BackColor = Color.Transparent;
        uhWindowTitle.Font = new Font("Segoe UI", 10F);
        uhWindowTitle.ForeColor = Color.FromArgb(38, 50, 56);
        uhWindowTitle.Location = new Point(258, 11);
        uhWindowTitle.Name = "uhWindowTitle";
        uhWindowTitle.Size = new Size(800, 32);
        uhWindowTitle.TabIndex = 1;
        uhWindowTitle.Text = "EcoTrack – Akıllı Geri Dönüşüm ve Atık Yönetim Sistemi";
        uhWindowTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // uhStatus
        // 
        uhStatus.AutoEllipsis = true;
        uhStatus.BackColor = Color.Transparent;
        uhStatus.Font = new Font("Segoe UI", 9F);
        uhStatus.ForeColor = Color.FromArgb(101, 117, 109);
        uhStatus.Location = new Point(258, 912);
        uhStatus.Name = "uhStatus";
        uhStatus.Size = new Size(549, 27);
        uhStatus.TabIndex = 2;
        uhStatus.Text = "Güvenli oturum • Yetkilendirilmiş erişim";
        uhStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // historyTitle
        // 
        historyTitle.AutoEllipsis = true;
        historyTitle.BackColor = Color.Transparent;
        historyTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
        historyTitle.ForeColor = Color.FromArgb(38, 50, 56);
        historyTitle.Location = new Point(274, 64);
        historyTitle.Name = "historyTitle";
        historyTitle.Size = new Size(743, 53);
        historyTitle.TabIndex = 3;
        historyTitle.Text = "Geçmişim ve puanlarım";
        historyTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // historySubtitle
        // 
        historySubtitle.AutoEllipsis = true;
        historySubtitle.BackColor = Color.Transparent;
        historySubtitle.Font = new Font("Segoe UI", 10F);
        historySubtitle.ForeColor = Color.FromArgb(101, 117, 109);
        historySubtitle.Location = new Point(274, 117);
        historySubtitle.Name = "historySubtitle";
        historySubtitle.Size = new Size(800, 32);
        historySubtitle.TabIndex = 4;
        historySubtitle.Text = "Taleplerinizin durumunu ve kazandığınız puanları görüntüleyin.";
        historySubtitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // historyMetric
        // 
        historyMetric.BackColor = Color.White;
        historyMetric.BorderStyle = BorderStyle.FixedSingle;
        historyMetric.Controls.Add(historyMetricTitle);
        historyMetric.Controls.Add(historyMetricValue);
        historyMetric.Controls.Add(historyMetricFoot);
        historyMetric.Location = new Point(274, 171);
        historyMetric.Margin = new Padding(3, 4, 3, 4);
        historyMetric.Name = "historyMetric";
        historyMetric.Size = new Size(240, 149);
        historyMetric.TabIndex = 5;
        // 
        // historyMetricTitle
        // 
        historyMetricTitle.AutoEllipsis = true;
        historyMetricTitle.BackColor = Color.Transparent;
        historyMetricTitle.Font = new Font("Segoe UI", 10F);
        historyMetricTitle.ForeColor = Color.FromArgb(101, 117, 109);
        historyMetricTitle.Location = new Point(16, 16);
        historyMetricTitle.Name = "historyMetricTitle";
        historyMetricTitle.Size = new Size(206, 27);
        historyMetricTitle.TabIndex = 0;
        historyMetricTitle.Text = "Toplam puan";
        historyMetricTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // historyMetricValue
        // 
        historyMetricValue.AutoEllipsis = true;
        historyMetricValue.BackColor = Color.Transparent;
        historyMetricValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        historyMetricValue.ForeColor = Color.FromArgb(38, 50, 56);
        historyMetricValue.Location = new Point(16, 48);
        historyMetricValue.Name = "historyMetricValue";
        historyMetricValue.Size = new Size(206, 51);
        historyMetricValue.TabIndex = 1;
        historyMetricValue.Text = "260";
        historyMetricValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // historyMetricFoot
        // 
        historyMetricFoot.AutoEllipsis = true;
        historyMetricFoot.BackColor = Color.Transparent;
        historyMetricFoot.Font = new Font("Segoe UI", 8F);
        historyMetricFoot.ForeColor = Color.FromArgb(101, 117, 109);
        historyMetricFoot.Location = new Point(16, 109);
        historyMetricFoot.Name = "historyMetricFoot";
        historyMetricFoot.Size = new Size(206, 24);
        historyMetricFoot.TabIndex = 2;
        historyMetricFoot.Text = "Onaylanan taleplerlerden";
        historyMetricFoot.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // historyGrid
        // 
        historyGrid.AllowUserToAddRows = false;
        historyGrid.AllowUserToDeleteRows = false;
        historyGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        historyGrid.BackgroundColor = Color.White;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 248);
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(101, 117, 109);
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        historyGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        historyGrid.ColumnHeadersHeight = 36;
        historyGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        historyGrid.Columns.AddRange(new DataGridViewColumn[] { historyGridColumn0, historyGridColumn1, historyGridColumn2, historyGridColumn3, historyGridColumn4, historyGridColumn5 });
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = SystemColors.Window;
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(234, 243, 235);
        dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(38, 50, 56);
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        historyGrid.DefaultCellStyle = dataGridViewCellStyle2;
        historyGrid.EnableHeadersVisualStyles = false;
        historyGrid.GridColor = Color.FromArgb(224, 231, 226);
        historyGrid.Location = new Point(274, 352);
        historyGrid.Margin = new Padding(3, 4, 3, 4);
        historyGrid.Name = "historyGrid";
        historyGrid.ReadOnly = true;
        historyGrid.RowHeadersVisible = false;
        historyGrid.RowHeadersWidth = 51;
        historyGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        historyGrid.Size = new Size(1029, 467);
        historyGrid.TabIndex = 6;
        // 
        // historyGridColumn0
        // 
        historyGridColumn0.HeaderText = "Talep no";
        historyGridColumn0.MinimumWidth = 6;
        historyGridColumn0.Name = "historyGridColumn0";
        historyGridColumn0.ReadOnly = true;
        // 
        // historyGridColumn1
        // 
        historyGridColumn1.HeaderText = "Tarih";
        historyGridColumn1.MinimumWidth = 6;
        historyGridColumn1.Name = "historyGridColumn1";
        historyGridColumn1.ReadOnly = true;
        // 
        // historyGridColumn2
        // 
        historyGridColumn2.HeaderText = "Kategori";
        historyGridColumn2.MinimumWidth = 6;
        historyGridColumn2.Name = "historyGridColumn2";
        historyGridColumn2.ReadOnly = true;
        // 
        // historyGridColumn3
        // 
        historyGridColumn3.HeaderText = "Miktar";
        historyGridColumn3.MinimumWidth = 6;
        historyGridColumn3.Name = "historyGridColumn3";
        historyGridColumn3.ReadOnly = true;
        // 
        // historyGridColumn4
        // 
        historyGridColumn4.HeaderText = "Durum";
        historyGridColumn4.MinimumWidth = 6;
        historyGridColumn4.Name = "historyGridColumn4";
        historyGridColumn4.ReadOnly = true;
        // 
        // historyGridColumn5
        // 
        historyGridColumn5.HeaderText = "Puan";
        historyGridColumn5.MinimumWidth = 6;
        historyGridColumn5.Name = "historyGridColumn5";
        historyGridColumn5.ReadOnly = true;
        // 
        // pageAdminDashboard
        // 
        pageAdminDashboard.BackColor = Color.FromArgb(245, 247, 246);
        pageAdminDashboard.Controls.Add(adSidebar);
        pageAdminDashboard.Controls.Add(adWindowTitle);
        pageAdminDashboard.Controls.Add(adStatus);
        pageAdminDashboard.Controls.Add(adminDashboardTitle);
        pageAdminDashboard.Controls.Add(adminDashboardSub);
        pageAdminDashboard.Controls.Add(dashboardReviewRequests);
        pageAdminDashboard.Controls.Add(adminMetricRow);
        pageAdminDashboard.Controls.Add(adminRecentCard);
        pageAdminDashboard.Controls.Add(adminSummaryCard);
        pageAdminDashboard.Location = new Point(4, 29);
        pageAdminDashboard.Margin = new Padding(3, 4, 3, 4);
        pageAdminDashboard.Name = "pageAdminDashboard";
        pageAdminDashboard.Size = new Size(221, 100);
        pageAdminDashboard.TabIndex = 5;
        pageAdminDashboard.Text = "06 · Yönetici Paneli";
        // 
        // adSidebar
        // 
        adSidebar.BackColor = Color.FromArgb(23, 61, 42);
        adSidebar.Controls.Add(adBrand);
        adSidebar.Controls.Add(adSection);
        adSidebar.Controls.Add(adDashboardNav);
        adSidebar.Controls.Add(adRequestsNav);
        adSidebar.Controls.Add(adCategoriesNav);
        adSidebar.Controls.Add(adProfile);
        adSidebar.Controls.Add(adLogout);
        adSidebar.Location = new Point(0, 0);
        adSidebar.Margin = new Padding(3, 4, 3, 4);
        adSidebar.Name = "adSidebar";
        adSidebar.Size = new Size(238, 955);
        adSidebar.TabIndex = 0;
        // 
        // adBrand
        // 
        adBrand.AutoEllipsis = true;
        adBrand.BackColor = Color.Transparent;
        adBrand.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        adBrand.ForeColor = Color.White;
        adBrand.Location = new Point(18, 24);
        adBrand.Name = "adBrand";
        adBrand.Size = new Size(200, 51);
        adBrand.TabIndex = 0;
        adBrand.Text = "♻  EcoTrack";
        adBrand.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adSection
        // 
        adSection.AutoEllipsis = true;
        adSection.BackColor = Color.Transparent;
        adSection.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        adSection.ForeColor = Color.FromArgb(194, 212, 199);
        adSection.Location = new Point(18, 104);
        adSection.Name = "adSection";
        adSection.Size = new Size(200, 29);
        adSection.TabIndex = 1;
        adSection.Text = "YÖNETİM ALANI";
        adSection.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adDashboardNav
        // 
        adDashboardNav.BackColor = Color.FromArgb(43, 88, 61);
        adDashboardNav.FlatAppearance.BorderSize = 0;
        adDashboardNav.FlatStyle = FlatStyle.Flat;
        adDashboardNav.Font = new Font("Segoe UI", 9F);
        adDashboardNav.ForeColor = Color.White;
        adDashboardNav.Location = new Point(14, 147);
        adDashboardNav.Margin = new Padding(3, 4, 3, 4);
        adDashboardNav.Name = "adDashboardNav";
        adDashboardNav.Size = new Size(210, 56);
        adDashboardNav.TabIndex = 2;
        adDashboardNav.Text = "Yönetici Paneli";
        adDashboardNav.UseVisualStyleBackColor = false;
        adDashboardNav.Click += adminDashboardNav_Click;
        // 
        // adRequestsNav
        // 
        adRequestsNav.BackColor = Color.FromArgb(23, 61, 42);
        adRequestsNav.FlatAppearance.BorderSize = 0;
        adRequestsNav.FlatStyle = FlatStyle.Flat;
        adRequestsNav.Font = new Font("Segoe UI", 9F);
        adRequestsNav.ForeColor = Color.FromArgb(194, 212, 199);
        adRequestsNav.Location = new Point(14, 211);
        adRequestsNav.Margin = new Padding(3, 4, 3, 4);
        adRequestsNav.Name = "adRequestsNav";
        adRequestsNav.Size = new Size(210, 56);
        adRequestsNav.TabIndex = 3;
        adRequestsNav.Text = "Talep Yönetimi";
        adRequestsNav.UseVisualStyleBackColor = false;
        adRequestsNav.Click += adminRequestsNav_Click;
        // 
        // adCategoriesNav
        // 
        adCategoriesNav.BackColor = Color.FromArgb(23, 61, 42);
        adCategoriesNav.FlatAppearance.BorderSize = 0;
        adCategoriesNav.FlatStyle = FlatStyle.Flat;
        adCategoriesNav.Font = new Font("Segoe UI", 9F);
        adCategoriesNav.ForeColor = Color.FromArgb(194, 212, 199);
        adCategoriesNav.Location = new Point(14, 275);
        adCategoriesNav.Margin = new Padding(3, 4, 3, 4);
        adCategoriesNav.Name = "adCategoriesNav";
        adCategoriesNav.Size = new Size(210, 56);
        adCategoriesNav.TabIndex = 4;
        adCategoriesNav.Text = "Atık Kategorileri";
        adCategoriesNav.UseVisualStyleBackColor = false;
        adCategoriesNav.Click += adminCategoriesNav_Click;
        // 
        // adProfile
        // 
        adProfile.AutoEllipsis = true;
        adProfile.BackColor = Color.Transparent;
        adProfile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        adProfile.ForeColor = Color.White;
        adProfile.Location = new Point(18, 807);
        adProfile.Name = "adProfile";
        adProfile.Size = new Size(201, 60);
        adProfile.TabIndex = 5;
        adProfile.Text = "Emre Demir\nYönetici";
        adProfile.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adLogout
        // 
        adLogout.BackColor = Color.FromArgb(23, 61, 42);
        adLogout.FlatAppearance.BorderSize = 0;
        adLogout.FlatStyle = FlatStyle.Flat;
        adLogout.Font = new Font("Segoe UI", 9F);
        adLogout.ForeColor = Color.FromArgb(194, 212, 199);
        adLogout.Location = new Point(14, 883);
        adLogout.Margin = new Padding(3, 4, 3, 4);
        adLogout.Name = "adLogout";
        adLogout.Size = new Size(210, 43);
        adLogout.TabIndex = 6;
        adLogout.Text = "Oturumu kapat";
        adLogout.UseVisualStyleBackColor = false;
        adLogout.Click += logout_Click;
        // 
        // adWindowTitle
        // 
        adWindowTitle.AutoEllipsis = true;
        adWindowTitle.BackColor = Color.Transparent;
        adWindowTitle.Font = new Font("Segoe UI", 10F);
        adWindowTitle.ForeColor = Color.FromArgb(38, 50, 56);
        adWindowTitle.Location = new Point(258, 11);
        adWindowTitle.Name = "adWindowTitle";
        adWindowTitle.Size = new Size(800, 32);
        adWindowTitle.TabIndex = 1;
        adWindowTitle.Text = "EcoTrack – Akıllı Geri Dönüşüm ve Atık Yönetim Sistemi";
        adWindowTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adStatus
        // 
        adStatus.AutoEllipsis = true;
        adStatus.BackColor = Color.Transparent;
        adStatus.Font = new Font("Segoe UI", 9F);
        adStatus.ForeColor = Color.FromArgb(101, 117, 109);
        adStatus.Location = new Point(258, 912);
        adStatus.Name = "adStatus";
        adStatus.Size = new Size(549, 27);
        adStatus.TabIndex = 2;
        adStatus.Text = "Güvenli oturum • Yetkilendirilmiş erişim";
        adStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adminDashboardTitle
        // 
        adminDashboardTitle.AutoEllipsis = true;
        adminDashboardTitle.BackColor = Color.Transparent;
        adminDashboardTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
        adminDashboardTitle.ForeColor = Color.FromArgb(38, 50, 56);
        adminDashboardTitle.Location = new Point(274, 64);
        adminDashboardTitle.Name = "adminDashboardTitle";
        adminDashboardTitle.Size = new Size(571, 53);
        adminDashboardTitle.TabIndex = 3;
        adminDashboardTitle.Text = "Yönetici paneli";
        adminDashboardTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adminDashboardSub
        // 
        adminDashboardSub.AutoEllipsis = true;
        adminDashboardSub.BackColor = Color.Transparent;
        adminDashboardSub.Font = new Font("Segoe UI", 10F);
        adminDashboardSub.ForeColor = Color.FromArgb(101, 117, 109);
        adminDashboardSub.Location = new Point(274, 117);
        adminDashboardSub.Name = "adminDashboardSub";
        adminDashboardSub.Size = new Size(743, 32);
        adminDashboardSub.TabIndex = 4;
        adminDashboardSub.Text = "Sistem genelindeki talepler, geri dönüşüm verileri ve kullanıcılar.";
        adminDashboardSub.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dashboardReviewRequests
        // 
        dashboardReviewRequests.BackColor = Color.FromArgb(46, 125, 50);
        dashboardReviewRequests.FlatAppearance.BorderSize = 0;
        dashboardReviewRequests.FlatStyle = FlatStyle.Flat;
        dashboardReviewRequests.Font = new Font("Segoe UI", 9F);
        dashboardReviewRequests.ForeColor = Color.White;
        dashboardReviewRequests.Location = new Point(914, 64);
        dashboardReviewRequests.Margin = new Padding(3, 4, 3, 4);
        dashboardReviewRequests.Name = "dashboardReviewRequests";
        dashboardReviewRequests.Size = new Size(217, 51);
        dashboardReviewRequests.TabIndex = 5;
        dashboardReviewRequests.Text = "Talepleri incele (18)";
        dashboardReviewRequests.UseVisualStyleBackColor = false;
        dashboardReviewRequests.Click += adminRequestsNav_Click;
        // 
        // adminMetricRow
        // 
        adminMetricRow.BackColor = Color.FromArgb(245, 247, 246);
        adminMetricRow.Controls.Add(adminTotalCard);
        adminMetricRow.Controls.Add(adminWeightCard);
        adminMetricRow.Controls.Add(adminPointsCard);
        adminMetricRow.Controls.Add(adminUsersCard);
        adminMetricRow.Location = new Point(274, 176);
        adminMetricRow.Margin = new Padding(3, 4, 3, 4);
        adminMetricRow.Name = "adminMetricRow";
        adminMetricRow.Size = new Size(1029, 165);
        adminMetricRow.TabIndex = 6;
        // 
        // adminTotalCard
        // 
        adminTotalCard.BackColor = Color.White;
        adminTotalCard.BorderStyle = BorderStyle.FixedSingle;
        adminTotalCard.Controls.Add(adminTotalTitle);
        adminTotalCard.Controls.Add(adminTotalValue);
        adminTotalCard.Controls.Add(adminTotalFoot);
        adminTotalCard.Location = new Point(0, 0);
        adminTotalCard.Margin = new Padding(3, 4, 3, 4);
        adminTotalCard.Name = "adminTotalCard";
        adminTotalCard.Size = new Size(217, 149);
        adminTotalCard.TabIndex = 0;
        // 
        // adminTotalTitle
        // 
        adminTotalTitle.AutoEllipsis = true;
        adminTotalTitle.BackColor = Color.Transparent;
        adminTotalTitle.Font = new Font("Segoe UI", 10F);
        adminTotalTitle.ForeColor = Color.FromArgb(101, 117, 109);
        adminTotalTitle.Location = new Point(16, 13);
        adminTotalTitle.Name = "adminTotalTitle";
        adminTotalTitle.Size = new Size(189, 27);
        adminTotalTitle.TabIndex = 0;
        adminTotalTitle.Text = "Toplam talep";
        adminTotalTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adminTotalValue
        // 
        adminTotalValue.AutoEllipsis = true;
        adminTotalValue.BackColor = Color.Transparent;
        adminTotalValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        adminTotalValue.ForeColor = Color.FromArgb(38, 50, 56);
        adminTotalValue.Location = new Point(16, 45);
        adminTotalValue.Name = "adminTotalValue";
        adminTotalValue.Size = new Size(189, 53);
        adminTotalValue.TabIndex = 1;
        adminTotalValue.Text = "128";
        adminTotalValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adminTotalFoot
        // 
        adminTotalFoot.AutoEllipsis = true;
        adminTotalFoot.BackColor = Color.Transparent;
        adminTotalFoot.Font = new Font("Segoe UI", 8F);
        adminTotalFoot.ForeColor = Color.FromArgb(101, 117, 109);
        adminTotalFoot.Location = new Point(16, 109);
        adminTotalFoot.Name = "adminTotalFoot";
        adminTotalFoot.Size = new Size(189, 24);
        adminTotalFoot.TabIndex = 2;
        adminTotalFoot.Text = "104 onaylı • 18 bekleyen • 6 reddedilmiş";
        adminTotalFoot.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adminWeightCard
        // 
        adminWeightCard.BackColor = Color.White;
        adminWeightCard.BorderStyle = BorderStyle.FixedSingle;
        adminWeightCard.Controls.Add(adminWeightTitle);
        adminWeightCard.Controls.Add(adminWeightValue);
        adminWeightCard.Controls.Add(adminWeightFoot);
        adminWeightCard.Location = new Point(231, 0);
        adminWeightCard.Margin = new Padding(3, 4, 3, 4);
        adminWeightCard.Name = "adminWeightCard";
        adminWeightCard.Size = new Size(217, 149);
        adminWeightCard.TabIndex = 1;
        // 
        // adminWeightTitle
        // 
        adminWeightTitle.AutoEllipsis = true;
        adminWeightTitle.BackColor = Color.Transparent;
        adminWeightTitle.Font = new Font("Segoe UI", 10F);
        adminWeightTitle.ForeColor = Color.FromArgb(101, 117, 109);
        adminWeightTitle.Location = new Point(16, 13);
        adminWeightTitle.Name = "adminWeightTitle";
        adminWeightTitle.Size = new Size(189, 27);
        adminWeightTitle.TabIndex = 0;
        adminWeightTitle.Text = "Onaylı atık miktarı";
        adminWeightTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adminWeightValue
        // 
        adminWeightValue.AutoEllipsis = true;
        adminWeightValue.BackColor = Color.Transparent;
        adminWeightValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        adminWeightValue.ForeColor = Color.FromArgb(38, 50, 56);
        adminWeightValue.Location = new Point(16, 45);
        adminWeightValue.Name = "adminWeightValue";
        adminWeightValue.Size = new Size(189, 53);
        adminWeightValue.TabIndex = 1;
        adminWeightValue.Text = "2.480 kg";
        adminWeightValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adminWeightFoot
        // 
        adminWeightFoot.AutoEllipsis = true;
        adminWeightFoot.BackColor = Color.Transparent;
        adminWeightFoot.Font = new Font("Segoe UI", 8F);
        adminWeightFoot.ForeColor = Color.FromArgb(101, 117, 109);
        adminWeightFoot.Location = new Point(16, 109);
        adminWeightFoot.Name = "adminWeightFoot";
        adminWeightFoot.Size = new Size(189, 24);
        adminWeightFoot.TabIndex = 2;
        adminWeightFoot.Text = "Elektronik atık: 24 adet";
        adminWeightFoot.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adminPointsCard
        // 
        adminPointsCard.BackColor = Color.White;
        adminPointsCard.BorderStyle = BorderStyle.FixedSingle;
        adminPointsCard.Controls.Add(adminPointsTitle);
        adminPointsCard.Controls.Add(adminPointsValue);
        adminPointsCard.Controls.Add(adminPointsFoot);
        adminPointsCard.Location = new Point(462, 0);
        adminPointsCard.Margin = new Padding(3, 4, 3, 4);
        adminPointsCard.Name = "adminPointsCard";
        adminPointsCard.Size = new Size(217, 149);
        adminPointsCard.TabIndex = 2;
        // 
        // adminPointsTitle
        // 
        adminPointsTitle.AutoEllipsis = true;
        adminPointsTitle.BackColor = Color.Transparent;
        adminPointsTitle.Font = new Font("Segoe UI", 10F);
        adminPointsTitle.ForeColor = Color.FromArgb(101, 117, 109);
        adminPointsTitle.Location = new Point(16, 13);
        adminPointsTitle.Name = "adminPointsTitle";
        adminPointsTitle.Size = new Size(189, 27);
        adminPointsTitle.TabIndex = 0;
        adminPointsTitle.Text = "Dağıtılan puan";
        adminPointsTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adminPointsValue
        // 
        adminPointsValue.AutoEllipsis = true;
        adminPointsValue.BackColor = Color.Transparent;
        adminPointsValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        adminPointsValue.ForeColor = Color.FromArgb(38, 50, 56);
        adminPointsValue.Location = new Point(16, 45);
        adminPointsValue.Name = "adminPointsValue";
        adminPointsValue.Size = new Size(189, 53);
        adminPointsValue.TabIndex = 1;
        adminPointsValue.Text = "17.800";
        adminPointsValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adminPointsFoot
        // 
        adminPointsFoot.AutoEllipsis = true;
        adminPointsFoot.BackColor = Color.Transparent;
        adminPointsFoot.Font = new Font("Segoe UI", 8F);
        adminPointsFoot.ForeColor = Color.FromArgb(101, 117, 109);
        adminPointsFoot.Location = new Point(16, 109);
        adminPointsFoot.Name = "adminPointsFoot";
        adminPointsFoot.Size = new Size(189, 24);
        adminPointsFoot.TabIndex = 2;
        adminPointsFoot.Text = "Yalnızca onaylı talepler";
        adminPointsFoot.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adminUsersCard
        // 
        adminUsersCard.BackColor = Color.White;
        adminUsersCard.BorderStyle = BorderStyle.FixedSingle;
        adminUsersCard.Controls.Add(adminUsersTitle);
        adminUsersCard.Controls.Add(adminUsersValue);
        adminUsersCard.Controls.Add(adminUsersFoot);
        adminUsersCard.Location = new Point(693, 0);
        adminUsersCard.Margin = new Padding(3, 4, 3, 4);
        adminUsersCard.Name = "adminUsersCard";
        adminUsersCard.Size = new Size(217, 149);
        adminUsersCard.TabIndex = 3;
        // 
        // adminUsersTitle
        // 
        adminUsersTitle.AutoEllipsis = true;
        adminUsersTitle.BackColor = Color.Transparent;
        adminUsersTitle.Font = new Font("Segoe UI", 10F);
        adminUsersTitle.ForeColor = Color.FromArgb(101, 117, 109);
        adminUsersTitle.Location = new Point(16, 13);
        adminUsersTitle.Name = "adminUsersTitle";
        adminUsersTitle.Size = new Size(189, 27);
        adminUsersTitle.TabIndex = 0;
        adminUsersTitle.Text = "Kullanıcı sayısı";
        adminUsersTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adminUsersValue
        // 
        adminUsersValue.AutoEllipsis = true;
        adminUsersValue.BackColor = Color.Transparent;
        adminUsersValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        adminUsersValue.ForeColor = Color.FromArgb(38, 50, 56);
        adminUsersValue.Location = new Point(16, 45);
        adminUsersValue.Name = "adminUsersValue";
        adminUsersValue.Size = new Size(189, 53);
        adminUsersValue.TabIndex = 1;
        adminUsersValue.Text = "86";
        adminUsersValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adminUsersFoot
        // 
        adminUsersFoot.AutoEllipsis = true;
        adminUsersFoot.BackColor = Color.Transparent;
        adminUsersFoot.Font = new Font("Segoe UI", 8F);
        adminUsersFoot.ForeColor = Color.FromArgb(101, 117, 109);
        adminUsersFoot.Location = new Point(16, 109);
        adminUsersFoot.Name = "adminUsersFoot";
        adminUsersFoot.Size = new Size(189, 24);
        adminUsersFoot.TabIndex = 2;
        adminUsersFoot.Text = "Aktif hesaplar";
        adminUsersFoot.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adminRecentCard
        // 
        adminRecentCard.BackColor = Color.White;
        adminRecentCard.BorderStyle = BorderStyle.FixedSingle;
        adminRecentCard.Controls.Add(adminRecentTitle);
        adminRecentCard.Controls.Add(adminRecentText);
        adminRecentCard.Location = new Point(274, 373);
        adminRecentCard.Margin = new Padding(3, 4, 3, 4);
        adminRecentCard.Name = "adminRecentCard";
        adminRecentCard.Size = new Size(651, 333);
        adminRecentCard.TabIndex = 7;
        // 
        // adminRecentTitle
        // 
        adminRecentTitle.AutoEllipsis = true;
        adminRecentTitle.BackColor = Color.Transparent;
        adminRecentTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        adminRecentTitle.ForeColor = Color.FromArgb(38, 50, 56);
        adminRecentTitle.Location = new Point(21, 21);
        adminRecentTitle.Name = "adminRecentTitle";
        adminRecentTitle.Size = new Size(606, 37);
        adminRecentTitle.TabIndex = 0;
        adminRecentTitle.Text = "Son talepler";
        adminRecentTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adminRecentText
        // 
        adminRecentText.AutoEllipsis = true;
        adminRecentText.BackColor = Color.Transparent;
        adminRecentText.Font = new Font("Segoe UI", 10F);
        adminRecentText.ForeColor = Color.FromArgb(101, 117, 109);
        adminRecentText.Location = new Point(21, 77);
        adminRecentText.Name = "adminRecentText";
        adminRecentText.Size = new Size(606, 213);
        adminRecentText.TabIndex = 1;
        adminRecentText.Text = "TLP-0128 • Plastik • 2,4 kg • Bekliyor\nTLP-0127 • Kâğıt • 5 kg • Onaylandı\nTLP-0126 • Elektronik • 1 adet • Bekliyor";
        adminRecentText.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adminSummaryCard
        // 
        adminSummaryCard.BackColor = Color.White;
        adminSummaryCard.BorderStyle = BorderStyle.FixedSingle;
        adminSummaryCard.Controls.Add(adminSummaryTitle);
        adminSummaryCard.Controls.Add(adminSummaryText);
        adminSummaryCard.Location = new Point(949, 373);
        adminSummaryCard.Margin = new Padding(3, 4, 3, 4);
        adminSummaryCard.Name = "adminSummaryCard";
        adminSummaryCard.Size = new Size(354, 213);
        adminSummaryCard.TabIndex = 8;
        // 
        // adminSummaryTitle
        // 
        adminSummaryTitle.AutoEllipsis = true;
        adminSummaryTitle.BackColor = Color.Transparent;
        adminSummaryTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        adminSummaryTitle.ForeColor = Color.FromArgb(38, 50, 56);
        adminSummaryTitle.Location = new Point(21, 21);
        adminSummaryTitle.Name = "adminSummaryTitle";
        adminSummaryTitle.Size = new Size(309, 37);
        adminSummaryTitle.TabIndex = 0;
        adminSummaryTitle.Text = "Sistem özeti";
        adminSummaryTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // adminSummaryText
        // 
        adminSummaryText.AutoEllipsis = true;
        adminSummaryText.BackColor = Color.Transparent;
        adminSummaryText.Font = new Font("Segoe UI", 10F);
        adminSummaryText.ForeColor = Color.FromArgb(101, 117, 109);
        adminSummaryText.Location = new Point(21, 77);
        adminSummaryText.Name = "adminSummaryText";
        adminSummaryText.Size = new Size(309, 120);
        adminSummaryText.TabIndex = 1;
        adminSummaryText.Text = "Bekleyen talepler: 18\nAktif kategoriler: 5\nSon güncelleme: bugün";
        adminSummaryText.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pageRequests
        // 
        pageRequests.BackColor = Color.FromArgb(245, 247, 246);
        pageRequests.Controls.Add(arSidebar);
        pageRequests.Controls.Add(arWindowTitle);
        pageRequests.Controls.Add(arStatus);
        pageRequests.Controls.Add(requestsTitle);
        pageRequests.Controls.Add(requestsSubtitle);
        pageRequests.Controls.Add(requestsFilterCard);
        pageRequests.Controls.Add(requestsGrid);
        pageRequests.Controls.Add(requestDetailCard);
        pageRequests.Location = new Point(4, 29);
        pageRequests.Margin = new Padding(3, 4, 3, 4);
        pageRequests.Name = "pageRequests";
        pageRequests.Size = new Size(221, 100);
        pageRequests.TabIndex = 6;
        pageRequests.Text = "07 · Talep Yönetimi";
        // 
        // arSidebar
        // 
        arSidebar.BackColor = Color.FromArgb(23, 61, 42);
        arSidebar.Controls.Add(arBrand);
        arSidebar.Controls.Add(arSection);
        arSidebar.Controls.Add(arDashboardNav);
        arSidebar.Controls.Add(arRequestsNav);
        arSidebar.Controls.Add(arCategoriesNav);
        arSidebar.Controls.Add(arProfile);
        arSidebar.Controls.Add(arLogout);
        arSidebar.Location = new Point(0, 0);
        arSidebar.Margin = new Padding(3, 4, 3, 4);
        arSidebar.Name = "arSidebar";
        arSidebar.Size = new Size(238, 955);
        arSidebar.TabIndex = 0;
        // 
        // arBrand
        // 
        arBrand.AutoEllipsis = true;
        arBrand.BackColor = Color.Transparent;
        arBrand.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        arBrand.ForeColor = Color.White;
        arBrand.Location = new Point(18, 24);
        arBrand.Name = "arBrand";
        arBrand.Size = new Size(200, 51);
        arBrand.TabIndex = 0;
        arBrand.Text = "♻  EcoTrack";
        arBrand.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // arSection
        // 
        arSection.AutoEllipsis = true;
        arSection.BackColor = Color.Transparent;
        arSection.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        arSection.ForeColor = Color.FromArgb(194, 212, 199);
        arSection.Location = new Point(18, 104);
        arSection.Name = "arSection";
        arSection.Size = new Size(200, 29);
        arSection.TabIndex = 1;
        arSection.Text = "YÖNETİM ALANI";
        arSection.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // arDashboardNav
        // 
        arDashboardNav.BackColor = Color.FromArgb(23, 61, 42);
        arDashboardNav.FlatAppearance.BorderSize = 0;
        arDashboardNav.FlatStyle = FlatStyle.Flat;
        arDashboardNav.Font = new Font("Segoe UI", 9F);
        arDashboardNav.ForeColor = Color.FromArgb(194, 212, 199);
        arDashboardNav.Location = new Point(14, 147);
        arDashboardNav.Margin = new Padding(3, 4, 3, 4);
        arDashboardNav.Name = "arDashboardNav";
        arDashboardNav.Size = new Size(210, 56);
        arDashboardNav.TabIndex = 2;
        arDashboardNav.Text = "Yönetici Paneli";
        arDashboardNav.UseVisualStyleBackColor = false;
        arDashboardNav.Click += adminDashboardNav_Click;
        // 
        // arRequestsNav
        // 
        arRequestsNav.BackColor = Color.FromArgb(43, 88, 61);
        arRequestsNav.FlatAppearance.BorderSize = 0;
        arRequestsNav.FlatStyle = FlatStyle.Flat;
        arRequestsNav.Font = new Font("Segoe UI", 9F);
        arRequestsNav.ForeColor = Color.White;
        arRequestsNav.Location = new Point(14, 211);
        arRequestsNav.Margin = new Padding(3, 4, 3, 4);
        arRequestsNav.Name = "arRequestsNav";
        arRequestsNav.Size = new Size(210, 56);
        arRequestsNav.TabIndex = 3;
        arRequestsNav.Text = "Talep Yönetimi";
        arRequestsNav.UseVisualStyleBackColor = false;
        arRequestsNav.Click += adminRequestsNav_Click;
        // 
        // arCategoriesNav
        // 
        arCategoriesNav.BackColor = Color.FromArgb(23, 61, 42);
        arCategoriesNav.FlatAppearance.BorderSize = 0;
        arCategoriesNav.FlatStyle = FlatStyle.Flat;
        arCategoriesNav.Font = new Font("Segoe UI", 9F);
        arCategoriesNav.ForeColor = Color.FromArgb(194, 212, 199);
        arCategoriesNav.Location = new Point(14, 275);
        arCategoriesNav.Margin = new Padding(3, 4, 3, 4);
        arCategoriesNav.Name = "arCategoriesNav";
        arCategoriesNav.Size = new Size(210, 56);
        arCategoriesNav.TabIndex = 4;
        arCategoriesNav.Text = "Atık Kategorileri";
        arCategoriesNav.UseVisualStyleBackColor = false;
        arCategoriesNav.Click += adminCategoriesNav_Click;
        // 
        // arProfile
        // 
        arProfile.AutoEllipsis = true;
        arProfile.BackColor = Color.Transparent;
        arProfile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        arProfile.ForeColor = Color.White;
        arProfile.Location = new Point(18, 807);
        arProfile.Name = "arProfile";
        arProfile.Size = new Size(201, 60);
        arProfile.TabIndex = 5;
        arProfile.Text = "Emre Demir\nYönetici";
        arProfile.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // arLogout
        // 
        arLogout.BackColor = Color.FromArgb(23, 61, 42);
        arLogout.FlatAppearance.BorderSize = 0;
        arLogout.FlatStyle = FlatStyle.Flat;
        arLogout.Font = new Font("Segoe UI", 9F);
        arLogout.ForeColor = Color.FromArgb(194, 212, 199);
        arLogout.Location = new Point(14, 883);
        arLogout.Margin = new Padding(3, 4, 3, 4);
        arLogout.Name = "arLogout";
        arLogout.Size = new Size(210, 43);
        arLogout.TabIndex = 6;
        arLogout.Text = "Oturumu kapat";
        arLogout.UseVisualStyleBackColor = false;
        arLogout.Click += logout_Click;
        // 
        // arWindowTitle
        // 
        arWindowTitle.AutoEllipsis = true;
        arWindowTitle.BackColor = Color.Transparent;
        arWindowTitle.Font = new Font("Segoe UI", 10F);
        arWindowTitle.ForeColor = Color.FromArgb(38, 50, 56);
        arWindowTitle.Location = new Point(258, 11);
        arWindowTitle.Name = "arWindowTitle";
        arWindowTitle.Size = new Size(800, 32);
        arWindowTitle.TabIndex = 1;
        arWindowTitle.Text = "EcoTrack – Akıllı Geri Dönüşüm ve Atık Yönetim Sistemi";
        arWindowTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // arStatus
        // 
        arStatus.AutoEllipsis = true;
        arStatus.BackColor = Color.Transparent;
        arStatus.Font = new Font("Segoe UI", 9F);
        arStatus.ForeColor = Color.FromArgb(101, 117, 109);
        arStatus.Location = new Point(258, 912);
        arStatus.Name = "arStatus";
        arStatus.Size = new Size(549, 27);
        arStatus.TabIndex = 2;
        arStatus.Text = "Güvenli oturum • Yetkilendirilmiş erişim";
        arStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // requestsTitle
        // 
        requestsTitle.AutoEllipsis = true;
        requestsTitle.BackColor = Color.Transparent;
        requestsTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
        requestsTitle.ForeColor = Color.FromArgb(38, 50, 56);
        requestsTitle.Location = new Point(274, 64);
        requestsTitle.Name = "requestsTitle";
        requestsTitle.Size = new Size(743, 53);
        requestsTitle.TabIndex = 3;
        requestsTitle.Text = "Talep yönetimi";
        requestsTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // requestsSubtitle
        // 
        requestsSubtitle.AutoEllipsis = true;
        requestsSubtitle.BackColor = Color.Transparent;
        requestsSubtitle.Font = new Font("Segoe UI", 10F);
        requestsSubtitle.ForeColor = Color.FromArgb(101, 117, 109);
        requestsSubtitle.Location = new Point(274, 117);
        requestsSubtitle.Name = "requestsSubtitle";
        requestsSubtitle.Size = new Size(823, 32);
        requestsSubtitle.TabIndex = 4;
        requestsSubtitle.Text = "Talepleri inceleyin, uygun olanları onaylayın veya gerekçesiyle reddedin.";
        requestsSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // requestsFilterCard
        // 
        requestsFilterCard.BackColor = Color.White;
        requestsFilterCard.BorderStyle = BorderStyle.FixedSingle;
        requestsFilterCard.Controls.Add(filterSearchLabel);
        requestsFilterCard.Controls.Add(txtFilterSearch);
        requestsFilterCard.Controls.Add(filterStatusLabel);
        requestsFilterCard.Controls.Add(cmbFilterStatus);
        requestsFilterCard.Controls.Add(filterCategoryLabel);
        requestsFilterCard.Controls.Add(cmbFilterCategory);
        requestsFilterCard.Controls.Add(btnFilterRequests);
        requestsFilterCard.Location = new Point(274, 168);
        requestsFilterCard.Margin = new Padding(3, 4, 3, 4);
        requestsFilterCard.Name = "requestsFilterCard";
        requestsFilterCard.Size = new Size(1028, 122);
        requestsFilterCard.TabIndex = 5;
        // 
        // filterSearchLabel
        // 
        filterSearchLabel.AutoEllipsis = true;
        filterSearchLabel.BackColor = Color.Transparent;
        filterSearchLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        filterSearchLabel.ForeColor = Color.FromArgb(38, 50, 56);
        filterSearchLabel.Location = new Point(16, 9);
        filterSearchLabel.Name = "filterSearchLabel";
        filterSearchLabel.Size = new Size(286, 24);
        filterSearchLabel.TabIndex = 0;
        filterSearchLabel.Text = "Talep no / kullanıcı";
        filterSearchLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtFilterSearch
        // 
        txtFilterSearch.BorderStyle = BorderStyle.FixedSingle;
        txtFilterSearch.Font = new Font("Segoe UI", 10F);
        txtFilterSearch.Location = new Point(16, 40);
        txtFilterSearch.Margin = new Padding(3, 4, 3, 4);
        txtFilterSearch.Name = "txtFilterSearch";
        txtFilterSearch.Size = new Size(285, 30);
        txtFilterSearch.TabIndex = 1;
        // 
        // filterStatusLabel
        // 
        filterStatusLabel.AutoEllipsis = true;
        filterStatusLabel.BackColor = Color.Transparent;
        filterStatusLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        filterStatusLabel.ForeColor = Color.FromArgb(38, 50, 56);
        filterStatusLabel.Location = new Point(320, 9);
        filterStatusLabel.Name = "filterStatusLabel";
        filterStatusLabel.Size = new Size(229, 24);
        filterStatusLabel.TabIndex = 2;
        filterStatusLabel.Text = "Durum";
        filterStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cmbFilterStatus
        // 
        cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterStatus.Font = new Font("Segoe UI", 10F);
        cmbFilterStatus.Items.AddRange(new object[] { "Tüm durumlar", "Bekliyor", "Onaylandı", "Reddedildi" });
        cmbFilterStatus.Location = new Point(320, 40);
        cmbFilterStatus.Margin = new Padding(3, 4, 3, 4);
        cmbFilterStatus.Name = "cmbFilterStatus";
        cmbFilterStatus.Size = new Size(217, 31);
        cmbFilterStatus.TabIndex = 3;
        // 
        // filterCategoryLabel
        // 
        filterCategoryLabel.AutoEllipsis = true;
        filterCategoryLabel.BackColor = Color.Transparent;
        filterCategoryLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        filterCategoryLabel.ForeColor = Color.FromArgb(38, 50, 56);
        filterCategoryLabel.Location = new Point(560, 9);
        filterCategoryLabel.Name = "filterCategoryLabel";
        filterCategoryLabel.Size = new Size(240, 24);
        filterCategoryLabel.TabIndex = 4;
        filterCategoryLabel.Text = "Kategori";
        filterCategoryLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cmbFilterCategory
        // 
        cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterCategory.Font = new Font("Segoe UI", 10F);
        cmbFilterCategory.Items.AddRange(new object[] { "Tüm kategoriler", "Plastik", "Kâğıt", "Cam", "Metal", "Elektronik" });
        cmbFilterCategory.Location = new Point(560, 40);
        cmbFilterCategory.Margin = new Padding(3, 4, 3, 4);
        cmbFilterCategory.Name = "cmbFilterCategory";
        cmbFilterCategory.Size = new Size(239, 31);
        cmbFilterCategory.TabIndex = 5;
        // 
        // btnFilterRequests
        // 
        btnFilterRequests.BackColor = Color.White;
        btnFilterRequests.FlatAppearance.BorderSize = 0;
        btnFilterRequests.FlatStyle = FlatStyle.Flat;
        btnFilterRequests.Font = new Font("Segoe UI", 9F);
        btnFilterRequests.ForeColor = Color.FromArgb(38, 50, 56);
        btnFilterRequests.Location = new Point(823, 40);
        btnFilterRequests.Margin = new Padding(3, 4, 3, 4);
        btnFilterRequests.Name = "btnFilterRequests";
        btnFilterRequests.Size = new Size(171, 43);
        btnFilterRequests.TabIndex = 6;
        btnFilterRequests.Text = "Filtrele";
        btnFilterRequests.UseVisualStyleBackColor = false;
        // 
        // requestsGrid
        // 
        requestsGrid.AllowUserToAddRows = false;
        requestsGrid.AllowUserToDeleteRows = false;
        requestsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        requestsGrid.BackgroundColor = Color.White;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.FromArgb(248, 250, 248);
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(101, 117, 109);
        dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
        requestsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
        requestsGrid.ColumnHeadersHeight = 36;
        requestsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        requestsGrid.Columns.AddRange(new DataGridViewColumn[] { requestsGridColumn0, requestsGridColumn1, requestsGridColumn2, requestsGridColumn3, requestsGridColumn4, requestsGridColumn5 });
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle4.BackColor = SystemColors.Window;
        dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(234, 243, 235);
        dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(38, 50, 56);
        dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
        requestsGrid.DefaultCellStyle = dataGridViewCellStyle4;
        requestsGrid.EnableHeadersVisualStyles = false;
        requestsGrid.GridColor = Color.FromArgb(224, 231, 226);
        requestsGrid.Location = new Point(274, 320);
        requestsGrid.Margin = new Padding(3, 4, 3, 4);
        requestsGrid.Name = "requestsGrid";
        requestsGrid.ReadOnly = true;
        requestsGrid.RowHeadersVisible = false;
        requestsGrid.RowHeadersWidth = 51;
        requestsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        requestsGrid.Size = new Size(651, 493);
        requestsGrid.TabIndex = 6;
        // 
        // requestsGridColumn0
        // 
        requestsGridColumn0.HeaderText = "Talep";
        requestsGridColumn0.MinimumWidth = 6;
        requestsGridColumn0.Name = "requestsGridColumn0";
        requestsGridColumn0.ReadOnly = true;
        // 
        // requestsGridColumn1
        // 
        requestsGridColumn1.HeaderText = "Kullanıcı";
        requestsGridColumn1.MinimumWidth = 6;
        requestsGridColumn1.Name = "requestsGridColumn1";
        requestsGridColumn1.ReadOnly = true;
        // 
        // requestsGridColumn2
        // 
        requestsGridColumn2.HeaderText = "Kategori";
        requestsGridColumn2.MinimumWidth = 6;
        requestsGridColumn2.Name = "requestsGridColumn2";
        requestsGridColumn2.ReadOnly = true;
        // 
        // requestsGridColumn3
        // 
        requestsGridColumn3.HeaderText = "Miktar";
        requestsGridColumn3.MinimumWidth = 6;
        requestsGridColumn3.Name = "requestsGridColumn3";
        requestsGridColumn3.ReadOnly = true;
        // 
        // requestsGridColumn4
        // 
        requestsGridColumn4.HeaderText = "Tarih";
        requestsGridColumn4.MinimumWidth = 6;
        requestsGridColumn4.Name = "requestsGridColumn4";
        requestsGridColumn4.ReadOnly = true;
        // 
        // requestsGridColumn5
        // 
        requestsGridColumn5.HeaderText = "Durum";
        requestsGridColumn5.MinimumWidth = 6;
        requestsGridColumn5.Name = "requestsGridColumn5";
        requestsGridColumn5.ReadOnly = true;
        // 
        // requestDetailCard
        // 
        requestDetailCard.BackColor = Color.White;
        requestDetailCard.BorderStyle = BorderStyle.FixedSingle;
        requestDetailCard.Controls.Add(selectedRequestTitle);
        requestDetailCard.Controls.Add(selectedRequestText);
        requestDetailCard.Controls.Add(btnApprove);
        requestDetailCard.Controls.Add(btnReject);
        requestDetailCard.Location = new Point(949, 320);
        requestDetailCard.Margin = new Padding(3, 4, 3, 4);
        requestDetailCard.Name = "requestDetailCard";
        requestDetailCard.Size = new Size(354, 493);
        requestDetailCard.TabIndex = 7;
        // 
        // selectedRequestTitle
        // 
        selectedRequestTitle.AutoEllipsis = true;
        selectedRequestTitle.BackColor = Color.Transparent;
        selectedRequestTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        selectedRequestTitle.ForeColor = Color.FromArgb(38, 50, 56);
        selectedRequestTitle.Location = new Point(18, 21);
        selectedRequestTitle.Name = "selectedRequestTitle";
        selectedRequestTitle.Size = new Size(318, 37);
        selectedRequestTitle.TabIndex = 0;
        selectedRequestTitle.Text = "Seçili talep • TLP-0128";
        selectedRequestTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // selectedRequestText
        // 
        selectedRequestText.AutoEllipsis = true;
        selectedRequestText.BackColor = Color.Transparent;
        selectedRequestText.Font = new Font("Segoe UI", 10F);
        selectedRequestText.ForeColor = Color.FromArgb(101, 117, 109);
        selectedRequestText.Location = new Point(18, 77);
        selectedRequestText.Name = "selectedRequestText";
        selectedRequestText.Size = new Size(318, 227);
        selectedRequestText.TabIndex = 1;
        selectedRequestText.Text = "Ayşe Yılmaz\nPlastik • 2,4 kg\n16 Ekim 2026\n\nAdres: Örnek Mahallesi, No: 12\nNot: Şişeler temizlendi.";
        selectedRequestText.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnApprove
        // 
        btnApprove.BackColor = Color.FromArgb(46, 125, 50);
        btnApprove.FlatAppearance.BorderSize = 0;
        btnApprove.FlatStyle = FlatStyle.Flat;
        btnApprove.Font = new Font("Segoe UI", 9F);
        btnApprove.ForeColor = Color.White;
        btnApprove.Location = new Point(18, 400);
        btnApprove.Margin = new Padding(3, 4, 3, 4);
        btnApprove.Name = "btnApprove";
        btnApprove.Size = new Size(137, 51);
        btnApprove.TabIndex = 2;
        btnApprove.Text = "Onayla";
        btnApprove.UseVisualStyleBackColor = false;
        btnApprove.Click += btnApprove_Click;
        // 
        // btnReject
        // 
        btnReject.BackColor = Color.White;
        btnReject.FlatAppearance.BorderSize = 0;
        btnReject.FlatStyle = FlatStyle.Flat;
        btnReject.Font = new Font("Segoe UI", 9F);
        btnReject.ForeColor = Color.FromArgb(211, 47, 47);
        btnReject.Location = new Point(183, 400);
        btnReject.Margin = new Padding(3, 4, 3, 4);
        btnReject.Name = "btnReject";
        btnReject.Size = new Size(137, 51);
        btnReject.TabIndex = 3;
        btnReject.Text = "Reddet";
        btnReject.UseVisualStyleBackColor = false;
        btnReject.Click += btnReject_Click;
        // 
        // pageCategories
        // 
        pageCategories.BackColor = Color.FromArgb(245, 247, 246);
        pageCategories.Controls.Add(acSidebar);
        pageCategories.Controls.Add(acWindowTitle);
        pageCategories.Controls.Add(acStatus);
        pageCategories.Controls.Add(categoriesTitle);
        pageCategories.Controls.Add(categoriesSubtitle);
        pageCategories.Controls.Add(btnNewCategory);
        pageCategories.Controls.Add(categoriesInfo);
        pageCategories.Controls.Add(categoriesGrid);
        pageCategories.Location = new Point(4, 29);
        pageCategories.Margin = new Padding(3, 4, 3, 4);
        pageCategories.Name = "pageCategories";
        pageCategories.Size = new Size(221, 100);
        pageCategories.TabIndex = 7;
        pageCategories.Text = "08 · Atık Kategorileri";
        // 
        // acSidebar
        // 
        acSidebar.BackColor = Color.FromArgb(23, 61, 42);
        acSidebar.Controls.Add(acBrand);
        acSidebar.Controls.Add(acSection);
        acSidebar.Controls.Add(acDashboardNav);
        acSidebar.Controls.Add(acRequestsNav);
        acSidebar.Controls.Add(acCategoriesNav);
        acSidebar.Controls.Add(acProfile);
        acSidebar.Controls.Add(acLogout);
        acSidebar.Location = new Point(0, 0);
        acSidebar.Margin = new Padding(3, 4, 3, 4);
        acSidebar.Name = "acSidebar";
        acSidebar.Size = new Size(238, 955);
        acSidebar.TabIndex = 0;
        // 
        // acBrand
        // 
        acBrand.AutoEllipsis = true;
        acBrand.BackColor = Color.Transparent;
        acBrand.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        acBrand.ForeColor = Color.White;
        acBrand.Location = new Point(18, 24);
        acBrand.Name = "acBrand";
        acBrand.Size = new Size(200, 51);
        acBrand.TabIndex = 0;
        acBrand.Text = "♻  EcoTrack";
        acBrand.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // acSection
        // 
        acSection.AutoEllipsis = true;
        acSection.BackColor = Color.Transparent;
        acSection.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        acSection.ForeColor = Color.FromArgb(194, 212, 199);
        acSection.Location = new Point(18, 104);
        acSection.Name = "acSection";
        acSection.Size = new Size(200, 29);
        acSection.TabIndex = 1;
        acSection.Text = "YÖNETİM ALANI";
        acSection.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // acDashboardNav
        // 
        acDashboardNav.BackColor = Color.FromArgb(23, 61, 42);
        acDashboardNav.FlatAppearance.BorderSize = 0;
        acDashboardNav.FlatStyle = FlatStyle.Flat;
        acDashboardNav.Font = new Font("Segoe UI", 9F);
        acDashboardNav.ForeColor = Color.FromArgb(194, 212, 199);
        acDashboardNav.Location = new Point(14, 147);
        acDashboardNav.Margin = new Padding(3, 4, 3, 4);
        acDashboardNav.Name = "acDashboardNav";
        acDashboardNav.Size = new Size(210, 56);
        acDashboardNav.TabIndex = 2;
        acDashboardNav.Text = "Yönetici Paneli";
        acDashboardNav.UseVisualStyleBackColor = false;
        acDashboardNav.Click += adminDashboardNav_Click;
        // 
        // acRequestsNav
        // 
        acRequestsNav.BackColor = Color.FromArgb(23, 61, 42);
        acRequestsNav.FlatAppearance.BorderSize = 0;
        acRequestsNav.FlatStyle = FlatStyle.Flat;
        acRequestsNav.Font = new Font("Segoe UI", 9F);
        acRequestsNav.ForeColor = Color.FromArgb(194, 212, 199);
        acRequestsNav.Location = new Point(14, 211);
        acRequestsNav.Margin = new Padding(3, 4, 3, 4);
        acRequestsNav.Name = "acRequestsNav";
        acRequestsNav.Size = new Size(210, 56);
        acRequestsNav.TabIndex = 3;
        acRequestsNav.Text = "Talep Yönetimi";
        acRequestsNav.UseVisualStyleBackColor = false;
        acRequestsNav.Click += adminRequestsNav_Click;
        // 
        // acCategoriesNav
        // 
        acCategoriesNav.BackColor = Color.FromArgb(43, 88, 61);
        acCategoriesNav.FlatAppearance.BorderSize = 0;
        acCategoriesNav.FlatStyle = FlatStyle.Flat;
        acCategoriesNav.Font = new Font("Segoe UI", 9F);
        acCategoriesNav.ForeColor = Color.White;
        acCategoriesNav.Location = new Point(14, 275);
        acCategoriesNav.Margin = new Padding(3, 4, 3, 4);
        acCategoriesNav.Name = "acCategoriesNav";
        acCategoriesNav.Size = new Size(210, 56);
        acCategoriesNav.TabIndex = 4;
        acCategoriesNav.Text = "Atık Kategorileri";
        acCategoriesNav.UseVisualStyleBackColor = false;
        acCategoriesNav.Click += adminCategoriesNav_Click;
        // 
        // acProfile
        // 
        acProfile.AutoEllipsis = true;
        acProfile.BackColor = Color.Transparent;
        acProfile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        acProfile.ForeColor = Color.White;
        acProfile.Location = new Point(18, 807);
        acProfile.Name = "acProfile";
        acProfile.Size = new Size(201, 60);
        acProfile.TabIndex = 5;
        acProfile.Text = "Emre Demir\nYönetici";
        acProfile.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // acLogout
        // 
        acLogout.BackColor = Color.FromArgb(23, 61, 42);
        acLogout.FlatAppearance.BorderSize = 0;
        acLogout.FlatStyle = FlatStyle.Flat;
        acLogout.Font = new Font("Segoe UI", 9F);
        acLogout.ForeColor = Color.FromArgb(194, 212, 199);
        acLogout.Location = new Point(14, 883);
        acLogout.Margin = new Padding(3, 4, 3, 4);
        acLogout.Name = "acLogout";
        acLogout.Size = new Size(210, 43);
        acLogout.TabIndex = 6;
        acLogout.Text = "Oturumu kapat";
        acLogout.UseVisualStyleBackColor = false;
        acLogout.Click += logout_Click;
        // 
        // acWindowTitle
        // 
        acWindowTitle.AutoEllipsis = true;
        acWindowTitle.BackColor = Color.Transparent;
        acWindowTitle.Font = new Font("Segoe UI", 10F);
        acWindowTitle.ForeColor = Color.FromArgb(38, 50, 56);
        acWindowTitle.Location = new Point(258, 11);
        acWindowTitle.Name = "acWindowTitle";
        acWindowTitle.Size = new Size(800, 32);
        acWindowTitle.TabIndex = 1;
        acWindowTitle.Text = "EcoTrack – Akıllı Geri Dönüşüm ve Atık Yönetim Sistemi";
        acWindowTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // acStatus
        // 
        acStatus.AutoEllipsis = true;
        acStatus.BackColor = Color.Transparent;
        acStatus.Font = new Font("Segoe UI", 9F);
        acStatus.ForeColor = Color.FromArgb(101, 117, 109);
        acStatus.Location = new Point(258, 912);
        acStatus.Name = "acStatus";
        acStatus.Size = new Size(549, 27);
        acStatus.TabIndex = 2;
        acStatus.Text = "Güvenli oturum • Yetkilendirilmiş erişim";
        acStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // categoriesTitle
        // 
        categoriesTitle.AutoEllipsis = true;
        categoriesTitle.BackColor = Color.Transparent;
        categoriesTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
        categoriesTitle.ForeColor = Color.FromArgb(38, 50, 56);
        categoriesTitle.Location = new Point(274, 64);
        categoriesTitle.Name = "categoriesTitle";
        categoriesTitle.Size = new Size(686, 53);
        categoriesTitle.TabIndex = 3;
        categoriesTitle.Text = "Atık kategorileri";
        categoriesTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // categoriesSubtitle
        // 
        categoriesSubtitle.AutoEllipsis = true;
        categoriesSubtitle.BackColor = Color.Transparent;
        categoriesSubtitle.Font = new Font("Segoe UI", 10F);
        categoriesSubtitle.ForeColor = Color.FromArgb(101, 117, 109);
        categoriesSubtitle.Location = new Point(274, 117);
        categoriesSubtitle.Name = "categoriesSubtitle";
        categoriesSubtitle.Size = new Size(834, 32);
        categoriesSubtitle.TabIndex = 4;
        categoriesSubtitle.Text = "Talep oluştururken kullanılan kategorileri, birimleri ve puan değerlerini yönetin.";
        categoriesSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnNewCategory
        // 
        btnNewCategory.BackColor = Color.FromArgb(46, 125, 50);
        btnNewCategory.FlatAppearance.BorderSize = 0;
        btnNewCategory.FlatStyle = FlatStyle.Flat;
        btnNewCategory.Font = new Font("Segoe UI", 9F);
        btnNewCategory.ForeColor = Color.White;
        btnNewCategory.Location = new Point(1074, 64);
        btnNewCategory.Margin = new Padding(3, 4, 3, 4);
        btnNewCategory.Name = "btnNewCategory";
        btnNewCategory.Size = new Size(206, 51);
        btnNewCategory.TabIndex = 5;
        btnNewCategory.Text = "Yeni kategori";
        btnNewCategory.UseVisualStyleBackColor = false;
        btnNewCategory.Click += btnNewCategory_Click;
        // 
        // categoriesInfo
        // 
        categoriesInfo.BackColor = Color.FromArgb(234, 243, 235);
        categoriesInfo.Controls.Add(categoriesInfoText);
        categoriesInfo.Location = new Point(274, 168);
        categoriesInfo.Margin = new Padding(3, 4, 3, 4);
        categoriesInfo.Name = "categoriesInfo";
        categoriesInfo.Size = new Size(1029, 56);
        categoriesInfo.TabIndex = 6;
        // 
        // categoriesInfoText
        // 
        categoriesInfoText.AutoEllipsis = true;
        categoriesInfoText.BackColor = Color.Transparent;
        categoriesInfoText.Font = new Font("Segoe UI", 9F);
        categoriesInfoText.ForeColor = Color.FromArgb(46, 125, 50);
        categoriesInfoText.Location = new Point(14, 8);
        categoriesInfoText.Name = "categoriesInfoText";
        categoriesInfoText.Size = new Size(1001, 40);
        categoriesInfoText.TabIndex = 0;
        categoriesInfoText.Text = "Puan değişiklikleri yalnızca yeni taleplere uygulanır. Mevcut taleplerin puanı değişmez.";
        categoriesInfoText.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // categoriesGrid
        // 
        categoriesGrid.AllowUserToAddRows = false;
        categoriesGrid.AllowUserToDeleteRows = false;
        categoriesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        categoriesGrid.BackgroundColor = Color.White;
        dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle5.BackColor = Color.FromArgb(248, 250, 248);
        dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dataGridViewCellStyle5.ForeColor = Color.FromArgb(101, 117, 109);
        dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
        categoriesGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
        categoriesGrid.ColumnHeadersHeight = 36;
        categoriesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        categoriesGrid.Columns.AddRange(new DataGridViewColumn[] { categoriesGridColumn0, categoriesGridColumn1, categoriesGridColumn2, categoriesGridColumn3 });
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = SystemColors.Window;
        dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle6.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(234, 243, 235);
        dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(38, 50, 56);
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
        categoriesGrid.DefaultCellStyle = dataGridViewCellStyle6;
        categoriesGrid.EnableHeadersVisualStyles = false;
        categoriesGrid.GridColor = Color.FromArgb(224, 231, 226);
        categoriesGrid.Location = new Point(274, 251);
        categoriesGrid.Margin = new Padding(3, 4, 3, 4);
        categoriesGrid.Name = "categoriesGrid";
        categoriesGrid.ReadOnly = true;
        categoriesGrid.RowHeadersVisible = false;
        categoriesGrid.RowHeadersWidth = 51;
        categoriesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        categoriesGrid.Size = new Size(1029, 520);
        categoriesGrid.TabIndex = 7;
        // 
        // categoriesGridColumn0
        // 
        categoriesGridColumn0.HeaderText = "Kategori";
        categoriesGridColumn0.MinimumWidth = 6;
        categoriesGridColumn0.Name = "categoriesGridColumn0";
        categoriesGridColumn0.ReadOnly = true;
        // 
        // categoriesGridColumn1
        // 
        categoriesGridColumn1.HeaderText = "Birim";
        categoriesGridColumn1.MinimumWidth = 6;
        categoriesGridColumn1.Name = "categoriesGridColumn1";
        categoriesGridColumn1.ReadOnly = true;
        // 
        // categoriesGridColumn2
        // 
        categoriesGridColumn2.HeaderText = "Birim puanı";
        categoriesGridColumn2.MinimumWidth = 6;
        categoriesGridColumn2.Name = "categoriesGridColumn2";
        categoriesGridColumn2.ReadOnly = true;
        // 
        // categoriesGridColumn3
        // 
        categoriesGridColumn3.HeaderText = "Durum";
        categoriesGridColumn3.MinimumWidth = 6;
        categoriesGridColumn3.Name = "categoriesGridColumn3";
        categoriesGridColumn3.ReadOnly = true;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 246);
        ClientSize = new Size(1371, 1000);
        Controls.Add(screenTabs);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(1140, 891);
        Name = "Form1";
        Text = "EcoTrack – Akıllı Geri Dönüşüm ve Atık Yönetim Sistemi";
        screenTabs.ResumeLayout(false);
        pageLogin.ResumeLayout(false);
        pageLogin.PerformLayout();
        loginPromo.ResumeLayout(false);
        loginInfo.ResumeLayout(false);
        pageRegister.ResumeLayout(false);
        pageRegister.PerformLayout();
        registerInfo.ResumeLayout(false);
        pageUserDashboard.ResumeLayout(false);
        udSidebar.ResumeLayout(false);
        userMetricRow.ResumeLayout(false);
        pointsCard.ResumeLayout(false);
        weightCard.ResumeLayout(false);
        approvedCard.ResumeLayout(false);
        pendingCard.ResumeLayout(false);
        userGoalCard.ResumeLayout(false);
        userRecentCard.ResumeLayout(false);
        pageNewRequest.ResumeLayout(false);
        nrSidebar.ResumeLayout(false);
        requestCard.ResumeLayout(false);
        requestCard.PerformLayout();
        pageHistory.ResumeLayout(false);
        uhSidebar.ResumeLayout(false);
        historyMetric.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)historyGrid).EndInit();
        pageAdminDashboard.ResumeLayout(false);
        adSidebar.ResumeLayout(false);
        adminMetricRow.ResumeLayout(false);
        adminTotalCard.ResumeLayout(false);
        adminWeightCard.ResumeLayout(false);
        adminPointsCard.ResumeLayout(false);
        adminUsersCard.ResumeLayout(false);
        adminRecentCard.ResumeLayout(false);
        adminSummaryCard.ResumeLayout(false);
        pageRequests.ResumeLayout(false);
        arSidebar.ResumeLayout(false);
        requestsFilterCard.ResumeLayout(false);
        requestsFilterCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)requestsGrid).EndInit();
        requestDetailCard.ResumeLayout(false);
        pageCategories.ResumeLayout(false);
        acSidebar.ResumeLayout(false);
        categoriesInfo.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)categoriesGrid).EndInit();
        ResumeLayout(false);
    }
}
