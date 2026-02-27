using System;

namespace Model
{
    public class UserInfo
    {
        /// <summary>
        /// 用户Id，自动编号
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 账号
        /// </summary>
        public string Account { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 创建者Id
        /// </summary>
        public int CreateUserId { get; set; }

        /// <summary>
        /// 创建时间，默认值：当前时间
        /// </summary>
        public DateTime CreateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 最后一次修改者Id
        /// </summary>
        public int LastUpdateUserId { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        public DateTime LastUpdateTime { get; set; }

        /// <summary>
        /// 数据状态，0正常，1删除
        /// </summary>
        public int Status { get; set; } = 0;
    }
}
