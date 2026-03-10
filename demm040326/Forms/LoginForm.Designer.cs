namespace demm040326.Forms
{
    partial class LoginForm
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
            this.lblTitle = new Label();
            this.lblLogin = new Label();
            this.lblPassword = new Label();
            this.txtLogin = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.lblStatus = new Label();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblTitle.Location = new Point(55, 20);
            this.lblTitle.Size = new Size(330, 35);
            this.lblTitle.Text = "Сервисный центр бытовой техники";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblLogin
            this.lblLogin.Location = new Point(50, 75);
            this.lblLogin.AutoSize = true;
            this.lblLogin.Text = "Логин:";

            // txtLogin
            this.txtLogin.Location = new Point(50, 95);
            this.txtLogin.Size = new Size(300, 27);

            // lblPassword
            this.lblPassword.Location = new Point(50, 135);
            this.lblPassword.AutoSize = true;
            this.lblPassword.Text = "Пароль:";

            // txtPassword
            this.txtPassword.Location = new Point(50, 155);
            this.txtPassword.Size = new Size(300, 27);
            this.txtPassword.UseSystemPasswordChar = true;

            // btnLogin
            this.btnLogin.Location = new Point(50, 205);
            this.btnLogin.Size = new Size(300, 40);
            this.btnLogin.Text = "Войти";
            this.btnLogin.Click += new EventHandler(this.BtnLogin_Click);

            // lblStatus
            this.lblStatus.ForeColor = Color.Red;
            this.lblStatus.Location = new Point(50, 255);
            this.lblStatus.AutoSize = true;
            this.lblStatus.Text = "";

            // LoginForm
            this.AcceptButton = this.btnLogin;
            this.ClientSize = new Size(400, 290);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.lblStatus);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Авторизация";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblTitle;
        private Label lblLogin;
        private Label lblPassword;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblStatus;
    }
}
