using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WindowsFormsApp1.Forms;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;
using WindowsFormsApp1.UI;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly InventoryStorage _storage = new InventoryStorage();
        private List<InventoryItem> _filteredItems = new List<InventoryItem>();
        private int _currentPage = 1;
        private const int PageSize = 15;

        public Form1()
        {
            InitializeComponent();
            SetupGrid();
            SetupFilters();
            ApplyTheme();
            RefreshData();
        }

        private void SetupGrid()
        {
            dataGridView.Columns.Clear();
            dataGridView.Columns.Add("InventoryNumber", "ИНВ. №");
            dataGridView.Columns.Add("Name", "НАЗВАНИЕ");
            dataGridView.Columns.Add("Quantity", "КОЛ-ВО");
            dataGridView.Columns.Add("Location", "МЕСТО");
            dataGridView.Columns.Add("Status", "СТАТУС");
            dataGridView.Columns.Add("Note", "ПРИМЕЧАНИЕ");

            dataGridView.Columns["InventoryNumber"].FillWeight = 70;
            dataGridView.Columns["Quantity"].FillWeight = 60;
            dataGridView.Columns["Location"].FillWeight = 90;
            dataGridView.Columns["Status"].FillWeight = 90;
            dataGridView.Columns["Note"].FillWeight = 120;
        }

        private void SetupFilters()
        {
            locationFilterCombo.Items.Clear();
            locationFilterCombo.Items.Add("Все места");
            locationFilterCombo.Items.AddRange(ItemForm.DefaultLocations);
            locationFilterCombo.SelectedIndex = 0;

            statusFilterCombo.Items.Clear();
            statusFilterCombo.Items.Add("Все состояния");
            statusFilterCombo.Items.AddRange(ItemForm.Statuses);
            statusFilterCombo.SelectedIndex = 0;
        }

        private void RefreshData()
        {
            if (dataGridView == null || searchTextBox == null)
                return;

            IEnumerable<InventoryItem> items = _storage.GetAll();

            string search = searchTextBox.Text.Trim();
            if (!string.IsNullOrEmpty(search))
                items = items.Where(i => i.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);

            string invSearch = inventoryNumberTextBox.Text.Trim();
            if (!string.IsNullOrEmpty(invSearch))
                items = items.Where(i => (i.InventoryNumber ?? string.Empty).IndexOf(invSearch, StringComparison.OrdinalIgnoreCase) >= 0);

            if (locationFilterCombo.SelectedIndex > 0 && locationFilterCombo.SelectedItem != null)
                items = items.Where(i => i.Location == locationFilterCombo.SelectedItem.ToString());

            if (statusFilterCombo.SelectedIndex > 0 && statusFilterCombo.SelectedItem != null)
                items = items.Where(i => i.Status == statusFilterCombo.SelectedItem.ToString());

            _filteredItems = items.ToList();

            int totalPages = Math.Max(1, (int)Math.Ceiling(_filteredItems.Count / (double)PageSize));
            if (_currentPage > totalPages)
                _currentPage = totalPages;

            dataGridView.Rows.Clear();
            foreach (var item in _filteredItems.Skip((_currentPage - 1) * PageSize).Take(PageSize))
            {
                int rowIndex = dataGridView.Rows.Add(item.InventoryNumber, item.Name, item.Quantity, item.Location, item.Status, item.Note);
                dataGridView.Rows[rowIndex].Tag = item.Id;
            }

            pageLabel.Text = string.Format("{0} / {1}", _currentPage, totalPages);
            prevPageButton.Enabled = _currentPage > 1;
            nextPageButton.Enabled = _currentPage < totalPages;
        }

        private InventoryItem GetSelectedItem()
        {
            if (dataGridView.SelectedRows.Count == 0)
                return null;

            object tag = dataGridView.SelectedRows[0].Tag;
            if (tag == null)
                return null;

            int id = Convert.ToInt32(tag);
            return _storage.GetById(id);
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            using (var form = new ItemForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK && form.ResultItem != null)
                {
                    _storage.Add(form.ResultItem);
                    _currentPage = 1;
                    RefreshData();
                }
            }
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            InventoryItem item = GetSelectedItem();
            if (item == null)
            {
                MessageBox.Show(this, "Выберите запись для редактирования.", "Изменение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new ItemForm(item, isEdit: true))
            {
                if (form.ShowDialog(this) == DialogResult.OK && form.ResultItem != null)
                {
                    form.ResultItem.Id = item.Id;
                    _storage.Update(form.ResultItem);
                    RefreshData();
                }
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            InventoryItem item = GetSelectedItem();
            if (item == null)
            {
                MessageBox.Show(this, "Выберите запись для удаления.", "Удаление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(this,
                string.Format("Удалить предмет «{0}»?\n\nЭто действие нельзя отменить.", item.Name),
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                _storage.Delete(item.Id);
                RefreshData();
            }
        }

        private void PrevPageButton_Click(object sender, EventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                RefreshData();
            }
        }

        private void NextPageButton_Click(object sender, EventArgs e)
        {
            int totalPages = Math.Max(1, (int)Math.Ceiling(_filteredItems.Count / (double)PageSize));
            if (_currentPage < totalPages)
            {
                _currentPage++;
                RefreshData();
            }
        }

        private void ThemeButton_Click(object sender, EventArgs e)
        {
            ThemeManager.ToggleTheme();
            ApplyTheme();
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            _currentPage = 1;
            RefreshData();
        }

        private void ApplyTheme()
        {
            BackColor = ThemeManager.Background;
            headerPanel.BackColor = ThemeManager.Background;
            filterPanel.BackColor = ThemeManager.PanelBackground;
            gridPanel.BackColor = ThemeManager.GridBackground;
            footerPanel.BackColor = ThemeManager.Background;
            buttonsPanel.BackColor = ThemeManager.Background;

            greetingLabel.ForeColor = ThemeManager.Foreground;
            ThemeManager.StyleLabel(searchLabel);
            ThemeManager.StyleLabel(inventoryNumberLabel);
            ThemeManager.StyleLabel(locationLabel);
            ThemeManager.StyleLabel(statusLabel);
            pageLabel.ForeColor = ThemeManager.MutedForeground;

            ThemeManager.StyleTextBox(searchTextBox);
            ThemeManager.StyleTextBox(inventoryNumberTextBox);
            ThemeManager.StyleComboBox(locationFilterCombo);
            ThemeManager.StyleComboBox(statusFilterCombo);
            ThemeManager.StyleDataGridView(dataGridView);

            addButton.ForeColor = Color.White;
            editButton.ForeColor = Color.White;
            deleteButton.ForeColor = Color.White;
            deleteButton.IsDanger = true;
            prevPageButton.ForeColor = Color.White;
            nextPageButton.ForeColor = Color.White;
            themeButton.ForeColor = Color.White;
            themeButton.Text = ThemeManager.ThemeButtonText;
        }
    }
}
