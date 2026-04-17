namespace WindowsFormsApp1
{
    partial class LoginForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.splitContainerMain = new System.Windows.Forms.SplitContainer();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.groupBoxBudget = new System.Windows.Forms.GroupBox();
            this.dgvBudgetStatus = new System.Windows.Forms.DataGridView();
            this.groupBoxTransactions = new System.Windows.Forms.GroupBox();
            this.dgvTransactions = new System.Windows.Forms.DataGridView();
            this.panelRight = new System.Windows.Forms.Panel();
            this.groupBoxBudgetManagement = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanelBudget = new System.Windows.Forms.TableLayoutPanel();
            this.lblBudgetCategory = new System.Windows.Forms.Label();
            this.numBudgetAmount = new System.Windows.Forms.NumericUpDown();
            this.btnSetBudget = new System.Windows.Forms.Button();
            this.lblBudgetAmount = new System.Windows.Forms.Label();
            this.groupBoxTransactionFilter = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanelFilter = new System.Windows.Forms.TableLayoutPanel();
            this.btnFilterByCategory = new System.Windows.Forms.Button();
            this.lblFilterCategory = new System.Windows.Forms.Label();
            this.cmbFilterCategory = new System.Windows.Forms.ComboBox();
            this.groupBoxAddTransaction = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanelTransaction = new System.Windows.Forms.TableLayoutPanel();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.numAmount = new System.Windows.Forms.NumericUpDown();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.chkIsIncome = new System.Windows.Forms.CheckBox();
            this.btnAddTransaction = new System.Windows.Forms.Button();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblBalance = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.groupBoxBudget.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBudgetStatus)).BeginInit();
            this.groupBoxTransactions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).BeginInit();
            this.panelRight.SuspendLayout();
            this.groupBoxBudgetManagement.SuspendLayout();
            this.tableLayoutPanelBudget.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBudgetAmount)).BeginInit();
            this.groupBoxTransactionFilter.SuspendLayout();
            this.tableLayoutPanelFilter.SuspendLayout();
            this.groupBoxAddTransaction.SuspendLayout();
            this.tableLayoutPanelTransaction.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainerMain
            // 
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMain.Location = new System.Drawing.Point(0, 45);
            this.splitContainerMain.Name = "splitContainerMain";
            // 
            // splitContainerMain.Panel1
            // 
            this.splitContainerMain.Panel1.Controls.Add(this.panelLeft);
            // 
            // splitContainerMain.Panel2
            // 
            this.splitContainerMain.Panel2.Controls.Add(this.panelRight);
            this.splitContainerMain.Size = new System.Drawing.Size(1200, 585);
            this.splitContainerMain.SplitterDistance = 650;
            this.splitContainerMain.TabIndex = 0;
            // 
            // panelLeft
            // 
            this.panelLeft.Controls.Add(this.groupBoxBudget);
            this.panelLeft.Controls.Add(this.groupBoxTransactions);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Padding = new System.Windows.Forms.Padding(10);
            this.panelLeft.Size = new System.Drawing.Size(650, 585);
            this.panelLeft.TabIndex = 0;
            // 
            // groupBoxBudget
            // 
            this.groupBoxBudget.Controls.Add(this.dgvBudgetStatus);
            this.groupBoxBudget.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxBudget.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBoxBudget.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.groupBoxBudget.Location = new System.Drawing.Point(10, 293);
            this.groupBoxBudget.Name = "groupBoxBudget";
            this.groupBoxBudget.Size = new System.Drawing.Size(630, 282);
            this.groupBoxBudget.TabIndex = 1;
            this.groupBoxBudget.TabStop = false;
            this.groupBoxBudget.Text = "Статус бюджета ";
            // 
            // dgvBudgetStatus
            // 
            this.dgvBudgetStatus.AllowUserToAddRows = false;
            this.dgvBudgetStatus.AllowUserToDeleteRows = false;
            this.dgvBudgetStatus.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBudgetStatus.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBudgetStatus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBudgetStatus.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvBudgetStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBudgetStatus.EnableHeadersVisualStyles = false;
            this.dgvBudgetStatus.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.dgvBudgetStatus.Location = new System.Drawing.Point(3, 21);
            this.dgvBudgetStatus.Name = "dgvBudgetStatus";
            this.dgvBudgetStatus.ReadOnly = true;
            this.dgvBudgetStatus.RowHeadersVisible = false;
            this.dgvBudgetStatus.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBudgetStatus.Size = new System.Drawing.Size(624, 258);
            this.dgvBudgetStatus.TabIndex = 0;
            // 
            // groupBoxTransactions
            // 
            this.groupBoxTransactions.Controls.Add(this.dgvTransactions);
            this.groupBoxTransactions.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxTransactions.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBoxTransactions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.groupBoxTransactions.Location = new System.Drawing.Point(10, 10);
            this.groupBoxTransactions.Name = "groupBoxTransactions";
            this.groupBoxTransactions.Size = new System.Drawing.Size(630, 283);
            this.groupBoxTransactions.TabIndex = 0;
            this.groupBoxTransactions.TabStop = false;
            this.groupBoxTransactions.Text = "История визита в тех. центр";
            // 
            // dgvTransactions
            // 
            this.dgvTransactions.AllowUserToAddRows = false;
            this.dgvTransactions.AllowUserToDeleteRows = false;
            this.dgvTransactions.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTransactions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTransactions.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvTransactions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTransactions.EnableHeadersVisualStyles = false;
            this.dgvTransactions.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.dgvTransactions.Location = new System.Drawing.Point(3, 21);
            this.dgvTransactions.Name = "dgvTransactions";
            this.dgvTransactions.ReadOnly = true;
            this.dgvTransactions.RowHeadersVisible = false;
            this.dgvTransactions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransactions.Size = new System.Drawing.Size(624, 259);
            this.dgvTransactions.TabIndex = 0;
            // 
            // panelRight
            // 
            this.panelRight.AutoScroll = true;
            this.panelRight.Controls.Add(this.groupBoxBudgetManagement);
            this.panelRight.Controls.Add(this.groupBoxTransactionFilter);
            this.panelRight.Controls.Add(this.groupBoxAddTransaction);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(0, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.Padding = new System.Windows.Forms.Padding(15, 10, 15, 15);
            this.panelRight.Size = new System.Drawing.Size(546, 585);
            this.panelRight.TabIndex = 0;
            // 
            // groupBoxBudgetManagement
            // 
            this.groupBoxBudgetManagement.Controls.Add(this.tableLayoutPanelBudget);
            this.groupBoxBudgetManagement.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxBudgetManagement.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBoxBudgetManagement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.groupBoxBudgetManagement.Location = new System.Drawing.Point(15, 403);
            this.groupBoxBudgetManagement.Name = "groupBoxBudgetManagement";
            this.groupBoxBudgetManagement.Size = new System.Drawing.Size(516, 110);
            this.groupBoxBudgetManagement.TabIndex = 2;
            this.groupBoxBudgetManagement.TabStop = false;
            this.groupBoxBudgetManagement.Text = "Бюджет под запчасти";
            // 
            // tableLayoutPanelBudget
            // 
            this.tableLayoutPanelBudget.ColumnCount = 3;
            this.tableLayoutPanelBudget.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanelBudget.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanelBudget.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanelBudget.Controls.Add(this.lblBudgetCategory, 0, 0);
            this.tableLayoutPanelBudget.Controls.Add(this.numBudgetAmount, 1, 0);
            this.tableLayoutPanelBudget.Controls.Add(this.btnSetBudget, 2, 0);
            this.tableLayoutPanelBudget.Controls.Add(this.lblBudgetAmount, 1, 1);
            this.tableLayoutPanelBudget.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelBudget.Location = new System.Drawing.Point(3, 21);
            this.tableLayoutPanelBudget.Name = "tableLayoutPanelBudget";
            this.tableLayoutPanelBudget.RowCount = 2;
            this.tableLayoutPanelBudget.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelBudget.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelBudget.Size = new System.Drawing.Size(510, 86);
            this.tableLayoutPanelBudget.TabIndex = 0;
            // 
            // lblBudgetCategory
            // 
            this.lblBudgetCategory.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblBudgetCategory.AutoSize = true;
            this.lblBudgetCategory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBudgetCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblBudgetCategory.Location = new System.Drawing.Point(102, 14);
            this.lblBudgetCategory.Name = "lblBudgetCategory";
            this.lblBudgetCategory.Size = new System.Drawing.Size(48, 15);
            this.lblBudgetCategory.TabIndex = 0;
            this.lblBudgetCategory.Text = "Сумма:";
            // 
            // numBudgetAmount
            // 
            this.numBudgetAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numBudgetAmount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numBudgetAmount.Location = new System.Drawing.Point(156, 3);
            this.numBudgetAmount.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numBudgetAmount.Name = "numBudgetAmount";
            this.numBudgetAmount.Size = new System.Drawing.Size(198, 23);
            this.numBudgetAmount.TabIndex = 1;
            this.numBudgetAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numBudgetAmount.ThousandsSeparator = true;
            this.numBudgetAmount.Value = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            // 
            // btnSetBudget
            // 
            this.btnSetBudget.BackColor = System.Drawing.Color.Red;
            this.btnSetBudget.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSetBudget.FlatAppearance.BorderSize = 0;
            this.btnSetBudget.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetBudget.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSetBudget.ForeColor = System.Drawing.Color.White;
            this.btnSetBudget.Location = new System.Drawing.Point(360, 3);
            this.btnSetBudget.Name = "btnSetBudget";
            this.btnSetBudget.Size = new System.Drawing.Size(147, 37);
            this.btnSetBudget.TabIndex = 2;
            this.btnSetBudget.Text = "Установить";
            this.btnSetBudget.UseVisualStyleBackColor = false;
            this.btnSetBudget.Click += new System.EventHandler(this.btnSetBudget_Click);
            // 
            // lblBudgetAmount
            // 
            this.lblBudgetAmount.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblBudgetAmount.AutoSize = true;
            this.lblBudgetAmount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBudgetAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblBudgetAmount.Location = new System.Drawing.Point(168, 57);
            this.lblBudgetAmount.Name = "lblBudgetAmount";
            this.lblBudgetAmount.Size = new System.Drawing.Size(186, 15);
            this.lblBudgetAmount.TabIndex = 3;
            this.lblBudgetAmount.Text = "Плановые траты на месяц (руб.)";
            this.lblBudgetAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // groupBoxTransactionFilter
            // 
            this.groupBoxTransactionFilter.Controls.Add(this.tableLayoutPanelFilter);
            this.groupBoxTransactionFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxTransactionFilter.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBoxTransactionFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.groupBoxTransactionFilter.Location = new System.Drawing.Point(15, 293);
            this.groupBoxTransactionFilter.Name = "groupBoxTransactionFilter";
            this.groupBoxTransactionFilter.Size = new System.Drawing.Size(516, 110);
            this.groupBoxTransactionFilter.TabIndex = 1;
            this.groupBoxTransactionFilter.TabStop = false;
            this.groupBoxTransactionFilter.Text = "Фильтрация операций";
            // 
            // tableLayoutPanelFilter
            // 
            this.tableLayoutPanelFilter.ColumnCount = 2;
            this.tableLayoutPanelFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelFilter.Controls.Add(this.btnFilterByCategory, 1, 1);
            this.tableLayoutPanelFilter.Controls.Add(this.lblFilterCategory, 0, 0);
            this.tableLayoutPanelFilter.Controls.Add(this.cmbFilterCategory, 0, 1);
            this.tableLayoutPanelFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelFilter.Location = new System.Drawing.Point(3, 21);
            this.tableLayoutPanelFilter.Name = "tableLayoutPanelFilter";
            this.tableLayoutPanelFilter.RowCount = 2;
            this.tableLayoutPanelFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelFilter.Size = new System.Drawing.Size(510, 86);
            this.tableLayoutPanelFilter.TabIndex = 0;
            // 
            // btnFilterByCategory
            // 
            this.btnFilterByCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnFilterByCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFilterByCategory.FlatAppearance.BorderSize = 0;
            this.btnFilterByCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilterByCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFilterByCategory.ForeColor = System.Drawing.Color.White;
            this.btnFilterByCategory.Location = new System.Drawing.Point(258, 46);
            this.btnFilterByCategory.Name = "btnFilterByCategory";
            this.btnFilterByCategory.Size = new System.Drawing.Size(249, 37);
            this.btnFilterByCategory.TabIndex = 2;
            this.btnFilterByCategory.Text = "Применить фильтр";
            this.btnFilterByCategory.UseVisualStyleBackColor = false;
            this.btnFilterByCategory.Click += new System.EventHandler(this.btnFilterByCategory_Click);
            // 
            // lblFilterCategory
            // 
            this.lblFilterCategory.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblFilterCategory.AutoSize = true;
            this.tableLayoutPanelFilter.SetColumnSpan(this.lblFilterCategory, 2);
            this.lblFilterCategory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFilterCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblFilterCategory.Location = new System.Drawing.Point(193, 28);
            this.lblFilterCategory.Name = "lblFilterCategory";
            this.lblFilterCategory.Size = new System.Drawing.Size(123, 15);
            this.lblFilterCategory.TabIndex = 0;
            this.lblFilterCategory.Text = "Выберите категорию";
            // 
            // cmbFilterCategory
            // 
            this.cmbFilterCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterCategory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFilterCategory.FormattingEnabled = true;
            this.cmbFilterCategory.Location = new System.Drawing.Point(3, 46);
            this.cmbFilterCategory.Name = "cmbFilterCategory";
            this.cmbFilterCategory.Size = new System.Drawing.Size(249, 23);
            this.cmbFilterCategory.TabIndex = 1;
            // 
            // groupBoxAddTransaction
            // 
            this.groupBoxAddTransaction.Controls.Add(this.tableLayoutPanelTransaction);
            this.groupBoxAddTransaction.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxAddTransaction.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBoxAddTransaction.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.groupBoxAddTransaction.Location = new System.Drawing.Point(15, 10);
            this.groupBoxAddTransaction.Name = "groupBoxAddTransaction";
            this.groupBoxAddTransaction.Size = new System.Drawing.Size(516, 283);
            this.groupBoxAddTransaction.TabIndex = 0;
            this.groupBoxAddTransaction.TabStop = false;
            this.groupBoxAddTransaction.Text = "Новая операция";
            // 
            // tableLayoutPanelTransaction
            // 
            this.tableLayoutPanelTransaction.ColumnCount = 2;
            this.tableLayoutPanelTransaction.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanelTransaction.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanelTransaction.Controls.Add(this.lblDescription, 0, 2);
            this.tableLayoutPanelTransaction.Controls.Add(this.txtDescription, 1, 2);
            this.tableLayoutPanelTransaction.Controls.Add(this.lblAmount, 0, 3);
            this.tableLayoutPanelTransaction.Controls.Add(this.numAmount, 1, 3);
            this.tableLayoutPanelTransaction.Controls.Add(this.lblCategory, 0, 4);
            this.tableLayoutPanelTransaction.Controls.Add(this.lblDate, 0, 1);
            this.tableLayoutPanelTransaction.Controls.Add(this.dtpDate, 1, 1);
            this.tableLayoutPanelTransaction.Controls.Add(this.chkIsIncome, 1, 0);
            this.tableLayoutPanelTransaction.Controls.Add(this.btnAddTransaction, 0, 6);
            this.tableLayoutPanelTransaction.Controls.Add(this.cmbCategory, 1, 4);
            this.tableLayoutPanelTransaction.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelTransaction.Location = new System.Drawing.Point(3, 21);
            this.tableLayoutPanelTransaction.Name = "tableLayoutPanelTransaction";
            this.tableLayoutPanelTransaction.RowCount = 7;
            this.tableLayoutPanelTransaction.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanelTransaction.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanelTransaction.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanelTransaction.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanelTransaction.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanelTransaction.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanelTransaction.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanelTransaction.Size = new System.Drawing.Size(510, 259);
            this.tableLayoutPanelTransaction.TabIndex = 0;
            // 
            // lblDescription
            // 
            this.lblDescription.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblDescription.Location = new System.Drawing.Point(124, 85);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(77, 15);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "Цель визита:";
            // 
            // txtDescription
            // 
            this.txtDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDescription.Location = new System.Drawing.Point(207, 77);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(300, 23);
            this.txtDescription.TabIndex = 3;
            // 
            // lblAmount
            // 
            this.lblAmount.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblAmount.Location = new System.Drawing.Point(153, 122);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(48, 15);
            this.lblAmount.TabIndex = 4;
            this.lblAmount.Text = "Сумма:";
            // 
            // numAmount
            // 
            this.numAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numAmount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numAmount.Location = new System.Drawing.Point(207, 114);
            this.numAmount.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.numAmount.Name = "numAmount";
            this.numAmount.Size = new System.Drawing.Size(300, 23);
            this.numAmount.TabIndex = 5;
            this.numAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numAmount.ThousandsSeparator = true;
            // 
            // lblCategory
            // 
            this.lblCategory.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblCategory.Location = new System.Drawing.Point(171, 159);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(30, 15);
            this.lblCategory.TabIndex = 6;
            this.lblCategory.Text = "Вид:";
            // 
            // lblDate
            // 
            this.lblDate.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblDate.Location = new System.Drawing.Point(166, 48);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(35, 15);
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = "Дата:";
            // 
            // dtpDate
            // 
            this.dtpDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDate.Location = new System.Drawing.Point(207, 40);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(300, 23);
            this.dtpDate.TabIndex = 1;
            // 
            // chkIsIncome
            // 
            this.chkIsIncome.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkIsIncome.AutoSize = true;
            this.chkIsIncome.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkIsIncome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.chkIsIncome.Location = new System.Drawing.Point(207, 9);
            this.chkIsIncome.Name = "chkIsIncome";
            this.chkIsIncome.Size = new System.Drawing.Size(66, 19);
            this.chkIsIncome.TabIndex = 7;
            this.chkIsIncome.Text = "Маржа";
            this.chkIsIncome.UseVisualStyleBackColor = true;
            // 
            // btnAddTransaction
            // 
            this.btnAddTransaction.BackColor = System.Drawing.Color.Black;
            this.tableLayoutPanelTransaction.SetColumnSpan(this.btnAddTransaction, 2);
            this.btnAddTransaction.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAddTransaction.FlatAppearance.BorderSize = 0;
            this.btnAddTransaction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddTransaction.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAddTransaction.ForeColor = System.Drawing.Color.White;
            this.btnAddTransaction.Location = new System.Drawing.Point(3, 225);
            this.btnAddTransaction.Name = "btnAddTransaction";
            this.btnAddTransaction.Size = new System.Drawing.Size(504, 31);
            this.btnAddTransaction.TabIndex = 8;
            this.btnAddTransaction.Text = "Добавить операцию";
            this.btnAddTransaction.UseVisualStyleBackColor = false;
            this.btnAddTransaction.Click += new System.EventHandler(this.btnAddTransaction_Click);
            // 
            // cmbCategory
            // 
            this.tableLayoutPanelTransaction.SetColumnSpan(this.cmbCategory, 2);
            this.cmbCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(3, 188);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(504, 23);
            this.cmbCategory.TabIndex = 4;
            // 
            // lblBalance
            // 
            this.lblBalance.AutoSize = true;
            this.lblBalance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            this.lblBalance.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBalance.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblBalance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.lblBalance.Location = new System.Drawing.Point(0, 0);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Padding = new System.Windows.Forms.Padding(15, 10, 0, 10);
            this.lblBalance.Size = new System.Drawing.Size(153, 45);
            this.lblBalance.TabIndex = 1;
            this.lblBalance.Text = "Сумма: 0.00 ₽";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 630);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1200, 22);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(160, 17);
            this.toolStripStatusLabel1.Text = "Менеджер автомастерской ";
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1200, 652);
            this.Controls.Add(this.splitContainerMain);
            this.Controls.Add(this.lblBalance);
            this.Controls.Add(this.statusStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Менеджер автомастерской";
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.groupBoxBudget.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBudgetStatus)).EndInit();
            this.groupBoxTransactions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.groupBoxBudgetManagement.ResumeLayout(false);
            this.tableLayoutPanelBudget.ResumeLayout(false);
            this.tableLayoutPanelBudget.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBudgetAmount)).EndInit();
            this.groupBoxTransactionFilter.ResumeLayout(false);
            this.tableLayoutPanelFilter.ResumeLayout(false);
            this.tableLayoutPanelFilter.PerformLayout();
            this.groupBoxAddTransaction.ResumeLayout(false);
            this.tableLayoutPanelTransaction.ResumeLayout(false);
            this.tableLayoutPanelTransaction.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.GroupBox groupBoxBudget;
        private System.Windows.Forms.DataGridView dgvBudgetStatus;
        private System.Windows.Forms.GroupBox groupBoxTransactions;
        private System.Windows.Forms.DataGridView dgvTransactions;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.GroupBox groupBoxBudgetManagement;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelBudget;
        private System.Windows.Forms.Label lblBudgetCategory;
        private System.Windows.Forms.NumericUpDown numBudgetAmount;
        private System.Windows.Forms.Button btnSetBudget;
        private System.Windows.Forms.Label lblBudgetAmount;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.GroupBox groupBoxTransactionFilter;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelFilter;
        private System.Windows.Forms.Button btnFilterByCategory;
        private System.Windows.Forms.Label lblFilterCategory;
        private System.Windows.Forms.ComboBox cmbFilterCategory;
        private System.Windows.Forms.GroupBox groupBoxAddTransaction;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelTransaction;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.NumericUpDown numAmount;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.CheckBox chkIsIncome;
        private System.Windows.Forms.Button btnAddTransaction;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
    }
}