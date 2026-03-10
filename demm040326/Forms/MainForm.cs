using demm040326.Models;
using Microsoft.EntityFrameworkCore;

namespace demm040326.Forms
{
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        private string _roleName = string.Empty;

        public MainForm(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _roleName = _currentUser.Role?.Name ?? "Неизвестно";

            lblUser.Text = $"{_currentUser.Fio} ({_roleName})";

            SetupPermissions();
            LoadStatusFilter();
            LoadRequests();
        }

        /// <summary>
        /// Настройка видимости кнопок по роли
        /// </summary>
        private void SetupPermissions()
        {
            switch (_roleName)
            {
                case "Заказчик":
                    btnDelete.Visible = false;
                    break;
                case "Специалист":
                    btnAdd.Visible = false;
                    btnDelete.Visible = false;
                    break;
                case "Оператор":
                    // Оператор имеет доступ ко всему кроме удаления
                    btnDelete.Visible = false;
                    break;
                case "Менеджер":
                    // Менеджер — полный доступ
                    break;
            }
        }

        /// <summary>
        /// Заполняем выпадающий список статусов из БД
        /// </summary>
        private void LoadStatusFilter()
        {
            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.Add("Все");

            try
            {
                using var context = new Dem050326Context();
                var statuses = context.Statuses.OrderBy(s => s.IdStatus).ToList();
                foreach (var s in statuses)
                {
                    cmbStatusFilter.Items.Add(s.Name);
                }
            }
            catch { }

            cmbStatusFilter.SelectedIndex = 0;
        }

        /// <summary>
        /// Загрузка заявок с фильтрами
        /// </summary>
        private void LoadRequests(string? searchText = null, string? statusFilter = null)
        {
            try
            {
                using var context = new Dem050326Context();

                IQueryable<Reguest> query = context.Reguests
                    .Include(r => r.OrgTechType)
                    .Include(r => r.ProblemDescryption)
                    .Include(r => r.Status)
                    .Include(r => r.Master)
                    .Include(r => r.Client);

                // Фильтр по роли
                if (_roleName == "Заказчик")
                {
                    query = query.Where(r => r.IdClient == _currentUser.IdUser);
                }
                else if (_roleName == "Мастер")
                {
                    query = query.Where(r => r.IdMaster == _currentUser.IdUser);
                }

                // Фильтр по статусу
                if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "Все")
                {
                    query = query.Where(r => r.Status != null && r.Status.Name == statusFilter);
                }

                // Поиск по номеру заявки или модели
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    if (int.TryParse(searchText, out int reqId))
                    {
                        query = query.Where(r => r.IdReguest == reqId);
                    }
                    else
                    {
                        query = query.Where(r =>
                            r.Model.Contains(searchText) ||
                            (r.OrgTechType != null && r.OrgTechType.Name.Contains(searchText)));
                    }
                }

                var requests = query.OrderByDescending(r => r.StartDate).ToList();

                dgvRequests.DataSource = requests.Select(r => new
                {
                    ID = r.IdReguest,
                    Дата = r.StartDate.ToString("dd.MM.yyyy"),
                    Тип = r.OrgTechType?.Name ?? "",
                    Модель = r.Model,
                    Проблема = r.ProblemDescryption?.Name ?? "",
                    Статус = r.Status?.Name ?? "",
                    Мастер = r.Master?.Fio ?? "Не назначен",
                    Клиент = r.Client?.Fio ?? "",
                    Завершена = r.CompletionDate?.ToString("dd.MM.yyyy") ?? "",
                    Запчасти = r.RepairParts ?? ""
                }).ToList();

                UpdateStats(context);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Статистика: всего заявок, выполнено, среднее время
        /// </summary>
        private void UpdateStats(Dem050326Context context)
        {
            try
            {
                int total = context.Reguests.Count();

                // «Готова к выдаче» — id=3
                int completed = context.Reguests.Count(r => r.CompletionDate != null);

                var withDates = context.Reguests
                    .Where(r => r.CompletionDate != null)
                    .ToList();

                string avgTime = "Н/Д";
                if (withDates.Any())
                {
                    double avgDays = withDates
                        .Average(r => (r.CompletionDate!.Value - r.StartDate).TotalDays);
                    avgTime = $"{avgDays:F1} дн.";
                }

                lblStats.Text = $"Всего заявок: {total}  |  Выполнено: {completed}  |  Среднее время выполнения: {avgTime}";
            }
            catch { }
        }

        /// <summary>
        /// Получить ID выбранной строки
        /// </summary>
        private int GetSelectedId()
        {
            if (dgvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заявку из списка!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return -1;
            }
            return Convert.ToInt32(dgvRequests.SelectedRows[0].Cells["ID"].Value);
        }

        // --- Обработчики ---

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            var form = new RequestForm(_currentUser);
            if (form.ShowDialog() == DialogResult.OK)
                LoadRequests();
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            int id = GetSelectedId();
            if (id == -1) return;

            var form = new RequestForm(_currentUser, id);
            if (form.ShowDialog() == DialogResult.OK)
                LoadRequests();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            int id = GetSelectedId();
            if (id == -1) return;

            if (MessageBox.Show($"Удалить заявку №{id}? Это действие необратимо.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using var context = new Dem050326Context();

                // Сначала удаляем комментарии к заявке
                var comments = context.Comments.Where(c => c.IdRequest == id);
                context.Comments.RemoveRange(comments);

                var request = context.Reguests.Find(id);
                if (request != null)
                {
                    context.Reguests.Remove(request);
                    context.SaveChanges();
                    MessageBox.Show("Заявка удалена.", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRequests();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnComments_Click(object? sender, EventArgs e)
        {
            int id = GetSelectedId();
            if (id == -1) return;

            var form = new CommentsForm(_currentUser, id);
            form.ShowDialog();
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbStatusFilter.SelectedIndex = 0;
            LoadRequests();
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            string? status = cmbStatusFilter.SelectedItem?.ToString();
            LoadRequests(txtSearch.Text.Trim(), status);
        }

        private void CmbStatusFilter_Changed(object? sender, EventArgs e)
        {
            string? status = cmbStatusFilter.SelectedItem?.ToString();
            LoadRequests(txtSearch.Text.Trim(), status);
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            this.Hide();
            var login = new LoginForm();
            login.FormClosed += (s, args) => this.Close();
            login.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            var login = new LoginForm();
            login.FormClosed += (s, args) => this.Close();
            login.Show();
        }
    }
}
