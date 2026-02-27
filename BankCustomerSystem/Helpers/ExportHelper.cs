using NPOI.HSSF.UserModel; // 对于 .xls 文件
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel; // 对于 .xlsx 文件
using System;
using System.Data;
using System.IO;
using System.Linq;

namespace BankCustomerSystem.Helpers
{
    public static class ExportHelper
    {
        public static void CreateExcel(string filePath, DataTable dataTable, string[] exportColumns)
        {
            IWorkbook workbook;
            if (filePath.EndsWith(".xlsx"))
                workbook = new XSSFWorkbook(); // 创建 .xlsx 文件
            else
                workbook = new HSSFWorkbook(); // 创建 .xls 文件

            var sheet = workbook.CreateSheet("Sheet1");

            // 写入表头
            var headerRow = sheet.CreateRow(0);
            for (int i = 0, j = 0; i < dataTable.Columns.Count; i++, j++)
            {
                if (exportColumns.Contains(dataTable.Columns[i].ColumnName))
                    headerRow.CreateCell(j).SetCellValue(dataTable.Columns[i].ColumnName);
                else
                    j--;
            }

            // 写入数据
            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                var dataRow = sheet.CreateRow(i + 1);
                for (int j = 0, k = 0; j < dataTable.Columns.Count; j++, k++)
                {
                    if (exportColumns.Contains(dataTable.Columns[j].ColumnName))
                        dataRow.CreateCell(k).SetCellValue(dataTable.Rows[i][j].ToString());
                    else
                        k--;
                }
            }

            // 保存文件
            using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(stream);
            }
        }
    }
}
