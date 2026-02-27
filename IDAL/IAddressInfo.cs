using Model;
using System.Data;

namespace IDAL
{
    /// <summary>
    /// 银行客户地址接口
    /// </summary>
    public interface IAddressInfo : IBase<AddressInfo>
    {
        /// <summary>
        /// 获取所有地址列表
        /// </summary>
        /// <param name="where">查询条件</param>
        /// <param name="isInsertItem">是否插入“请选择”项</param>
        /// <returns>数据集</returns>
        DataSet GetList(string where, bool isInsertItem);
    }
}
