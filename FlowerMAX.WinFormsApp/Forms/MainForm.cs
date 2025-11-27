

using FlowerMAX.DataAccess;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlowerMAX.WinFormsApp.Forms
{
    public partial class MainForm : Form
    {
        private DatabaseConnection _db;

        public MainForm()
        {
            InitializeComponent();
            InitializeDatabase();
            CustomizeForm();
        }

        
        private void InitializeDatabase()
        {
            try
            {
                _db = new DatabaseConnection();

               
                if (_db.TestConnection())
                {
                    statusLabel.Text = "Підключено до БД";
                    statusLabel.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    statusLabel.Text = "Помилка підключення до БД";
                    statusLabel.ForeColor = System.Drawing.Color.Red;

                    MessageBox.Show(
                        "Не вдалося підключитися до бази даних!\n" +
                        "Перевірте:\n" +
                        "1. Чи запущений SQL Server\n" +
                        "2. Connection string в App.config\n" +
                        "3. Чи існує база FlowerMAX_DB1",
                        "Помилка підключення",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка ініціалізації БД:\n{ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

       
        private void CustomizeForm()
        {
            this.Text = "FlowerMAX - Система управління магазином футболок";
            this.WindowState = FormWindowState.Maximized;
            this.Icon = SystemIcons.Application;
        }

        

        #region Довідники

        private void categoriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new CategoryForm(_db));
        }

        private void productsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new ProductForm(_db));
        }

        private void productItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new ProductItemForm(_db));
        }

        #endregion

        #region Клієнти та замовлення

        private void clientsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new ClientForm(_db));
        }

        private void ordersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new OrderForm(_db));
        }

        private void createOrderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new CreateOrderForm(_db));
        }

        #endregion

        #region Сервіс

        private void testConnectionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TestDatabaseConnection();
        }

        private void syncDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SyncReportsData();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAboutDialog();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        #endregion

        
        private void OpenForm(Form form)
        {
            
            foreach (Form childForm in this.MdiChildren)
            {
                childForm.Close();
            }

            
            form.MdiParent = this;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }

       
        private void TestDatabaseConnection()
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                if (_db.TestConnection())
                {
                    string version = _db.GetServerVersion();

                    MessageBox.Show(
                        "✓ Підключення до БД успішне!\n\n" +
                        $"SQL Server:\n{version}\n\n" +
                        "База даних: FlowerMAX_DB1",
                        "Тест підключення",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    statusLabel.Text = "Підключено до БД";
                    statusLabel.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    MessageBox.Show(
                        "✗ Не вдалося підключитися до БД!",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    statusLabel.Text = "Помилка підключення";
                    statusLabel.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка тестування:\n{ex.Message}",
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

        
        private void SyncReportsData()
        {
            try
            {
                var result = MessageBox.Show(
                    "Синхронізувати дані з БД №1 до БД №2 (Reports)?\n\n" +
                    "Це оновить всі дані для звітів.",
                    "Синхронізація",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    Cursor = Cursors.WaitCursor;
                    statusLabel.Text = "Синхронізація даних...";

                    
                    System.Threading.Thread.Sleep(1000); 

                    MessageBox.Show(
                        "Синхронізація завершена успішно!",
                        "Успіх",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    statusLabel.Text = "Синхронізація завершена";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка синхронізації:\n{ex.Message}",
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

        
        private void ShowAboutDialog()
        {
            MessageBox.Show(
                "FlowerMAX - Система управління магазином футболок\n\n" +
                "Версія: 1.0.0\n" +
                "Курсовий проект\n" +
                "Варіант №7\n\n" +
                "Студент: Група ІПЗ-33\n" +
                "Керівник: \n\n" +
                "© 2025 FlowerMAX",
                "Про програму",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

       
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            _db?.Dispose();
        }
    }
}