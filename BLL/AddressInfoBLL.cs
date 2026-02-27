using DALFactory;
using IDAL;
using Model;
using System.Data;

namespace BLL
{
    public class AddressInfoBLL
    {
        // 创建某个DAL实例
        private readonly IAddressInfo dal = DataAccess.CreateDAL<IAddressInfo>("AddressInfoDAL");

        /// <summary>
        /// 删除地址
        /// </summary>
        /// <param name="primaryKey">地址表主键AddressId</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Delete(int primaryKey)
        {
            return dal.Delete(primaryKey);
        }

        /// <summary>
        /// 批量删除地址
        /// </summary>
        /// <param name="primaryKeys">多个地址表主键AddressId，以英文逗号分割</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool DeleteMore(string primaryKeys)
        {
            return dal.DeleteMore(primaryKeys);
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="where">查询条件</param>
        /// <param name="page">当前页码</param>
        /// <param name="pageSize">每页显示条数，默认值：10</param>
        /// <param name="orderBy">排序列，默认值：创建时间倒序</param>
        /// <returns></returns>
        public DataSet GetListByPage(string where, int page, int pageSize = 10, string orderBy = "CreateTime desc")
        {
            return dal.GetListByPage(where, page, pageSize, orderBy);
        }

        /// <summary>
        /// 获取所有地址列表
        /// </summary>
        /// <param name="where">查询条件</param>
        /// <param name="isInsertItem">是否插入“请选择”项</param>
        /// <returns>数据集</returns>
        public DataSet GetList(string where, bool isInsertItem = false)
        {
            return dal.GetList(where, isInsertItem);
        }

        /// <summary>
        /// 获取一个地址
        /// </summary>
        /// <param name="primaryKey">地址表主键AddressId</param>
        /// <returns>模型AddressInfo</returns>
        public AddressInfo GetModel(int primaryKey)
        {
            return dal.GetModel(primaryKey);
        }

        /// <summary>
        /// 获取总页码，配合GetListByPage()使用
        /// </summary>
        /// <param name="where">查询条件</param>
        /// <param name="pageSize">每页显示条数，默认值：10</param>
        /// <returns>总页码</returns>
        public int GetTotalPage(string where, int pageSize = 10)
        {
            return dal.GetTotalPage(where, pageSize);
        }

        /// <summary>
        /// 插入一个地址
        /// </summary>
        /// <param name="item">模型AddressInfo</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Insert(AddressInfo item)
        {
            return dal.Insert(item);
        }

        /// <summary>
        /// 更新一个地址
        /// </summary>
        /// <param name="item">模型AddressInfo</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Update(AddressInfo item)
        {
            return dal.Update(item);
        }
    }
}
