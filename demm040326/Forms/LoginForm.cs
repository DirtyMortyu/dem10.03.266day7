using demm040326.Models;
using Microsoft.EntityFrameworkCore;

namespace demm040326.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var context = new Dem050326Context();

                // Ищем пользователя и подгружаем его роль
                var user = context.Users
                    .Include(u => u.Role)
                    .FirstOrDefault(u =>
                        u.Login == txtLogin.Text.Trim() &&
                        u.Password == txtPassword.Text.Trim());

                if (user == null)
                {
                    lblStatus.Text = "Неверный логин или пароль!";
                    return;
                }

                this.Hide();
                var mainForm = new MainForm(user);
                mainForm.FormClosed += (s, args) => this.Close();
                mainForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка подключения к базе данных:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
