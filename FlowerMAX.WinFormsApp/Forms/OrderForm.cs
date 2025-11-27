// =============================================
// FlowerMAX.WinFormsApp - OrderForm.cs
// Перегляд та управління замовленнями
// =============================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using FlowerMAX.DataAccess;
using FlowerMAX.DataAccess.Repositories;
using FlowerMAX.DataModels;

namespace FlowerMAX.WinFormsApp.Forms
{
    public partial class OrderForm : Form
    {
        private readonly DatabaseConnection _db;
        private readonly OrderRepository _orderRepo;

        public OrderForm(DatabaseConnection db)
        {
            InitializeComponent();
            _db = db;
            _orderRepo = new OrderRepository(_db);

            InitializeForm();
            LoadOrders();
        }

        private void InitializeForm()
        {
            this.Text = "Управління замовленнями";

            // Налаштування dgvOrders
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.MultiSelect = false;
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.ReadOnly = true;

            SetupOrdersGridColumns();

            // Налаштування dgvDetails
            dgvDetails.AutoGenerateColumns = false;
            dgvDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetails.AllowUserToAddRows = false;
            dgvDetails.ReadOnly = true;

            SetupDetailsGridColumns();

            // Заповнення ComboBox статусів
            cmbStatusFilter.Items.Add("Всі статуси");
            cmbStatusFilter.Items.AddRange(new object[]
            {
                "New", "Confirmed", "Packing", "Shipping", "Delivered", "Cancelled", "Returned"
            });
            cmbStatusFilter.SelectedIndex = 0;

            UpdateButtonStates();
        }

