using DALFactory;
using IDAL;
using Model;
using System.Data;

namespace BLL
{
    public class UserInfoBLL
    {
        private readonly IUserInfo dal = DataAccess.CreateDAL<IUserInfo>("UserInfoDAL");

        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="primaryKey">用户表主键UserId</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Delete(int primaryKey)
        {
           return dal.Delete(primaryKey);
        }

        /// <summary>
        /// 批量删除用户
        /// </summary>
        /// <param name="primaryKeys">多个用户表主键UserId，以英文逗号分割</param>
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
        /// 获取一个用户
        /// </summary>
        /// <param name="primaryKey">用户表主键UserId</param>
        /// <returns>模型UserInfo</returns>
        public UserInfo GetModel(int primaryKey)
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
        /// 插入一个用户
        /// </summary>
        /// <param name="item">模型UserInfo</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Insert(UserInfo item)
        {
            return dal.Insert(item);
        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="account">账号</param>
        /// <param name="password">密码</param>
        /// <param name="userId">输出参数：登录成功的UserId</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Login(string account, string password, out int userId)
        {
            return dal.Login(account, password, out userId);
        }

        /// <summary>
        /// 更新一个用户
        /// </summary>
        /// <param name="item">模型UserInfo</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Update(UserInfo item)
        {
            return dal.Update(item);
        }
    }
}
