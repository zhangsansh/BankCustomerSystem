namespace BankCustomerSystem
{
    partial class MainFrm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainFrm));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.系统管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.用户列表ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.用户添加ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.注销ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.退出系统ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.地址管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.地址列表ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.地址添加ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.客户管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.客户列表ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.客户添加ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbUserList = new System.Windows.Forms.ToolStripButton();
            this.tsbUserAdd = new System.Windows.Forms.ToolStripButton();
            this.tsbLogout = new System.Windows.Forms.ToolStripButton();
            this.tsbSystemExit = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbAddressList = new System.Windows.Forms.ToolStripButton();
            this.tsbAddressAdd = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbCustomerList = new System.Windows.Forms.ToolStripButton();
            this.tsbCustomerAdd = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tsslCurrentAccount = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.tsslCopyright = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.tsslCurrentTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerCurrentTime = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.系统管理ToolStripMenuItem,
            this.地址管理ToolStripMenuItem,
            this.客户管理ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1373, 36);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // 系统管理ToolStripMenuItem
            // 
            this.系统管理ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.用户列表ToolStripMenuItem,
            this.用户添加ToolStripMenuItem,
            this.toolStripSeparator1,
            this.注销ToolStripMenuItem,
            this.退出系统ToolStripMenuItem});
            this.系统管理ToolStripMenuItem.Name = "系统管理ToolStripMenuItem";
            this.系统管理ToolStripMenuItem.Size = new System.Drawing.Size(120, 32);
            this.系统管理ToolStripMenuItem.Text = "系统管理(&S)";
            // 
            // 用户列表ToolStripMenuItem
            // 
            this.用户列表ToolStripMenuItem.Image = global::BankCustomerSystem.Properties.Resources.file;
            this.用户列表ToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.用户列表ToolStripMenuItem.Name = "用户列表ToolStripMenuItem";
            this.用户列表ToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.U)));
            this.用户列表ToolStripMenuItem.Size = new System.Drawing.Size(301, 34);
            this.用户列表ToolStripMenuItem.Text = "用户列表";
            this.用户列表ToolStripMenuItem.Click += new System.EventHandler(this.用户列表ToolStripMenuItem_Click);
            // 
            // 用户添加ToolStripMenuItem
            // 
            this.用户添加ToolStripMenuItem.Image = global::BankCustomerSystem.Properties.Resources.file_add;
            this.用户添加ToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.用户添加ToolStripMenuItem.Name = "用户添加ToolStripMenuItem";
            this.用户添加ToolStripMenuItem.Size = new System.Drawing.Size(301, 34);
            this.用户添加ToolStripMenuItem.Text = "用户添加";
            this.用户添加ToolStripMenuItem.Click += new System.EventHandler(this.用户添加ToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(298, 6);
            // 
            // 注销ToolStripMenuItem
            // 
            this.注销ToolStripMenuItem.Image = global::BankCustomerSystem.Properties.Resources._lock;
            this.注销ToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.注销ToolStripMenuItem.Name = "注销ToolStripMenuItem";
            this.注销ToolStripMenuItem.Size = new System.Drawing.Size(301, 34);
            this.注销ToolStripMenuItem.Text = "注销";
            this.注销ToolStripMenuItem.Click += new System.EventHandler(this.注销ToolStripMenuItem_Click);
            // 
            // 退出系统ToolStripMenuItem
            // 
            this.退出系统ToolStripMenuItem.Image = global::BankCustomerSystem.Properties.Resources.import;
            this.退出系统ToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.退出系统ToolStripMenuItem.Name = "退出系统ToolStripMenuItem";
            this.退出系统ToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.E)));
            this.退出系统ToolStripMenuItem.Size = new System.Drawing.Size(301, 34);
            this.退出系统ToolStripMenuItem.Text = "退出系统";
            this.退出系统ToolStripMenuItem.Click += new System.EventHandler(this.退出系统ToolStripMenuItem_Click);
            // 
            // 地址管理ToolStripMenuItem
            // 
            this.地址管理ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.地址列表ToolStripMenuItem,
            this.地址添加ToolStripMenuItem});
            this.地址管理ToolStripMenuItem.Name = "地址管理ToolStripMenuItem";
            this.地址管理ToolStripMenuItem.Size = new System.Drawing.Size(123, 32);
            this.地址管理ToolStripMenuItem.Text = "地址管理(&A)";
            // 
            // 地址列表ToolStripMenuItem
            // 
            this.地址列表ToolStripMenuItem.Image = global::BankCustomerSystem.Properties.Resources.map;
            this.地址列表ToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.地址列表ToolStripMenuItem.Name = "地址列表ToolStripMenuItem";
            this.地址列表ToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.A)));
            this.地址列表ToolStripMenuItem.Size = new System.Drawing.Size(301, 34);
            this.地址列表ToolStripMenuItem.Text = "地址列表";
            this.地址列表ToolStripMenuItem.Click += new System.EventHandler(this.地址列表ToolStripMenuItem_Click);
            // 
            // 地址添加ToolStripMenuItem
            // 
            this.地址添加ToolStripMenuItem.Image = global::BankCustomerSystem.Properties.Resources.discount;
            this.地址添加ToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.地址添加ToolStripMenuItem.Name = "地址添加ToolStripMenuItem";
            this.地址添加ToolStripMenuItem.Size = new System.Drawing.Size(301, 34);
            this.地址添加ToolStripMenuItem.Text = "地址添加";
            this.地址添加ToolStripMenuItem.Click += new System.EventHandler(this.地址添加ToolStripMenuItem_Click);
            // 
            // 客户管理ToolStripMenuItem
            // 
            this.客户管理ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.客户列表ToolStripMenuItem,
            this.客户添加ToolStripMenuItem});
            this.客户管理ToolStripMenuItem.Name = "客户管理ToolStripMenuItem";
            this.客户管理ToolStripMenuItem.Size = new System.Drawing.Size(122, 32);
            this.客户管理ToolStripMenuItem.Text = "客户管理(&C)";
            // 
            // 客户列表ToolStripMenuItem
            // 
            this.客户列表ToolStripMenuItem.Image = global::BankCustomerSystem.Properties.Resources.file_common;
            this.客户列表ToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.客户列表ToolStripMenuItem.Name = "客户列表ToolStripMenuItem";
            this.客户列表ToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.C)));
            this.客户列表ToolStripMenuItem.Size = new System.Drawing.Size(300, 34);
            this.客户列表ToolStripMenuItem.Text = "客户列表";
            this.客户列表ToolStripMenuItem.Click += new System.EventHandler(this.客户列表ToolStripMenuItem_Click);
            // 
            // 客户添加ToolStripMenuItem
            // 
            this.客户添加ToolStripMenuItem.Image = global::BankCustomerSystem.Properties.Resources.complete;
            this.客户添加ToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.客户添加ToolStripMenuItem.Name = "客户添加ToolStripMenuItem";
            this.客户添加ToolStripMenuItem.Size = new System.Drawing.Size(300, 34);
            this.客户添加ToolStripMenuItem.Text = "客户添加";
            this.客户添加ToolStripMenuItem.Click += new System.EventHandler(this.客户添加ToolStripMenuItem_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbUserList,
            this.tsbUserAdd,
            this.tsbLogout,
            this.tsbSystemExit,
            this.toolStripSeparator2,
            this.tsbAddressList,
            this.tsbAddressAdd,
            this.toolStripSeparator3,
            this.tsbCustomerList,
            this.tsbCustomerAdd,
            this.toolStripSeparator4});
            this.toolStrip1.Location = new System.Drawing.Point(0, 36);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1373, 38);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbUserList
            // 
            this.tsbUserList.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbUserList.Image = global::BankCustomerSystem.Properties.Resources.file;
            this.tsbUserList.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbUserList.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbUserList.Name = "tsbUserList";
            this.tsbUserList.Size = new System.Drawing.Size(34, 33);
            this.tsbUserList.Text = "用户列表";
            this.tsbUserList.Click += new System.EventHandler(this.tsbUserList_Click);
            // 
            // tsbUserAdd
            // 
            this.tsbUserAdd.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbUserAdd.Image = global::BankCustomerSystem.Properties.Resources.file_add;
            this.tsbUserAdd.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbUserAdd.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbUserAdd.Name = "tsbUserAdd";
            this.tsbUserAdd.Size = new System.Drawing.Size(34, 33);
            this.tsbUserAdd.Text = "用户添加";
            this.tsbUserAdd.Click += new System.EventHandler(this.tsbUserAdd_Click);
            // 
            // tsbLogout
            // 
            this.tsbLogout.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbLogout.Image = global::BankCustomerSystem.Properties.Resources._lock;
            this.tsbLogout.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbLogout.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbLogout.Name = "tsbLogout";
            this.tsbLogout.Size = new System.Drawing.Size(34, 33);
            this.tsbLogout.Text = "注销";
            this.tsbLogout.Click += new System.EventHandler(this.tsbLogout_Click);
            // 
            // tsbSystemExit
            // 
            this.tsbSystemExit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbSystemExit.Image = global::BankCustomerSystem.Properties.Resources.import;
            this.tsbSystemExit.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbSystemExit.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbSystemExit.Name = "tsbSystemExit";
            this.tsbSystemExit.Size = new System.Drawing.Size(34, 33);
            this.tsbSystemExit.Text = "退出系统";
            this.tsbSystemExit.Click += new System.EventHandler(this.tsbSystemExit_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 38);
            // 
            // tsbAddressList
            // 
            this.tsbAddressList.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbAddressList.Image = global::BankCustomerSystem.Properties.Resources.map;
            this.tsbAddressList.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbAddressList.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbAddressList.Name = "tsbAddressList";
            this.tsbAddressList.Size = new System.Drawing.Size(34, 33);
            this.tsbAddressList.Text = "地址列表";
            this.tsbAddressList.Click += new System.EventHandler(this.tsbAddressList_Click);
            // 
            // tsbAddressAdd
            // 
            this.tsbAddressAdd.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbAddressAdd.Image = global::BankCustomerSystem.Properties.Resources.discount;
            this.tsbAddressAdd.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbAddressAdd.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbAddressAdd.Name = "tsbAddressAdd";
            this.tsbAddressAdd.Size = new System.Drawing.Size(34, 33);
            this.tsbAddressAdd.Text = "地址添加";
            this.tsbAddressAdd.Click += new System.EventHandler(this.tsbAddressAdd_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 38);
            // 
            // tsbCustomerList
            // 
            this.tsbCustomerList.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbCustomerList.Image = global::BankCustomerSystem.Properties.Resources.file_common;
            this.tsbCustomerList.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbCustomerList.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbCustomerList.Name = "tsbCustomerList";
            this.tsbCustomerList.Size = new System.Drawing.Size(34, 33);
            this.tsbCustomerList.Text = "客户列表";
            this.tsbCustomerList.Click += new System.EventHandler(this.tsbCustomerList_Click);
            // 
            // tsbCustomerAdd
            // 
            this.tsbCustomerAdd.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbCustomerAdd.Image = global::BankCustomerSystem.Properties.Resources.complete;
            this.tsbCustomerAdd.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbCustomerAdd.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbCustomerAdd.Name = "tsbCustomerAdd";
            this.tsbCustomerAdd.Size = new System.Drawing.Size(34, 33);
            this.tsbCustomerAdd.Text = "客户添加";
            this.tsbCustomerAdd.Click += new System.EventHandler(this.tsbCustomerAdd_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 38);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsslCurrentAccount,
            this.toolStripSeparator5,
            this.tsslCopyright,
            this.toolStripSeparator6,
            this.tsslCurrentTime});
            this.statusStrip1.Location = new System.Drawing.Point(0, 580);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1373, 31);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // tsslCurrentAccount
            // 
            this.tsslCurrentAccount.Name = "tsslCurrentAccount";
            this.tsslCurrentAccount.Size = new System.Drawing.Size(448, 24);
            this.tsslCurrentAccount.Spring = true;
            this.tsslCurrentAccount.Text = "当前登录账号：";
            this.tsslCurrentAccount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 31);
            // 
            // tsslCopyright
            // 
            this.tsslCopyright.Name = "tsslCopyright";
            this.tsslCopyright.Size = new System.Drawing.Size(448, 24);
            this.tsslCopyright.Spring = true;
            this.tsslCopyright.Text = "版权所有©传鼎智能";
            this.tsslCopyright.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(6, 31);
            // 
            // tsslCurrentTime
            // 
            this.tsslCurrentTime.Name = "tsslCurrentTime";
            this.tsslCurrentTime.Size = new System.Drawing.Size(448, 24);
            this.tsslCurrentTime.Spring = true;
            this.tsslCurrentTime.Text = "当前时间：";
            this.tsslCurrentTime.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // timerCurrentTime
            // 
            this.timerCurrentTime.Enabled = true;
            this.timerCurrentTime.Tick += new System.EventHandler(this.timerCurrentTime_Tick);
            // 
            // MainFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1373, 611);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "银行客户系统";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainFrm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.Timer timerCurrentTime;
        private System.Windows.Forms.ToolStripMenuItem 系统管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 用户列表ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 用户添加ToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem 退出系统ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 地址管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 地址列表ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 地址添加ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 客户管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 客户列表ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 客户添加ToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton tsbUserList;
        private System.Windows.Forms.ToolStripButton tsbUserAdd;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton tsbAddressList;
        private System.Windows.Forms.ToolStripButton tsbAddressAdd;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton tsbCustomerList;
        private System.Windows.Forms.ToolStripButton tsbCustomerAdd;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton tsbSystemExit;
        private System.Windows.Forms.ToolStripStatusLabel tsslCurrentAccount;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripStatusLabel tsslCopyright;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripStatusLabel tsslCurrentTime;
        private System.Windows.Forms.ToolStripMenuItem 注销ToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton tsbLogout;
    }
}