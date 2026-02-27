using BankCustomerSystem.Helpers;
using BLL;
using Model;
using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace BankCustomerSystem.Forms
{
    public partial class CustomerAddAndEdit : Form
    {
        private CustomerInfoBLL customerInfoBLL = new CustomerInfoBLL();
        private bool isEdit = false;
        private int editId = 0;
        private CustomerInfo editItem = null;
        public CustomerAddAndEdit(bool isEdit = false, int editId = 0)
        {
            InitializeComponent();
            this.isEdit = isEdit;
            this.editId = editId;
        }

        private void CustomerAddAndEdit_Load(object sender, EventArgs e)
        {
            ComboBoxHelper.BindSex(cbbSex);
            ComboBoxHelper.BindAddress(cbbAddressId);

            if (isEdit)
            {
                this.Text = "编辑客户";
                this.btnAdd.Text = "保存";

                editItem = customerInfoBLL.GetModel(editId);
                if (editItem != null)
                {
                    txtCustomerName.Text = editItem.CustomerName;
                    cbbSex.SelectedValue = editItem.Sex ? 1 : 0;
                    nudAge.Value = editItem.Age;
                    txtPhone.Text = editItem.Phone;
                    cbbAddressId.SelectedValue = editItem.AddressId;
                }
            }
            else
            {
                this.Text = "添加客户";
                this.btnAdd.Text = "添加";

                txtCustomerName.Text = "";
                cbbSex.SelectedIndex = 0;
                nudAge.Value = 0;
                txtPhone.Text = "";
                cbbAddressId.SelectedIndex = 0;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerName.Text.Trim()))
            {
                MessageBox.Show("客户姓名不能为空！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cbbSex.SelectedValue.ToString() == "-1")
            {
                MessageBox.Show("请选择性别！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!(nudAge.Value >= 18 && nudAge.Value <= 65))
            {
                MessageBox.Show("年龄必须在[18,65]之间！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Regex regPhone = new Regex("^(13[0-9]|14[01456879]|15[0-35-9]|16[2567]|17[0-8]|18[0-9]|19[0-35-9])\\d{8}$");
            if (!regPhone.IsMatch(txtPhone.Text.Trim()))
            {
                MessageBox.Show("请输入正确格式的手机号！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cbbAddressId.SelectedValue.ToString() == "-1")
            {
                MessageBox.Show("请选择地址！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (isEdit)
            {
                DataSet ds = customerInfoBLL.GetListByPage($" and CustomerName='{txtCustomerName.Text.Trim()}' and CustomerId <> {editItem.CustomerId}", 1);
                if (ds != null && ds.Tables.Count != 0 && ds.Tables[0].Rows.Count != 0)
                {
                    MessageBox.Show("客户姓名不能和除本条数据外的其他数据重复！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataSet ds2 = customerInfoBLL.GetListByPage($" and Phone='{txtPhone.Text.Trim()}' and CustomerId <> {editItem.CustomerId}", 1);
                if (ds2 != null && ds2.Tables.Count != 0 && ds2.Tables[0].Rows.Count != 0)
                {
                    MessageBox.Show("手机号不能和除本条数据外的其他数据重复！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                editItem.CustomerName = txtCustomerName.Text.Trim();
                editItem.Sex = cbbSex.SelectedValue.ToString() == "1";
                editItem.Age = Convert.ToInt32(nudAge.Value);
                editItem.Phone = txtPhone.Text.Trim();
                editItem.AddressId = Convert.ToInt32(cbbAddressId.SelectedValue);
                editItem.LastUpdateUserId = LoginInfoHelper.CurrentUserInfo.UserId;
                editItem.LastUpdateTime = DateTime.Now;
                if (!customerInfoBLL.Update(editItem))
                {
                    MessageBox.Show("添加客户有误，请联系管理员！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                DataSet ds = customerInfoBLL.GetListByPage($" and CustomerName='{txtCustomerName.Text.Trim()}'", 1);
                if (ds != null && ds.Tables.Count != 0 && ds.Tables[0].Rows.Count != 0)
                {
                    MessageBox.Show("客户姓名不能和其他数据重复！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataSet ds2 = customerInfoBLL.GetListByPage($" and Phone='{txtPhone.Text.Trim()}'", 1);
                if (ds2 != null && ds2.Tables.Count != 0 && ds2.Tables[0].Rows.Count != 0)
                {
                    MessageBox.Show("手机号不能和其他数据重复！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                CustomerInfo item = new CustomerInfo()
                {
                    CustomerName = txtCustomerName.Text.Trim(),
                    Sex = cbbSex.SelectedValue.ToString() == "1",
                    Age = Convert.ToInt32(nudAge.Value),
                    Phone = txtPhone.Text.Trim(),
                    AddressId = Convert.ToInt32(cbbAddressId.SelectedValue),
                    CreateUserId = LoginInfoHelper.CurrentUserInfo.UserId,
                    CreateTime = DateTime.Now,
                    Status = 0
                };
                if (!customerInfoBLL.Insert(item))
                {
                    MessageBox.Show("添加客户有误，请联系管理员！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            DialogResult = DialogResult.OK;
        }
    }
}
