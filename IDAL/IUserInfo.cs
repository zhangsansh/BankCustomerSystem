using Model;

namespace IDAL
{
    /// <summary>
    /// 用户信息接口
    /// </summary>
    public interface IUserInfo : IBase<UserInfo>
    {
        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="account">账号</param>
        /// <param name="password">密码</param>
        /// <param name="userId">输出参数：登录成功的UserId</param>
        /// <returns>布尔，true登录成功，false登录失败</returns>
        bool Login(string account, string password, out int userId);
    }
}
