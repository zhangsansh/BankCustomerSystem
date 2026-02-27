using BankCustomerSystem.Models;
using BLL;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace BankCustomerSystem.Helpers
{
    public static class ComboBoxHelper
    {
        private static AddressInfoBLL addressInfoBLL = new AddressInfoBLL();
        public static void BindStatus(ComboBox comboBox)
        {
            List<Status> list = new List<Status>()
            {
                new Status(){ Name="全部", Value=-1},
                new Status(){ Name="正常", Value=0},
                new Status(){ Name="禁用", Value=1},
            };
            comboBox.DataSource = list;
            comboBox.DisplayMember = "Name";
            comboBox.ValueMember = "Value";
        }

        public static void BindPageSize(ComboBox comboBox)
        {
            List<PageSize> list = new List<PageSize>()
            {
                new PageSize(){ Name="10条", Value=10},
                new PageSize(){ Name="20条", Value=20},
                new PageSize(){ Name="30条", Value=30},
                new PageSize(){ Name="40条", Value=40},
                new PageSize(){ Name="50条", Value=50},

            };
            comboBox.DataSource = list;
            comboBox.DisplayMember = "Name";
            comboBox.ValueMember = "Value";
        }

        public static void BindSex(ComboBox comboBox)
        {
            List<Sex> list = new List<Sex>()
            {
                new Sex(){ Name="请选择", Value=-1},
                new Sex(){ Name="男", Value=1},
                new Sex(){ Name="女", Value=0},
            };
            comboBox.DataSource = list;
            comboBox.DisplayMember = "Name";
            comboBox.ValueMember = "Value";
        }

        public static void BindAddress(ComboBox comboBox)
        {
            DataSet ds = addressInfoBLL.GetList(" and Status = 0", true);
            comboBox.DataSource = ds.Tables[0];
            comboBox.DisplayMember = "FullAddress";
            comboBox.ValueMember = "AddressId";
        }
    }
}
