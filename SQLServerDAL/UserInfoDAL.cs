using DBUtility;
using IDAL;
using Model;
using System;
using System.Data;
using System.Data.SqlClient;

namespace SQLServerDAL
{
    public class UserInfoDAL : IUserInfo
    {
        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="primaryKey">用户表主键UserId</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Delete(int primaryKey)
        {
            SqlParameter parameter = new SqlParameter("@UserId", SqlDbType.Int);
            parameter.Value = primaryKey;
            string sql = $"update UserInfo set Status = 1 where UserId = @UserId";
            int row = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString, CommandType.Text, sql, parameter);
            return row > 0;
        }

        /// <summary>
        /// 批量删除用户
        /// </summary>
        /// <param name="primaryKeys">多个用户表主键UserId，以英文逗号分割</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool DeleteMore(string primaryKeys)
        {
            string sql = $"update UserInfo set Status = 1 where UserId in ("+ primaryKeys + ")";
            int row = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString, CommandType.Text, sql);
            return row > 0;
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
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@Page", SqlDbType.Int),
                new SqlParameter("@PageSize", SqlDbType.Int)
            };
            parameters[0].Value = page;
            parameters[1].Value = pageSize;
            string sql = $"select * from v_UserInfo where 1=1";
            if (!string.IsNullOrWhiteSpace(where)) sql += where;
            sql += $" order by "+ orderBy + " offset (@Page-1)*@PageSize rows fetch next @PageSize rows only";
            return SqlHelper.ExecuteDataset(SqlHelper.ConnectionString, CommandType.Text, sql, parameters);
        }

        /// <summary>
        /// 获取一个用户
        /// </summary>
        /// <param name="primaryKey">用户表主键UserId</param>
        /// <returns>模型UserInfo</returns>
        public UserInfo GetModel(int primaryKey)
        {
            SqlParameter parameter = new SqlParameter("@UserId", SqlDbType.Int);
            parameter.Value = primaryKey;
            string sql = $"select * from UserInfo where UserId = @UserId";
            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString, CommandType.Text, sql, parameter);
            if (ds != null && ds.Tables.Count == 1)
            {
                DataTable dt = ds.Tables[0];
                if (dt != null && dt.Rows.Count == 1)
                {
                    UserInfo model = new UserInfo()
                    {
                        UserId = Convert.ToInt32(dt.Rows[0]["UserId"]),
                        Account = dt.Rows[0]["Account"].ToString(),
                        Password = dt.Rows[0]["Password"].ToString(),
                        CreateUserId = Convert.ToInt32(dt.Rows[0]["CreateUserId"]),
                        CreateTime = Convert.ToDateTime(dt.Rows[0]["CreateTime"]),
                        Status = Convert.ToInt32(dt.Rows[0]["Status"])
                    };
                    if (dt.Rows[0]["LastUpdateUserId"].ToString() != "")
                        model.LastUpdateUserId = Convert.ToInt32(dt.Rows[0]["LastUpdateUserId"]);
                    if (dt.Rows[0]["LastUpdateTime"].ToString() != "")
                        model.LastUpdateTime = Convert.ToDateTime(dt.Rows[0]["LastUpdateTime"]);
                    return model;
                }
            }
            return null;
        }

        /// <summary>
        /// 获取总页码，配合GetListByPage()使用
        /// </summary>
        /// <param name="where">查询条件</param>
        /// <param name="pageSize">每页显示条数，默认值：10</param>
        /// <returns>总页码</returns>
        public int GetTotalPage(string where, int pageSize = 10)
        {
            SqlParameter parameter = new SqlParameter("@PageSize", SqlDbType.Int);
            parameter.Value = pageSize;
            string sql = $"select case when count(*)%@PageSize=0 then count(*)/@PageSize else count(*)/@PageSize+1 end as TotalPage from UserInfo where 1=1 ";
            if (!string.IsNullOrWhiteSpace(where)) sql += where;
            object obj = SqlHelper.ExecuteScalar(SqlHelper.ConnectionString, CommandType.Text, sql, parameter);
            if (obj != null) return Convert.ToInt32(obj);
            return 0;
        }

        /// <summary>
        /// 插入一个用户
        /// </summary>
        /// <param name="item">模型UserInfo</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Insert(UserInfo item)
        {
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@Account", SqlDbType.VarChar),
                new SqlParameter("@Password", SqlDbType.VarChar),
                new SqlParameter("@CreateUserId", SqlDbType.Int),
                new SqlParameter("@CreateTime", SqlDbType.DateTime),
                new SqlParameter("@Status", SqlDbType.Int),
            };
            parameters[0].Value = item.Account;
            parameters[1].Value = item.Password;
            parameters[2].Value = item.CreateUserId;
            parameters[3].Value = item.CreateTime;
            parameters[4].Value = item.Status;
            string sql = $"insert into UserInfo(Account,Password,CreateUserId,CreateTime,Status) values (@Account,@Password,@CreateUserId,@CreateTime,@Status)";
            int row = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString, CommandType.Text, sql, parameters);
            return row > 0;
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
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@Account", SqlDbType.VarChar),
                new SqlParameter("@Password", SqlDbType.VarChar),
            };
            parameters[0].Value = account;
            parameters[1].Value = password;

            string sql = $"select UserId from UserInfo where Account = @Account and Password = @Password and Status = 0";
            object obj = SqlHelper.ExecuteScalar(SqlHelper.ConnectionString, CommandType.Text, sql, parameters);
            if (obj != null)
            {
                userId = Convert.ToInt32(obj);
                return userId > 0;
            }
            userId = 0;
            return false;
        }

        /// <summary>
        /// 更新一个用户
        /// </summary>
        /// <param name="item">模型UserInfo</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Update(UserInfo item)
        {
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@UserId", SqlDbType.Int),
                new SqlParameter("@Account", SqlDbType.VarChar),
                new SqlParameter("@Password", SqlDbType.VarChar),
                new SqlParameter("@LastUpdateUserId", SqlDbType.Int),
                new SqlParameter("@LastUpdateTime", SqlDbType.DateTime),
                new SqlParameter("@Status", SqlDbType.Int),
            };
            parameters[0].Value = item.UserId;
            parameters[1].Value = item.Account;
            parameters[2].Value = item.Password;
            parameters[3].Value = item.LastUpdateUserId;
            parameters[4].Value = item.LastUpdateTime;
            parameters[5].Value = item.Status;
            string sql = $"update UserInfo set Account = @Account, Password = @Password, " +
                $"LastUpdateUserId = @LastUpdateUserId, LastUpdateTime = @LastUpdateTime, " +
                $"Status = @Status where UserId = @UserId";
            int row = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString, CommandType.Text, sql, parameters);
            return row > 0;
        }
    }
}
