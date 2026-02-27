using BankCustomerSystem.Helpers;
using BLL;
using Model;
using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace BankCustomerSystem.Forms
{
    public partial class UserAddAndEdit : Form
    {
        private UserInfoBLL userInfoBLL = new UserInfoBLL();
        private bool isEdit = false;
        private int editId = 0;
        private UserInfo editItem = null;
        public UserAddAndEdit(bool isEdit = false, int editId = 0)
        {
            InitializeComponent();
            this.isEdit = isEdit;
            this.editId = editId;
        }

        private void UserAddAndEdit_Load(object sender, EventArgs e)
        {
            if (isEdit)
            {
                this.Text = "编辑用户";
                this.btnAdd.Text = "保存";

                editItem = userInfoBLL.GetModel(editId);
                if (editItem != null)
                {
                    txtAccount.Text = editItem.Account;
                    txtPassword.Text = editItem.Password;
                }
            }
            else
            {
                this.Text = "添加用户";
                this.btnAdd.Text = "添加";

                txtAccount.Text = "";
                txtPassword.Text = "";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Regex reg = new Regex("^[a-zA-Z]\\w{5,11}$");
            if (!reg.IsMatch(txtAccount.Text.Trim()))
            {
                MessageBox.Show("账号(以字母开头，长度在6~12之间，只能包含字母、数字和下划线)！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!reg.IsMatch(txtPassword.Text.Trim()))
            {
                MessageBox.Show("密码(以字母开头，长度在6~12之间，只能包含字母、数字和下划线)！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (isEdit)
            {
                DataSet ds = userInfoBLL.GetListByPage($" and Account='{txtAccount.Text.Trim()}' and UserId <> {editItem.UserId}", 1);
                if (ds != null && ds.Tables.Count != 0 && ds.Tables[0].Rows.Count != 0)
                {
                    MessageBox.Show("账号不能和除本条数据外的其他数据重复！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                editItem.Account = txtAccount.Text.Trim();
                editItem.Password = txtPassword.Text.Trim();
                editItem.LastUpdateUserId = LoginInfoHelper.CurrentUserInfo.UserId;
                editItem.LastUpdateTime = DateTime.Now;
                if (!userInfoBLL.Update(editItem))
                {
                    MessageBox.Show("添加用户有误，请联系管理员！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                DataSet ds = userInfoBLL.GetListByPage($" and Account='{txtAccount.Text.Trim()}'", 1);
                if (ds != null && ds.Tables.Count != 0 && ds.Tables[0].Rows.Count != 0)
                {
                    MessageBox.Show("账号不能和其他数据重复！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                UserInfo item = new UserInfo()
                {
                    Account = txtAccount.Text.Trim(),
                    Password = txtPassword.Text.Trim(),
                    CreateUserId = LoginInfoHelper.CurrentUserInfo.UserId,
                    CreateTime = DateTime.Now,
                    Status = 0
                };
                if (!userInfoBLL.Insert(item))
                {
                    MessageBox.Show("添加用户有误，请联系管理员！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            DialogResult = DialogResult.OK;
        }
    }
}
