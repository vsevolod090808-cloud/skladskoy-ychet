using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.UI;

namespace WindowsFormsApp1.Forms
{
    public class ItemForm : Form
    {
        private readonly TextBox _inventoryNumberTextBox;
        private readonly TextBox _nameTextBox;
        private readonly NumericUpDown _quantityInput;
        private readonly ComboBox _locationCombo;
        private readonly ComboBox _statusCombo;
        private readonly TextBox _noteTextBox;

        public InventoryItem ResultItem { get; private set; }

        public static readonly string[] DefaultLocations =
        {
            "зал №1", "зал №2", "кладовая", "сцена", "раздевалка", "офис", "коридор"
        };

        public static readonly string[] Statuses =
        {
            "Исправно", "Требует ремонта", "Списано"
        };

        public ItemForm(InventoryItem item = null, bool isEdit = false)
        {
            Text = isEdit ? "Изменить предмет" : "Добавить предмет";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(440, 480);
            Font = new Font("Segoe UI", 9.5F);
            BackColor = ThemeManager.Background;
            ForeColor = ThemeManager.Foreground;

            var titleLabel = new Label
            {
                Text = isEdit ? "Редактирование записи" : "Новый предмет",
                Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold),
                Location = new Point(24, 20),
                AutoSize = true
            };
            ThemeManager.StyleLabel(titleLabel, true);

            _inventoryNumberTextBox = CreateTextBox(24, 88, 392);
            _nameTextBox = CreateTextBox(24, 152, 392);
            _quantityInput = new NumericUpDown
            {
                Location = new Point(24, 216),
                Width = 392,
                Minimum = 1,
                Maximum = 99999,
                Value = 1,
                BackColor = ThemeManager.InputBackground,
                ForeColor = ThemeManager.Foreground,
                BorderStyle = BorderStyle.FixedSingle
            };

            _locationCombo = new ComboBox
            {
                Location = new Point(24, 280),
                Width = 392,
                DropDownStyle = ComboBoxStyle.DropDown
            };
            _locationCombo.Items.AddRange(DefaultLocations);
            ThemeManager.StyleComboBox(_locationCombo);

            _statusCombo = new ComboBox
            {
                Location = new Point(24, 344),
                Width = 392,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _statusCombo.Items.AddRange(Statuses);
            ThemeManager.StyleComboBox(_statusCombo);

            _noteTextBox = CreateTextBox(24, 424, 392);
            _noteTextBox.Multiline = true;
            _noteTextBox.Height = 56;
            _noteTextBox.ScrollBars = ScrollBars.Vertical;

            AddLabel("Инвентарный номер", 24, 68);
            AddLabel("Название *", 24, 132);
            AddLabel("Количество (шт.) *", 24, 196);
            AddLabel("Место хранения *", 24, 260);
            AddLabel("Состояние *", 24, 324);
            AddLabel("Примечание", 24, 404);

            var saveButton = new RoundedButton
            {
                Text = "Сохранить",
                Location = new Point(24, 496),
                Size = new Size(188, 44),
                ForeColor = Color.White
            };
            saveButton.Click += SaveButton_Click;

            var cancelButton = new RoundedButton
            {
                Text = "Отмена",
                Location = new Point(228, 496),
                Size = new Size(188, 44),
                ForeColor = Color.White
            };
            cancelButton.Click += CancelButton_Click;

            ClientSize = new Size(440, 560);

            Controls.Add(titleLabel);
            Controls.Add(_inventoryNumberTextBox);
            Controls.Add(_nameTextBox);
            Controls.Add(_quantityInput);
            Controls.Add(_locationCombo);
            Controls.Add(_statusCombo);
            Controls.Add(_noteTextBox);
            Controls.Add(saveButton);
            Controls.Add(cancelButton);

            if (item != null)
            {
                _inventoryNumberTextBox.Text = item.InventoryNumber ?? string.Empty;
                _nameTextBox.Text = item.Name ?? string.Empty;
                _quantityInput.Value = Math.Max(_quantityInput.Minimum, Math.Min(_quantityInput.Maximum, item.Quantity));
                if (!string.IsNullOrEmpty(item.Location))
                {
                    if (!_locationCombo.Items.Contains(item.Location))
                        _locationCombo.Items.Add(item.Location);
                    _locationCombo.Text = item.Location;
                }
                if (!string.IsNullOrEmpty(item.Status) && Array.IndexOf(Statuses, item.Status) >= 0)
                    _statusCombo.SelectedItem = item.Status;
                else
                    _statusCombo.SelectedIndex = 0;
                _noteTextBox.Text = item.Note ?? string.Empty;
            }
            else
            {
                _locationCombo.SelectedIndex = 0;
                _statusCombo.SelectedIndex = 0;
            }

            AcceptButton = saveButton;
            CancelButton = cancelButton;
        }

        private void AddLabel(string text, int x, int y)
        {
            var label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F)
            };
            ThemeManager.StyleLabel(label);
            Controls.Add(label);
        }

        private static TextBox CreateTextBox(int x, int y, int width)
        {
            var textBox = new TextBox
            {
                Location = new Point(x, y),
                Width = width
            };
            ThemeManager.StyleTextBox(textBox);
            return textBox;
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_nameTextBox.Text))
            {
                MessageBox.Show(this, "Введите название предмета.", "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _nameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(_locationCombo.Text))
            {
                MessageBox.Show(this, "Укажите место хранения.", "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _locationCombo.Focus();
                return;
            }

            if (_statusCombo.SelectedItem == null)
            {
                MessageBox.Show(this, "Выберите состояние предмета.", "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _statusCombo.Focus();
                return;
            }

            ResultItem = new InventoryItem
            {
                InventoryNumber = _inventoryNumberTextBox.Text.Trim(),
                Name = _nameTextBox.Text.Trim(),
                Quantity = (int)_quantityInput.Value,
                Location = _locationCombo.Text.Trim(),
                Status = _statusCombo.SelectedItem.ToString(),
                Note = _noteTextBox.Text.Trim()
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
