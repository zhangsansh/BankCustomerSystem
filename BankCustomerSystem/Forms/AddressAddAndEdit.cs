using BankCustomerSystem.Helpers;
using BLL;
using Model;
using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace BankCustomerSystem.Forms
{
    public partial class AddressAddAndEdit : Form
    {
        private AddressInfoBLL addressInfoBLL = new AddressInfoBLL();
        private bool isEdit = false;
        private int editId = 0;
        private AddressInfo editItem = null;
        public AddressAddAndEdit(bool isEdit = false, int editId = 0)
        {
            InitializeComponent();
            this.isEdit = isEdit;
            this.editId = editId;
        }

        private void AddressAddAndEdit_Load(object sender, EventArgs e)
        {
            if (isEdit)
            {
                this.Text = "编辑地址";
                this.btnAdd.Text = "保存";

                editItem = addressInfoBLL.GetModel(editId);
                if (editItem != null)
                {
                    txtProvinceName.Text = editItem.ProvinceName;
                    txtCity.Text = editItem.City;
                    txtArea.Text = editItem.Area;
                    txtDetailAddress.Text = editItem.DetailAddress;
                }
            }
            else
            {
                this.Text = "添加地址";
                this.btnAdd.Text = "添加";

                txtProvinceName.Text = "";
                txtCity.Text = "";
                txtArea.Text = "";
                txtDetailAddress.Text = "";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtProvinceName.Text.Trim()) ||
                string.IsNullOrEmpty(txtCity.Text.Trim()) ||
                string.IsNullOrEmpty(txtArea.Text.Trim()) ||
                string.IsNullOrEmpty(txtDetailAddress.Text.Trim()))
            {
                MessageBox.Show("省份、城市、区域，街道都不能为空！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (isEdit)
            {
                editItem.ProvinceName = txtProvinceName.Text.Trim();
                editItem.City = txtCity.Text.Trim();
                editItem.Area = txtArea.Text.Trim();
                editItem.DetailAddress = txtDetailAddress.Text.Trim();
                editItem.LastUpdateUserId = LoginInfoHelper.CurrentUserInfo.UserId;
                editItem.LastUpdateTime = DateTime.Now;
                if (!addressInfoBLL.Update(editItem))
                {
                    MessageBox.Show("添加地址有误，请联系管理员！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                AddressInfo item = new AddressInfo()
                {
                    ProvinceName = txtProvinceName.Text.Trim(),
                    City = txtCity.Text.Trim(),
                    Area = txtArea.Text.Trim(),
                    DetailAddress = txtDetailAddress.Text.Trim(),
                    CreateUserId = LoginInfoHelper.CurrentUserInfo.UserId,
                    CreateTime = DateTime.Now,
                    Status = 0
                };
                if (!addressInfoBLL.Insert(item))
                {
                    MessageBox.Show("添加地址有误，请联系管理员！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            DialogResult = DialogResult.OK;
        }
    }
}
