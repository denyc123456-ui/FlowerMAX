// =============================================
// FlowerMAX.WinFormsApp - ProductItemForm.cs
// ЗАГЛУШКА - Товарні позиції (для компіляції)
// =============================================

using System;
using System.Windows.Forms;
using FlowerMAX.DataAccess;

namespace FlowerMAX.WinFormsApp.Forms
{
    /// <summary>
    /// Форма для управління товарними позиціями
    /// STUB VERSION - базова реалізація для компіляції
    /// </summary>
    public partial class ProductItemForm : Form
    {
        private readonly DatabaseConnection _db;

        public ProductItemForm(DatabaseConnection db)
        {
            _db = db;
            InitializeComponent();

            this.Text = "Товарні позиції - В розробці";
            this.Size = new System.Drawing.Size(800, 600);

            ShowStubMessage();
        }

        private void ShowStubMessage()
        {
            var label = new Label
            {
                Text = "Форма 'Товарні позиції' в розробці\n\n" +
                       "Тут буде відображення та редагування\n" +
                       "конкретних товарних позицій з різними\n" +
                       "комбінаціями: колір + розмір + принт",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new System.Drawing.Font("Segoe UI", 12)
            };

            this.Controls.Add(label);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Name = "ProductItemForm";
            this.Text = "Товарні позиції";
            this.ResumeLayout(false);
        }
    }
}