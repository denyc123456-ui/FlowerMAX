// =============================================
// FlowerMAX.WinFormsApp - ProductForm.cs
// CRUD операції для товарів (базових моделей)
// =============================================

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using FlowerMAX.DataAccess;
using FlowerMAX.DataAccess.Repositories;
using FlowerMAX.DataModels;

// ВАЖЛИВО: Додайте цей 'using alias', щоб уникнути конфлікту
using UiSize = System.Drawing.Size;

namespace FlowerMAX.WinFormsApp.Forms
{
    public partial class ProductForm : Form
    {
        private readonly DatabaseConnection _db;
        private readonly ProductRepository _productRepo;
        private readonly CategoryRepository _categoryRepo;
        private List<Product> _products;

        // =============================================
        // ПОЛЯ ЕЛЕМЕНТІВ КЕРУВАННЯ (ДОДАНО)
        // =============================================
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
        // =============================================


        public ProductForm(DatabaseConnection db)
        {
            InitializeComponent(); // Тепер цей метод існує
            _db = db;
            _productRepo = new ProductRepository(_db);
            _categoryRepo = new CategoryRepository(_db);

            InitializeForm();
            LoadProducts();
        }

        private void InitializeForm()
        {
            this.Text = "Управління товарами";

            // Налаштування DataGridView
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.ReadOnly = true;

            SetupDataGridViewColumns();
            UpdateButtonStates();
        }

