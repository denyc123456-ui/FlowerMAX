using System;
using System.Data;
using System.Data.SqlClient; // Необхідно для SQL команд
using System.Drawing;        // Необхідно для UI (Point, Size)
using System.Windows.Forms;
using FlowerMAX.DataAccess;

namespace FlowerMAX.WinFormsApp.Forms
{
    public partial class CreateOrderForm : Form
    {
        private readonly DatabaseConnection _db;

        // Елементи інтерфейсу
        private ComboBox cmbClients;
        private TextBox txtAddress;
        private ComboBox cmbPaymentMethod;
        private ComboBox cmbProducts;
        private NumericUpDown numQuantity;
        private DataGridView dgvOrderItems;
        private Label lblTotalAmount;
        private Button btnAddItem;
        private Button btnSaveOrder;

        // Дані
        private DataTable _cartTable;
        private decimal _totalAmount = 0;

        public CreateOrderForm(DatabaseConnection db)
        {
            _db = db;
            InitializeComponent(); // Побудова інтерфейсу
            InitializeData();      // Підготовка даних
        }

        // --- 1. Оновлена ініціалізація даних ---
        private void InitializeData()
        {
            // 1. Створюємо структуру таблиці
            _cartTable = new DataTable();
            _cartTable.Columns.Add("ProductID", typeof(int));
            _cartTable.Columns.Add("ProductInfo", typeof(string));
            _cartTable.Columns.Add("Price", typeof(decimal));
            _cartTable.Columns.Add("Quantity", typeof(int));
            _cartTable.Columns.Add("Sum", typeof(decimal));

            // 2. Підписуємось на подію "Дані зв'язано"
            // Це гарантує, що ми будемо форматувати стовпці тільки коли вони вже існують
            dgvOrderItems.DataBindingComplete += DgvOrderItems_DataBindingComplete;

            // 3. Прив'язуємо дані
            dgvOrderItems.DataSource = _cartTable;

            // 4. Завантаження списків з БД
            LoadClients();
            LoadProducts();

            // 5. Заповнення методів оплати
            cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "Card", "Online" });
            cmbPaymentMethod.SelectedIndex = 0;
        }

        // --- Цей метод спрацює автоматично, коли таблиця отримає дані ---
        private void DgvOrderItems_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // Перевіряємо, чи стовпці вже створені, щоб уникнути помилки
            if (dgvOrderItems.Columns["ProductInfo"] != null)
            {
                dgvOrderItems.Columns["ProductID"].Visible = false; // Ховаємо ID

                dgvOrderItems.Columns["ProductInfo"].HeaderText = "Товар";
                dgvOrderItems.Columns["ProductInfo"].Width = 250;

                dgvOrderItems.Columns["Price"].HeaderText = "Ціна";
                dgvOrderItems.Columns["Quantity"].HeaderText = "К-сть";
                dgvOrderItems.Columns["Sum"].HeaderText = "Сума";
            }
        }


        private void LoadClients()
        {
            try
            {
                // Отримуємо НОВЕ з'єднання
                using (var conn = _db.GetConnection())
                {
                    conn.Open(); // Відкриваємо його тут
                    string query = "SELECT ClientID, FullName FROM Clients ORDER BY FullName";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbClients.DisplayMember = "FullName";
                    cmbClients.ValueMember = "ClientID";
                    cmbClients.DataSource = dt;
                } // Тут з'єднання автоматично закривається і знищується
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження клієнтів: " + ex.Message);
            }
        }

        private void LoadProducts()
        {
            try
            {
                using (var conn = _db.GetConnection())
                {
                    conn.Open();
                    // Запит об'єднує назву, колір та розмір для зручності
                    string query = @"
                        SELECT p.ProductID, 
                               p.ProductName + ' (' + c.ColorName + ', ' + sz.SizeName + ')' as DisplayName,
                               p.Price
                        FROM Products p
                        JOIN Ref_Colors c ON p.ColorID = c.ColorID
                        JOIN Ref_Sizes sz ON p.SizeID = sz.SizeID
                        WHERE p.AvailableQuantity > 0"; // Показуємо тільки доступні

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbProducts.DisplayMember = "DisplayName";
                    cmbProducts.ValueMember = "ProductID";
                    cmbProducts.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження товарів: " + ex.Message);
            }
        }

        // --- 3. Логіка кнопок ---

        // Додавання товару в кошик
        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedItem == null) return;

            // Отримання даних з ComboBox (DataRowView, бо джерело - DataTable)
            DataRowView selectedRow = cmbProducts.SelectedItem as DataRowView;
            int productId = Convert.ToInt32(selectedRow["ProductID"]);
            string productName = selectedRow["DisplayName"].ToString();
            decimal price = Convert.ToDecimal(selectedRow["Price"]);
            int qty = (int)numQuantity.Value;

            if (qty <= 0) return;

            decimal sum = price * qty;

            // Додаємо в таблицю
            _cartTable.Rows.Add(productId, productName, price, qty, sum);

            // Оновлюємо загальну суму
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            _totalAmount = 0;
            foreach (DataRow row in _cartTable.Rows)
            {
                _totalAmount += Convert.ToDecimal(row["Sum"]);
            }
            lblTotalAmount.Text = $"Загальна сума: {_totalAmount:F2} грн";
        }

        // Збереження замовлення (Транзакція)
        private void BtnSaveOrder_Click(object sender, EventArgs e)
        {
            if (_cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Кошик порожній! Додайте товари.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbClients.SelectedValue == null)
            {
                MessageBox.Show("Оберіть клієнта.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = _db.GetConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. Створення заголовка замовлення (sp_CreateOrder)
                    SqlCommand cmdHeader = new SqlCommand("sp_CreateOrder", conn, transaction);
                    cmdHeader.CommandType = CommandType.StoredProcedure;

                    cmdHeader.Parameters.AddWithValue("@ClientID", cmbClients.SelectedValue);
                    cmdHeader.Parameters.AddWithValue("@DeliveryAddress", txtAddress.Text);
                    cmdHeader.Parameters.AddWithValue("@PaymentMethod", cmbPaymentMethod.Text);

                    // Вихідний параметр ID
                    SqlParameter outIdParam = new SqlParameter("@NewOrderID", SqlDbType.Int);
                    outIdParam.Direction = ParameterDirection.Output;
                    cmdHeader.Parameters.Add(outIdParam);

                    cmdHeader.ExecuteNonQuery();
                    int newOrderID = (int)outIdParam.Value;

                    // 2. Додавання позицій (sp_AddOrderItem)
                    foreach (DataRow row in _cartTable.Rows)
                    {
                        SqlCommand cmdItem = new SqlCommand("sp_AddOrderItem", conn, transaction);
                        cmdItem.CommandType = CommandType.StoredProcedure;

                        cmdItem.Parameters.AddWithValue("@OrderID", newOrderID);
                        cmdItem.Parameters.AddWithValue("@ProductID", row["ProductID"]);
                        cmdItem.Parameters.AddWithValue("@Quantity", row["Quantity"]);

                        cmdItem.ExecuteNonQuery();
                    }

                    // 3. Підтвердження транзакції
                    transaction.Commit();
                    MessageBox.Show($"Замовлення №{newOrderID} успішно створено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (SqlException sqlEx)
                {
                    transaction.Rollback();
                    // Помилки від RAISERROR в SQL будуть тут
                    MessageBox.Show($"Помилка БД: {sqlEx.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show($"Системна помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // --- 4. Побудова інтерфейсу (Замість Designer.cs) ---
        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Налаштування форми
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Text = "Створення нового замовлення";
            this.StartPosition = FormStartPosition.CenterScreen;

            // Створення міток (Labels)
            Label lblClient = new Label() { Text = "Клієнт:", Location = new Point(20, 20), AutoSize = true };
            Label lblAddress = new Label() { Text = "Адреса доставки:", Location = new Point(20, 60), AutoSize = true };
            Label lblPayment = new Label() { Text = "Оплата:", Location = new Point(20, 100), AutoSize = true };
            Label lblProduct = new Label() { Text = "Товар:", Location = new Point(20, 150), AutoSize = true };
            Label lblQty = new Label() { Text = "Кількість:", Location = new Point(450, 150), AutoSize = true };

            // Створення полів вводу
            cmbClients = new ComboBox() { Location = new Point(120, 17), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            txtAddress = new TextBox() { Location = new Point(120, 57), Width = 300 };
            cmbPaymentMethod = new ComboBox() { Location = new Point(120, 97), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };

            cmbProducts = new ComboBox() { Location = new Point(70, 147), Width = 350, DropDownStyle = ComboBoxStyle.DropDownList };
            numQuantity = new NumericUpDown() { Location = new Point(520, 148), Width = 60, Minimum = 1, Maximum = 1000, Value = 1 };

            // Кнопки
            btnAddItem = new Button() { Text = "Додати в кошик", Location = new Point(600, 145), Width = 120, Height = 30 };
            btnAddItem.Click += BtnAddItem_Click;

            // Таблиця (Grid)
            dgvOrderItems = new DataGridView()
            {
                Location = new Point(20, 190),
                Width = 740,
                Height = 300,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true
            };

            // Підсумок та збереження
            lblTotalAmount = new Label()
            {
                Text = "Загальна сума: 0.00 грн",
                Location = new Point(20, 510),
                AutoSize = true,
                Font = new Font("Arial", 14, FontStyle.Bold)
            };

            btnSaveOrder = new Button()
            {
                Text = "Створити замовлення",
                Location = new Point(560, 500),
                Width = 200,
                Height = 50,
                BackColor = Color.LightGreen
            };
            btnSaveOrder.Click += BtnSaveOrder_Click;

            // Додавання на форму
            this.Controls.Add(lblClient);
            this.Controls.Add(cmbClients);
            this.Controls.Add(lblAddress);
            this.Controls.Add(txtAddress);
            this.Controls.Add(lblPayment);
            this.Controls.Add(cmbPaymentMethod);

            this.Controls.Add(lblProduct);
            this.Controls.Add(cmbProducts);
            this.Controls.Add(lblQty);
            this.Controls.Add(numQuantity);
            this.Controls.Add(btnAddItem);

            this.Controls.Add(dgvOrderItems);
            this.Controls.Add(lblTotalAmount);
            this.Controls.Add(btnSaveOrder);

            this.ResumeLayout(false);
        }
    }
}