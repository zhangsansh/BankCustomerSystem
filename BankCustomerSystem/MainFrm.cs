using BankCustomerSystem.Forms;
using BankCustomerSystem.Helpers;
using System;
using System.Windows.Forms;

namespace BankCustomerSystem
{
    public partial class MainFrm : Form
    {
        #region 构造函数
        public MainFrm()
        {
            InitializeComponent();
        }
        #endregion

        #region 窗体加载
        private void MainFrm_Load(object sender, EventArgs e)
        {
            tsslCurrentAccount.Text = $"当前登录账号：{LoginInfoHelper.CurrentUserInfo.Account}";
        }
        #endregion

        #region 打开窗体
        public void OpenForm(Form form, bool isAdd = false)
        {
            // 保证Mdi容器中的子窗体只打开一次。
            foreach (var item in this.MdiChildren)
            {
                if (form.GetType() == item.GetType())
                {
                    item.Activate();
                    return;
                }
            }

            // 如果是列表窗体，把打开的窗体显示到那个MDI容器中
            if (!isAdd)
            {
                form.Show();
                form.MdiParent = this;
                form.WindowState = FormWindowState.Maximized;
            }
            else
            {
                form.ShowDialog();
            }
        }
        #endregion

        #region 菜单逻辑
        private void 用户列表ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new UserList());
        }

        private void 用户添加ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new UserAddAndEdit(), true);
        }

        private void 注销ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void 退出系统ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("你确定要退出系统吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void 地址列表ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new AddressList());
        }

        private void 地址添加ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new AddressAddAndEdit(), true);
        }

        private void 客户列表ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new CustomerList());
        }

        private void 客户添加ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new CustomerAddAndEdit(), true);
        }

        #endregion

        #region 工具栏逻辑

        private void tsbUserList_Click(object sender, EventArgs e)
        {
            OpenForm(new UserList());
        }

        private void tsbUserAdd_Click(object sender, EventArgs e)
        {
            OpenForm(new UserAddAndEdit(), true);
        }

        private void tsbAddressList_Click(object sender, EventArgs e)
        {
            OpenForm(new AddressList());
        }

        private void tsbAddressAdd_Click(object sender, EventArgs e)
        {
            OpenForm(new AddressAddAndEdit(), true);
        }

        private void tsbCustomerList_Click(object sender, EventArgs e)
        {
            OpenForm(new CustomerList());
        }

        private void tsbCustomerAdd_Click(object sender, EventArgs e)
        {
            OpenForm(new CustomerAddAndEdit(), true);
        }

        private void tsbLogout_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void tsbSystemExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("你确定要退出系统吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        #endregion

        #region 定时器业务逻辑
        private void timerCurrentTime_Tick(object sender, EventArgs e)
        {
            tsslCurrentTime.Text = $"当前时间：{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}";
        }

        private void MainFrm_FormClosing(object sender, FormClosingEventArgs e)
        {
            timerCurrentTime.Enabled = false;
            timerCurrentTime = null;
        }
        #endregion
        
    }
}
