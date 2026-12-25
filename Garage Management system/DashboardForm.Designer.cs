namespace Garage_Management_system
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnPayments = new System.Windows.Forms.Button();
            this.btnServices = new System.Windows.Forms.Button();
            this.btnMechanics = new System.Windows.Forms.Button();
            this.btnVehicles = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.pnlSidebarDivider = new System.Windows.Forms.Panel();
            this.lblSystemName = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.lblWelcomeUser = new System.Windows.Forms.Label();
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.pnlHeaderBorder = new System.Windows.Forms.Panel();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlRecentServices = new System.Windows.Forms.Panel();
            this.dgvRecentServices = new System.Windows.Forms.DataGridView();
            this.lblRecentServicesTitle = new System.Windows.Forms.Label();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.tlpCards = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCustomers = new System.Windows.Forms.Panel();
            this.lblCustomersCount = new System.Windows.Forms.Label();
            this.lblCustomersTitle = new System.Windows.Forms.Label();
            this.pnlCustomersAccent = new System.Windows.Forms.Panel();
            this.pnlVehicles = new System.Windows.Forms.Panel();
            this.lblVehiclesCount = new System.Windows.Forms.Label();
            this.lblVehiclesTitle = new System.Windows.Forms.Label();
            this.pnlVehiclesAccent = new System.Windows.Forms.Panel();
            this.pnlMechanics = new System.Windows.Forms.Panel();
            this.lblMechanicsCount = new System.Windows.Forms.Label();
            this.lblMechanicsTitle = new System.Windows.Forms.Label();
            this.pnlMechanicsAccent = new System.Windows.Forms.Panel();
            this.pnlPending = new System.Windows.Forms.Panel();
            this.lblPendingCount = new System.Windows.Forms.Label();
            this.lblPendingTitle = new System.Windows.Forms.Label();
            this.pnlPendingAccent = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlRecentServices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentServices)).BeginInit();
            this.tlpCards.SuspendLayout();
            this.pnlCustomers.SuspendLayout();
            this.pnlVehicles.SuspendLayout();
            this.pnlMechanics.SuspendLayout();
            this.pnlPending.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnPayments);
            this.pnlSidebar.Controls.Add(this.btnServices);
            this.pnlSidebar.Controls.Add(this.btnMechanics);
            this.pnlSidebar.Controls.Add(this.btnVehicles);
            this.pnlSidebar.Controls.Add(this.btnCustomers);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.pnlSidebarDivider);
            this.pnlSidebar.Controls.Add(this.lblSystemName);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(240, 639);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(37, 545);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(149, 45);
            this.btnLogout.TabIndex = 8;
            this.btnLogout.Text = "➜] Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnPayments
            // 
            this.btnPayments.BackColor = System.Drawing.Color.Gray;
            this.btnPayments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPayments.FlatAppearance.BorderSize = 0;
            this.btnPayments.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayments.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPayments.ForeColor = System.Drawing.Color.White;
            this.btnPayments.Location = new System.Drawing.Point(10, 353);
            this.btnPayments.Name = "btnPayments";
            this.btnPayments.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnPayments.Size = new System.Drawing.Size(220, 45);
            this.btnPayments.TabIndex = 7;
            this.btnPayments.Text = "Payments";
            this.btnPayments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPayments.UseVisualStyleBackColor = false;
            // 
            // btnServices
            // 
            this.btnServices.BackColor = System.Drawing.Color.Gray;
            this.btnServices.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnServices.FlatAppearance.BorderSize = 0;
            this.btnServices.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnServices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServices.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnServices.ForeColor = System.Drawing.Color.White;
            this.btnServices.Location = new System.Drawing.Point(10, 302);
            this.btnServices.Name = "btnServices";
            this.btnServices.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnServices.Size = new System.Drawing.Size(220, 45);
            this.btnServices.TabIndex = 6;
            this.btnServices.Text = "Services";
            this.btnServices.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnServices.UseVisualStyleBackColor = false;
            // 
            // btnMechanics
            // 
            this.btnMechanics.BackColor = System.Drawing.Color.Gray;
            this.btnMechanics.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMechanics.FlatAppearance.BorderSize = 0;
            this.btnMechanics.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnMechanics.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMechanics.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMechanics.ForeColor = System.Drawing.Color.White;
            this.btnMechanics.Location = new System.Drawing.Point(10, 251);
            this.btnMechanics.Name = "btnMechanics";
            this.btnMechanics.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnMechanics.Size = new System.Drawing.Size(220, 45);
            this.btnMechanics.TabIndex = 5;
            this.btnMechanics.Text = "Mechanics";
            this.btnMechanics.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMechanics.UseVisualStyleBackColor = false;
            // 
            // btnVehicles
            // 
            this.btnVehicles.BackColor = System.Drawing.Color.Gray;
            this.btnVehicles.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVehicles.FlatAppearance.BorderSize = 0;
            this.btnVehicles.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnVehicles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVehicles.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVehicles.ForeColor = System.Drawing.Color.White;
            this.btnVehicles.Location = new System.Drawing.Point(10, 200);
            this.btnVehicles.Name = "btnVehicles";
            this.btnVehicles.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnVehicles.Size = new System.Drawing.Size(220, 45);
            this.btnVehicles.TabIndex = 4;
            this.btnVehicles.Text = "Vehicles";
            this.btnVehicles.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnVehicles.UseVisualStyleBackColor = false;
            // 
            // btnCustomers
            // 
            this.btnCustomers.BackColor = System.Drawing.Color.Gray;
            this.btnCustomers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustomers.FlatAppearance.BorderSize = 0;
            this.btnCustomers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomers.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCustomers.ForeColor = System.Drawing.Color.White;
            this.btnCustomers.Location = new System.Drawing.Point(10, 149);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnCustomers.Size = new System.Drawing.Size(220, 45);
            this.btnCustomers.TabIndex = 3;
            this.btnCustomers.Text = "Customers";
            this.btnCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustomers.UseVisualStyleBackColor = false;
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.SystemColors.GrayText;
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(10, 98);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(220, 45);
            this.btnDashboard.TabIndex = 2;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            // 
            // pnlSidebarDivider
            // 
            this.pnlSidebarDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(68)))), ((int)(((byte)(108)))));
            this.pnlSidebarDivider.Location = new System.Drawing.Point(20, 78);
            this.pnlSidebarDivider.Name = "pnlSidebarDivider";
            this.pnlSidebarDivider.Size = new System.Drawing.Size(200, 1);
            this.pnlSidebarDivider.TabIndex = 1;
            // 
            // lblSystemName
            // 
            this.lblSystemName.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSystemName.ForeColor = System.Drawing.Color.White;
            this.lblSystemName.Location = new System.Drawing.Point(0, 12);
            this.lblSystemName.Name = "lblSystemName";
            this.lblSystemName.Size = new System.Drawing.Size(240, 60);
            this.lblSystemName.TabIndex = 0;
            this.lblSystemName.Text = "GARAGE MANAGEMENT";
            this.lblSystemName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblUserRole);
            this.pnlHeader.Controls.Add(this.lblWelcomeUser);
            this.pnlHeader.Controls.Add(this.lblDashboardTitle);
            this.pnlHeader.Controls.Add(this.pnlHeaderBorder);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(240, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(944, 75);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblUserRole
            // 
            this.lblUserRole.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblUserRole.Location = new System.Drawing.Point(650, 38);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(268, 18);
            this.lblUserRole.TabIndex = 3;
            this.lblUserRole.Text = "Garage Management System  •  Active Session";
            this.lblUserRole.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblWelcomeUser
            // 
            this.lblWelcomeUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWelcomeUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcomeUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblWelcomeUser.Location = new System.Drawing.Point(650, 16);
            this.lblWelcomeUser.Name = "lblWelcomeUser";
            this.lblWelcomeUser.Size = new System.Drawing.Size(268, 22);
            this.lblWelcomeUser.TabIndex = 2;
            this.lblWelcomeUser.Text = "Welcome, Admin";
            this.lblWelcomeUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDashboardTitle
            // 
            this.lblDashboardTitle.AutoSize = true;
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboardTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblDashboardTitle.Location = new System.Drawing.Point(26, 20);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Size = new System.Drawing.Size(138, 32);
            this.lblDashboardTitle.TabIndex = 1;
            this.lblDashboardTitle.Text = "Dashboard";
            // 
            // pnlHeaderBorder
            // 
            this.pnlHeaderBorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pnlHeaderBorder.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeaderBorder.Location = new System.Drawing.Point(0, 74);
            this.pnlHeaderBorder.Name = "pnlHeaderBorder";
            this.pnlHeaderBorder.Size = new System.Drawing.Size(944, 1);
            this.pnlHeaderBorder.TabIndex = 0;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlMain.Controls.Add(this.pnlRecentServices);
            this.pnlMain.Controls.Add(this.pnlSpacer);
            this.pnlMain.Controls.Add(this.tlpCards);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(240, 75);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(28, 24, 28, 28);
            this.pnlMain.Size = new System.Drawing.Size(944, 564);
            this.pnlMain.TabIndex = 2;
            // 
            // pnlRecentServices
            // 
            this.pnlRecentServices.BackColor = System.Drawing.Color.White;
            this.pnlRecentServices.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRecentServices.Controls.Add(this.dgvRecentServices);
            this.pnlRecentServices.Controls.Add(this.lblRecentServicesTitle);
            this.pnlRecentServices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRecentServices.Location = new System.Drawing.Point(28, 178);
            this.pnlRecentServices.Name = "pnlRecentServices";
            this.pnlRecentServices.Padding = new System.Windows.Forms.Padding(20, 16, 20, 20);
            this.pnlRecentServices.Size = new System.Drawing.Size(888, 358);
            this.pnlRecentServices.TabIndex = 2;
            // 
            // dgvRecentServices
            // 
            this.dgvRecentServices.AllowUserToAddRows = false;
            this.dgvRecentServices.AllowUserToDeleteRows = false;
            this.dgvRecentServices.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvRecentServices.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRecentServices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecentServices.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecentServices.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecentServices.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRecentServices.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRecentServices.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRecentServices.ColumnHeadersHeight = 40;
            this.dgvRecentServices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRecentServices.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvRecentServices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecentServices.EnableHeadersVisualStyles = false;
            this.dgvRecentServices.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvRecentServices.Location = new System.Drawing.Point(20, 54);
            this.dgvRecentServices.MultiSelect = false;
            this.dgvRecentServices.Name = "dgvRecentServices";
            this.dgvRecentServices.ReadOnly = true;
            this.dgvRecentServices.RowHeadersVisible = false;
            this.dgvRecentServices.RowTemplate.Height = 36;
            this.dgvRecentServices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentServices.Size = new System.Drawing.Size(846, 282);
            this.dgvRecentServices.TabIndex = 1;
            this.dgvRecentServices.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRecentServices_CellContentClick);
            // 
            // lblRecentServicesTitle
            // 
            this.lblRecentServicesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRecentServicesTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecentServicesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblRecentServicesTitle.Location = new System.Drawing.Point(20, 16);
            this.lblRecentServicesTitle.Name = "lblRecentServicesTitle";
            this.lblRecentServicesTitle.Size = new System.Drawing.Size(846, 38);
            this.lblRecentServicesTitle.TabIndex = 0;
            this.lblRecentServicesTitle.Text = "Recent Services";
            this.lblRecentServicesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSpacer
            // 
            this.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer.Location = new System.Drawing.Point(28, 154);
            this.pnlSpacer.Name = "pnlSpacer";
            this.pnlSpacer.Size = new System.Drawing.Size(888, 24);
            this.pnlSpacer.TabIndex = 1;
            // 
            // tlpCards
            // 
            this.tlpCards.ColumnCount = 4;
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.Controls.Add(this.pnlCustomers, 0, 0);
            this.tlpCards.Controls.Add(this.pnlVehicles, 1, 0);
            this.tlpCards.Controls.Add(this.pnlMechanics, 2, 0);
            this.tlpCards.Controls.Add(this.pnlPending, 3, 0);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpCards.Location = new System.Drawing.Point(28, 24);
            this.tlpCards.Name = "tlpCards";
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.Size = new System.Drawing.Size(888, 130);
            this.tlpCards.TabIndex = 0;
            // 
            // pnlCustomers
            // 
            this.pnlCustomers.BackColor = System.Drawing.Color.White;
            this.pnlCustomers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCustomers.Controls.Add(this.lblCustomersCount);
            this.pnlCustomers.Controls.Add(this.lblCustomersTitle);
            this.pnlCustomers.Controls.Add(this.pnlCustomersAccent);
            this.pnlCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCustomers.Location = new System.Drawing.Point(0, 0);
            this.pnlCustomers.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlCustomers.Name = "pnlCustomers";
            this.pnlCustomers.Size = new System.Drawing.Size(206, 130);
            this.pnlCustomers.TabIndex = 0;
            // 
            // lblCustomersCount
            // 
            this.lblCustomersCount.AutoSize = true;
            this.lblCustomersCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomersCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblCustomersCount.Location = new System.Drawing.Point(16, 52);
            this.lblCustomersCount.Name = "lblCustomersCount";
            this.lblCustomersCount.Size = new System.Drawing.Size(60, 47);
            this.lblCustomersCount.TabIndex = 2;
            this.lblCustomersCount.Text = "50";
            // 
            // lblCustomersTitle
            // 
            this.lblCustomersTitle.AutoSize = true;
            this.lblCustomersTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCustomersTitle.Location = new System.Drawing.Point(18, 22);
            this.lblCustomersTitle.Name = "lblCustomersTitle";
            this.lblCustomersTitle.Size = new System.Drawing.Size(116, 19);
            this.lblCustomersTitle.TabIndex = 1;
            this.lblCustomersTitle.Text = "Total Customers";
            // 
            // pnlCustomersAccent
            // 
            this.pnlCustomersAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.pnlCustomersAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCustomersAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlCustomersAccent.Name = "pnlCustomersAccent";
            this.pnlCustomersAccent.Size = new System.Drawing.Size(204, 4);
            this.pnlCustomersAccent.TabIndex = 0;
            // 
            // pnlVehicles
            // 
            this.pnlVehicles.BackColor = System.Drawing.Color.White;
            this.pnlVehicles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlVehicles.Controls.Add(this.lblVehiclesCount);
            this.pnlVehicles.Controls.Add(this.lblVehiclesTitle);
            this.pnlVehicles.Controls.Add(this.pnlVehiclesAccent);
            this.pnlVehicles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlVehicles.Location = new System.Drawing.Point(222, 0);
            this.pnlVehicles.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlVehicles.Name = "pnlVehicles";
            this.pnlVehicles.Size = new System.Drawing.Size(206, 130);
            this.pnlVehicles.TabIndex = 1;
            // 
            // lblVehiclesCount
            // 
            this.lblVehiclesCount.AutoSize = true;
            this.lblVehiclesCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVehiclesCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblVehiclesCount.Location = new System.Drawing.Point(16, 52);
            this.lblVehiclesCount.Name = "lblVehiclesCount";
            this.lblVehiclesCount.Size = new System.Drawing.Size(60, 47);
            this.lblVehiclesCount.TabIndex = 2;
            this.lblVehiclesCount.Text = "35";
            // 
            // lblVehiclesTitle
            // 
            this.lblVehiclesTitle.AutoSize = true;
            this.lblVehiclesTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVehiclesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblVehiclesTitle.Location = new System.Drawing.Point(18, 22);
            this.lblVehiclesTitle.Name = "lblVehiclesTitle";
            this.lblVehiclesTitle.Size = new System.Drawing.Size(99, 19);
            this.lblVehiclesTitle.TabIndex = 1;
            this.lblVehiclesTitle.Text = "Total Vehicles";
            // 
            // pnlVehiclesAccent
            // 
            this.pnlVehiclesAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.pnlVehiclesAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlVehiclesAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlVehiclesAccent.Name = "pnlVehiclesAccent";
            this.pnlVehiclesAccent.Size = new System.Drawing.Size(204, 4);
            this.pnlVehiclesAccent.TabIndex = 0;
            // 
            // pnlMechanics
            // 
            this.pnlMechanics.BackColor = System.Drawing.Color.White;
            this.pnlMechanics.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMechanics.Controls.Add(this.lblMechanicsCount);
            this.pnlMechanics.Controls.Add(this.lblMechanicsTitle);
            this.pnlMechanics.Controls.Add(this.pnlMechanicsAccent);
            this.pnlMechanics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMechanics.Location = new System.Drawing.Point(444, 0);
            this.pnlMechanics.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlMechanics.Name = "pnlMechanics";
            this.pnlMechanics.Size = new System.Drawing.Size(206, 130);
            this.pnlMechanics.TabIndex = 2;
            // 
            // lblMechanicsCount
            // 
            this.lblMechanicsCount.AutoSize = true;
            this.lblMechanicsCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMechanicsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblMechanicsCount.Location = new System.Drawing.Point(16, 52);
            this.lblMechanicsCount.Name = "lblMechanicsCount";
            this.lblMechanicsCount.Size = new System.Drawing.Size(60, 47);
            this.lblMechanicsCount.TabIndex = 2;
            this.lblMechanicsCount.Text = "10";
            // 
            // lblMechanicsTitle
            // 
            this.lblMechanicsTitle.AutoSize = true;
            this.lblMechanicsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMechanicsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblMechanicsTitle.Location = new System.Drawing.Point(18, 22);
            this.lblMechanicsTitle.Name = "lblMechanicsTitle";
            this.lblMechanicsTitle.Size = new System.Drawing.Size(115, 19);
            this.lblMechanicsTitle.TabIndex = 1;
            this.lblMechanicsTitle.Text = "Total Mechanics";
            // 
            // pnlMechanicsAccent
            // 
            this.pnlMechanicsAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.pnlMechanicsAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMechanicsAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlMechanicsAccent.Name = "pnlMechanicsAccent";
            this.pnlMechanicsAccent.Size = new System.Drawing.Size(204, 4);
            this.pnlMechanicsAccent.TabIndex = 0;
            // 
            // pnlPending
            // 
            this.pnlPending.BackColor = System.Drawing.Color.White;
            this.pnlPending.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPending.Controls.Add(this.lblPendingCount);
            this.pnlPending.Controls.Add(this.lblPendingTitle);
            this.pnlPending.Controls.Add(this.pnlPendingAccent);
            this.pnlPending.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPending.Location = new System.Drawing.Point(666, 0);
            this.pnlPending.Margin = new System.Windows.Forms.Padding(0);
            this.pnlPending.Name = "pnlPending";
            this.pnlPending.Size = new System.Drawing.Size(222, 130);
            this.pnlPending.TabIndex = 3;
            // 
            // lblPendingCount
            // 
            this.lblPendingCount.AutoSize = true;
            this.lblPendingCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblPendingCount.Location = new System.Drawing.Point(16, 52);
            this.lblPendingCount.Name = "lblPendingCount";
            this.lblPendingCount.Size = new System.Drawing.Size(40, 47);
            this.lblPendingCount.TabIndex = 2;
            this.lblPendingCount.Text = "5";
            // 
            // lblPendingTitle
            // 
            this.lblPendingTitle.AutoSize = true;
            this.lblPendingTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblPendingTitle.Location = new System.Drawing.Point(18, 22);
            this.lblPendingTitle.Name = "lblPendingTitle";
            this.lblPendingTitle.Size = new System.Drawing.Size(124, 19);
            this.lblPendingTitle.TabIndex = 1;
            this.lblPendingTitle.Text = "Pending Services";
            // 
            // pnlPendingAccent
            // 
            this.pnlPendingAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.pnlPendingAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPendingAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlPendingAccent.Name = "pnlPendingAccent";
            this.pnlPendingAccent.Size = new System.Drawing.Size(220, 4);
            this.pnlPendingAccent.TabIndex = 0;
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1184, 639);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Garage Management System - Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlSidebar.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlRecentServices.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentServices)).EndInit();
            this.tlpCards.ResumeLayout(false);
            this.pnlCustomers.ResumeLayout(false);
            this.pnlCustomers.PerformLayout();
            this.pnlVehicles.ResumeLayout(false);
            this.pnlVehicles.PerformLayout();
            this.pnlMechanics.ResumeLayout(false);
            this.pnlMechanics.PerformLayout();
            this.pnlPending.ResumeLayout(false);
            this.pnlPending.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblSystemName;
        private System.Windows.Forms.Panel pnlSidebarDivider;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnVehicles;
        private System.Windows.Forms.Button btnMechanics;
        private System.Windows.Forms.Button btnServices;
        private System.Windows.Forms.Button btnPayments;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderBorder;
        private System.Windows.Forms.Label lblDashboardTitle;
        private System.Windows.Forms.Label lblWelcomeUser;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.TableLayoutPanel tlpCards;
        private System.Windows.Forms.Panel pnlCustomers;
        private System.Windows.Forms.Panel pnlCustomersAccent;
        private System.Windows.Forms.Label lblCustomersTitle;
        private System.Windows.Forms.Label lblCustomersCount;
        private System.Windows.Forms.Panel pnlVehicles;
        private System.Windows.Forms.Panel pnlVehiclesAccent;
        private System.Windows.Forms.Label lblVehiclesTitle;
        private System.Windows.Forms.Label lblVehiclesCount;
        private System.Windows.Forms.Panel pnlMechanics;
        private System.Windows.Forms.Panel pnlMechanicsAccent;
        private System.Windows.Forms.Label lblMechanicsTitle;
        private System.Windows.Forms.Label lblMechanicsCount;
        private System.Windows.Forms.Panel pnlPending;
        private System.Windows.Forms.Panel pnlPendingAccent;
        private System.Windows.Forms.Label lblPendingTitle;
        private System.Windows.Forms.Label lblPendingCount;
        private System.Windows.Forms.Panel pnlSpacer;
        private System.Windows.Forms.Panel pnlRecentServices;
        private System.Windows.Forms.Label lblRecentServicesTitle;
        private System.Windows.Forms.DataGridView dgvRecentServices;
    }
}