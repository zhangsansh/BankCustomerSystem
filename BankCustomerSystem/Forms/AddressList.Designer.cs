namespace BankCustomerSystem.Forms
{
    partial class AddressList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddressList));
            this.btnLast = new System.Windows.Forms.Button();
            this.btnClearEnd = new System.Windows.Forms.Button();
            this.btnClearStart = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.cbbStatus = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpCreateTimeEnd = new System.Windows.Forms.DateTimePicker();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnPrev = new System.Windows.Forms.Button();
            this.btnFirst = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dtpCreateTimeStart = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.txtProvinceName = new System.Windows.Forms.TextBox();
            this.lblPageAndTotalPage = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPage = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cbbPageSize = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnGo = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnDeleteMore = new System.Windows.Forms.Button();
            this.txtDetailAddress = new System.Windows.Forms.TextBox();
            this.txtArea = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnExport = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnLast
            // 
            this.btnLast.Image = global::BankCustomerSystem.Properties.Resources.arrow_double_right;
            this.btnLast.Location = new System.Drawing.Point(390, 11);
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(100, 40);
            this.btnLast.TabIndex = 5;
            this.btnLast.Text = "尾页";
            this.btnLast.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLast.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLast.UseVisualStyleBackColor = true;
            this.btnLast.Click += new System.EventHandler(this.btnLast_Click);
            // 
            // btnClearEnd
            // 
            this.btnClearEnd.Image = ((System.Drawing.Image)(resources.GetObject("btnClearEnd.Image")));
            this.btnClearEnd.Location = new System.Drawing.Point(530, 60);
            this.btnClearEnd.Name = "btnClearEnd";
            this.btnClearEnd.Size = new System.Drawing.Size(45, 40);
            this.btnClearEnd.TabIndex = 13;
            this.btnClearEnd.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClearEnd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClearEnd.UseVisualStyleBackColor = true;
            this.btnClearEnd.Click += new System.EventHandler(this.btnClearEnd_Click);
            // 
            // btnClearStart
            // 
            this.btnClearStart.Image = ((System.Drawing.Image)(resources.GetObject("btnClearStart.Image")));
            this.btnClearStart.Location = new System.Drawing.Point(278, 60);
            this.btnClearStart.Name = "btnClearStart";
            this.btnClearStart.Size = new System.Drawing.Size(45, 40);
            this.btnClearStart.TabIndex = 10;
            this.btnClearStart.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClearStart.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClearStart.UseVisualStyleBackColor = true;
            this.btnClearStart.Click += new System.EventHandler(this.btnClearStart_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Image = global::BankCustomerSystem.Properties.Resources.add_circle;
            this.btnAdd.Location = new System.Drawing.Point(964, 60);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 40);
            this.btnAdd.TabIndex = 17;
            this.btnAdd.Text = "添加";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Image = global::BankCustomerSystem.Properties.Resources.search;
            this.btnSearch.Location = new System.Drawing.Point(858, 60);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 40);
            this.btnSearch.TabIndex = 16;
            this.btnSearch.Text = "查询";
            this.btnSearch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // cbbStatus
            // 
            this.cbbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbStatus.FormattingEnabled = true;
            this.cbbStatus.Location = new System.Drawing.Point(649, 67);
            this.cbbStatus.Name = "cbbStatus";
            this.cbbStatus.Size = new System.Drawing.Size(140, 26);
            this.cbbStatus.TabIndex = 15;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(581, 71);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 18);
            this.label5.TabIndex = 14;
            this.label5.Text = "状态：";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(329, 71);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(26, 18);
            this.label4.TabIndex = 11;
            this.label4.Text = "至";
            // 
            // dtpCreateTimeEnd
            // 
            this.dtpCreateTimeEnd.CustomFormat = " ";
            this.dtpCreateTimeEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCreateTimeEnd.Location = new System.Drawing.Point(361, 66);
            this.dtpCreateTimeEnd.Name = "dtpCreateTimeEnd";
            this.dtpCreateTimeEnd.Size = new System.Drawing.Size(140, 28);
            this.dtpCreateTimeEnd.TabIndex = 12;
            this.dtpCreateTimeEnd.ValueChanged += new System.EventHandler(this.dtpCreateTimeEnd_ValueChanged);
            // 
            // btnNext
            // 
            this.btnNext.Image = global::BankCustomerSystem.Properties.Resources.arrow_right;
            this.btnNext.Location = new System.Drawing.Point(284, 11);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(100, 40);
            this.btnNext.TabIndex = 4;
            this.btnNext.Text = "下一页";
            this.btnNext.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNext.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnPrev
            // 
            this.btnPrev.Image = global::BankCustomerSystem.Properties.Resources.arrow_left;
            this.btnPrev.Location = new System.Drawing.Point(109, 11);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(100, 40);
            this.btnPrev.TabIndex = 2;
            this.btnPrev.Text = "前一页";
            this.btnPrev.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPrev.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPrev.UseVisualStyleBackColor = true;
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
            // 
            // btnFirst
            // 
            this.btnFirst.Image = global::BankCustomerSystem.Properties.Resources.arrow_double_left;
            this.btnFirst.Location = new System.Drawing.Point(3, 11);
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(100, 40);
            this.btnFirst.TabIndex = 1;
            this.btnFirst.Text = "首页";
            this.btnFirst.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnFirst.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnFirst.UseVisualStyleBackColor = true;
            this.btnFirst.Click += new System.EventHandler(this.btnFirst_Click);
            // 
            // panel3
            // 
            this.panel3.Location = new System.Drawing.Point(0, 337);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1516, 180);
            this.panel3.TabIndex = 1;
            // 
            // dtpCreateTimeStart
            // 
            this.dtpCreateTimeStart.CustomFormat = " ";
            this.dtpCreateTimeStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCreateTimeStart.Location = new System.Drawing.Point(109, 66);
            this.dtpCreateTimeStart.Name = "dtpCreateTimeStart";
            this.dtpCreateTimeStart.Size = new System.Drawing.Size(140, 28);
            this.dtpCreateTimeStart.TabIndex = 9;
            this.dtpCreateTimeStart.ValueChanged += new System.EventHandler(this.dtpCreateTimeStart_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(5, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 18);
            this.label3.TabIndex = 8;
            this.label3.Text = "创建时间：";
            // 
            // txtCity
            // 
            this.txtCity.Location = new System.Drawing.Point(361, 20);
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(140, 28);
            this.txtCity.TabIndex = 3;
            // 
            // txtProvinceName
            // 
            this.txtProvinceName.Location = new System.Drawing.Point(109, 20);
            this.txtProvinceName.Name = "txtProvinceName";
            this.txtProvinceName.Size = new System.Drawing.Size(140, 28);
            this.txtProvinceName.TabIndex = 1;
            // 
            // lblPageAndTotalPage
            // 
            this.lblPageAndTotalPage.AutoSize = true;
            this.lblPageAndTotalPage.Location = new System.Drawing.Point(227, 22);
            this.lblPageAndTotalPage.Name = "lblPageAndTotalPage";
            this.lblPageAndTotalPage.Size = new System.Drawing.Size(35, 18);
            this.lblPageAndTotalPage.TabIndex = 3;
            this.lblPageAndTotalPage.Text = "0/0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(294, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "城市：";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 30;
            this.dataGridView1.Size = new System.Drawing.Size(1684, 436);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
            this.dataGridView1.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DataGridView1_CellMouseClick);
            this.dataGridView1.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.DataGridView1_CellPainting);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(5, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "所属省份：";
            // 
            // txtPage
            // 
            this.txtPage.Location = new System.Drawing.Point(867, 17);
            this.txtPage.Name = "txtPage";
            this.txtPage.Size = new System.Drawing.Size(97, 28);
            this.txtPage.TabIndex = 9;
            this.txtPage.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPage_KeyPress);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(763, 22);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(98, 18);
            this.label9.TabIndex = 8;
            this.label9.Text = "当前页码：";
            // 
            // cbbPageSize
            // 
            this.cbbPageSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbPageSize.FormattingEnabled = true;
            this.cbbPageSize.Location = new System.Drawing.Point(636, 18);
            this.cbbPageSize.Name = "cbbPageSize";
            this.cbbPageSize.Size = new System.Drawing.Size(121, 26);
            this.cbbPageSize.TabIndex = 7;
            this.cbbPageSize.SelectedIndexChanged += new System.EventHandler(this.cbbPageSize_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(496, 22);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(134, 18);
            this.label8.TabIndex = 6;
            this.label8.Text = "每页显示条数：";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.dataGridView1);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(0, 118);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1684, 436);
            this.panel4.TabIndex = 4;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.txtPage);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.cbbPageSize);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.btnGo);
            this.panel2.Controls.Add(this.btnLast);
            this.panel2.Controls.Add(this.lblPageAndTotalPage);
            this.panel2.Controls.Add(this.btnNext);
            this.panel2.Controls.Add(this.btnPrev);
            this.panel2.Controls.Add(this.btnFirst);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 554);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1684, 60);
            this.panel2.TabIndex = 3;
            // 
            // btnGo
            // 
            this.btnGo.Image = global::BankCustomerSystem.Properties.Resources.refresh;
            this.btnGo.Location = new System.Drawing.Point(970, 11);
            this.btnGo.Name = "btnGo";
            this.btnGo.Size = new System.Drawing.Size(100, 40);
            this.btnGo.TabIndex = 10;
            this.btnGo.Text = "跳转";
            this.btnGo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnGo.UseVisualStyleBackColor = true;
            this.btnGo.Click += new System.EventHandler(this.btnGo_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnExport);
            this.panel1.Controls.Add(this.btnClearEnd);
            this.panel1.Controls.Add(this.btnClearStart);
            this.panel1.Controls.Add(this.btnDeleteMore);
            this.panel1.Controls.Add(this.btnAdd);
            this.panel1.Controls.Add(this.btnSearch);
            this.panel1.Controls.Add(this.cbbStatus);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.dtpCreateTimeEnd);
            this.panel1.Controls.Add(this.dtpCreateTimeStart);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtDetailAddress);
            this.panel1.Controls.Add(this.txtArea);
            this.panel1.Controls.Add(this.txtCity);
            this.panel1.Controls.Add(this.txtProvinceName);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1684, 118);
            this.panel1.TabIndex = 0;
            // 
            // btnDeleteMore
            // 
            this.btnDeleteMore.Image = global::BankCustomerSystem.Properties.Resources.ashbin;
            this.btnDeleteMore.Location = new System.Drawing.Point(1070, 60);
            this.btnDeleteMore.Name = "btnDeleteMore";
            this.btnDeleteMore.Size = new System.Drawing.Size(120, 40);
            this.btnDeleteMore.TabIndex = 17;
            this.btnDeleteMore.Text = "批量删除";
            this.btnDeleteMore.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnDeleteMore.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDeleteMore.UseVisualStyleBackColor = true;
            this.btnDeleteMore.Click += new System.EventHandler(this.btnDeleteMore_Click);
            // 
            // txtDetailAddress
            // 
            this.txtDetailAddress.Location = new System.Drawing.Point(923, 20);
            this.txtDetailAddress.Name = "txtDetailAddress";
            this.txtDetailAddress.Size = new System.Drawing.Size(373, 28);
            this.txtDetailAddress.TabIndex = 7;
            // 
            // txtArea
            // 
            this.txtArea.Location = new System.Drawing.Point(649, 20);
            this.txtArea.Name = "txtArea";
            this.txtArea.Size = new System.Drawing.Size(140, 28);
            this.txtArea.TabIndex = 5;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(855, 25);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(62, 18);
            this.label7.TabIndex = 6;
            this.label7.Text = "街道：";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(581, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 18);
            this.label6.TabIndex = 4;
            this.label6.Text = "区域：";
            // 
            // btnExport
            // 
            this.btnExport.Image = global::BankCustomerSystem.Properties.Resources.bottom;
            this.btnExport.Location = new System.Drawing.Point(1196, 60);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(100, 40);
            this.btnExport.TabIndex = 20;
            this.btnExport.Text = "导出";
            this.btnExport.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // AddressList
            // 
            this.AcceptButton = this.btnSearch;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1684, 614);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AddressList";
            this.Text = "地址列表";
            this.Load += new System.EventHandler(this.AddressList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnLast;
        private System.Windows.Forms.Button btnClearEnd;
        private System.Windows.Forms.Button btnClearStart;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.ComboBox cbbStatus;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpCreateTimeEnd;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnFirst;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DateTimePicker dtpCreateTimeStart;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.TextBox txtProvinceName;
        private System.Windows.Forms.Label lblPageAndTotalPage;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPage;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbbPageSize;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnGo;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtArea;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtDetailAddress;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnDeleteMore;
        private System.Windows.Forms.Button btnExport;
    }
}