        private void SetupOrdersGridColumns()
        {
            dgvOrders.Columns.Clear();

            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "OrderNumber",
                HeaderText = "№ Замовлення",
                DataPropertyName = "OrderNumber",
                Width = 120
            });

            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "OrderDate",
                HeaderText = "Дата",
                DataPropertyName = "OrderDate",
                Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" }
            });

            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ClientName",
                HeaderText = "Клієнт",
                DataPropertyName = "ClientName",
                Width = 200
            });

            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalAmount",
                HeaderText = "Сума (грн)",
                DataPropertyName = "TotalAmount",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "Статус",
                DataPropertyName = "Status",
                Width = 100
            });

            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PaymentStatus",
                HeaderText = "Оплата",
                DataPropertyName = "PaymentStatus",
                Width = 90
            });

            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DeliveryCity",
                HeaderText = "Місто доставки",
                DataPropertyName = "DeliveryCity",
                Width = 130
            });
        }

        private void SetupDetailsGridColumns()
        {
            dgvDetails.Columns.Clear();

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText = "Товар",
                DataPropertyName = "ProductName",
                Width = 200
            });

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColorName",
                HeaderText = "Колір",
                DataPropertyName = "ColorName",
                Width = 100
            });

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SizeName",
                HeaderText = "Розмір",
                DataPropertyName = "SizeName",
                Width = 80
            });

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PrintName",
                HeaderText = "Принт",
                DataPropertyName = "PrintName",
                Width = 150
            });

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                HeaderText = "К-сть",
                DataPropertyName = "Quantity",
                Width = 60,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "UnitPrice",
                HeaderText = "Ціна",
                DataPropertyName = "UnitPrice",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Subtotal",
                HeaderText = "Сума",
                DataPropertyName = "Subtotal",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
        }

        private void LoadOrders()
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                List<Order> orders = _orderRepo.GetAll();

                // Фільтрація за статусом
                if (cmbStatusFilter.SelectedIndex > 0)
                {
                    string status = cmbStatusFilter.SelectedItem.ToString();
                    orders = orders.FindAll(o => o.Status == status);
                }

                dgvOrders.DataSource = orders;
                lblStatus.Text = $"Замовлень знайдено: {orders.Count}";

                if (orders.Count > 0)
                {
                    dgvOrders.Rows[0].Selected = true;
                    LoadOrderDetails(orders[0].OrderID);
                }
                else
                {
                    dgvDetails.DataSource = null;
                }

                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження замовлень:\n{ex.Message}",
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

        private void LoadOrderDetails(int orderId)
        {
            try
            {
                var details = _orderRepo.GetOrderDetails(orderId);
                dgvDetails.DataSource = details;

                lblDetailsStatus.Text = $"Товарів у замовленні: {details.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження деталей:\n{ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void UpdateButtonStates()
        {
            bool hasSelection = dgvOrders.SelectedRows.Count > 0;

            if (hasSelection)
            {
                var selectedOrder = dgvOrders.SelectedRows[0].DataBoundItem as Order;
                if (selectedOrder != null)
                {
                    // Можна змінювати статус тільки для активних замовлень
                    btnChangeStatus.Enabled = selectedOrder.Status != "Delivered" &&
                                            selectedOrder.Status != "Cancelled";
                    btnViewInfo.Enabled = true;
                }
            }
            else
            {
                btnChangeStatus.Enabled = false;
                btnViewInfo.Enabled = false;
            }
        }

        // =============================================
        // ОБРОБНИКИ ПОДІЙ
        // =============================================

        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count > 0)
            {
                var selectedOrder = dgvOrders.SelectedRows[0].DataBoundItem as Order;
                if (selectedOrder != null)
                {
                    LoadOrderDetails(selectedOrder.OrderID);
                    UpdateOrderInfoPanel(selectedOrder);
                }
            }

            UpdateButtonStates();
        }

        private void UpdateOrderInfoPanel(Order order)
        {
            lblOrderInfo.Text = $"Замовлення: {order.OrderNumber}\n" +
                               $"Клієнт: {order.ClientName}\n" +
                               $"Email: {order.Email}\n" +
                               $"Телефон: {order.Phone}\n" +
                               $"Адреса: {order.DeliveryAddress}, {order.DeliveryCity}\n" +
                               $"Оплата: {order.PaymentMethod} ({order.PaymentStatus})";
        }

        private void btnChangeStatus_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
                return;

            var selectedOrder = dgvOrders.SelectedRows[0].DataBoundItem as Order;
            if (selectedOrder == null)
                return;

            using (var dialog = new ChangeStatusDialog(selectedOrder.Status))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var request = new UpdateOrderStatusRequest
                        {
                            OrderID = selectedOrder.OrderID,
                            NewStatus = dialog.NewStatus,
                            Notes = dialog.Notes
                        };

                        bool success = _orderRepo.UpdateOrderStatus(request);

                        if (success)
                        {
                            MessageBox.Show(
                                $"Статус замовлення змінено на '{dialog.NewStatus}'!",
                                "Успіх",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            LoadOrders();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Помилка зміни статусу:\n{ex.Message}",
                            "Помилка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        private void btnViewInfo_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
                return;

            var selectedOrder = dgvOrders.SelectedRows[0].DataBoundItem as Order;
            if (selectedOrder == null)
                return;

            var details = _orderRepo.GetOrderDetails(selectedOrder.OrderID);

            string info = $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
            info += $"ЗАМОВЛЕННЯ {selectedOrder.OrderNumber}\n";
            info += $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n";
            info += $"Дата: {selectedOrder.OrderDate:dd.MM.yyyy HH:mm}\n";
            info += $"Статус: {selectedOrder.Status}\n";
            info += $"Оплата: {selectedOrder.PaymentStatus}\n\n";
            info += $"КЛІЄНТ:\n";
            info += $"  {selectedOrder.ClientName}\n";
            info += $"  {selectedOrder.Email}\n";
            info += $"  {selectedOrder.Phone}\n\n";
            info += $"ДОСТАВКА:\n";
            info += $"  {selectedOrder.DeliveryAddress}\n";
            info += $"  {selectedOrder.DeliveryCity}\n";
            info += $"  Спосіб оплати: {selectedOrder.PaymentMethod}\n\n";
            info += $"ТОВАРИ:\n";

            foreach (var detail in details)
            {
                info += $"  • {detail.ProductName} ({detail.ColorName}/{detail.SizeName}/{detail.PrintName})\n";
                info += $"    {detail.Quantity} шт. × {detail.UnitPrice:N2} грн = {detail.Subtotal:N2} грн\n";
            }

            info += $"\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
            info += $"РАЗОМ: {selectedOrder.TotalAmount:N2} грн\n";
            info += $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";

            MessageBox.Show(info, "Деталі замовлення", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOrders();
        }

        // Мінімальний Designer
        private void InitializeComponent()
        {
            this.splitContainer = new SplitContainer();
            this.dgvOrders = new DataGridView();
            this.dgvDetails = new DataGridView();
            this.cmbStatusFilter = new ComboBox();
            this.btnChangeStatus = new Button();
            this.btnViewInfo = new Button();
            this.btnRefresh = new Button();
            this.lblStatus = new Label();
            this.lblDetailsStatus = new Label();
            this.lblOrderInfo = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.SuspendLayout();

            // splitContainer
            this.splitContainer.Dock = DockStyle.Fill;
            this.splitContainer.Location = new Point(0, 60);
            this.splitContainer.Orientation = Orientation.Horizontal;
            this.splitContainer.Size = new System.Drawing.Size(1200, 600);
            this.splitContainer.SplitterDistance = 300;

            // dgvOrders
            this.dgvOrders.Dock = DockStyle.Fill;
            this.dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;
            this.splitContainer.Panel1.Controls.Add(dgvOrders);

            // dgvDetails
            this.dgvDetails.Dock = DockStyle.Fill;
            this.splitContainer.Panel2.Controls.Add(dgvDetails);

            // cmbStatusFilter
            this.cmbStatusFilter.Location = new Point(10, 20);
            this.cmbStatusFilter.Size = new System.Drawing.Size(150, 25);
            this.cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.SelectedIndexChanged += cmbStatusFilter_SelectedIndexChanged;

            // btnChangeStatus
            this.btnChangeStatus.Location = new Point(170, 20);
            this.btnChangeStatus.Size = new System.Drawing.Size(120, 30);
            this.btnChangeStatus.Text = "Змінити статус";
            this.btnChangeStatus.Click += btnChangeStatus_Click;

            // btnViewInfo
            this.btnViewInfo.Location = new Point(300, 20);
            this.btnViewInfo.Size = new System.Drawing.Size(100, 30);
            this.btnViewInfo.Text = "Детальніше";
            this.btnViewInfo.Click += btnViewInfo_Click;

            // btnRefresh
            this.btnRefresh.Location = new Point(410, 20);
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.Text = "Оновити";
            this.btnRefresh.Click += btnRefresh_Click;

            // lblStatus
            this.lblStatus.Location = new Point(520, 25);
            this.lblStatus.Size = new System.Drawing.Size(300, 20);

            // lblDetailsStatus
            this.lblDetailsStatus.Location = new Point(10, 670);
            this.lblDetailsStatus.Size = new System.Drawing.Size(300, 20);

            // lblOrderInfo
            this.lblOrderInfo.Location = new Point(820, 25);
            this.lblOrderInfo.Size = new System.Drawing.Size(370, 120);
            this.lblOrderInfo.Text = "Оберіть замовлення";

            // OrderForm
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(splitContainer);
            this.Controls.Add(cmbStatusFilter);
            this.Controls.Add(btnChangeStatus);
            this.Controls.Add(btnViewInfo);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(lblStatus);
            this.Controls.Add(lblDetailsStatus);
            this.Controls.Add(lblOrderInfo);
            this.Text = "Замовлення";

            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.ResumeLayout(false);
        }

        private SplitContainer splitContainer;
        private DataGridView dgvOrders, dgvDetails;
        private ComboBox cmbStatusFilter;
        private Button btnChangeStatus, btnViewInfo, btnRefresh;
        private Label lblStatus, lblDetailsStatus, lblOrderInfo;
    }

    // =============================================
    // ДІАЛОГ ЗМІНИ СТАТУСУ
    // =============================================

    public class ChangeStatusDialog : Form
    {
        private Label lblCurrentStatus, lblNewStatus, lblNotes;
        private ComboBox cmbNewStatus;
        private TextBox txtNotes;
        private Button btnOK, btnCancel;

        public string NewStatus => cmbNewStatus.SelectedItem?.ToString();
        public string Notes => txtNotes.Text;

        public ChangeStatusDialog(string currentStatus)
        {
            InitializeComponents(currentStatus);
        }

        private void InitializeComponents(string currentStatus)
        {
            this.Size = new System.Drawing.Size(450, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Зміна статусу замовлення";

            int y = 20;

            lblCurrentStatus = new Label
            {
                Text = $"Поточний статус: {currentStatus}",
                Location = new Point(20, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            y += 35;

            lblNewStatus = new Label { Text = "Новий статус:", Location = new Point(20, y), AutoSize = true };
            cmbNewStatus = new ComboBox
            {
                Location = new Point(150, y),
                Size = new System.Drawing.Size(260, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbNewStatus.Items.AddRange(new object[]
            {
                "Confirmed", "Packing", "Shipping", "Delivered", "Cancelled", "Returned"
            });
            cmbNewStatus.SelectedIndex = 0;
            y += 35;

            lblNotes = new Label { Text = "Примітки:", Location = new Point(20, y), AutoSize = true };
            y += 25;

            txtNotes = new TextBox
            {
                Location = new Point(20, y),
                Size = new System.Drawing.Size(390, 80),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            y += 90;

            btnOK = new Button
            {
                Text = "Змінити",
                Location = new Point(250, y),
                Size = new System.Drawing.Size(80, 30),
                DialogResult = DialogResult.OK
            };

            btnCancel = new Button
            {
                Text = "Скасувати",
                Location = new Point(335, y),
                Size = new System.Drawing.Size(80, 30),
                DialogResult = DialogResult.Cancel
            };

            this.Controls.AddRange(new Control[]
            {
                lblCurrentStatus, lblNewStatus, cmbNewStatus, lblNotes, txtNotes, btnOK, btnCancel
            });

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }
    }
}