namespace demm040326.Forms
{
    partial class CommentsForm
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
            this.lstComments = new ListBox();
            this.txtMessage = new TextBox();
            this.btnAdd = new Button();
            this.btnClose = new Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblTitle.Location = new Point(10, 10);
            this.lblTitle.AutoSize = true;

            // lstComments
            this.lstComments.Location = new Point(10, 42);
            this.lstComments.Size = new Size(460, 250);
            this.lstComments.Font = new Font("Segoe UI", 10F);

            // txtMessage
            this.txtMessage.Location = new Point(10, 300);
            this.txtMessage.Multiline = true;
            this.txtMessage.Size = new Size(460, 55);
            this.txtMessage.PlaceholderText = "Введите комментарий...";

            // btnAdd
            this.btnAdd.Location = new Point(10, 365);
            this.btnAdd.Size = new Size(225, 35);
            this.btnAdd.Text = "Добавить комментарий";
            this.btnAdd.Click += new EventHandler(this.BtnAdd_Click);

            // btnClose
            this.btnClose.Location = new Point(245, 365);
            this.btnClose.Size = new Size(225, 35);
            this.btnClose.Text = "Закрыть";
            this.btnClose.Click += new EventHandler(this.BtnClose_Click);

            // CommentsForm
            this.ClientSize = new Size(490, 415);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lstComments);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Комментарии";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblTitle;
        private ListBox lstComments;
        private TextBox txtMessage;
        private Button btnAdd;
        private Button btnClose;
    }
}
