namespace demm040326.Forms
{
    partial class RequestForm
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
            lblTitle = new Label();
            lblType = new Label();
            cmbType = new ComboBox();
            lblModel = new Label();
            txtModel = new TextBox();
            lblProblem = new Label();
            cmbProblem = new ComboBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            lblMaster = new Label();
            cmbMaster = new ComboBox();
            lblClient = new Label();
            cmbClient = new ComboBox();
            lblParts = new Label();
            txtParts = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(131, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Новая заявка";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(20, 50);
            lblType.Name = "lblType";
            lblType.Size = new Size(95, 15);
            lblType.TabIndex = 1;
            lblType.Text = "Вид оргтехники:";
            // 
            // cmbType
            // 
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Location = new Point(20, 70);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(350, 23);
            cmbType.TabIndex = 2;
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Location = new Point(20, 108);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(53, 15);
            lblModel.TabIndex = 3;
            lblModel.Text = "Модель:";
            // 
            // txtModel
            // 
            txtModel.Location = new Point(20, 128);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(350, 23);
            txtModel.TabIndex = 4;
            // 
            // lblProblem
            // 
            lblProblem.AutoSize = true;
            lblProblem.Location = new Point(20, 166);
            lblProblem.Name = "lblProblem";
            lblProblem.Size = new Size(127, 15);
            lblProblem.TabIndex = 5;
            lblProblem.Text = "Описание проблемы:";
            // 
            // cmbProblem
            // 
            cmbProblem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProblem.Location = new Point(20, 186);
            cmbProblem.Name = "cmbProblem";
            cmbProblem.Size = new Size(350, 23);
            cmbProblem.TabIndex = 6;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(20, 224);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(46, 15);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Статус:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Location = new Point(20, 244);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(350, 23);
            cmbStatus.TabIndex = 8;
            // 
            // lblMaster
            // 
            lblMaster.AutoSize = true;
            lblMaster.Location = new Point(20, 282);
            lblMaster.Name = "lblMaster";
            lblMaster.Size = new Size(51, 15);
            lblMaster.TabIndex = 9;
            lblMaster.Text = "Мастер:";
            // 
            // cmbMaster
            // 
            cmbMaster.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMaster.Location = new Point(20, 302);
            cmbMaster.Name = "cmbMaster";
            cmbMaster.Size = new Size(350, 23);
            cmbMaster.TabIndex = 10;
            // 
            // lblClient
            // 
            lblClient.AutoSize = true;
            lblClient.Location = new Point(20, 340);
            lblClient.Name = "lblClient";
            lblClient.Size = new Size(49, 15);
            lblClient.TabIndex = 11;
            lblClient.Text = "Клиент:";
            // 
            // cmbClient
            // 
            cmbClient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClient.Location = new Point(20, 360);
            cmbClient.Name = "cmbClient";
            cmbClient.Size = new Size(350, 23);
            cmbClient.TabIndex = 12;
            // 
            // lblParts
            // 
            lblParts.AutoSize = true;
            lblParts.Location = new Point(20, 398);
            lblParts.Name = "lblParts";
            lblParts.Size = new Size(61, 15);
            lblParts.TabIndex = 13;
            lblParts.Text = "Запчасти:";
            // 
            // txtParts
            // 
            txtParts.Location = new Point(20, 418);
            txtParts.Name = "txtParts";
            txtParts.Size = new Size(350, 23);
            txtParts.TabIndex = 14;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(20, 465);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(170, 40);
            btnSave.TabIndex = 15;
            btnSave.Text = "Сохранить";
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(200, 465);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(170, 40);
            btnCancel.TabIndex = 16;
            btnCancel.Text = "Отмена";
            btnCancel.Click += BtnCancel_Click;
            // 
            // RequestForm
            // 
            ClientSize = new Size(389, 517);
            Controls.Add(lblTitle);
            Controls.Add(lblType);
            Controls.Add(cmbType);
            Controls.Add(lblModel);
            Controls.Add(txtModel);
            Controls.Add(lblProblem);
            Controls.Add(cmbProblem);
            Controls.Add(lblStatus);
            Controls.Add(cmbStatus);
            Controls.Add(lblMaster);
            Controls.Add(cmbMaster);
            Controls.Add(lblClient);
            Controls.Add(cmbClient);
            Controls.Add(lblParts);
            Controls.Add(txtParts);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "RequestForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Заявка";
            Load += RequestForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblType;
        private ComboBox cmbType;
        private Label lblModel;
        private TextBox txtModel;
        private Label lblProblem;
        private ComboBox cmbProblem;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Label lblMaster;
        private ComboBox cmbMaster;
        private Label lblClient;
        private ComboBox cmbClient;
        private Label lblParts;
        private TextBox txtParts;
        private Button btnSave;
        private Button btnCancel;
    }
}
