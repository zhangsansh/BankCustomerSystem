using System;

namespace Model
{
    public class AddressInfo
    {
        /// <summary>
        /// 银行客户地址Id，自动编号
        /// </summary>
        public int AddressId { get; set; }

        /// <summary>
        /// 省份，没有单独开表
        /// </summary>
        public string ProvinceName { get; set; }

        /// <summary>
        /// 城市，没有单独开表
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 区域，没有单独开表
        /// </summary>
        public string Area { get; set; }

        /// <summary>
        /// 地址详情，可以拼接上省份，城市，区域
        /// </summary>
        public string DetailAddress { get; set; }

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
