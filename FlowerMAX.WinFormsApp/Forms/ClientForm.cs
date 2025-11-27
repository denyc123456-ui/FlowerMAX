// =============================================
// FlowerMAX.WinFormsApp - ClientForm.cs
// CRUD операції для клієнтів
// =============================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using FlowerMAX.DataAccess;
using FlowerMAX.DataAccess.Repositories;
using FlowerMAX.DataModels;

namespace FlowerMAX.WinFormsApp.Forms
{
    public partial class ClientForm : Form
    {
        private readonly DatabaseConnection _db;
        private readonly ClientRepository _clientRepo;
        private readonly OrderRepository _orderRepo;

        public ClientForm(DatabaseConnection db)
        {
            InitializeComponent();
            _db = db;
            _clientRepo = new ClientRepository(_db);
            _orderRepo = new OrderRepository(_db);

            InitializeForm();
            LoadClients();
        }

        private void InitializeForm()
        {
            this.Text = "Управління клієнтами";

            dgvClients.AutoGenerateColumns = false;
            dgvClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClients.MultiSelect = false;
            dgvClients.AllowUserToAddRows = false;
            dgvClients.ReadOnly = true;

            SetupDataGridViewColumns();
            UpdateButtonStates();
        }

        private void SetupDataGridViewColumns()
        {
            dgvClients.Columns.Clear();

            dgvClients.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ClientID",
                HeaderText = "ID",
                DataPropertyName = "ClientID",
                Width = 60
            });

