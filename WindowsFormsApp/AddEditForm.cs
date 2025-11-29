using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using WarehouseApp.Models;
using WarehouseApp.Data;

namespace WindowsFormsApp
{
    public partial class AddEditForm : Form
    {

        private Equipment equipment;

        public AddEditForm()
        {
            InitializeComponent();
            this.Text = "Додати обладнання";

            comboBoxStatus.Items.AddRange(new[] { "В наявності", "Закінчилося", "Списано", "Замовлено" });
            comboBoxStatus.SelectedIndex = 0;

            comboBoxWarehouse.Items.AddRange(new[] { "Склад 1", "Склад 2", "Склад 3" });
            comboBoxWarehouse.SelectedIndex = 0;
        }

        public AddEditForm(Equipment eq) : this()
        {
            equipment = eq;
            txtName.Text = eq.Name;
            txtType.Text = eq.Type;
            txtQuantity.Text = eq.Quantity.ToString();
            comboBoxStatus.SelectedItem = eq.Status;
            comboBoxWarehouse.SelectedItem = eq.Warehouse;
            this.Text = "Редагувати обладнання";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtType.Text) ||
                !int.TryParse(txtQuantity.Text, out int qty))
            {
                MessageBox.Show("Будь ласка, заповніть усі поля коректно.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity))
            {
                MessageBox.Show("Введіть коректну кількість.");
                return;
            }

            if (equipment == null)
            {
                var equipment = new Equipment
                {
                    Name = txtName.Text,
                    Type = txtType.Text,
                    Quantity = quantity,
                    Status = comboBoxStatus.SelectedItem.ToString(),
                    Warehouse = comboBoxWarehouse.SelectedItem.ToString(),
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                Database.Add(equipment);
            }
            else
            {
                equipment.Name = txtName.Text;
                equipment.Type = txtType.Text;
                equipment.Quantity = quantity;
                equipment.Status = comboBoxStatus.SelectedItem.ToString();
                equipment.Warehouse = comboBoxWarehouse.SelectedItem.ToString();
                equipment.UpdatedAt = DateTime.Now;
                Database.Update(equipment);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        

    }
}