        private void SetupDataGridViewColumns()
        {
            dgvProducts.Columns.Clear();

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductID",
                HeaderText = "ID",
                DataPropertyName = "ProductID",
                Width = 60
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SKU",
                HeaderText = "Артикул",
                DataPropertyName = "SKU",
                Width = 100
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText = "Назва товару",
                DataPropertyName = "ProductName",
                Width = 200
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CategoryName",
                HeaderText = "Категорія",
                DataPropertyName = "CategoryName",
                Width = 150
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BasePrice",
                HeaderText = "Базова ціна",
                DataPropertyName = "BasePrice",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dgvProducts.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "IsActive",
                HeaderText = "Активний",
                DataPropertyName = "IsActive",
                Width = 80
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Description",
                HeaderText = "Опис",
                DataPropertyName = "Description",
                Width = 300
            });
        }

        private void LoadProducts()
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                _products = _productRepo.GetAll();
                dgvProducts.DataSource = _products;

                lblStatus.Text = $"Завантажено товарів: {_products.Count}";

                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження товарів:\n{ex.Message}",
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
            bool hasSelection = dgvProducts.SelectedRows.Count > 0;
            btnEdit.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
        }

        // =============================================
        // ОБРОБНИКИ ПОДІЙ
        // =============================================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var dialog = new ProductEditDialog(_categoryRepo, null))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        int newId = _productRepo.Create(dialog.Product);

                        MessageBox.Show(
                            $"Товар '{dialog.Product.ProductName}' успішно створено!\nID: {newId}",
                            "Успіх",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        LoadProducts();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Помилка створення товару:\n{ex.Message}",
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
            if (dgvProducts.SelectedRows.Count == 0) return;

            var selectedProduct = dgvProducts.SelectedRows[0].DataBoundItem as Product;
            if (selectedProduct == null) return;

            using (var dialog = new ProductEditDialog(_categoryRepo, selectedProduct))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        bool success = _productRepo.Update(dialog.Product);

                        if (success)
                        {
                            MessageBox.Show(
                                $"Товар '{dialog.Product.ProductName}' успішно оновлено!",
                                "Успіх",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            LoadProducts();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Помилка оновлення товару:\n{ex.Message}",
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
            if (dgvProducts.SelectedRows.Count == 0) return;

            var selectedProduct = dgvProducts.SelectedRows[0].DataBoundItem as Product;
            if (selectedProduct == null) return;

            var result = MessageBox.Show(
                $"Ви впевнені, що хочете видалити товар '{selectedProduct.ProductName}'?\n\n" +
                "УВАГА: Це може вплинути на товарні позиції!",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    bool success = _productRepo.Delete(selectedProduct.ProductID);

                    if (success)
                    {
                        MessageBox.Show(
                            $"Товар '{selectedProduct.ProductName}' успішно видалено!",
                            "Успіх",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        LoadProducts();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Помилка видалення товару:\n{ex.Message}\n\n" +
                        "Можливо, товар використовується в товарних позиціях.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEdit_Click(sender, e);
            }
        }

        // =============================================
        // МЕТОД INITIALIZECOMPONENT (ДОДАНО)
        // =============================================
        private void InitializeComponent()
        {
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.SuspendLayout();

            // 
            // dgvProducts
            // 
            this.dgvProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvProducts.Location = new System.Drawing.Point(12, 51);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.Size = new System.Drawing.Size(960, 450);
            this.dgvProducts.TabIndex = 0;
            this.dgvProducts.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellDoubleClick);
            this.dgvProducts.SelectionChanged += new System.EventHandler(this.dgvProducts_SelectionChanged);
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(12, 515);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(111, 13);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Завантажено: 0";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(12, 12);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 30);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Додати";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(122, 12);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 30);
            this.btnEdit.TabIndex = 3;
            this.btnEdit.Text = "Редагувати";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(232, 12);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 30);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "Видалити";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(342, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Оновити";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // ProductForm
            // 
            this.ClientSize = new System.Drawing.Size(984, 541);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.dgvProducts);
            this.Name = "ProductForm";
            this.Text = "ProductForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

    }

    // =============================================
    // ДІАЛОГ РЕДАГУВАННЯ ТОВАРУ
    // =============================================

    public class ProductEditDialog : Form
    {
        private Label lblSKU, lblName, lblCategory, lblPrice, lblDescription;
        private TextBox txtSKU, txtName, txtPrice, txtDescription;
        private ComboBox cmbCategory;
        private CheckBox chkIsActive;
        private Button btnOK, btnCancel;

        private readonly CategoryRepository _categoryRepo;
        public Product Product { get; private set; }

        public ProductEditDialog(CategoryRepository categoryRepo, Product product)
        {
            _categoryRepo = categoryRepo;
            InitializeComponents();
            LoadCategories();

            if (product != null)
            {
                this.Text = "Редагування товару";
                Product = product;
                FillForm();
            }
            else
            {
                this.Text = "Новий товар";
                Product = new Product { IsActive = true };
            }
        }

        private void InitializeComponents()
        {
            // ВИПРАВЛЕНО: Використано System.Drawing.Size (або 'UiSize' alias)
            this.Size = new UiSize(500, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            int yPos = 20;
            int labelWidth = 120;
            int controlWidth = 340;

            // SKU
            lblSKU = new Label { Text = "Артикул: *", Location = new System.Drawing.Point(20, yPos), AutoSize = true };
            // ВИПРАВЛЕНО:
            txtSKU = new TextBox { Location = new System.Drawing.Point(20, yPos + 20), Size = new UiSize(controlWidth, 23), MaxLength = 50 };
            yPos += 60;

            // Назва
            lblName = new Label { Text = "Назва товару: *", Location = new System.Drawing.Point(20, yPos), AutoSize = true };
            // ВИПРАВЛЕНО:
            txtName = new TextBox { Location = new System.Drawing.Point(20, yPos + 20), Size = new UiSize(controlWidth, 23), MaxLength = 100 };
            yPos += 60;

            // Категорія
            lblCategory = new Label { Text = "Категорія: *", Location = new System.Drawing.Point(20, yPos), AutoSize = true };
            // ВИПРАВЛЕНО:
            cmbCategory = new ComboBox { Location = new System.Drawing.Point(20, yPos + 20), Size = new UiSize(controlWidth, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            yPos += 60;

            // Базова ціна
            lblPrice = new Label { Text = "Базова ціна (грн): *", Location = new System.Drawing.Point(20, yPos), AutoSize = true };
            // ВИПРАВЛЕНО:
            txtPrice = new TextBox { Location = new System.Drawing.Point(20, yPos + 20), Size = new UiSize(controlWidth, 23) };
            yPos += 60;

            // Опис
            lblDescription = new Label { Text = "Опис:", Location = new System.Drawing.Point(20, yPos), AutoSize = true };
            // ВИПРАВЛЕНО:
            txtDescription = new TextBox { Location = new System.Drawing.Point(20, yPos + 20), Size = new UiSize(controlWidth, 80), Multiline = true, MaxLength = 500, ScrollBars = ScrollBars.Vertical };
            yPos += 110;

            // Активний
            chkIsActive = new CheckBox { Text = "Активний товар", Location = new System.Drawing.Point(20, yPos), AutoSize = true, Checked = true };
            yPos += 40;

            // Buttons
            // ВИПРАВЛЕНО:
            btnOK = new Button { Text = "Зберегти", Location = new System.Drawing.Point(200, yPos), Size = new UiSize(80, 30), DialogResult = DialogResult.OK };
            btnOK.Click += BtnOK_Click;

            // ВИПРАВЛЕНО:
            btnCancel = new Button { Text = "Скасувати", Location = new System.Drawing.Point(285, yPos), Size = new UiSize(80, 30), DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[]
            {
                lblSKU, txtSKU,
                lblName, txtName,
                lblCategory, cmbCategory,
                lblPrice, txtPrice,
                lblDescription, txtDescription,
                chkIsActive,
                btnOK, btnCancel
            });

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }

        private void LoadCategories()
        {
            try
            {
                var categories = _categoryRepo.GetAll();
                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження категорій:\n{ex.Message}", "Помилка");
            }
        }

        private void FillForm()
        {
            txtSKU.Text = Product.SKU;
            txtName.Text = Product.ProductName;
            txtPrice.Text = Product.BasePrice.ToString("F2");
            txtDescription.Text = Product.Description;
            chkIsActive.Checked = Product.IsActive;

            if (Product.CategoryID > 0)
            {
                cmbCategory.SelectedValue = Product.CategoryID;
            }
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSKU.Text))
            {
                MessageBox.Show("Артикул є обов'язковим полем!", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSKU.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Назва товару є обов'язковим полем!", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            if (cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Оберіть категорію!", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Введіть коректну ціну (більше 0)!", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            Product.SKU = txtSKU.Text.Trim();
            Product.ProductName = txtName.Text.Trim();
            Product.CategoryID = (int)cmbCategory.SelectedValue;
            Product.BasePrice = price;
            Product.Description = txtDescription.Text.Trim();
            Product.IsActive = chkIsActive.Checked;
        }
    }
}