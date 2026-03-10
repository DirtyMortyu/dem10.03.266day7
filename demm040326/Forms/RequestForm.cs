using demm040326.Models;
using Microsoft.EntityFrameworkCore;

namespace demm040326.Forms
{
    public partial class RequestForm : Form
    {
        private readonly User _currentUser;
        private readonly int? _requestId;
        private string _roleName;

        // Списки из справочников
        private List<OrgTechType> _techTypes = new();
        private List<ProblemDescryption> _problems = new();
        private List<Status> _statuses = new();
        private List<User> _masters = new();
        private List<User> _clients = new();

        public RequestForm(User currentUser, int? requestId = null)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _requestId = requestId;
            _roleName = _currentUser.Role?.Name ?? "";

            LoadDictionaries();
            SetupForRole();

            if (_requestId.HasValue)
            {
                lblTitle.Text = $"Редактирование заявки №{_requestId}";
                LoadRequestData();
            }
            else
            {
                // Для новой заявки — статус «Новая заявка» по умолчанию
                var newStatus = _statuses.FirstOrDefault(s => s.Name == "Новая заявка");
                if (newStatus != null)
                    cmbStatus.SelectedItem = newStatus;

                // Если заказчик, автоматически выбираем его как клиента
                if (_roleName == "Заказчик")
                {
                    var self = _clients.FirstOrDefault(c => c.IdUser == _currentUser.IdUser);
                    if (self != null)
                        cmbClient.SelectedItem = self;
                }
            }
        }

        /// <summary>
        /// Загрузка справочников из БД
        /// </summary>
        private void LoadDictionaries()
        {
            try
            {
                using var context = new Dem050326Context();

                // Типы техники
                _techTypes = context.OrgTechTypes.OrderBy(t => t.IdOrgTechType).ToList();
                cmbType.DataSource = _techTypes;
                cmbType.DisplayMember = "Name";

                // Описания проблем
                _problems = context.ProblemDescryptions.OrderBy(p => p.IdProblemDescryption).ToList();
                cmbProblem.DataSource = _problems;
                cmbProblem.DisplayMember = "Name";

                // Статусы
                _statuses = context.Statuses.OrderBy(s => s.IdStatus).ToList();
                cmbStatus.DataSource = _statuses;
                cmbStatus.DisplayMember = "Name";

                // Мастера (роль id=2)
                _masters = context.Users
                    .Include(u => u.Role)
                    .Where(u => u.IdType == 2)
                    .OrderBy(u => u.Fio)
                    .ToList();

                cmbMaster.Items.Clear();
                cmbMaster.Items.Add("Не назначен");
                foreach (var m in _masters)
                    cmbMaster.Items.Add(m);
                cmbMaster.SelectedIndex = 0;

                // Клиенты (роль id=4 — Заказчик)
                _clients = context.Users
                    .Include(u => u.Role)
                    .Where(u => u.IdType == 4)
                    .OrderBy(u => u.Fio)
                    .ToList();

                cmbClient.DataSource = _clients;
                cmbClient.DisplayMember = "Fio";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Настройка полей по роли пользователя
        /// </summary>
        private void SetupForRole()
        {
            if (_roleName == "Заказчик")
            {
                // Заказчик не может менять статус, мастера, запчасти
                cmbStatus.Enabled = false;
                cmbMaster.Enabled = false;
                cmbClient.Enabled = false;
                txtParts.Enabled = false;
            }
            else if (_roleName == "Мастер")
            {
                // Мастер может менять статус и запчасти, но не тип/модель/клиента
                cmbType.Enabled = false;
                txtModel.Enabled = false;
                cmbProblem.Enabled = false;
                cmbMaster.Enabled = false;
                cmbClient.Enabled = false;
            }
        }

        /// <summary>
        /// Загрузка данных существующей заявки
        /// </summary>
        private void LoadRequestData()
        {
            try
            {
                using var context = new Dem050326Context();

                var request = context.Reguests
                    .Include(r => r.OrgTechType)
                    .Include(r => r.ProblemDescryption)
                    .Include(r => r.Status)
                    .Include(r => r.Master)
                    .Include(r => r.Client)
                    .FirstOrDefault(r => r.IdReguest == _requestId);

                if (request == null)
                {
                    MessageBox.Show("Заявка не найдена!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                // Выбираем тип техники
                var techType = _techTypes.FirstOrDefault(t => t.IdOrgTechType == request.IdOrgTechType);
                if (techType != null) cmbType.SelectedItem = techType;

                txtModel.Text = request.Model;

                // Выбираем проблему
                var problem = _problems.FirstOrDefault(p => p.IdProblemDescryption == request.IdProblemDescryption);
                if (problem != null) cmbProblem.SelectedItem = problem;

                // Выбираем статус
                var status = _statuses.FirstOrDefault(s => s.IdStatus == request.IdStatus);
                if (status != null) cmbStatus.SelectedItem = status;

                // Выбираем мастера
                if (request.IdMaster.HasValue)
                {
                    var master = _masters.FirstOrDefault(m => m.IdUser == request.IdMaster);
                    if (master != null) cmbMaster.SelectedItem = master;
                }

                // Выбираем клиента
                var client = _clients.FirstOrDefault(c => c.IdUser == request.IdClient);
                if (client != null) cmbClient.SelectedItem = client;

                txtParts.Text = request.RepairParts ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заявки:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            // Валидация
            if (cmbType.SelectedItem is not OrgTechType selectedType)
            {
                MessageBox.Show("Выберите вид оргтехники!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Введите модель!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbProblem.SelectedItem is not ProblemDescryption selectedProblem)
            {
                MessageBox.Show("Выберите описание проблемы!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbStatus.SelectedItem is not Status selectedStatus)
            {
                MessageBox.Show("Выберите статус!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbClient.SelectedItem is not User selectedClient)
            {
                MessageBox.Show("Выберите клиента!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var context = new Dem050326Context();

                Reguest request;

                if (_requestId.HasValue)
                {
                    request = context.Reguests.Find(_requestId.Value)!;
                }
                else
                {
                    request = new Reguest
                    {
                        StartDate = DateTime.Now
                    };
                    context.Reguests.Add(request);
                }

                request.IdOrgTechType = selectedType.IdOrgTechType;
                request.Model = txtModel.Text.Trim();
                request.IdProblemDescryption = selectedProblem.IdProblemDescryption;
                request.IdStatus = selectedStatus.IdStatus;
                request.IdClient = selectedClient.IdUser;
                request.RepairParts = string.IsNullOrWhiteSpace(txtParts.Text) ? null : txtParts.Text.Trim();

                // Мастер
                if (cmbMaster.SelectedItem is User selectedMaster)
                {
                    request.IdMaster = selectedMaster.IdUser;
                }
                else
                {
                    request.IdMaster = null;
                }

                // Дата завершения — автоматически при статусе «Готова к выдаче»
                if (selectedStatus.Name == "Готова к выдаче" && request.CompletionDate == null)
                {
                    request.CompletionDate = DateTime.Now;
                }

                context.SaveChanges();

                MessageBox.Show("Заявка сохранена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void RequestForm_Load(object sender, EventArgs e)
        {

        }
    }
}
