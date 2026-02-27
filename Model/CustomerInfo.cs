using System;

namespace Model
{
    public class CustomerInfo
    {
        /// <summary>
        /// 银行客户Id
        /// </summary>
        public int CustomerId { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string CustomerName { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        public bool Sex { get; set; }

        /// <summary>
        /// 年龄
        /// </summary>
        public int Age { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 客户地址Id，外键
        /// </summary>
        public int AddressId { get; set; }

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
