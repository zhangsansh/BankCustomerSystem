using System.Data;

namespace IDAL
{
    /// <summary>
    /// 基接口
    /// </summary>
    /// <typeparam name="T">模型T</typeparam>
    public interface IBase<T>
    {
        /// <summary>
        /// 插入模型
        /// </summary>
        /// <param name="item">模型</param>
        /// <returns>布尔，true成功，false失败</returns>
        bool Insert(T item);

        /// <summary>
        /// 更新模型
        /// </summary>
        /// <param name="item">模型</param>
        /// <returns>布尔，true成功，false失败</returns>
        bool Update(T item);

        /// <summary>
        /// 按主键删除一条数据
        /// </summary>
        /// <param name="primaryKey">主键</param>
        /// <returns>布尔，true成功，false失败</returns>
        bool Delete(int primaryKey);

        /// <summary>
        /// 按主键删除多条数据
        /// </summary>
        /// <param name="primaryKeys">主键，以英文逗号分割</param>
        /// <returns>布尔，true成功，false失败</returns>
        bool DeleteMore(string primaryKeys);

        /// <summary>
        /// 获取一个模型
        /// </summary>
        /// <param name="primaryKey">主键</param>
        /// <returns>模型</returns>
        T GetModel(int primaryKey);

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="where">查询条件，拼接SQL语句，有注入风险</param>
        /// <param name="page">当前页码</param>
        /// <param name="pageSize">每页显示条数</param>
        /// <param name="orderBy">排序列</param>
        /// <returns>数据集</returns>
        DataSet GetListByPage(string where, int page, int pageSize, string orderBy);

        /// <summary>
        /// 获取总页数
        /// </summary>
        /// <param name="where">查询条件，拼接SQL语句，有注入风险</param>
        /// <param name="pageSize">每页显示条数</param>
        /// <returns>总页数</returns>
        int GetTotalPage(string where, int pageSize);
    }
}
