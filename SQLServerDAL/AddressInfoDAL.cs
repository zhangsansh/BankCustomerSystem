using DBUtility;
using IDAL;
using Model;
using System;
using System.Data;
using System.Data.SqlClient;

namespace SQLServerDAL
{
    public class AddressInfoDAL : IAddressInfo
    {
        /// <summary>
        /// 删除地址
        /// </summary>
        /// <param name="primaryKey">地址表主键AddressId</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Delete(int primaryKey)
        {
            SqlParameter parameter = new SqlParameter("@AddressId", SqlDbType.Int);
            parameter.Value = primaryKey;
            string sql = $"update AddressInfo set Status = 1 where AddressId = @AddressId";
            int row = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString, CommandType.Text, sql, parameter);
            return row > 0;
        }

        /// <summary>
        /// 批量删除地址
        /// </summary>
        /// <param name="primaryKeys">多个地址表主键AddressId，以英文逗号分割</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool DeleteMore(string primaryKeys)
        {
            string sql = $"update AddressInfo set Status = 1 where AddressId in ("+ primaryKeys + ")";
            int row = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString, CommandType.Text, sql);
            return row > 0;
        }

        /// <summary>
        /// 获取所有地址列表
        /// </summary>
        /// <param name="where">查询条件</param>
        /// <param name="isInsertItem">是否插入“请选择”项</param>
        /// <returns>数据集</returns>
        public DataSet GetList(string where, bool isInsertItem = false)
        {
            string sql = $"select * from v_AddressInfo where 1=1 ";
            if (isInsertItem)
                sql = $"select -1 as AddressId,'','','','','请选择' as FullAddress,0,'',getdate(),null,null,null,0,'正常' union all select * from v_AddressInfo where 1=1 ";
            if (!string.IsNullOrWhiteSpace(where)) sql += where;
            return SqlHelper.ExecuteDataset(SqlHelper.ConnectionString, CommandType.Text, sql, null);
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
            string sql = $"select * from v_AddressInfo where 1=1";
            if (!string.IsNullOrWhiteSpace(where)) sql += where;
            sql += $" order by " + orderBy + " offset (@Page-1)*@PageSize rows fetch next @PageSize rows only";
            return SqlHelper.ExecuteDataset(SqlHelper.ConnectionString, CommandType.Text, sql, parameters);
        }

        /// <summary>
        /// 获取一个地址
        /// </summary>
        /// <param name="primaryKey">地址表主键AddressId</param>
        /// <returns>模型AddressInfo</returns>
        public AddressInfo GetModel(int primaryKey)
        {
            SqlParameter parameter = new SqlParameter("@AddressId", SqlDbType.Int);
            parameter.Value = primaryKey;
            string sql = $"select * from AddressInfo where AddressId = @AddressId";
            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString, CommandType.Text, sql, parameter);
            if (ds != null && ds.Tables.Count == 1)
            {
                DataTable dt = ds.Tables[0];
                if (dt != null && dt.Rows.Count == 1)
                {
                    AddressInfo model = new AddressInfo()
                    {
                        AddressId = Convert.ToInt32(dt.Rows[0]["AddressId"]),
                        ProvinceName = dt.Rows[0]["ProvinceName"].ToString(),
                        City = dt.Rows[0]["City"].ToString(),
                        Area = dt.Rows[0]["Area"].ToString(),
                        DetailAddress = dt.Rows[0]["DetailAddress"].ToString(),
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
            string sql = $"select case when count(*)%@PageSize=0 then count(*)/@PageSize else count(*)/@PageSize+1 end as TotalPage from AddressInfo where 1=1 ";
            if (!string.IsNullOrWhiteSpace(where)) sql += where;
            object obj = SqlHelper.ExecuteScalar(SqlHelper.ConnectionString, CommandType.Text, sql, parameter);
            if (obj != null) return Convert.ToInt32(obj);
            return 0;
        }

        /// <summary>
        /// 插入一个地址
        /// </summary>
        /// <param name="item">模型AddressInfo</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Insert(AddressInfo item)
        {
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@ProvinceName", SqlDbType.VarChar),
                new SqlParameter("@City", SqlDbType.VarChar),
                new SqlParameter("@Area", SqlDbType.VarChar),
                new SqlParameter("@DetailAddress", SqlDbType.VarChar),
                new SqlParameter("@CreateUserId", SqlDbType.Int),
                new SqlParameter("@CreateTime", SqlDbType.DateTime),
                new SqlParameter("@Status", SqlDbType.Int),
            };
            parameters[0].Value = item.ProvinceName;
            parameters[1].Value = item.City;
            parameters[2].Value = item.Area;
            parameters[3].Value = item.DetailAddress;
            parameters[4].Value = item.CreateUserId;
            parameters[5].Value = item.CreateTime;
            parameters[6].Value = item.Status;
            string sql = $"insert into AddressInfo(ProvinceName,City,Area,DetailAddress,CreateUserId,CreateTime,Status) values (@ProvinceName,@City,@Area,@DetailAddress,@CreateUserId,@CreateTime,@Status)";
            int row = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString, CommandType.Text, sql, parameters);
            return row > 0;
        }

        /// <summary>
        /// 更新一个地址
        /// </summary>
        /// <param name="item">模型AddressInfo</param>
        /// <returns>布尔，true成功，false失败</returns>
        public bool Update(AddressInfo item)
        {
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@AddressId", SqlDbType.Int),
                new SqlParameter("@ProvinceName", SqlDbType.VarChar),
                new SqlParameter("@City", SqlDbType.VarChar),
                new SqlParameter("@Area", SqlDbType.VarChar),
                new SqlParameter("@DetailAddress", SqlDbType.VarChar),
                new SqlParameter("@LastUpdateUserId", SqlDbType.Int),
                new SqlParameter("@LastUpdateTime", SqlDbType.DateTime),
                new SqlParameter("@Status", SqlDbType.Int),
            };
            parameters[0].Value = item.AddressId;
            parameters[1].Value = item.ProvinceName;
            parameters[2].Value = item.City;
            parameters[3].Value = item.Area;
            parameters[4].Value = item.DetailAddress;
            parameters[5].Value = item.LastUpdateUserId;
            parameters[6].Value = item.LastUpdateTime;
            parameters[7].Value = item.Status;
            string sql = $"update AddressInfo set ProvinceName = @ProvinceName, City = @City, " +
                $"Area = @Area, DetailAddress = @DetailAddress, " +
                $"LastUpdateUserId = @LastUpdateUserId, LastUpdateTime = @LastUpdateTime, " +
                $"Status = @Status where AddressId = @AddressId";
            int row = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString, CommandType.Text, sql, parameters);
            return row > 0;
        }
    }
}
