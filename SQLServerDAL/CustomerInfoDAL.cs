using DBUtility;
using IDAL;
using Model;
using System;
using System.Data;
using System.Data.SqlClient;

namespace SQLServerDAL
{
    public class CustomerInfoDAL : ICustomerInfo
    {
        /// <summary>
        /// 删除银行客户
        /// </summary>
        /// <param name="primaryKey">银行客户表主键CustomerId</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Delete(int primaryKey)
        {
            SqlParameter parameter = new SqlParameter("@CustomerId", SqlDbType.Int);
            parameter.Value = primaryKey;
            string sql = $"update CustomerInfo set Status = 1 where CustomerId = @CustomerId";
            int row = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString, CommandType.Text, sql, parameter);
            return row > 0;
        }

        /// <summary>
        /// 批量删除银行客户
        /// </summary>
        /// <param name="primaryKeys">多个银行客户表主键CustomerId，以英文逗号分割</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool DeleteMore(string primaryKeys)
        {
            string sql = $"update CustomerInfo set Status = 1 where CustomerId in ("+ primaryKeys + ")";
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
            string sql = $"select * from v_CustomerInfo where 1=1";
            if (!string.IsNullOrWhiteSpace(where)) sql += where;
            sql += $" order by " + orderBy + " offset (@Page-1)*@PageSize rows fetch next @PageSize rows only";
            return SqlHelper.ExecuteDataset(SqlHelper.ConnectionString, CommandType.Text, sql, parameters);
        }

        /// <summary>
        /// 获取一个银行客户
        /// </summary>
        /// <param name="primaryKey">银行客户表主键CustomerId</param>
        /// <returns>模型CustomerInfo</returns>
        public CustomerInfo GetModel(int primaryKey)
        {
            SqlParameter parameter = new SqlParameter("@CustomerId", SqlDbType.Int);
            parameter.Value = primaryKey;
            string sql = $"select * from CustomerInfo where CustomerId = @CustomerId";
            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString, CommandType.Text, sql, parameter);
            if (ds != null && ds.Tables.Count == 1)
            {
                DataTable dt = ds.Tables[0];
                if (dt != null && dt.Rows.Count == 1)
                {
                    CustomerInfo model = new CustomerInfo()
                    {
                        CustomerId = Convert.ToInt32(dt.Rows[0]["CustomerId"]),
                        CustomerName = dt.Rows[0]["CustomerName"].ToString(),
                        Sex = Convert.ToBoolean(dt.Rows[0]["Sex"]),
                        Age = Convert.ToInt32(dt.Rows[0]["Age"]),
                        Phone = dt.Rows[0]["Phone"].ToString(),
                        AddressId = Convert.ToInt32(dt.Rows[0]["AddressId"]),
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
            string sql = $"select case when count(*)%@PageSize=0 then count(*)/@PageSize else count(*)/@PageSize+1 end as TotalPage from CustomerInfo where 1=1 ";
            if (!string.IsNullOrWhiteSpace(where)) sql += where;
            object obj = SqlHelper.ExecuteScalar(SqlHelper.ConnectionString, CommandType.Text, sql, parameter);
            if (obj != null) return Convert.ToInt32(obj);
            return 0;
        }

        /// <summary>
        /// 插入一个银行客户
        /// </summary>
        /// <param name="item">模型CustomerInfo</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Insert(CustomerInfo item)
        {
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@CustomerName", SqlDbType.VarChar),
                new SqlParameter("@Sex", SqlDbType.VarChar),
                new SqlParameter("@Age", SqlDbType.VarChar),
                new SqlParameter("@Phone", SqlDbType.VarChar),
                new SqlParameter("@AddressId", SqlDbType.Int),
                new SqlParameter("@CreateUserId", SqlDbType.Int),
                new SqlParameter("@CreateTime", SqlDbType.DateTime),
                new SqlParameter("@Status", SqlDbType.Int),
            };
            parameters[0].Value = item.CustomerName;
            parameters[1].Value = item.Sex;
            parameters[2].Value = item.Age;
            parameters[3].Value = item.Phone;
            parameters[4].Value = item.AddressId;
            parameters[5].Value = item.CreateUserId;
            parameters[6].Value = item.CreateTime;
            parameters[7].Value = item.Status;
            string sql = $"insert into CustomerInfo(CustomerName,Sex,Age,Phone,AddressId,CreateUserId,CreateTime,Status) values (@CustomerName,@Sex,@Age,@Phone,@AddressId,@CreateUserId,@CreateTime,@Status)";
            int row = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString, CommandType.Text, sql, parameters);
            return row > 0;
        }

        /// <summary>
        /// 更新一个银行客户
        /// </summary>
        /// <param name="item">模型CustomerInfo</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Update(CustomerInfo item)
        {
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@CustomerId", SqlDbType.Int),
                new SqlParameter("@CustomerName", SqlDbType.VarChar),
                new SqlParameter("@Sex", SqlDbType.VarChar),
                new SqlParameter("@Age", SqlDbType.VarChar),
                new SqlParameter("@Phone", SqlDbType.VarChar),
                new SqlParameter("@AddressId", SqlDbType.Int),
                new SqlParameter("@LastUpdateUserId", SqlDbType.Int),
                new SqlParameter("@LastUpdateTime", SqlDbType.DateTime),
                new SqlParameter("@Status", SqlDbType.Int),
            };
            parameters[0].Value = item.CustomerId;
            parameters[1].Value = item.CustomerName;
            parameters[2].Value = item.Sex;
            parameters[3].Value = item.Age;
            parameters[4].Value = item.Phone;
            parameters[5].Value = item.AddressId;
            parameters[6].Value = item.LastUpdateUserId;
            parameters[7].Value = item.LastUpdateTime;
            parameters[8].Value = item.Status;
            string sql = $"update CustomerInfo set CustomerName = @CustomerName, Sex = @Sex, " +
                $"Age = @Age, Phone = @Phone, AddressId = @AddressId, " +
                $"LastUpdateUserId = @LastUpdateUserId, LastUpdateTime = @LastUpdateTime, " +
                $"Status = @Status where CustomerId = @CustomerId";
            int row = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString, CommandType.Text, sql, parameters);
            return row > 0;
        }
    }
}
