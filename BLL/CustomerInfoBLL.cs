using DALFactory;
using IDAL;
using Model;
using System.Data;

namespace BLL
{
    public class CustomerInfoBLL
    {
        private readonly ICustomerInfo dal = DataAccess.CreateDAL<ICustomerInfo>("CustomerInfoDAL");

        /// <summary>
        /// 删除银行客户
        /// </summary>
        /// <param name="primaryKey">银行客户表主键CustomerId</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Delete(int primaryKey)
        {
            return dal.Delete(primaryKey);
        }

        /// <summary>
        /// 批量删除银行客户
        /// </summary>
        /// <param name="primaryKeys">多个银行客户表主键CustomerId，以英文逗号分割</param>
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
        /// 获取一个银行客户
        /// </summary>
        /// <param name="primaryKey">银行客户表主键CustomerId</param>
        /// <returns>模型CustomerInfo</returns>
        public CustomerInfo GetModel(int primaryKey)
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
        /// 插入一个银行客户
        /// </summary>
        /// <param name="item">模型CustomerInfo</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Insert(CustomerInfo item)
        {
            return dal.Insert(item);
        }

        /// <summary>
        /// 更新一个银行客户
        /// </summary>
        /// <param name="item">模型CustomerInfo</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Update(CustomerInfo item)
        {
            return dal.Update(item);
        }
    }
}
