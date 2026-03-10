using demm040326.Models;
using Microsoft.EntityFrameworkCore;

namespace demm040326.Forms
{
    public partial class CommentsForm : Form
    {
        private readonly User _currentUser;
        private readonly int _requestId;
        private string _roleName;

        public CommentsForm(User currentUser, int requestId)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _requestId = requestId;
            _roleName = _currentUser.Role?.Name ?? "";

            lblTitle.Text = $"Комментарии к заявке №{_requestId}";

            // Только мастера и менеджеры могут добавлять комментарии
            bool canComment = _roleName == "Мастер" || _roleName == "Менеджер";
            txtMessage.Enabled = canComment;
            btnAdd.Enabled = canComment;

            LoadComments();
        }

        private void LoadComments()
        {
            try
            {
                using var context = new Dem050326Context();

                var comments = context.Comments
                    .Include(c => c.Master)
                    .Where(c => c.IdRequest == _requestId)
                    .OrderBy(c => c.IdComment)
                    .ToList();

                lstComments.Items.Clear();

                if (comments.Count == 0)
                {
                    lstComments.Items.Add("Комментариев пока нет.");
                    return;
                }

                foreach (var c in comments)
                {
                    string author = c.Master?.Fio ?? "Неизвестный";
                    lstComments.Items.Add($"[{author}]: {c.Message}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки комментариев:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text))
            {
                MessageBox.Show("Введите текст комментария!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var context = new Dem050326Context();

                var comment = new Comment
                {
                    Message = txtMessage.Text.Trim(),
                    IdMaster = _currentUser.IdUser,
                    IdRequest = _requestId
                };

                context.Comments.Add(comment);
                context.SaveChanges();

                txtMessage.Clear();
                LoadComments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления комментария:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
