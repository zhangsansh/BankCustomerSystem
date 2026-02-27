using BankCustomerSystem.Helpers;
using BLL;
using SQLServerDAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sunisoft.IrisSkin;
using Org.BouncyCastle.Crypto.Digests;
using System.IO;

namespace BankCustomerSystem
{
    public partial class LoginFrm : Form
    {
        private UserInfoBLL userInfoBLL = new UserInfoBLL();
        SkinEngine skinEngine1 = new SkinEngine();
        public LoginFrm()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.UserPaint, true);//自绘
            this.SetStyle(ControlStyles.DoubleBuffer, true);// 双缓冲
            this.SetStyle(ControlStyles.ResizeRedraw, true); //调整大小时重绘
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true); //禁止檫除背景
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true); //双缓冲
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true); //透明效果
        }

        private void LoginFrm_Load(object sender, EventArgs e)
        {
            string path = Path.Combine(Environment.CurrentDirectory, "../../libs/Skins");
            BindCbbSkin(path);
        }

        //
        private void BindCbbSkin(string path)
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(path);
            FileInfo[] fileInfos = directoryInfo.GetFiles("*.ssk");
            foreach (FileInfo fileInfo in fileInfos)
            {
                cbbSkin.Items.Add(fileInfo.Name);
            }
            cbbSkin.SelectedIndex = 0;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!userInfoBLL.Login(txtAccount.Text, txtPassword.Text, out int userId))
            {
                MessageBox.Show("账号或密码有误，请重新输入！\n或账号被禁用，请联系管理员！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            };

            LoginInfoHelper.CurrentUserInfo = userInfoBLL.GetModel(userId);
            DialogResult = DialogResult.OK;
        }

        private void cbbSkin_SelectedIndexChanged(object sender, EventArgs e)
        {
             //skinEngine1皮肤引擎实例, 皮肤文件以 .ssk结尾
            skinEngine1.SkinFile = Path.Combine(Environment.CurrentDirectory, $"../../libs/Skins/{cbbSkin.SelectedItem.ToString()}");
        }
    }
}
