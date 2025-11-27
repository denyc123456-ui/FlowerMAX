

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using FlowerMAX.DataAccess;
using FlowerMAX.DataAccess.Repositories;
using FlowerMAX.DataModels;

namespace FlowerMAX.WinFormsApp.Forms
{
    public partial class CategoryForm : Form
    {
        private readonly DatabaseConnection _db;
        private readonly CategoryRepository _repository;
        private Category _selectedCategory;

        public CategoryForm(DatabaseConnection db)
        {
            InitializeComponent();
            _db = db;
            _repository = new CategoryRepository(_db);

            InitializeForm();
            LoadCategories();
        }

        
        private void InitializeForm()
        {
            this.Text = "Управління категоріями";

            
            dgvCategories.AutoGenerateColumns = false;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.MultiSelect = false;
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.ReadOnly = true;

            SetupDataGridViewColumns();

            
            UpdateButtonStates();
        }

        
        private void SetupDataGridViewColumns()
        {
            dgvCategories.Columns.Clear();

            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CategoryID",
                HeaderText = "ID",
                DataPropertyName = "CategoryID",
                Width = 60,
                ReadOnly = true
            });

            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CategoryName",
                HeaderText = "Назва категорії",
                DataPropertyName = "CategoryName",
                Width = 200,
                ReadOnly = true
            });

            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Description",
                HeaderText = "Опис",
                DataPropertyName = "Description",
                Width = 400,
                ReadOnly = true
            });

            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreatedAt",
                HeaderText = "Дата створення",
                DataPropertyName = "CreatedAt",
                Width = 150,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd.MM.yyyy HH:mm"
                }
            });
        }

        
        private void LoadCategories()
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                List<Category> categories = _repository.GetAll();
                dgvCategories.DataSource = categories;

                lblStatus.Text = $"Завантажено записів: {categories.Count}";

                if (categories.Count > 0)
                {
                    dgvCategories.Rows[0].Selected = true;
                }

                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження категорій:\n{ex.Message}",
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
            bool hasSelection = dgvCategories.SelectedRows.Count > 0;

            btnEdit.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
        }

       

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var dialog = new CategoryEditDialog(null))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        int newId = _repository.Create(dialog.Category);

                        MessageBox.Show(
                            $"Категорію '{dialog.Category.CategoryName}' успішно створено!\nID: {newId}",
                            "Успіх",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        LoadCategories();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Помилка створення категорії:\n{ex.Message}",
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
            if (dgvCategories.SelectedRows.Count == 0)
                return;

            var selectedCategory = dgvCategories.SelectedRows[0].DataBoundItem as Category;
            if (selectedCategory == null)
                return;

            using (var dialog = new CategoryEditDialog(selectedCategory))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        bool success = _repository.Update(dialog.Category);

                        if (success)
                        {
                            MessageBox.Show(
                                $"Категорію '{dialog.Category.CategoryName}' успішно оновлено!",
                                "Успіх",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            LoadCategories();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Не вдалося оновити категорію!",
                                "Помилка",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Помилка оновлення категорії:\n{ex.Message}",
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
            if (dgvCategories.SelectedRows.Count == 0)
                return;

            var selectedCategory = dgvCategories.SelectedRows[0].DataBoundItem as Category;
            if (selectedCategory == null)
                return;

            var result = MessageBox.Show(
                $"Ви впевнені, що хочете видалити категорію '{selectedCategory.CategoryName}'?\n\n" +
                "УВАГА: Це може вплинути на пов'язані товари!",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    bool success = _repository.Delete(selectedCategory.CategoryID);

                    if (success)
                    {
                        MessageBox.Show(
                            $"Категорію '{selectedCategory.CategoryName}' успішно видалено!",
                            "Успіх",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        LoadCategories();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Не вдалося видалити категорію!",
                            "Помилка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Помилка видалення категорії:\n{ex.Message}\n\n" +
                        "Можливо, категорія використовується в товарах.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void dgvCategories_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        private void dgvCategories_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEdit_Click(sender, e);
            }
        }
    }

    

    public class CategoryEditDialog : Form
    {
        private Label lblName;
        private TextBox txtName;
        private Label lblDescription;
        private TextBox txtDescription;
        private Button btnOK;
        private Button btnCancel;

        public Category Category { get; private set; }

        public CategoryEditDialog(Category category)
        {
            InitializeComponents();

            if (category != null)
            {
              
                this.Text = "Редагування категорії";
                Category = category;
                txtName.Text = category.CategoryName;
                txtDescription.Text = category.Description;
            }
            else
            {
              
                this.Text = "Нова категорія";
                Category = new Category();
            }
        }

        private void InitializeComponents()
        {
          
            this.Size = new System.Drawing.Size(450, 250);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            
            lblName = new Label
            {
                Text = "Назва категорії: *",
                Location = new System.Drawing.Point(20, 20),
                AutoSize = true
            };

            lblDescription = new Label
            {
                Text = "Опис:",
                Location = new System.Drawing.Point(20, 60),
                AutoSize = true
            };

            
            txtName = new TextBox
            {
                Location = new System.Drawing.Point(20, 40),
                Size = new System.Drawing.Size(400, 23),
                MaxLength = 50
            };

            txtDescription = new TextBox
            {
                Location = new System.Drawing.Point(20, 80),
                Size = new System.Drawing.Size(400, 80),
                Multiline = true,
                MaxLength = 200,
                ScrollBars = ScrollBars.Vertical
            };

            
            btnOK = new Button
            {
                Text = "Зберегти",
                Location = new System.Drawing.Point(260, 180),
                Size = new System.Drawing.Size(80, 30),
                DialogResult = DialogResult.OK
            };
            btnOK.Click += BtnOK_Click;

            btnCancel = new Button
            {
                Text = "Скасувати",
                Location = new System.Drawing.Point(345, 180),
                Size = new System.Drawing.Size(80, 30),
                DialogResult = DialogResult.Cancel
            };

            
            this.Controls.AddRange(new Control[]
            {
                lblName, txtName,
                lblDescription, txtDescription,
                btnOK, btnCancel
            });

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(
                    "Назва категорії є обов'язковим полем!",
                    "Помилка валідації",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtName.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            
            Category.CategoryName = txtName.Text.Trim();
            Category.Description = txtDescription.Text.Trim();
        }
    }
}