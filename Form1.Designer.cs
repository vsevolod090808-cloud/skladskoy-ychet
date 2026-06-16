namespace WindowsFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        private void InitializeComponent()
        {
            this.headerPanel = new System.Windows.Forms.Panel();
            this.greetingLabel = new System.Windows.Forms.Label();
            this.filterPanel = new System.Windows.Forms.Panel();
            this.statusFilterCombo = new System.Windows.Forms.ComboBox();
            this.statusLabel = new System.Windows.Forms.Label();
            this.locationFilterCombo = new System.Windows.Forms.ComboBox();
            this.locationLabel = new System.Windows.Forms.Label();
            this.inventoryNumberTextBox = new System.Windows.Forms.TextBox();
            this.inventoryNumberLabel = new System.Windows.Forms.Label();
            this.searchTextBox = new System.Windows.Forms.TextBox();
            this.searchLabel = new System.Windows.Forms.Label();
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.gridPanel = new System.Windows.Forms.Panel();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.buttonsPanel = new System.Windows.Forms.Panel();
            this.deleteButton = new WindowsFormsApp1.UI.RoundedButton();
            this.editButton = new WindowsFormsApp1.UI.RoundedButton();
            this.addButton = new WindowsFormsApp1.UI.RoundedButton();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.themeButton = new WindowsFormsApp1.UI.RoundedButton();
            this.pageLabel = new System.Windows.Forms.Label();
            this.nextPageButton = new WindowsFormsApp1.UI.RoundedButton();
            this.prevPageButton = new WindowsFormsApp1.UI.RoundedButton();
            this.headerPanel.SuspendLayout();
            this.filterPanel.SuspendLayout();
            this.mainLayout.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.gridPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.buttonsPanel.SuspendLayout();
            this.footerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // headerPanel
            // 
            this.headerPanel.Controls.Add(this.greetingLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(24, 20, 24, 8);
            this.headerPanel.Size = new System.Drawing.Size(1100, 64);
            this.headerPanel.TabIndex = 0;
            // 
            // greetingLabel
            // 
            this.greetingLabel.AutoSize = true;
            this.greetingLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.greetingLabel.Location = new System.Drawing.Point(24, 16);
            this.greetingLabel.Name = "greetingLabel";
            this.greetingLabel.Size = new System.Drawing.Size(248, 32);
            this.greetingLabel.TabIndex = 0;
            this.greetingLabel.Text = "Привет, пользователь!";
            // 
            // filterPanel
            // 
            this.filterPanel.Controls.Add(this.statusFilterCombo);
            this.filterPanel.Controls.Add(this.statusLabel);
            this.filterPanel.Controls.Add(this.locationFilterCombo);
            this.filterPanel.Controls.Add(this.locationLabel);
            this.filterPanel.Controls.Add(this.inventoryNumberTextBox);
            this.filterPanel.Controls.Add(this.inventoryNumberLabel);
            this.filterPanel.Controls.Add(this.searchTextBox);
            this.filterPanel.Controls.Add(this.searchLabel);
            this.filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.filterPanel.Location = new System.Drawing.Point(0, 64);
            this.filterPanel.Name = "filterPanel";
            this.filterPanel.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
            this.filterPanel.Size = new System.Drawing.Size(1100, 64);
            this.filterPanel.TabIndex = 1;
            // 
            // statusFilterCombo
            // 
            this.statusFilterCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statusFilterCombo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.statusFilterCombo.Location = new System.Drawing.Point(880, 18);
            this.statusFilterCombo.Name = "statusFilterCombo";
            this.statusFilterCombo.Size = new System.Drawing.Size(192, 25);
            this.statusFilterCombo.TabIndex = 7;
            this.statusFilterCombo.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.statusLabel.Location = new System.Drawing.Point(820, 22);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(64, 15);
            this.statusLabel.TabIndex = 6;
            this.statusLabel.Text = "Состояние";
            // 
            // locationFilterCombo
            // 
            this.locationFilterCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.locationFilterCombo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.locationFilterCombo.Location = new System.Drawing.Point(640, 18);
            this.locationFilterCombo.Name = "locationFilterCombo";
            this.locationFilterCombo.Size = new System.Drawing.Size(168, 25);
            this.locationFilterCombo.TabIndex = 5;
            this.locationFilterCombo.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            // 
            // locationLabel
            // 
            this.locationLabel.AutoSize = true;
            this.locationLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.locationLabel.Location = new System.Drawing.Point(560, 22);
            this.locationLabel.Name = "locationLabel";
            this.locationLabel.Size = new System.Drawing.Size(42, 15);
            this.locationLabel.TabIndex = 4;
            this.locationLabel.Text = "Место";
            // 
            // inventoryNumberTextBox
            // 
            this.inventoryNumberTextBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.inventoryNumberTextBox.Location = new System.Drawing.Point(392, 18);
            this.inventoryNumberTextBox.Name = "inventoryNumberTextBox";
            this.inventoryNumberTextBox.Size = new System.Drawing.Size(160, 24);
            this.inventoryNumberTextBox.TabIndex = 3;
            this.inventoryNumberTextBox.TextChanged += new System.EventHandler(this.FilterChanged);
            // 
            // inventoryNumberLabel
            // 
            this.inventoryNumberLabel.AutoSize = true;
            this.inventoryNumberLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.inventoryNumberLabel.Location = new System.Drawing.Point(320, 22);
            this.inventoryNumberLabel.Name = "inventoryNumberLabel";
            this.inventoryNumberLabel.Size = new System.Drawing.Size(46, 15);
            this.inventoryNumberLabel.TabIndex = 2;
            this.inventoryNumberLabel.Text = "Инв. №";
            // 
            // searchTextBox
            // 
            this.searchTextBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.searchTextBox.Location = new System.Drawing.Point(88, 18);
            this.searchTextBox.Name = "searchTextBox";
            this.searchTextBox.Size = new System.Drawing.Size(220, 24);
            this.searchTextBox.TabIndex = 1;
            this.searchTextBox.TextChanged += new System.EventHandler(this.FilterChanged);
            // 
            // searchLabel
            // 
            this.searchLabel.AutoSize = true;
            this.searchLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.searchLabel.Location = new System.Drawing.Point(24, 22);
            this.searchLabel.Name = "searchLabel";
            this.searchLabel.Size = new System.Drawing.Size(42, 15);
            this.searchLabel.TabIndex = 0;
            this.searchLabel.Text = "Поиск";
            // 
            // mainLayout
            // 
            this.mainLayout.ColumnCount = 1;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Controls.Add(this.contentPanel, 0, 0);
            this.mainLayout.Controls.Add(this.footerPanel, 0, 1);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Location = new System.Drawing.Point(0, 128);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.RowCount = 2;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.mainLayout.Size = new System.Drawing.Size(1100, 572);
            this.mainLayout.TabIndex = 2;
            // 
            // contentPanel
            // 
            this.contentPanel.Controls.Add(this.gridPanel);
            this.contentPanel.Controls.Add(this.buttonsPanel);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(3, 3);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
            this.contentPanel.Size = new System.Drawing.Size(1094, 502);
            this.contentPanel.TabIndex = 0;
            // 
            // gridPanel
            // 
            this.gridPanel.Controls.Add(this.dataGridView);
            this.gridPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPanel.Location = new System.Drawing.Point(24, 0);
            this.gridPanel.Name = "gridPanel";
            this.gridPanel.Padding = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.gridPanel.Size = new System.Drawing.Size(878, 502);
            this.gridPanel.TabIndex = 0;
            // 
            // dataGridView
            // 
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.Location = new System.Drawing.Point(0, 0);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.Size = new System.Drawing.Size(862, 502);
            this.dataGridView.TabIndex = 0;
            // 
            // buttonsPanel
            // 
            this.buttonsPanel.Controls.Add(this.deleteButton);
            this.buttonsPanel.Controls.Add(this.editButton);
            this.buttonsPanel.Controls.Add(this.addButton);
            this.buttonsPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.buttonsPanel.Location = new System.Drawing.Point(902, 0);
            this.buttonsPanel.Name = "buttonsPanel";
            this.buttonsPanel.Padding = new System.Windows.Forms.Padding(8, 8, 0, 8);
            this.buttonsPanel.Size = new System.Drawing.Size(168, 502);
            this.buttonsPanel.TabIndex = 1;
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(8, 120);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(152, 48);
            this.deleteButton.TabIndex = 2;
            this.deleteButton.Text = "УДАЛИТЬ";
            this.deleteButton.Click += new System.EventHandler(this.DeleteButton_Click);
            // 
            // editButton
            // 
            this.editButton.Location = new System.Drawing.Point(8, 64);
            this.editButton.Name = "editButton";
            this.editButton.Size = new System.Drawing.Size(152, 48);
            this.editButton.TabIndex = 1;
            this.editButton.Text = "ИЗМЕНИТЬ";
            this.editButton.Click += new System.EventHandler(this.EditButton_Click);
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(8, 8);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(152, 48);
            this.addButton.TabIndex = 0;
            this.addButton.Text = "ДОБАВИТЬ";
            this.addButton.Click += new System.EventHandler(this.AddButton_Click);
            // 
            // footerPanel
            // 
            this.footerPanel.Controls.Add(this.themeButton);
            this.footerPanel.Controls.Add(this.pageLabel);
            this.footerPanel.Controls.Add(this.nextPageButton);
            this.footerPanel.Controls.Add(this.prevPageButton);
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footerPanel.Location = new System.Drawing.Point(3, 511);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Padding = new System.Windows.Forms.Padding(24, 8, 24, 16);
            this.footerPanel.Size = new System.Drawing.Size(1094, 58);
            this.footerPanel.TabIndex = 1;
            // 
            // themeButton
            // 
            this.themeButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.themeButton.Location = new System.Drawing.Point(900, 8);
            this.themeButton.Name = "themeButton";
            this.themeButton.Size = new System.Drawing.Size(170, 40);
            this.themeButton.TabIndex = 3;
            this.themeButton.Text = "Тёмная тема";
            this.themeButton.Click += new System.EventHandler(this.ThemeButton_Click);
            // 
            // pageLabel
            // 
            this.pageLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pageLabel.AutoSize = true;
            this.pageLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.pageLabel.Location = new System.Drawing.Point(522, 18);
            this.pageLabel.Name = "pageLabel";
            this.pageLabel.Size = new System.Drawing.Size(38, 19);
            this.pageLabel.TabIndex = 2;
            this.pageLabel.Text = "1 / 1";
            // 
            // nextPageButton
            // 
            this.nextPageButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.nextPageButton.Location = new System.Drawing.Point(580, 8);
            this.nextPageButton.Name = "nextPageButton";
            this.nextPageButton.Size = new System.Drawing.Size(44, 40);
            this.nextPageButton.TabIndex = 1;
            this.nextPageButton.Text = ">";
            this.nextPageButton.Click += new System.EventHandler(this.NextPageButton_Click);
            // 
            // prevPageButton
            // 
            this.prevPageButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.prevPageButton.Location = new System.Drawing.Point(468, 8);
            this.prevPageButton.Name = "prevPageButton";
            this.prevPageButton.Size = new System.Drawing.Size(44, 40);
            this.prevPageButton.TabIndex = 0;
            this.prevPageButton.Text = "<";
            this.prevPageButton.Click += new System.EventHandler(this.PrevPageButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.mainLayout);
            this.Controls.Add(this.filterPanel);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Инвентаризация";
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.filterPanel.ResumeLayout(false);
            this.filterPanel.PerformLayout();
            this.mainLayout.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            this.gridPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.buttonsPanel.ResumeLayout(false);
            this.footerPanel.ResumeLayout(false);
            this.footerPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label greetingLabel;
        private System.Windows.Forms.Panel filterPanel;
        private System.Windows.Forms.ComboBox statusFilterCombo;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.ComboBox locationFilterCombo;
        private System.Windows.Forms.Label locationLabel;
        private System.Windows.Forms.TextBox inventoryNumberTextBox;
        private System.Windows.Forms.Label inventoryNumberLabel;
        private System.Windows.Forms.TextBox searchTextBox;
        private System.Windows.Forms.Label searchLabel;
        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel gridPanel;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Panel buttonsPanel;
        private UI.RoundedButton addButton;
        private UI.RoundedButton editButton;
        private UI.RoundedButton deleteButton;
        private System.Windows.Forms.Panel footerPanel;
        private UI.RoundedButton prevPageButton;
        private UI.RoundedButton nextPageButton;
        private System.Windows.Forms.Label pageLabel;
        private UI.RoundedButton themeButton;
    }
}