            dgvClients.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FullName",
                HeaderText = "ПІБ",
                DataPropertyName = "FullName",
                Width = 200
            });

            dgvClients.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Email",
                HeaderText = "Email",
                DataPropertyName = "Email",
                Width = 200
            });

            dgvClients.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Phone",
                HeaderText = "Телефон",
                DataPropertyName = "Phone",
                Width = 130
            });

            dgvClients.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "City",
                HeaderText = "Місто",
                DataPropertyName = "City",
                Width = 120
            });

            dgvClients.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RegistrationDate",
                HeaderText = "Дата реєстрації",
                DataPropertyName = "RegistrationDate",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd.MM.yyyy"
                }
            });

            dgvClients.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "IsActive",
                HeaderText = "Активний",
                DataPropertyName = "IsActive",
                Width = 80
            });
        }

        private void LoadClients()
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                List<Client> clients = _clientRepo.GetAll();
                dgvClients.DataSource = clients;

                lblStatus.Text = $"Завантажено клієнтів: {clients.Count}";

                if (clients.Count > 0)
                {
                    dgvClients.Rows[0].Selected = true;
                }

                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження клієнтів:\n{ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void UpdateButtonStates()
        {
            bool hasSelection = dgvClients.SelectedRows.Count > 0;
            btnEdit.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
            btnViewOrders.Enabled = hasSelection;
        }

        // =============================================
        // ОБРОБНИКИ ПОДІЙ
        // =============================================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var dialog = new ClientEditDialog(null))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        int newId = _clientRepo.Create(dialog.Client);

                        MessageBox.Show(
                            $"Клієнта '{dialog.Client.FullName}' успішно створено!\nID: {newId}",
                            "Успіх",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        LoadClients();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Помилка створення клієнта:\n{ex.Message}",
                            "Помилка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count == 0)
                return;

            var selectedClient = dgvClients.SelectedRows[0].DataBoundItem as Client;
            if (selectedClient == null)
                return;

            using (var dialog = new ClientEditDialog(selectedClient))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        bool success = _clientRepo.Update(dialog.Client);

                        if (success)
                        {
                            MessageBox.Show(
                                $"Клієнта '{dialog.Client.FullName}' успішно оновлено!",
                                "Успіх",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            LoadClients();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Помилка оновлення клієнта:\n{ex.Message}",
                            "Помилка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count == 0)
                return;

            var selectedClient = dgvClients.SelectedRows[0].DataBoundItem as Client;
            if (selectedClient == null)
                return;

            var result = MessageBox.Show(
                $"Ви впевнені, що хочете деактивувати клієнта '{selectedClient.FullName}'?\n\n" +
                "Клієнт буде позначений як неактивний, але дані збережуться.",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    bool success = _clientRepo.Delete(selectedClient.ClientID);

                    if (success)
                    {
                        MessageBox.Show(
                            $"Клієнта '{selectedClient.FullName}' деактивовано!",
                            "Успіх",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        LoadClients();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Помилка деактивації клієнта:\n{ex.Message}",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void btnViewOrders_Click(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count == 0)
                return;

            var selectedClient = dgvClients.SelectedRows[0].DataBoundItem as Client;
            if (selectedClient == null)
                return;

            try
            {
                var orders = _orderRepo.GetByClientId(selectedClient.ClientID);

                string message = $"Клієнт: {selectedClient.FullName}\n";
                message += $"Email: {selectedClient.Email}\n";
                message += $"Телефон: {selectedClient.Phone}\n\n";
                message += $"Кількість замовлень: {orders.Count}\n\n";

                if (orders.Count > 0)
                {
                    message += "Останні замовлення:\n";
                    for (int i = 0; i < Math.Min(5, orders.Count); i++)
                    {
                        var order = orders[i];
                        message += $"  • {order.OrderNumber} - {order.OrderDate:dd.MM.yyyy} - {order.TotalAmount:N2} грн - {order.Status}\n";
                    }
                }
                else
                {
                    message += "Замовлень не знайдено.";
                }

                MessageBox.Show(message, "Історія замовлень", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження замовлень:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadClients();
        }

        private void dgvClients_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        private void dgvClients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEdit_Click(sender, e);
            }
        }

        // Мінімальний Designer
        private void InitializeComponent()
        {
            this.dgvClients = new DataGridView();
            this.btnAdd = new Button();
            this.btnEdit = new Button();
            this.btnDelete = new Button();
            this.btnViewOrders = new Button();
            this.btnRefresh = new Button();
            this.lblStatus = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).BeginInit();
            this.SuspendLayout();

            // dgvClients
            this.dgvClients.Location = new Point(10, 60);
            this.dgvClients.Size = new System.Drawing.Size(980, 450);
            this.dgvClients.SelectionChanged += dgvClients_SelectionChanged;
            this.dgvClients.CellDoubleClick += dgvClients_CellDoubleClick;

            // btnAdd
            this.btnAdd.Location = new Point(10, 20);
            this.btnAdd.Size = new System.Drawing.Size(110, 30);
            this.btnAdd.Text = "Додати";
            this.btnAdd.Click += btnAdd_Click;

            // btnEdit
            this.btnEdit.Location = new Point(130, 20);
            this.btnEdit.Size = new System.Drawing.Size(110, 30);
            this.btnEdit.Text = "Редагувати";
            this.btnEdit.Click += btnEdit_Click;

            // btnDelete
            this.btnDelete.Location = new Point(250, 20);
            this.btnDelete.Size = new System.Drawing.Size(110, 30);
            this.btnDelete.Text = "Деактивувати";
            this.btnDelete.Click += btnDelete_Click;

            // btnViewOrders
            this.btnViewOrders.Location = new Point(370, 20);
            this.btnViewOrders.Size = new System.Drawing.Size(130, 30);
            this.btnViewOrders.Text = "Історія замовлень";
            this.btnViewOrders.Click += btnViewOrders_Click;

            // btnRefresh
            this.btnRefresh.Location = new Point(510, 20);
            this.btnRefresh.Size = new System.Drawing.Size(110, 30);
            this.btnRefresh.Text = "Оновити";
            this.btnRefresh.Click += btnRefresh_Click;

            // lblStatus
            this.lblStatus.Location = new Point(10, 520);
            this.lblStatus.Size = new System.Drawing.Size(300, 20);
            this.lblStatus.Text = "Завантажено: 0";

            // ClientForm
            this.ClientSize = new System.Drawing.Size(1000, 550);
            this.Controls.Add(dgvClients);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnEdit);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnViewOrders);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(lblStatus);
            this.Text = "Клієнти";

            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).EndInit();
            this.ResumeLayout(false);
        }

        private DataGridView dgvClients;
        private Button btnAdd, btnEdit, btnDelete, btnViewOrders, btnRefresh;
        private Label lblStatus;
    }

    // =============================================
    // ДІАЛОГ РЕДАГУВАННЯ КЛІЄНТА
    // =============================================

    public class ClientEditDialog : Form
    {
        private Label lblFirstName, lblLastName, lblEmail, lblPhone, lblAddress, lblCity, lblPostalCode, lblActive;
        private TextBox txtFirstName, txtLastName, txtEmail, txtPhone, txtAddress, txtCity, txtPostalCode;
        private CheckBox chkActive;
        private Button btnOK, btnCancel;

        public Client Client { get; private set; }

        public ClientEditDialog(Client client)
        {
            InitializeComponents();

            if (client != null)
            {
                this.Text = "Редагування клієнта";
                Client = client;
                txtFirstName.Text = client.FirstName;
                txtLastName.Text = client.LastName;
                txtEmail.Text = client.Email;
                txtPhone.Text = client.Phone;
                txtAddress.Text = client.Address;
                txtCity.Text = client.City;
                txtPostalCode.Text = client.PostalCode;
                chkActive.Checked = client.IsActive;
            }
            else
            {
                this.Text = "Новий клієнт";
                Client = new Client { IsActive = true };
                chkActive.Checked = true;
            }
        }

        private void InitializeComponents()
        {
            this.Size = new System.Drawing.Size(500, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            int y = 20;
            int labelWidth = 120;
            int controlX = labelWidth + 30;

            // Ім'я
            lblFirstName = new Label { Text = "Ім'я: *", Location = new Point(20, y), AutoSize = true };
            txtFirstName = new TextBox { Location = new Point(controlX, y), Size = new System.Drawing.Size(320, 23), MaxLength = 50 };
            y += 35;

            // Прізвище
            lblLastName = new Label { Text = "Прізвище: *", Location = new Point(20, y), AutoSize = true };
            txtLastName = new TextBox { Location = new Point(controlX, y), Size = new System.Drawing.Size(320, 23), MaxLength = 50 };
            y += 35;

            // Email
            lblEmail = new Label { Text = "Email: *", Location = new Point(20, y), AutoSize = true };
            txtEmail = new TextBox { Location = new Point(controlX, y), Size = new System.Drawing.Size(320, 23), MaxLength = 100 };
            y += 35;

            // Телефон
            lblPhone = new Label { Text = "Телефон: *", Location = new Point(20, y), AutoSize = true };
            txtPhone = new TextBox { Location = new Point(controlX, y), Size = new System.Drawing.Size(200, 23), MaxLength = 20 };
            y += 35;

            // Адреса
            lblAddress = new Label { Text = "Адреса:", Location = new Point(20, y), AutoSize = true };
            txtAddress = new TextBox { Location = new Point(controlX, y), Size = new System.Drawing.Size(320, 23), MaxLength = 200 };
            y += 35;

            // Місто
            lblCity = new Label { Text = "Місто:", Location = new Point(20, y), AutoSize = true };
            txtCity = new TextBox { Location = new Point(controlX, y), Size = new System.Drawing.Size(200, 23), MaxLength = 50 };
            y += 35;

            // Поштовий індекс
            lblPostalCode = new Label { Text = "Поштовий індекс:", Location = new Point(20, y), AutoSize = true };
            txtPostalCode = new TextBox { Location = new Point(controlX, y), Size = new System.Drawing.Size(100, 23), MaxLength = 10 };
            y += 35;

            // Активний
            chkActive = new CheckBox { Text = "Активний", Location = new Point(controlX, y), AutoSize = true };
            y += 40;

            // Кнопки
            btnOK = new Button { Text = "Зберегти", Location = new Point(290, y), Size = new System.Drawing.Size(80, 30), DialogResult = DialogResult.OK };
            btnOK.Click += BtnOK_Click;

            btnCancel = new Button { Text = "Скасувати", Location = new Point(375, y), Size = new System.Drawing.Size(80, 30), DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[]
            {
                lblFirstName, txtFirstName,
                lblLastName, txtLastName,
                lblEmail, txtEmail,
                lblPhone, txtPhone,
                lblAddress, txtAddress,
                lblCity, txtCity,
                lblPostalCode, txtPostalCode,
                chkActive,
                btnOK, btnCancel
            });

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            // Валідація
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Ім'я є обов'язковим полем!", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Прізвище є обов'язковим полем!", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Введіть коректний email!", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text) || txtPhone.Text.Length < 10)
            {
                MessageBox.Show("Введіть коректний номер телефону (мінімум 10 символів)!", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            // Збереження даних
            Client.FirstName = txtFirstName.Text.Trim();
            Client.LastName = txtLastName.Text.Trim();
            Client.Email = txtEmail.Text.Trim();
            Client.Phone = txtPhone.Text.Trim();
            Client.Address = txtAddress.Text.Trim();
            Client.City = txtCity.Text.Trim();
            Client.PostalCode = txtPostalCode.Text.Trim();
            Client.IsActive = chkActive.Checked;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }
    }
}