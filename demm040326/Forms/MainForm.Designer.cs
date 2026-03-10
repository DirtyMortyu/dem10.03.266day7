namespace demm040326.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvRequests = new DataGridView();
            lblUser = new Label();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnComments = new Button();
            btnRefresh = new Button();
            btnLogout = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            cmbStatusFilter = new ComboBox();
            lblFilter = new Label();
            panelTop = new Panel();
            panelButtons = new Panel();
            button2 = new Button();
            lblStats = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            panelTop.SuspendLayout();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // dgvRequests
            // 
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AllowUserToDeleteRows = false;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.BackgroundColor = Color.White;
            dgvRequests.Dock = DockStyle.Fill;
            dgvRequests.Location = new Point(0, 85);
            dgvRequests.MultiSelect = false;
            dgvRequests.Name = "dgvRequests";
            dgvRequests.ReadOnly = true;
            dgvRequests.RowHeadersVisible = false;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.Size = new Size(950, 410);
            dgvRequests.TabIndex = 0;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblUser.Location = new Point(12, 10);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(0, 20);
            lblUser.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 10);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(140, 35);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Добавить заявку";
            btnAdd.Click += BtnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(162, 10);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(140, 35);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Редактировать";
            btnEdit.Click += BtnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(312, 10);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(130, 35);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Удалить";
            btnDelete.Click += BtnDelete_Click;
            // 
            // btnComments
            // 
            btnComments.Location = new Point(452, 10);
            btnComments.Name = "btnComments";
            btnComments.Size = new Size(140, 35);
            btnComments.TabIndex = 3;
            btnComments.Text = "Комментарии";
            btnComments.Click += BtnComments_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(602, 10);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(110, 35);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Обновить";
            btnRefresh.Click += BtnRefresh_Click;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.Location = new Point(1530, 10);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(100, 30);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Выйти";
            btnLogout.Click += BtnLogout_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(12, 48);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Поиск по № или модели...";
            txtSearch.Size = new Size(200, 23);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(218, 47);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 28);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Найти";
            btnSearch.Click += BtnSearch_Click;
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.Location = new Point(360, 47);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(200, 23);
            cmbStatusFilter.TabIndex = 4;
            cmbStatusFilter.SelectedIndexChanged += CmbStatusFilter_Changed;
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Location = new Point(310, 51);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(46, 15);
            lblFilter.TabIndex = 3;
            lblFilter.Text = "Статус:";
            // 
            // panelTop
            // 
            panelTop.Controls.Add(lblUser);
            panelTop.Controls.Add(txtSearch);
            panelTop.Controls.Add(btnSearch);
            panelTop.Controls.Add(lblFilter);
            panelTop.Controls.Add(cmbStatusFilter);
            panelTop.Controls.Add(btnLogout);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Padding = new Padding(10);
            panelTop.Size = new Size(950, 85);
            panelTop.TabIndex = 1;
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(button2);
            panelButtons.Controls.Add(btnAdd);
            panelButtons.Controls.Add(btnEdit);
            panelButtons.Controls.Add(btnDelete);
            panelButtons.Controls.Add(btnComments);
            panelButtons.Controls.Add(btnRefresh);
            panelButtons.Controls.Add(lblStats);
            panelButtons.Dock = DockStyle.Bottom;
            panelButtons.Location = new Point(0, 495);
            panelButtons.Name = "panelButtons";
            panelButtons.Padding = new Padding(10);
            panelButtons.Size = new Size(950, 85);
            panelButtons.TabIndex = 2;
            // 
            // button2
            // 
            button2.Location = new Point(828, 10);
            button2.Name = "button2";
            button2.Size = new Size(110, 35);
            button2.TabIndex = 6;
            button2.Text = "Выйти";
            button2.Click += button2_Click;
            // 
            // lblStats
            // 
            lblStats.AutoSize = true;
            lblStats.Font = new Font("Segoe UI", 9F);
            lblStats.Location = new Point(12, 55);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(0, 15);
            lblStats.TabIndex = 5;
            // 
            // MainForm
            // 
            ClientSize = new Size(950, 580);
            Controls.Add(dgvRequests);
            Controls.Add(panelTop);
            Controls.Add(panelButtons);
            MinimumSize = new Size(950, 580);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Учёт заявок на ремонт оргтехники — IT-Can";
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelButtons.ResumeLayout(false);
            panelButtons.PerformLayout();
            ResumeLayout(false);
        }

        private DataGridView dgvRequests;
        private Label lblUser;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnComments;
        private Button btnRefresh;
        private Button btnLogout;
        private TextBox txtSearch;
        private Button btnSearch;
        private ComboBox cmbStatusFilter;
        private Label lblFilter;
        private Panel panelTop;
        private Panel panelButtons;
        private Label lblStats;
        private Button button2;
    }
}
