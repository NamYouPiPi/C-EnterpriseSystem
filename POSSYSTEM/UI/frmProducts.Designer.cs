namespace POSSYSTEM.Presentation
{
    partial class frmProducts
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
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label12 = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.txtc_name = new System.Windows.Forms.TextBox();
            this.txtId = new System.Windows.Forms.TextBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.txtInsert = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dvgCategory = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbmIsactive = new System.Windows.Forms.ComboBox();
            this.cmbfilterByCategory = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnProSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.txtSalePrie = new System.Windows.Forms.TextBox();
            this.txtSalePrice = new System.Windows.Forms.TextBox();
            this.txtPunit = new System.Windows.Forms.TextBox();
            this.txtPName = new System.Windows.Forms.TextBox();
            this.txtPId = new System.Windows.Forms.TextBox();
            this.btnPBrowse = new System.Windows.Forms.Button();
            this.ProImage = new System.Windows.Forms.PictureBox();
            this.btnReorderLevel = new System.Windows.Forms.Button();
            this.btnGetLowStock = new System.Windows.Forms.Button();
            this.btnDel = new System.Windows.Forms.Button();
            this.btneditp = new System.Windows.Forms.Button();
            this.btnpAdd = new System.Windows.Forms.Button();
            this.cmbCate = new System.Windows.Forms.ComboBox();
            this.dtpro = new System.Windows.Forms.DateTimePicker();
            this.label10 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dvgProducts = new System.Windows.Forms.DataGridView();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgCategory)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ProImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvgProducts)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // tabPage1
            // 
            this.tabPage1.AllowDrop = true;
            this.tabPage1.Controls.Add(this.label12);
            this.tabPage1.Controls.Add(this.btnSearch);
            this.tabPage1.Controls.Add(this.textBox1);
            this.tabPage1.Controls.Add(this.txtc_name);
            this.tabPage1.Controls.Add(this.txtId);
            this.tabPage1.Controls.Add(this.btnUpdate);
            this.tabPage1.Controls.Add(this.btnDelete);
            this.tabPage1.Controls.Add(this.txtInsert);
            this.tabPage1.Controls.Add(this.label9);
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.dvgCategory);
            this.tabPage1.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage1.Location = new System.Drawing.Point(4, 31);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(975, 899);
            this.tabPage1.TabIndex = 2;
            this.tabPage1.Text = "Categories";
            this.tabPage1.UseVisualStyleBackColor = true;
            this.tabPage1.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(13, 198);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(58, 19);
            this.label12.TabIndex = 12;
            this.label12.Text = "Name :";
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(233, 248);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(122, 30);
            this.btnSearch.TabIndex = 11;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(35, 248);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(172, 30);
            this.textBox1.TabIndex = 10;
            // 
            // txtc_name
            // 
            this.txtc_name.Location = new System.Drawing.Point(94, 194);
            this.txtc_name.Margin = new System.Windows.Forms.Padding(4);
            this.txtc_name.Multiline = true;
            this.txtc_name.Name = "txtc_name";
            this.txtc_name.Size = new System.Drawing.Size(183, 35);
            this.txtc_name.TabIndex = 6;
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(94, 146);
            this.txtId.Margin = new System.Windows.Forms.Padding(4);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.Size = new System.Drawing.Size(183, 27);
            this.txtId.TabIndex = 4;
            // 
            // btnUpdate
            // 
            this.btnUpdate.AutoEllipsis = true;
            this.btnUpdate.BackColor = System.Drawing.Color.Thistle;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Location = new System.Drawing.Point(257, 299);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(84, 39);
            this.btnUpdate.TabIndex = 9;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.AutoEllipsis = true;
            this.btnDelete.BackColor = System.Drawing.Color.Thistle;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(148, 299);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(82, 39);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // txtInsert
            // 
            this.txtInsert.AutoEllipsis = true;
            this.txtInsert.BackColor = System.Drawing.Color.Thistle;
            this.txtInsert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.txtInsert.Location = new System.Drawing.Point(28, 299);
            this.txtInsert.Margin = new System.Windows.Forms.Padding(4);
            this.txtInsert.Name = "txtInsert";
            this.txtInsert.Size = new System.Drawing.Size(93, 39);
            this.txtInsert.TabIndex = 7;
            this.txtInsert.Text = "Add New ";
            this.txtInsert.UseVisualStyleBackColor = false;
            this.txtInsert.Click += new System.EventHandler(this.txtInsert_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(11, 150);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(35, 19);
            this.label9.TabIndex = 3;
            this.label9.Text = "Id : ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Brown;
            this.label7.Location = new System.Drawing.Point(157, 26);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(226, 26);
            this.label7.TabIndex = 2;
            this.label7.Text = "Management Category ";
            // 
            // dvgCategory
            // 
            this.dvgCategory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgCategory.Location = new System.Drawing.Point(15, 365);
            this.dvgCategory.Margin = new System.Windows.Forms.Padding(4);
            this.dvgCategory.Name = "dvgCategory";
            this.dvgCategory.RowHeadersWidth = 51;
            this.dvgCategory.RowTemplate.Height = 24;
            this.dvgCategory.Size = new System.Drawing.Size(326, 263);
            this.dvgCategory.TabIndex = 0;
            this.dvgCategory.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dvgCategory_CellClick);
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.tabPage2.Controls.Add(this.panel1);
            this.tabPage2.Controls.Add(this.label11);
            this.tabPage2.Controls.Add(this.label8);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.cbmIsactive);
            this.tabPage2.Controls.Add(this.cmbfilterByCategory);
            this.tabPage2.Controls.Add(this.btnRefresh);
            this.tabPage2.Controls.Add(this.btnProSearch);
            this.tabPage2.Controls.Add(this.txtSearch);
            this.tabPage2.Controls.Add(this.txtSalePrie);
            this.tabPage2.Controls.Add(this.txtSalePrice);
            this.tabPage2.Controls.Add(this.txtPunit);
            this.tabPage2.Controls.Add(this.txtPName);
            this.tabPage2.Controls.Add(this.txtPId);
            this.tabPage2.Controls.Add(this.btnPBrowse);
            this.tabPage2.Controls.Add(this.ProImage);
            this.tabPage2.Controls.Add(this.btnReorderLevel);
            this.tabPage2.Controls.Add(this.btnGetLowStock);
            this.tabPage2.Controls.Add(this.btnDel);
            this.tabPage2.Controls.Add(this.btneditp);
            this.tabPage2.Controls.Add(this.btnpAdd);
            this.tabPage2.Controls.Add(this.cmbCate);
            this.tabPage2.Controls.Add(this.dtpro);
            this.tabPage2.Controls.Add(this.label10);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.label2);
            this.tabPage2.Controls.Add(this.dvgProducts);
            this.tabPage2.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.tabPage2.Location = new System.Drawing.Point(4, 31);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage2.Size = new System.Drawing.Size(975, 899);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Products";
            this.tabPage2.Click += new System.EventHandler(this.tabPage2_Click);
            this.tabPage2.DragDrop += new System.Windows.Forms.DragEventHandler(this.tabPage2_DragDrop);
            this.tabPage2.DragEnter += new System.Windows.Forms.DragEventHandler(this.tabPage2_DragDrop);
            this.tabPage2.DragOver += new System.Windows.Forms.DragEventHandler(this.tabPage2_DragDrop);
            this.tabPage2.Validated += new System.EventHandler(this.tabPage2_Validated);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Thistle;
            this.panel1.Controls.Add(this.label5);
            this.panel1.Location = new System.Drawing.Point(-4, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(981, 65);
            this.panel1.TabIndex = 37;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(365, 17);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(281, 34);
            this.label5.TabIndex = 33;
            this.label5.Text = "Management Products";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(621, 279);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(54, 22);
            this.label11.TabIndex = 36;
            this.label11.Text = "status";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(587, 226);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(88, 22);
            this.label8.TabIndex = 35;
            this.label8.Text = "CostPrice";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(246, 279);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(49, 22);
            this.label6.TabIndex = 34;
            this.label6.Text = "date:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(230, 226);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 22);
            this.label1.TabIndex = 33;
            this.label1.Text = "Category";
            // 
            // cbmIsactive
            // 
            this.cbmIsactive.FormattingEnabled = true;
            this.cbmIsactive.Location = new System.Drawing.Point(693, 274);
            this.cbmIsactive.Margin = new System.Windows.Forms.Padding(4);
            this.cbmIsactive.Name = "cbmIsactive";
            this.cbmIsactive.Size = new System.Drawing.Size(260, 30);
            this.cbmIsactive.TabIndex = 31;
            // 
            // cmbfilterByCategory
            // 
            this.cmbfilterByCategory.FormattingEnabled = true;
            this.cmbfilterByCategory.Location = new System.Drawing.Point(693, 330);
            this.cmbfilterByCategory.Margin = new System.Windows.Forms.Padding(4);
            this.cmbfilterByCategory.Name = "cmbfilterByCategory";
            this.cmbfilterByCategory.Size = new System.Drawing.Size(260, 30);
            this.cmbfilterByCategory.TabIndex = 28;
            this.cmbfilterByCategory.SelectedIndexChanged += new System.EventHandler(this.cmbfilterByCategory_SelectedIndexChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.Tan;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(731, 373);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(124, 45);
            this.btnRefresh.TabIndex = 27;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnProSearch
            // 
            this.btnProSearch.Location = new System.Drawing.Point(234, 330);
            this.btnProSearch.Margin = new System.Windows.Forms.Padding(4);
            this.btnProSearch.Name = "btnProSearch";
            this.btnProSearch.Size = new System.Drawing.Size(108, 35);
            this.btnProSearch.TabIndex = 26;
            this.btnProSearch.Text = "Search";
            this.btnProSearch.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(26, 339);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.Multiline = true;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(197, 26);
            this.txtSearch.TabIndex = 25;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // txtSalePrie
            // 
            this.txtSalePrie.Location = new System.Drawing.Point(693, 165);
            this.txtSalePrie.Margin = new System.Windows.Forms.Padding(4);
            this.txtSalePrie.Multiline = true;
            this.txtSalePrie.Name = "txtSalePrie";
            this.txtSalePrie.Size = new System.Drawing.Size(260, 30);
            this.txtSalePrie.TabIndex = 5;
            // 
            // txtSalePrice
            // 
            this.txtSalePrice.Location = new System.Drawing.Point(693, 212);
            this.txtSalePrice.Margin = new System.Windows.Forms.Padding(4);
            this.txtSalePrice.Multiline = true;
            this.txtSalePrice.Name = "txtSalePrice";
            this.txtSalePrice.Size = new System.Drawing.Size(260, 36);
            this.txtSalePrice.TabIndex = 3;
            // 
            // txtPunit
            // 
            this.txtPunit.AllowDrop = true;
            this.txtPunit.Location = new System.Drawing.Point(693, 115);
            this.txtPunit.Margin = new System.Windows.Forms.Padding(4);
            this.txtPunit.Name = "txtPunit";
            this.txtPunit.Size = new System.Drawing.Size(260, 30);
            this.txtPunit.TabIndex = 2;
            // 
            // txtPName
            // 
            this.txtPName.Location = new System.Drawing.Point(325, 165);
            this.txtPName.Margin = new System.Windows.Forms.Padding(4);
            this.txtPName.Name = "txtPName";
            this.txtPName.Size = new System.Drawing.Size(246, 30);
            this.txtPName.TabIndex = 1;
            // 
            // txtPId
            // 
            this.txtPId.Location = new System.Drawing.Point(325, 115);
            this.txtPId.Margin = new System.Windows.Forms.Padding(4);
            this.txtPId.Name = "txtPId";
            this.txtPId.ReadOnly = true;
            this.txtPId.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.txtPId.Size = new System.Drawing.Size(246, 30);
            this.txtPId.TabIndex = 3;
            // 
            // btnPBrowse
            // 
            this.btnPBrowse.BackColor = System.Drawing.Color.White;
            this.btnPBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPBrowse.ForeColor = System.Drawing.Color.Coral;
            this.btnPBrowse.Location = new System.Drawing.Point(47, 294);
            this.btnPBrowse.Margin = new System.Windows.Forms.Padding(4);
            this.btnPBrowse.Name = "btnPBrowse";
            this.btnPBrowse.Size = new System.Drawing.Size(144, 37);
            this.btnPBrowse.TabIndex = 8;
            this.btnPBrowse.Text = "Browse";
            this.btnPBrowse.UseVisualStyleBackColor = false;
            this.btnPBrowse.Click += new System.EventHandler(this.btnPBrowse_Click);
            // 
            // ProImage
            // 
            this.ProImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ProImage.Location = new System.Drawing.Point(47, 115);
            this.ProImage.Margin = new System.Windows.Forms.Padding(4);
            this.ProImage.Name = "ProImage";
            this.ProImage.Size = new System.Drawing.Size(162, 155);
            this.ProImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ProImage.TabIndex = 22;
            this.ProImage.TabStop = false;
            // 
            // btnReorderLevel
            // 
            this.btnReorderLevel.BackColor = System.Drawing.Color.Tomato;
            this.btnReorderLevel.FlatAppearance.BorderSize = 0;
            this.btnReorderLevel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReorderLevel.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReorderLevel.Location = new System.Drawing.Point(564, 373);
            this.btnReorderLevel.Margin = new System.Windows.Forms.Padding(4);
            this.btnReorderLevel.Name = "btnReorderLevel";
            this.btnReorderLevel.Size = new System.Drawing.Size(141, 45);
            this.btnReorderLevel.TabIndex = 13;
            this.btnReorderLevel.Text = "Reorder Level";
            this.btnReorderLevel.UseVisualStyleBackColor = false;
            this.btnReorderLevel.Click += new System.EventHandler(this.btnReorderLevel_Click);
            // 
            // btnGetLowStock
            // 
            this.btnGetLowStock.BackColor = System.Drawing.Color.Wheat;
            this.btnGetLowStock.FlatAppearance.BorderSize = 0;
            this.btnGetLowStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetLowStock.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetLowStock.Location = new System.Drawing.Point(414, 373);
            this.btnGetLowStock.Margin = new System.Windows.Forms.Padding(4);
            this.btnGetLowStock.Name = "btnGetLowStock";
            this.btnGetLowStock.Size = new System.Drawing.Size(130, 45);
            this.btnGetLowStock.TabIndex = 12;
            this.btnGetLowStock.Text = "LowStock";
            this.btnGetLowStock.UseVisualStyleBackColor = false;
            this.btnGetLowStock.Click += new System.EventHandler(this.btnGetLowStock_Click);
            // 
            // btnDel
            // 
            this.btnDel.BackColor = System.Drawing.Color.Coral;
            this.btnDel.FlatAppearance.BorderSize = 0;
            this.btnDel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDel.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDel.Location = new System.Drawing.Point(273, 373);
            this.btnDel.Margin = new System.Windows.Forms.Padding(4);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(116, 45);
            this.btnDel.TabIndex = 11;
            this.btnDel.Text = "Delete";
            this.btnDel.UseVisualStyleBackColor = false;
            this.btnDel.Click += new System.EventHandler(this.btnDel_Click);
            // 
            // btneditp
            // 
            this.btneditp.BackColor = System.Drawing.Color.Wheat;
            this.btneditp.FlatAppearance.BorderSize = 0;
            this.btneditp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btneditp.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btneditp.Location = new System.Drawing.Point(155, 373);
            this.btneditp.Margin = new System.Windows.Forms.Padding(4);
            this.btneditp.Name = "btneditp";
            this.btneditp.Size = new System.Drawing.Size(97, 45);
            this.btneditp.TabIndex = 10;
            this.btneditp.Text = "Update";
            this.btneditp.UseVisualStyleBackColor = false;
            this.btneditp.Click += new System.EventHandler(this.btneditp_Click);
            // 
            // btnpAdd
            // 
            this.btnpAdd.BackColor = System.Drawing.Color.MediumTurquoise;
            this.btnpAdd.FlatAppearance.BorderSize = 0;
            this.btnpAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnpAdd.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnpAdd.ForeColor = System.Drawing.Color.Black;
            this.btnpAdd.Location = new System.Drawing.Point(26, 373);
            this.btnpAdd.Margin = new System.Windows.Forms.Padding(4);
            this.btnpAdd.Name = "btnpAdd";
            this.btnpAdd.Size = new System.Drawing.Size(99, 45);
            this.btnpAdd.TabIndex = 9;
            this.btnpAdd.Text = "Add New";
            this.btnpAdd.UseVisualStyleBackColor = false;
            this.btnpAdd.Click += new System.EventHandler(this.btnpAdd_Click);
            // 
            // cmbCate
            // 
            this.cmbCate.FormattingEnabled = true;
            this.cmbCate.Location = new System.Drawing.Point(325, 218);
            this.cmbCate.Margin = new System.Windows.Forms.Padding(4);
            this.cmbCate.Name = "cmbCate";
            this.cmbCate.Size = new System.Drawing.Size(246, 30);
            this.cmbCate.TabIndex = 4;
            this.cmbCate.SelectedIndexChanged += new System.EventHandler(this.cmbCate_SelectedIndexChanged);
            // 
            // dtpro
            // 
            this.dtpro.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpro.Location = new System.Drawing.Point(325, 271);
            this.dtpro.Margin = new System.Windows.Forms.Padding(4);
            this.dtpro.Name = "dtpro";
            this.dtpro.Size = new System.Drawing.Size(246, 30);
            this.dtpro.TabIndex = 7;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(577, 173);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(98, 22);
            this.label10.TabIndex = 8;
            this.label10.Text = "SalePrice :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(621, 123);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 22);
            this.label4.TabIndex = 8;
            this.label4.Text = "Unit :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(245, 123);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 22);
            this.label3.TabIndex = 6;
            this.label3.Text = "Id :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(228, 173);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 22);
            this.label2.TabIndex = 5;
            this.label2.Text = "Name :";
            // 
            // dvgProducts
            // 
            this.dvgProducts.AllowDrop = true;
            this.dvgProducts.BackgroundColor = System.Drawing.Color.Cornsilk;
            this.dvgProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgProducts.Location = new System.Drawing.Point(-13, 426);
            this.dvgProducts.Margin = new System.Windows.Forms.Padding(4);
            this.dvgProducts.Name = "dvgProducts";
            this.dvgProducts.RowHeadersWidth = 51;
            this.dvgProducts.RowTemplate.Height = 24;
            this.dvgProducts.Size = new System.Drawing.Size(988, 246);
            this.dvgProducts.TabIndex = 0;
            this.dvgProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dvgProducts_CellClick);
            this.dvgProducts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dvgProducts_CellContentClick);
            // 
            // tabControl1
            // 
            this.tabControl1.AllowDrop = true;
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.tabControl1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(2, 1);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(983, 934);
            this.tabControl1.TabIndex = 0;
            // 
            // frmProducts
            // 
            this.AccessibleRole = System.Windows.Forms.AccessibleRole.Alert;
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(981, 704);
            this.ControlBox = false;
            this.Controls.Add(this.tabControl1);
            this.Cursor = System.Windows.Forms.Cursors.SizeNWSE;
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.ImeMode = System.Windows.Forms.ImeMode.Off;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "frmProducts";
            this.Text = "frmProducts";
            this.Load += new System.EventHandler(this.frmProducts_Load);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgCategory)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ProImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvgProducts)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox txtc_name;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button txtInsert;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dvgCategory;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.ComboBox cbmIsactive;
        private System.Windows.Forms.ComboBox cmbfilterByCategory;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnProSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.TextBox txtSalePrie;
        private System.Windows.Forms.TextBox txtSalePrice;
        private System.Windows.Forms.TextBox txtPunit;
        private System.Windows.Forms.TextBox txtPName;
        private System.Windows.Forms.TextBox txtPId;
        private System.Windows.Forms.Button btnPBrowse;
        private System.Windows.Forms.PictureBox ProImage;
        private System.Windows.Forms.Button btnReorderLevel;
        private System.Windows.Forms.Button btnGetLowStock;
        private System.Windows.Forms.Button btnDel;
        private System.Windows.Forms.Button btneditp;
        private System.Windows.Forms.Button btnpAdd;
        private System.Windows.Forms.ComboBox cmbCate;
        private System.Windows.Forms.DateTimePicker dtpro;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dvgProducts;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label12;
    }
}