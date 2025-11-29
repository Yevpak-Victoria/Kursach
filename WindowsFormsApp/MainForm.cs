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
    public partial class MainForm : Form
    {

        private List<Equipment> equipmentList;

        public MainForm()
        {
            InitializeComponent();

            comboStatusFilter.Items.AddRange(new string[]
            {
        "Всі",
        "В наявності",
        "Закінчилося",
        "Замовлено",
        "Списано"
            });
            comboStatusFilter.SelectedIndex = 0;

            dataGridView1.DataBindingComplete += (s, e) => ColorRows(); // Ось ця стрічка

            LoadData();

            var uniqueTypes = equipmentList.Select(e => e.Type).Distinct().ToList();
            uniqueTypes.Insert(0, "Всі");
            comboBoxType.DataSource = uniqueTypes;

            var uniqueWarehouses = equipmentList.Select(e => e.Warehouse).Distinct().ToList();
            uniqueWarehouses.Insert(0, "Всі");
            comboBoxWarehouse.DataSource = uniqueWarehouses;

            comboStatusFilter.SelectedIndexChanged += (s, e) => ApplyFilters();
            comboBoxType.SelectedIndexChanged += (s, e) => ApplyFilters();
            comboBoxWarehouse.SelectedIndexChanged += (s, e) => ApplyFilters();
        }

        private void LoadData()
        {
            equipmentList = Database.GetAll();
            LoadFilters();
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Назва", DataPropertyName = "Name" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Тип", DataPropertyName = "Type" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Кількість", DataPropertyName = "Quantity" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Стан", DataPropertyName = "Status" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Склад", DataPropertyName = "Warehouse" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Створено", DataPropertyName = "CreatedAt" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Оновлено", DataPropertyName = "UpdatedAt" });

            dataGridView1.DataSource = equipmentList;

            if (dataGridView1.Columns.Count > 0)
            {
                int defaultWidth = 100;

                for (int i = 0; i < dataGridView1.Columns.Count; i++)
                {
                    if (i == 0 || i == 1)
                    {
                        dataGridView1.Columns[i].Width = defaultWidth * 2;
                    }
                    else
                    {
                        dataGridView1.Columns[i].Width = defaultWidth;
                    }
                }
            }

            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.RowsDefaultCellStyle.BackColor = Color.White;
            dataGridView1.RowsDefaultCellStyle.ForeColor = Color.Black;

            
        }

        private void ColorRows()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.DataBoundItem is Equipment eq)
                {
                    switch (eq.Status)
                    {
                        case "В наявності":
                            row.DefaultCellStyle.BackColor = Color.White;
                            row.DefaultCellStyle.ForeColor = Color.Black;
                            break;
                        case "Закінчилося":
                            row.DefaultCellStyle.BackColor = Color.LightGray;
                            row.DefaultCellStyle.ForeColor = Color.Black;
                            break;
                        case "Замовлено":
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                            row.DefaultCellStyle.ForeColor = Color.Black;
                            break;
                        case "Списано":
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                            row.DefaultCellStyle.ForeColor = Color.Black;
                            break;
                    }
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new AddEditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Виберіть запис для редагування.");
                return;
            }

            var selected = (Equipment)dataGridView1.CurrentRow.DataBoundItem;
            var form = new AddEditForm(selected);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Виберіть запис для видалення.");
                return;
            }

            var selected = (Equipment)dataGridView1.CurrentRow.DataBoundItem;
            var confirm = MessageBox.Show($"Видалити \"{selected.Name}\"?", "Підтвердження", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                Database.Delete(selected.Id);
                LoadData();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void comboStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (equipmentList == null)
                return;

            var searchTerm = txtSearch.Text.ToLower();
            var selectedStatus = comboStatusFilter.SelectedItem?.ToString() ?? "Всі";
            var selectedType = comboBoxType.SelectedItem?.ToString() ?? "Всі";
            var selectedWarehouse = comboBoxWarehouse.SelectedItem?.ToString() ?? "Всі";

            var filtered = equipmentList.Where(eq =>
                (string.IsNullOrWhiteSpace(searchTerm) || eq.Name.ToLower().Contains(searchTerm)) &&
                (selectedStatus == "Всі" || eq.Status == selectedStatus) &&
                (selectedType == "Всі" || eq.Type == selectedType) &&
                (selectedWarehouse == "Всі" || eq.Warehouse == selectedWarehouse)
            ).ToList();

            dataGridView1.DataSource = filtered;
        }

        private void LoadFilters()
        {
            // Унікальні типи
            var types = equipmentList.Select(e => e.Type).Distinct().OrderBy(t => t).ToList();
            types.Insert(0, "Всі");

            comboBoxType.DataSource = types;

            // Унікальні склади
            var warehouses = equipmentList.Select(e => e.Warehouse).Distinct().OrderBy(w => w).ToList();
            warehouses.Insert(0, "Всі");

            comboBoxWarehouse.DataSource = warehouses;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxWarehouse_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
