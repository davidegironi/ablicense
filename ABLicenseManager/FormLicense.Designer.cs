namespace AB.License.Manager
{
    partial class FormLicense
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label productLabel;
            System.Windows.Forms.Label ownerLabel;
            System.Windows.Forms.Label machineHashLabel;
            System.Windows.Forms.Label expirationDateLabel;
            System.Windows.Forms.Label keyLabel;
            System.Windows.Forms.Label valueLabel;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLicense));
            this.panel_filters = new System.Windows.Forms.Panel();
            this.button_filters_reload = new System.Windows.Forms.Button();
            this.panel_list = new System.Windows.Forms.Panel();
            this.advancedDataGridView_main = new Zuby.ADGV.AdvancedDataGridView();
            this.filenameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ownerDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.expirationDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vLicenseBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tabControl_main = new System.Windows.Forms.TabControl();
            this.tabPage_tabHome = new System.Windows.Forms.TabPage();
            this.panel_tabHome_updates = new System.Windows.Forms.Panel();
            this.button_tabHome_cancel = new System.Windows.Forms.Button();
            this.button_tabHome_save = new System.Windows.Forms.Button();
            this.panel_tabHome_data = new System.Windows.Forms.Panel();
            this.validSignCheckBox = new System.Windows.Forms.CheckBox();
            this.signedCheckBox = new System.Windows.Forms.CheckBox();
            this.expirationDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.xMLLicenseBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.machineHashTextBox = new System.Windows.Forms.TextBox();
            this.ownerTextBox = new System.Windows.Forms.TextBox();
            this.productTextBox = new System.Windows.Forms.TextBox();
            this.panel_tabHome_actions = new System.Windows.Forms.Panel();
            this.button_tabHome_export = new System.Windows.Forms.Button();
            this.button_tabHome_duplicate = new System.Windows.Forms.Button();
            this.button_tabHome_sign = new System.Windows.Forms.Button();
            this.button_tabHome_new = new System.Windows.Forms.Button();
            this.button_tabHome_edit = new System.Windows.Forms.Button();
            this.button_tabHome_delete = new System.Windows.Forms.Button();
            this.tabPage_tabMeta = new System.Windows.Forms.TabPage();
            this.panel_tabMeta_updates = new System.Windows.Forms.Panel();
            this.button_tabMeta_save = new System.Windows.Forms.Button();
            this.button_tabMeta_cancel = new System.Windows.Forms.Button();
            this.panel_tabMeta_data = new System.Windows.Forms.Panel();
            this.valueTextBox = new System.Windows.Forms.TextBox();
            this.xMLLicenseMetaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.keyTextBox = new System.Windows.Forms.TextBox();
            this.panel_tabMeta_actions = new System.Windows.Forms.Panel();
            this.button_tabMeta_edit = new System.Windows.Forms.Button();
            this.button_tabMeta_new = new System.Windows.Forms.Button();
            this.button_tabMeta_delete = new System.Windows.Forms.Button();
            this.panel_tabMeta_list = new System.Windows.Forms.Panel();
            this.advancedDataGridView_tabMeta_main = new Zuby.ADGV.AdvancedDataGridView();
            this.keyDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.valueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vLicenseMetaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            productLabel = new System.Windows.Forms.Label();
            ownerLabel = new System.Windows.Forms.Label();
            machineHashLabel = new System.Windows.Forms.Label();
            expirationDateLabel = new System.Windows.Forms.Label();
            keyLabel = new System.Windows.Forms.Label();
            valueLabel = new System.Windows.Forms.Label();
            this.panel_filters.SuspendLayout();
            this.panel_list.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_main)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vLicenseBindingSource)).BeginInit();
            this.tabControl_main.SuspendLayout();
            this.tabPage_tabHome.SuspendLayout();
            this.panel_tabHome_updates.SuspendLayout();
            this.panel_tabHome_data.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.xMLLicenseBindingSource)).BeginInit();
            this.panel_tabHome_actions.SuspendLayout();
            this.tabPage_tabMeta.SuspendLayout();
            this.panel_tabMeta_updates.SuspendLayout();
            this.panel_tabMeta_data.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.xMLLicenseMetaBindingSource)).BeginInit();
            this.panel_tabMeta_actions.SuspendLayout();
            this.panel_tabMeta_list.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_tabMeta_main)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vLicenseMetaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // productLabel
            // 
            productLabel.AutoSize = true;
            productLabel.Location = new System.Drawing.Point(6, 6);
            productLabel.Name = "productLabel";
            productLabel.Size = new System.Drawing.Size(47, 13);
            productLabel.TabIndex = 0;
            productLabel.Text = "Product:";
            // 
            // ownerLabel
            // 
            ownerLabel.AutoSize = true;
            ownerLabel.Location = new System.Drawing.Point(6, 45);
            ownerLabel.Name = "ownerLabel";
            ownerLabel.Size = new System.Drawing.Size(41, 13);
            ownerLabel.TabIndex = 2;
            ownerLabel.Text = "Owner:";
            // 
            // machineHashLabel
            // 
            machineHashLabel.AutoSize = true;
            machineHashLabel.Location = new System.Drawing.Point(6, 123);
            machineHashLabel.Name = "machineHashLabel";
            machineHashLabel.Size = new System.Drawing.Size(79, 13);
            machineHashLabel.TabIndex = 6;
            machineHashLabel.Text = "Machine Hash:";
            // 
            // expirationDateLabel
            // 
            expirationDateLabel.AutoSize = true;
            expirationDateLabel.Location = new System.Drawing.Point(6, 84);
            expirationDateLabel.Name = "expirationDateLabel";
            expirationDateLabel.Size = new System.Drawing.Size(82, 13);
            expirationDateLabel.TabIndex = 7;
            expirationDateLabel.Text = "Expiration Date:";
            // 
            // keyLabel
            // 
            keyLabel.AutoSize = true;
            keyLabel.Location = new System.Drawing.Point(6, 6);
            keyLabel.Name = "keyLabel";
            keyLabel.Size = new System.Drawing.Size(28, 13);
            keyLabel.TabIndex = 0;
            keyLabel.Text = "Key:";
            // 
            // valueLabel
            // 
            valueLabel.AutoSize = true;
            valueLabel.Location = new System.Drawing.Point(6, 45);
            valueLabel.Name = "valueLabel";
            valueLabel.Size = new System.Drawing.Size(37, 13);
            valueLabel.TabIndex = 2;
            valueLabel.Text = "Value:";
            // 
            // panel_filters
            // 
            this.panel_filters.Controls.Add(this.button_filters_reload);
            this.panel_filters.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_filters.Location = new System.Drawing.Point(0, 0);
            this.panel_filters.Name = "panel_filters";
            this.panel_filters.Size = new System.Drawing.Size(459, 40);
            this.panel_filters.TabIndex = 0;
            // 
            // button_filters_reload
            // 
            this.button_filters_reload.Location = new System.Drawing.Point(12, 11);
            this.button_filters_reload.Name = "button_filters_reload";
            this.button_filters_reload.Size = new System.Drawing.Size(75, 23);
            this.button_filters_reload.TabIndex = 2;
            this.button_filters_reload.Text = "Reload";
            this.button_filters_reload.UseVisualStyleBackColor = true;
            this.button_filters_reload.Click += new System.EventHandler(this.button_filters_reload_Click);
            // 
            // panel_list
            // 
            this.panel_list.Controls.Add(this.advancedDataGridView_main);
            this.panel_list.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_list.Location = new System.Drawing.Point(0, 40);
            this.panel_list.Name = "panel_list";
            this.panel_list.Size = new System.Drawing.Size(459, 472);
            this.panel_list.TabIndex = 1;
            // 
            // advancedDataGridView_main
            // 
            this.advancedDataGridView_main.AllowUserToAddRows = false;
            this.advancedDataGridView_main.AllowUserToDeleteRows = false;
            this.advancedDataGridView_main.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.advancedDataGridView_main.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.advancedDataGridView_main.AutoGenerateColumns = false;
            this.advancedDataGridView_main.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.advancedDataGridView_main.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.filenameDataGridViewTextBoxColumn,
            this.productDataGridViewTextBoxColumn,
            this.ownerDataGridViewTextBoxColumn,
            this.expirationDateDataGridViewTextBoxColumn});
            this.advancedDataGridView_main.DataSource = this.vLicenseBindingSource;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.advancedDataGridView_main.DefaultCellStyle = dataGridViewCellStyle3;
            this.advancedDataGridView_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.advancedDataGridView_main.FilterAndSortEnabled = true;
            this.advancedDataGridView_main.Location = new System.Drawing.Point(0, 0);
            this.advancedDataGridView_main.MultiSelect = false;
            this.advancedDataGridView_main.Name = "advancedDataGridView_main";
            this.advancedDataGridView_main.ReadOnly = true;
            this.advancedDataGridView_main.RowHeadersVisible = false;
            this.advancedDataGridView_main.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.advancedDataGridView_main.Size = new System.Drawing.Size(459, 472);
            this.advancedDataGridView_main.TabIndex = 10;
            this.advancedDataGridView_main.SortStringChanged += new System.EventHandler(this.advancedDataGridView_main_SortStringChanged);
            this.advancedDataGridView_main.FilterStringChanged += new System.EventHandler(this.advancedDataGridView_main_FilterStringChanged);
            // 
            // filenameDataGridViewTextBoxColumn
            // 
            this.filenameDataGridViewTextBoxColumn.DataPropertyName = "Filename";
            this.filenameDataGridViewTextBoxColumn.HeaderText = "Filename";
            this.filenameDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.filenameDataGridViewTextBoxColumn.Name = "filenameDataGridViewTextBoxColumn";
            this.filenameDataGridViewTextBoxColumn.ReadOnly = true;
            this.filenameDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            this.filenameDataGridViewTextBoxColumn.Width = 90;
            // 
            // productDataGridViewTextBoxColumn
            // 
            this.productDataGridViewTextBoxColumn.DataPropertyName = "Product";
            this.productDataGridViewTextBoxColumn.HeaderText = "Product";
            this.productDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.productDataGridViewTextBoxColumn.Name = "productDataGridViewTextBoxColumn";
            this.productDataGridViewTextBoxColumn.ReadOnly = true;
            this.productDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            this.productDataGridViewTextBoxColumn.Width = 80;
            // 
            // ownerDataGridViewTextBoxColumn
            // 
            this.ownerDataGridViewTextBoxColumn.DataPropertyName = "Owner";
            this.ownerDataGridViewTextBoxColumn.HeaderText = "Owner";
            this.ownerDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.ownerDataGridViewTextBoxColumn.Name = "ownerDataGridViewTextBoxColumn";
            this.ownerDataGridViewTextBoxColumn.ReadOnly = true;
            this.ownerDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            this.ownerDataGridViewTextBoxColumn.Width = 80;
            // 
            // expirationDateDataGridViewTextBoxColumn
            // 
            this.expirationDateDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.expirationDateDataGridViewTextBoxColumn.DataPropertyName = "ExpirationDate";
            dataGridViewCellStyle2.Format = "d";
            dataGridViewCellStyle2.NullValue = null;
            this.expirationDateDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle2;
            this.expirationDateDataGridViewTextBoxColumn.HeaderText = "ExpirationDate";
            this.expirationDateDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.expirationDateDataGridViewTextBoxColumn.Name = "expirationDateDataGridViewTextBoxColumn";
            this.expirationDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.expirationDateDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // vLicenseBindingSource
            // 
            this.vLicenseBindingSource.DataSource = typeof(AB.License.Manager.Objects.View.VLicense);
            this.vLicenseBindingSource.CurrentChanged += new System.EventHandler(this.vLicenseBindingSource_CurrentChanged);
            // 
            // tabControl_main
            // 
            this.tabControl_main.Controls.Add(this.tabPage_tabHome);
            this.tabControl_main.Controls.Add(this.tabPage_tabMeta);
            this.tabControl_main.Dock = System.Windows.Forms.DockStyle.Right;
            this.tabControl_main.Location = new System.Drawing.Point(459, 0);
            this.tabControl_main.Name = "tabControl_main";
            this.tabControl_main.SelectedIndex = 0;
            this.tabControl_main.Size = new System.Drawing.Size(400, 512);
            this.tabControl_main.TabIndex = 2;
            // 
            // tabPage_tabHome
            // 
            this.tabPage_tabHome.AutoScroll = true;
            this.tabPage_tabHome.Controls.Add(this.panel_tabHome_updates);
            this.tabPage_tabHome.Controls.Add(this.panel_tabHome_data);
            this.tabPage_tabHome.Controls.Add(this.panel_tabHome_actions);
            this.tabPage_tabHome.Location = new System.Drawing.Point(4, 22);
            this.tabPage_tabHome.Name = "tabPage_tabHome";
            this.tabPage_tabHome.Size = new System.Drawing.Size(392, 486);
            this.tabPage_tabHome.TabIndex = 0;
            this.tabPage_tabHome.Text = "License";
            this.tabPage_tabHome.UseVisualStyleBackColor = true;
            // 
            // panel_tabHome_updates
            // 
            this.panel_tabHome_updates.Controls.Add(this.button_tabHome_cancel);
            this.panel_tabHome_updates.Controls.Add(this.button_tabHome_save);
            this.panel_tabHome_updates.Location = new System.Drawing.Point(6, 243);
            this.panel_tabHome_updates.Name = "panel_tabHome_updates";
            this.panel_tabHome_updates.Size = new System.Drawing.Size(380, 30);
            this.panel_tabHome_updates.TabIndex = 7;
            // 
            // button_tabHome_cancel
            // 
            this.button_tabHome_cancel.Location = new System.Drawing.Point(302, 4);
            this.button_tabHome_cancel.Name = "button_tabHome_cancel";
            this.button_tabHome_cancel.Size = new System.Drawing.Size(75, 23);
            this.button_tabHome_cancel.TabIndex = 5;
            this.button_tabHome_cancel.Text = "Cancel";
            this.button_tabHome_cancel.UseVisualStyleBackColor = true;
            // 
            // button_tabHome_save
            // 
            this.button_tabHome_save.Location = new System.Drawing.Point(221, 4);
            this.button_tabHome_save.Name = "button_tabHome_save";
            this.button_tabHome_save.Size = new System.Drawing.Size(75, 23);
            this.button_tabHome_save.TabIndex = 4;
            this.button_tabHome_save.Text = "Save";
            this.button_tabHome_save.UseVisualStyleBackColor = true;
            // 
            // panel_tabHome_data
            // 
            this.panel_tabHome_data.Controls.Add(this.validSignCheckBox);
            this.panel_tabHome_data.Controls.Add(this.signedCheckBox);
            this.panel_tabHome_data.Controls.Add(expirationDateLabel);
            this.panel_tabHome_data.Controls.Add(this.expirationDateDateTimePicker);
            this.panel_tabHome_data.Controls.Add(machineHashLabel);
            this.panel_tabHome_data.Controls.Add(this.machineHashTextBox);
            this.panel_tabHome_data.Controls.Add(ownerLabel);
            this.panel_tabHome_data.Controls.Add(this.ownerTextBox);
            this.panel_tabHome_data.Controls.Add(productLabel);
            this.panel_tabHome_data.Controls.Add(this.productTextBox);
            this.panel_tabHome_data.Location = new System.Drawing.Point(6, 71);
            this.panel_tabHome_data.Name = "panel_tabHome_data";
            this.panel_tabHome_data.Size = new System.Drawing.Size(380, 166);
            this.panel_tabHome_data.TabIndex = 6;
            // 
            // validSignCheckBox
            // 
            this.validSignCheckBox.AutoSize = true;
            this.validSignCheckBox.Location = new System.Drawing.Point(302, 100);
            this.validSignCheckBox.Name = "validSignCheckBox";
            this.validSignCheckBox.Size = new System.Drawing.Size(73, 17);
            this.validSignCheckBox.TabIndex = 10;
            this.validSignCheckBox.Text = "Valid Sign";
            this.validSignCheckBox.UseVisualStyleBackColor = true;
            // 
            // signedCheckBox
            // 
            this.signedCheckBox.AutoSize = true;
            this.signedCheckBox.Location = new System.Drawing.Point(221, 100);
            this.signedCheckBox.Name = "signedCheckBox";
            this.signedCheckBox.Size = new System.Drawing.Size(59, 17);
            this.signedCheckBox.TabIndex = 9;
            this.signedCheckBox.Text = "Signed";
            this.signedCheckBox.UseVisualStyleBackColor = true;
            // 
            // expirationDateDateTimePicker
            // 
            this.expirationDateDateTimePicker.CustomFormat = "yyyy/MM/dd";
            this.expirationDateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.xMLLicenseBindingSource, "ExpirationDate", true));
            this.expirationDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.expirationDateDateTimePicker.Location = new System.Drawing.Point(9, 100);
            this.expirationDateDateTimePicker.Name = "expirationDateDateTimePicker";
            this.expirationDateDateTimePicker.Size = new System.Drawing.Size(100, 20);
            this.expirationDateDateTimePicker.TabIndex = 8;
            // 
            // xMLLicenseBindingSource
            // 
            this.xMLLicenseBindingSource.DataSource = typeof(AB.License.Objects.XMLLicense);
            // 
            // machineHashTextBox
            // 
            this.machineHashTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.xMLLicenseBindingSource, "MachineHash", true));
            this.machineHashTextBox.Location = new System.Drawing.Point(9, 139);
            this.machineHashTextBox.Name = "machineHashTextBox";
            this.machineHashTextBox.Size = new System.Drawing.Size(368, 20);
            this.machineHashTextBox.TabIndex = 7;
            // 
            // ownerTextBox
            // 
            this.ownerTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.xMLLicenseBindingSource, "Owner", true));
            this.ownerTextBox.Location = new System.Drawing.Point(9, 61);
            this.ownerTextBox.Name = "ownerTextBox";
            this.ownerTextBox.Size = new System.Drawing.Size(180, 20);
            this.ownerTextBox.TabIndex = 3;
            // 
            // productTextBox
            // 
            this.productTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.xMLLicenseBindingSource, "Product", true));
            this.productTextBox.Location = new System.Drawing.Point(9, 22);
            this.productTextBox.Name = "productTextBox";
            this.productTextBox.Size = new System.Drawing.Size(180, 20);
            this.productTextBox.TabIndex = 1;
            // 
            // panel_tabHome_actions
            // 
            this.panel_tabHome_actions.Controls.Add(this.button_tabHome_export);
            this.panel_tabHome_actions.Controls.Add(this.button_tabHome_duplicate);
            this.panel_tabHome_actions.Controls.Add(this.button_tabHome_sign);
            this.panel_tabHome_actions.Controls.Add(this.button_tabHome_new);
            this.panel_tabHome_actions.Controls.Add(this.button_tabHome_edit);
            this.panel_tabHome_actions.Controls.Add(this.button_tabHome_delete);
            this.panel_tabHome_actions.Location = new System.Drawing.Point(6, 6);
            this.panel_tabHome_actions.Name = "panel_tabHome_actions";
            this.panel_tabHome_actions.Size = new System.Drawing.Size(380, 59);
            this.panel_tabHome_actions.TabIndex = 0;
            // 
            // button_tabHome_export
            // 
            this.button_tabHome_export.Location = new System.Drawing.Point(138, 33);
            this.button_tabHome_export.Name = "button_tabHome_export";
            this.button_tabHome_export.Size = new System.Drawing.Size(75, 23);
            this.button_tabHome_export.TabIndex = 6;
            this.button_tabHome_export.Text = "Export";
            this.button_tabHome_export.UseVisualStyleBackColor = true;
            this.button_tabHome_export.Click += new System.EventHandler(this.button_tabHome_export_Click);
            // 
            // button_tabHome_duplicate
            // 
            this.button_tabHome_duplicate.Location = new System.Drawing.Point(219, 33);
            this.button_tabHome_duplicate.Name = "button_tabHome_duplicate";
            this.button_tabHome_duplicate.Size = new System.Drawing.Size(75, 23);
            this.button_tabHome_duplicate.TabIndex = 5;
            this.button_tabHome_duplicate.Text = "Duplicate";
            this.button_tabHome_duplicate.UseVisualStyleBackColor = true;
            this.button_tabHome_duplicate.Click += new System.EventHandler(this.button_tabHome_duplicate_Click);
            // 
            // button_tabHome_sign
            // 
            this.button_tabHome_sign.Location = new System.Drawing.Point(300, 33);
            this.button_tabHome_sign.Name = "button_tabHome_sign";
            this.button_tabHome_sign.Size = new System.Drawing.Size(75, 23);
            this.button_tabHome_sign.TabIndex = 4;
            this.button_tabHome_sign.Text = "Sign";
            this.button_tabHome_sign.UseVisualStyleBackColor = true;
            this.button_tabHome_sign.Click += new System.EventHandler(this.button_tabHome_sign_Click);
            // 
            // button_tabHome_new
            // 
            this.button_tabHome_new.Location = new System.Drawing.Point(3, 4);
            this.button_tabHome_new.Name = "button_tabHome_new";
            this.button_tabHome_new.Size = new System.Drawing.Size(75, 23);
            this.button_tabHome_new.TabIndex = 1;
            this.button_tabHome_new.Text = "New";
            this.button_tabHome_new.UseVisualStyleBackColor = true;
            this.button_tabHome_new.Click += new System.EventHandler(this.button_tabHome_new_Click);
            // 
            // button_tabHome_edit
            // 
            this.button_tabHome_edit.Location = new System.Drawing.Point(84, 4);
            this.button_tabHome_edit.Name = "button_tabHome_edit";
            this.button_tabHome_edit.Size = new System.Drawing.Size(75, 23);
            this.button_tabHome_edit.TabIndex = 2;
            this.button_tabHome_edit.Text = "Edit";
            this.button_tabHome_edit.UseVisualStyleBackColor = true;
            this.button_tabHome_edit.Click += new System.EventHandler(this.button_tabHome_edit_Click);
            // 
            // button_tabHome_delete
            // 
            this.button_tabHome_delete.Location = new System.Drawing.Point(165, 4);
            this.button_tabHome_delete.Name = "button_tabHome_delete";
            this.button_tabHome_delete.Size = new System.Drawing.Size(75, 23);
            this.button_tabHome_delete.TabIndex = 3;
            this.button_tabHome_delete.Text = "Delete";
            this.button_tabHome_delete.UseVisualStyleBackColor = true;
            // 
            // tabPage_tabMeta
            // 
            this.tabPage_tabMeta.Controls.Add(this.panel_tabMeta_updates);
            this.tabPage_tabMeta.Controls.Add(this.panel_tabMeta_data);
            this.tabPage_tabMeta.Controls.Add(this.panel_tabMeta_actions);
            this.tabPage_tabMeta.Controls.Add(this.panel_tabMeta_list);
            this.tabPage_tabMeta.Location = new System.Drawing.Point(4, 22);
            this.tabPage_tabMeta.Name = "tabPage_tabMeta";
            this.tabPage_tabMeta.Size = new System.Drawing.Size(392, 486);
            this.tabPage_tabMeta.TabIndex = 1;
            this.tabPage_tabMeta.Text = "Metas";
            this.tabPage_tabMeta.UseVisualStyleBackColor = true;
            // 
            // panel_tabMeta_updates
            // 
            this.panel_tabMeta_updates.Controls.Add(this.button_tabMeta_save);
            this.panel_tabMeta_updates.Controls.Add(this.button_tabMeta_cancel);
            this.panel_tabMeta_updates.Location = new System.Drawing.Point(3, 288);
            this.panel_tabMeta_updates.Name = "panel_tabMeta_updates";
            this.panel_tabMeta_updates.Size = new System.Drawing.Size(380, 30);
            this.panel_tabMeta_updates.TabIndex = 3;
            // 
            // button_tabMeta_save
            // 
            this.button_tabMeta_save.Location = new System.Drawing.Point(221, 4);
            this.button_tabMeta_save.Name = "button_tabMeta_save";
            this.button_tabMeta_save.Size = new System.Drawing.Size(75, 23);
            this.button_tabMeta_save.TabIndex = 5;
            this.button_tabMeta_save.Text = "Save";
            this.button_tabMeta_save.UseVisualStyleBackColor = true;
            // 
            // button_tabMeta_cancel
            // 
            this.button_tabMeta_cancel.Location = new System.Drawing.Point(302, 4);
            this.button_tabMeta_cancel.Name = "button_tabMeta_cancel";
            this.button_tabMeta_cancel.Size = new System.Drawing.Size(75, 23);
            this.button_tabMeta_cancel.TabIndex = 6;
            this.button_tabMeta_cancel.Text = "Cancel";
            this.button_tabMeta_cancel.UseVisualStyleBackColor = true;
            // 
            // panel_tabMeta_data
            // 
            this.panel_tabMeta_data.Controls.Add(valueLabel);
            this.panel_tabMeta_data.Controls.Add(this.valueTextBox);
            this.panel_tabMeta_data.Controls.Add(keyLabel);
            this.panel_tabMeta_data.Controls.Add(this.keyTextBox);
            this.panel_tabMeta_data.Location = new System.Drawing.Point(3, 195);
            this.panel_tabMeta_data.Name = "panel_tabMeta_data";
            this.panel_tabMeta_data.Size = new System.Drawing.Size(380, 87);
            this.panel_tabMeta_data.TabIndex = 2;
            // 
            // valueTextBox
            // 
            this.valueTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.xMLLicenseMetaBindingSource, "Value", true));
            this.valueTextBox.Location = new System.Drawing.Point(9, 61);
            this.valueTextBox.Name = "valueTextBox";
            this.valueTextBox.Size = new System.Drawing.Size(100, 20);
            this.valueTextBox.TabIndex = 3;
            // 
            // xMLLicenseMetaBindingSource
            // 
            this.xMLLicenseMetaBindingSource.DataSource = typeof(AB.License.Objects.XMLLicenseMeta);
            // 
            // keyTextBox
            // 
            this.keyTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.xMLLicenseMetaBindingSource, "Key", true));
            this.keyTextBox.Location = new System.Drawing.Point(9, 22);
            this.keyTextBox.Name = "keyTextBox";
            this.keyTextBox.Size = new System.Drawing.Size(100, 20);
            this.keyTextBox.TabIndex = 1;
            // 
            // panel_tabMeta_actions
            // 
            this.panel_tabMeta_actions.Controls.Add(this.button_tabMeta_edit);
            this.panel_tabMeta_actions.Controls.Add(this.button_tabMeta_new);
            this.panel_tabMeta_actions.Controls.Add(this.button_tabMeta_delete);
            this.panel_tabMeta_actions.Location = new System.Drawing.Point(3, 159);
            this.panel_tabMeta_actions.Name = "panel_tabMeta_actions";
            this.panel_tabMeta_actions.Size = new System.Drawing.Size(380, 30);
            this.panel_tabMeta_actions.TabIndex = 1;
            // 
            // button_tabMeta_edit
            // 
            this.button_tabMeta_edit.Location = new System.Drawing.Point(84, 3);
            this.button_tabMeta_edit.Name = "button_tabMeta_edit";
            this.button_tabMeta_edit.Size = new System.Drawing.Size(75, 23);
            this.button_tabMeta_edit.TabIndex = 6;
            this.button_tabMeta_edit.Text = "Edit";
            this.button_tabMeta_edit.UseVisualStyleBackColor = true;
            this.button_tabMeta_edit.Click += new System.EventHandler(this.button_tabMeta_edit_Click);
            // 
            // button_tabMeta_new
            // 
            this.button_tabMeta_new.Location = new System.Drawing.Point(3, 3);
            this.button_tabMeta_new.Name = "button_tabMeta_new";
            this.button_tabMeta_new.Size = new System.Drawing.Size(75, 23);
            this.button_tabMeta_new.TabIndex = 4;
            this.button_tabMeta_new.Text = "New";
            this.button_tabMeta_new.UseVisualStyleBackColor = true;
            // 
            // button_tabMeta_delete
            // 
            this.button_tabMeta_delete.Location = new System.Drawing.Point(165, 3);
            this.button_tabMeta_delete.Name = "button_tabMeta_delete";
            this.button_tabMeta_delete.Size = new System.Drawing.Size(75, 23);
            this.button_tabMeta_delete.TabIndex = 5;
            this.button_tabMeta_delete.Text = "Delete";
            this.button_tabMeta_delete.UseVisualStyleBackColor = true;
            // 
            // panel_tabMeta_list
            // 
            this.panel_tabMeta_list.Controls.Add(this.advancedDataGridView_tabMeta_main);
            this.panel_tabMeta_list.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_tabMeta_list.Location = new System.Drawing.Point(0, 0);
            this.panel_tabMeta_list.Name = "panel_tabMeta_list";
            this.panel_tabMeta_list.Size = new System.Drawing.Size(392, 150);
            this.panel_tabMeta_list.TabIndex = 0;
            // 
            // advancedDataGridView_tabMeta_main
            // 
            this.advancedDataGridView_tabMeta_main.AllowUserToAddRows = false;
            this.advancedDataGridView_tabMeta_main.AllowUserToDeleteRows = false;
            this.advancedDataGridView_tabMeta_main.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.advancedDataGridView_tabMeta_main.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.advancedDataGridView_tabMeta_main.AutoGenerateColumns = false;
            this.advancedDataGridView_tabMeta_main.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.advancedDataGridView_tabMeta_main.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.keyDataGridViewTextBoxColumn,
            this.valueDataGridViewTextBoxColumn});
            this.advancedDataGridView_tabMeta_main.DataSource = this.vLicenseMetaBindingSource;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.advancedDataGridView_tabMeta_main.DefaultCellStyle = dataGridViewCellStyle5;
            this.advancedDataGridView_tabMeta_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.advancedDataGridView_tabMeta_main.FilterAndSortEnabled = true;
            this.advancedDataGridView_tabMeta_main.Location = new System.Drawing.Point(0, 0);
            this.advancedDataGridView_tabMeta_main.MultiSelect = false;
            this.advancedDataGridView_tabMeta_main.Name = "advancedDataGridView_tabMeta_main";
            this.advancedDataGridView_tabMeta_main.ReadOnly = true;
            this.advancedDataGridView_tabMeta_main.RowHeadersVisible = false;
            this.advancedDataGridView_tabMeta_main.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.advancedDataGridView_tabMeta_main.Size = new System.Drawing.Size(392, 150);
            this.advancedDataGridView_tabMeta_main.TabIndex = 11;
            this.advancedDataGridView_tabMeta_main.SortStringChanged += new System.EventHandler(this.advancedDataGridView_tabMeta_main_SortStringChanged);
            this.advancedDataGridView_tabMeta_main.FilterStringChanged += new System.EventHandler(this.advancedDataGridView_tabMeta_main_FilterStringChanged);
            // 
            // keyDataGridViewTextBoxColumn
            // 
            this.keyDataGridViewTextBoxColumn.DataPropertyName = "Key";
            this.keyDataGridViewTextBoxColumn.HeaderText = "Key";
            this.keyDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.keyDataGridViewTextBoxColumn.Name = "keyDataGridViewTextBoxColumn";
            this.keyDataGridViewTextBoxColumn.ReadOnly = true;
            this.keyDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            this.keyDataGridViewTextBoxColumn.Width = 250;
            // 
            // valueDataGridViewTextBoxColumn
            // 
            this.valueDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.valueDataGridViewTextBoxColumn.DataPropertyName = "Value";
            this.valueDataGridViewTextBoxColumn.HeaderText = "Value";
            this.valueDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.valueDataGridViewTextBoxColumn.Name = "valueDataGridViewTextBoxColumn";
            this.valueDataGridViewTextBoxColumn.ReadOnly = true;
            this.valueDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // vLicenseMetaBindingSource
            // 
            this.vLicenseMetaBindingSource.DataSource = typeof(AB.License.Manager.Objects.View.VLicenseMeta);
            // 
            // FormLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(859, 512);
            this.Controls.Add(this.panel_list);
            this.Controls.Add(this.panel_filters);
            this.Controls.Add(this.tabControl_main);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(750, 550);
            this.Name = "FormLicense";
            this.Text = "Licenses";
            this.Load += new System.EventHandler(this.FormLicense_Load);
            this.panel_filters.ResumeLayout(false);
            this.panel_list.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_main)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vLicenseBindingSource)).EndInit();
            this.tabControl_main.ResumeLayout(false);
            this.tabPage_tabHome.ResumeLayout(false);
            this.panel_tabHome_updates.ResumeLayout(false);
            this.panel_tabHome_data.ResumeLayout(false);
            this.panel_tabHome_data.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.xMLLicenseBindingSource)).EndInit();
            this.panel_tabHome_actions.ResumeLayout(false);
            this.tabPage_tabMeta.ResumeLayout(false);
            this.panel_tabMeta_updates.ResumeLayout(false);
            this.panel_tabMeta_data.ResumeLayout(false);
            this.panel_tabMeta_data.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.xMLLicenseMetaBindingSource)).EndInit();
            this.panel_tabMeta_actions.ResumeLayout(false);
            this.panel_tabMeta_list.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_tabMeta_main)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vLicenseMetaBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_filters;
        private System.Windows.Forms.Panel panel_list;
        private System.Windows.Forms.TabControl tabControl_main;
        private System.Windows.Forms.TabPage tabPage_tabHome;
        private System.Windows.Forms.TabPage tabPage_tabMeta;
        private System.Windows.Forms.BindingSource vLicenseBindingSource;
        private System.Windows.Forms.Panel panel_tabHome_data;
        private System.Windows.Forms.Button button_tabHome_cancel;
        private System.Windows.Forms.Button button_tabHome_save;
        private System.Windows.Forms.Panel panel_tabHome_actions;
        private System.Windows.Forms.Button button_tabHome_new;
        private System.Windows.Forms.Button button_tabHome_edit;
        private System.Windows.Forms.Button button_tabHome_delete;
        private System.Windows.Forms.TextBox machineHashTextBox;
        private System.Windows.Forms.BindingSource xMLLicenseBindingSource;
        private System.Windows.Forms.TextBox ownerTextBox;
        private System.Windows.Forms.TextBox productTextBox;
        private System.Windows.Forms.DateTimePicker expirationDateDateTimePicker;
        private System.Windows.Forms.Panel panel_tabHome_updates;
        private System.Windows.Forms.Button button_tabHome_sign;
        private System.Windows.Forms.CheckBox validSignCheckBox;
        private System.Windows.Forms.CheckBox signedCheckBox;
        private System.Windows.Forms.Panel panel_tabMeta_updates;
        private System.Windows.Forms.Panel panel_tabMeta_data;
        private System.Windows.Forms.TextBox valueTextBox;
        private System.Windows.Forms.BindingSource xMLLicenseMetaBindingSource;
        private System.Windows.Forms.TextBox keyTextBox;
        private System.Windows.Forms.Panel panel_tabMeta_actions;
        private System.Windows.Forms.Panel panel_tabMeta_list;
        private System.Windows.Forms.Button button_tabMeta_new;
        private System.Windows.Forms.Button button_tabMeta_delete;
        private System.Windows.Forms.Button button_tabMeta_save;
        private System.Windows.Forms.Button button_tabMeta_cancel;
        private System.Windows.Forms.BindingSource vLicenseMetaBindingSource;
        private System.Windows.Forms.Button button_tabMeta_edit;
        private System.Windows.Forms.Button button_tabHome_export;
        private System.Windows.Forms.Button button_tabHome_duplicate;
        private Zuby.ADGV.AdvancedDataGridView advancedDataGridView_main;
        private System.Windows.Forms.DataGridViewTextBoxColumn filenameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn productDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ownerDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn expirationDateDataGridViewTextBoxColumn;
        private Zuby.ADGV.AdvancedDataGridView advancedDataGridView_tabMeta_main;
        private System.Windows.Forms.DataGridViewTextBoxColumn keyDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn valueDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button button_filters_reload;
    }
}