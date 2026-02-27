using BankCustomerSystem.Helpers;
using BankCustomerSystem.Models;
using BLL;
using NPOI.SS.Formula.Functions;
using NPOI.SS.Util;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BankCustomerSystem.Forms
{
    public partial class AddressList : Form
    {
        private AddressInfoBLL addressInfoBLL = new AddressInfoBLL();
        private int page = 1;
        private int pageSize = 10;
        private int totalPage = 0;
        private DataSet exportDataSet = null;
        public AddressList()
        {
            InitializeComponent();
        }

        private void AddressList_Load(object sender, EventArgs e)
        {
            ComboBoxHelper.BindStatus(cbbStatus);
            ComboBoxHelper.BindPageSize(cbbPageSize);
            cbbPageSize.SelectedIndex = 1;

            BindDataGridView();
        }

        private void BindDataGridView()
        {
            string where = string.Empty;
            if (!string.IsNullOrEmpty(txtProvinceName.Text.Trim()))
                where += $" and ProvinceName like '%{txtProvinceName.Text}%' ";

            if (!string.IsNullOrEmpty(txtCity.Text.Trim()))
                where += $" and City like '%{txtCity.Text}%' ";

            if (!string.IsNullOrEmpty(txtArea.Text.Trim()))
                where += $" and Area like '%{txtArea.Text}%' ";

            if (!string.IsNullOrEmpty(txtDetailAddress.Text.Trim()))
                where += $" and DetailAddress like '%{txtDetailAddress.Text}%' ";

            if (!string.IsNullOrEmpty(dtpCreateTimeStart.Text.Trim()))
                where += $" and CreateTime >= '{dtpCreateTimeStart.Value.ToString("yyyy-MM-dd") + " 00:00:00"}' ";

            if (!string.IsNullOrEmpty(dtpCreateTimeEnd.Text.Trim()))
                where += $" and CreateTime <= '{dtpCreateTimeEnd.Value.ToString("yyyy-MM-dd") + " 23:59:59"}' ";

            if (cbbStatus.SelectedIndex != 0)
                where += $" and Status = {cbbStatus.SelectedValue} ";

            exportDataSet = addressInfoBLL.GetListByPage(where, page, pageSize, "CreateTime desc,AddressId desc");
            dataGridView1.DataSource = exportDataSet.Tables[0];

            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridView1.ColumnHeadersHeight = 40;
            dataGridView1.RowTemplate.Height = 40;

            dataGridView1.Columns["AddressId"].HeaderText = "编号";
            dataGridView1.Columns["ProvinceName"].HeaderText = "省份";
            dataGridView1.Columns["City"].HeaderText = "城市";
            dataGridView1.Columns["Area"].HeaderText = "区域";
            dataGridView1.Columns["DetailAddress"].HeaderText = "街道";
            dataGridView1.Columns["FullAddress"].HeaderText = "详细地址";
            dataGridView1.Columns["CreateUserName"].HeaderText = "创建人";
            dataGridView1.Columns["CreateTime"].HeaderText = "创建时间";
            dataGridView1.Columns["LastUpdateUserName"].HeaderText = "修改人";
            dataGridView1.Columns["LastUpdateTime"].HeaderText = "修改时间";
            dataGridView1.Columns["StatusName"].HeaderText = "状态";

            dataGridView1.Columns["CreateUserId"].Visible = false;
            dataGridView1.Columns["LastUpdateUserId"].Visible = false;
            dataGridView1.Columns["Status"].Visible = false;

            if (!dataGridView1.Columns.Contains("Operate"))
                dataGridView1.Columns.Add("Operate", "操作");

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            totalPage = addressInfoBLL.GetTotalPage(where, pageSize);
            lblPageAndTotalPage.Text = $"{page}/{totalPage}";
            txtPage.Text = page.ToString();

            if (page == 1)
            {
                btnFirst.Enabled = false;
                btnPrev.Enabled = false;
                btnNext.Enabled = true;
                btnLast.Enabled = true;
            }

            if (page == totalPage)
            {
                btnFirst.Enabled = true;
                btnPrev.Enabled = true;
                btnNext.Enabled = false;
                btnLast.Enabled = false;
            }

            if (page > 1 && page < totalPage)
            {
                btnFirst.Enabled = true;
                btnPrev.Enabled = true;
                btnNext.Enabled = true;
                btnLast.Enabled = true;
            }
        }

        private void cbbPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            page = 1;
            PageSize ps = cbbPageSize.SelectedItem as PageSize;
            pageSize = ps.Value;
            BindDataGridView();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            page = 1;
            BindDataGridView();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddressAddAndEdit addressAddAndEdit = new AddressAddAndEdit();
            if (addressAddAndEdit.ShowDialog() == DialogResult.OK)
            {
                BindDataGridView();
            }
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            page = 1;
            BindDataGridView();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (page > 1) page--;
            BindDataGridView();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (page < totalPage) page++;
            BindDataGridView();
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            page = totalPage;
            BindDataGridView();
        }

        private void btnGo_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPage.Text.Trim()))
            {
                page = Convert.ToInt32(txtPage.Text);
                if (page >= 1 && page <= totalPage)
                    BindDataGridView();
                else
                {
                    MessageBox.Show($"页码必须在[1,{totalPage}]不能为空！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                MessageBox.Show("页码不能为空！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void txtPage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void dtpCreateTimeStart_ValueChanged(object sender, EventArgs e)
        {
            dtpCreateTimeStart.CustomFormat = "yyyy-MM-dd";
        }

        private void dtpCreateTimeEnd_ValueChanged(object sender, EventArgs e)
        {
            dtpCreateTimeEnd.CustomFormat = "yyyy-MM-dd";
        }

        private void btnClearStart_Click(object sender, EventArgs e)
        {
            dtpCreateTimeStart.CustomFormat = " ";
        }

        private void btnClearEnd_Click(object sender, EventArgs e)
        {
            dtpCreateTimeEnd.CustomFormat = " ";
        }

        private void DataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex >= 0 && e.RowIndex >= 0)
            {
                //当前鼠标在当前单元格中的坐标
                Point curPosition = e.Location;
                if (dataGridView1.Columns[e.ColumnIndex].HeaderText == "操作")
                {
                    Graphics g = dataGridView1.CreateGraphics();  // 拿画板
                    Font myFont = new Font("宋体", 9F);

                    SizeF sizeDel = g.MeasureString("删除", myFont);
                    SizeF sizeMod = g.MeasureString("编辑", myFont);
                    float fDel = sizeDel.Width / (sizeDel.Width + sizeMod.Width);
                    float fMod = sizeMod.Width / (sizeDel.Width + sizeMod.Width);

                    Rectangle rectTotal = new Rectangle(0, 0, dataGridView1.Columns[e.ColumnIndex].Width, dataGridView1.Rows[e.RowIndex].Height);
                    RectangleF rectDel = new RectangleF(rectTotal.Left, rectTotal.Top, rectTotal.Width * fDel, rectTotal.Height);
                    RectangleF rectMod = new RectangleF(rectDel.Right, rectTotal.Top, rectTotal.Width * fMod, rectTotal.Height);

                    int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["AddressId"].Value);
                    int status = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["Status"].Value);
                    //判断当前鼠标在哪个“按钮”范围内
                    if (rectDel.Contains(curPosition))//删除
                    {
                        if (status == 1)
                        {
                            MessageBox.Show("删除的数据，不用再次删除！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        DialogResult dr = MessageBox.Show($"你确定要删除编号={id}此条数据吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (dr == DialogResult.Yes)
                        {
                            if (addressInfoBLL.Delete(id))
                            {
                                BindDataGridView();
                            }
                        }
                    }

                    if (rectMod.Contains(curPosition))//编辑
                    {
                        if (status == 1)
                        {
                            MessageBox.Show("删除的数据，不能编辑！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        AddressAddAndEdit addressAddAndEdit = new AddressAddAndEdit(true, id);
                        if (addressAddAndEdit.ShowDialog() == DialogResult.OK)
                        {
                            BindDataGridView();
                        }
                    }
                }
            }
        }

        private void DataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // 控制在数据行中重绘
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (dataGridView1.Columns[e.ColumnIndex].Name == "Operate")
                {
                    e.PaintBackground(e.CellBounds, false);

                    Font font = new Font("宋体", 9);
                    // e.Graphics.MeasureString测量文字的大小（宽高）
                    SizeF sizeDel = e.Graphics.MeasureString("删除", font);
                    SizeF sizeMod = e.Graphics.MeasureString("编辑", font);

                    // 求出来文字占宽比
                    float fDel = sizeDel.Width / (sizeDel.Width + sizeMod.Width);
                    float fMod = sizeMod.Width / (sizeDel.Width + sizeMod.Width);

                    // 求出文字绘制矩形区域
                    RectangleF rectDel = new RectangleF(e.CellBounds.Left, e.CellBounds.Top, e.CellBounds.Width * fDel, e.CellBounds.Height);
                    RectangleF rectMod = new RectangleF(rectDel.Right, e.CellBounds.Top, e.CellBounds.Width * fMod, e.CellBounds.Height);

                    Brush brush1 = new SolidBrush(Color.Red);
                    Brush brush2 = new SolidBrush(Color.Blue);

                    StringFormat format = StringFormat.GenericDefault.Clone() as StringFormat;
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Center;

                    e.Graphics.DrawString("删除", font, brush1, rectDel, format);
                    e.Graphics.DrawString("编辑", font, brush2, rectMod, format);

                    // 3。阻止系统再次处理此事件，防止系统绘制把自定义绘制替换。
                    e.Handled = true;
                }
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "StatusName")
            {
                if (e.Value != null && e.Value != DBNull.Value && e.Value.ToString() == "禁用")
                {
                    e.CellStyle.ForeColor = Color.Blue;
                }
            }
        }

        private void btnDeleteMore_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("请选择要批量删除的数据后，再操作！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string ids = string.Empty;
            for (int i = 0; i < dataGridView1.SelectedRows.Count; i++)
            {
                ids += dataGridView1.SelectedRows[i].Cells["AddressId"].Value.ToString() + ",";
            }

            if (!string.IsNullOrEmpty(ids))
            {
                ids = ids.Substring(0, ids.Length - 1);
                DialogResult dr = MessageBox.Show("你是否要删除这些选中的数据吗？！", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    if (!addressInfoBLL.DeleteMore(ids))
                    {
                        MessageBox.Show("添加地址有误，请联系管理员！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    BindDataGridView();
                }
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (exportDataSet != null && exportDataSet.Tables.Count > 0 && exportDataSet.Tables[0].Rows.Count > 0)
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel files(*.xlsx)|*.xlsx|Excel files(*.xls)|*.xls";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportHelper.CreateExcel(
                   saveFileDialog.FileName,
                   exportDataSet.Tables[0],
                    new string[]
                    {
                        "AddressId", "ProvinceName", "City", "Area",
                        "DetailAddress", "FullAddress", "CreateUserName", "CreateTime",
                        "LastUpdateUserName", "LastUpdateTime", "StatusName"
                   });
                };
            }
            else
            {
                MessageBox.Show("网格中没有数据，无法导出！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
}
