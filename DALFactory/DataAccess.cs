using System;
using System.Configuration;
using System.Reflection;

namespace DALFactory
{
    /// <summary>
    /// DAL抽象工厂，主要用来生成各种DAL，让BLL层和DAL不见面，两层之间达到解耦的目的
    /// 如果在这里创建对象报错，请检查app.config里是否修改了<add key="DAL"></add> 
    /// </summary>
    public sealed class DataAccess
    {
        // 读取app.config中配置的DAL的程序集路径
        private static readonly string assemblyPath = ConfigurationManager.AppSettings["DAL"];

        #region CreateObject 
        /// <summary>
        /// 使用缓存创建DAL对象，主要为了提升创建DAL时性能。每一次创建DAL后，如果缓存中没有存储此DAL，会把DAL缓存一下，以便下次再次创建时，不用重新创建，而从缓存中取，从而提升性。
        /// </summary>
        /// <param name="assemblyPath">程序集路径</param>
        /// <param name="classNamespace">命令空间</param>
        /// <returns>DAL对象</returns>
        private static object CreateObject(string assemblyPath, string classNamespace)
        {
            // 先从缓存中取某个DAL实例，如果为null，说明缓存中还没有存储过此DAL实例。
            object objType = DataCache.GetCache(classNamespace);
            if (objType == null)
            {
                try
                {
                    // Assembly程序集，它的Load()方法专门用来加载程序集，必须保证UI层bin/debug下有此程序集，且还得有此程序的间接引用的其他程序，如DBUtility。
                    // Assembly.Load()加载程序集。
                    // CreateInstance()创建DAL实例。Instance实例， 相当于CustomerInfoDAL abc = new CustomerInfoDAL()
                    objType = Assembly.Load(assemblyPath).CreateInstance(classNamespace);
                    DataCache.SetCache(classNamespace, objType);// 写入缓存
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);// 记录错误日志
                }
            }
            return objType;
        }
        #endregion

        #region 泛型生成
        /// <summary>
        /// 创建数据层接口。T是某个DAL实现的接口类型。
        /// 如果你要传递ICustomerInfo接口类型，说明你要创建CustomerInfoDAL的实例。
        /// 原来生成一个DAL实例如：CustomerInfoDAL customerInfoDAL = new CustomerInfoDAL();
        /// 现在DALFatctory也没有依赖SQLServerDAL，说明不能直接实例化，也没有依赖SQLServerDAL的接口层IDAL。
        /// 所以使用泛型来代替接口层中的类型。
        /// </summary>
        public static T CreateDAL<T>(string className)
        {
            // 拿到某个DAL的完整命名空间：程序集.类名
            // 如：要创建CustomerInfoDAL实例， SQLServerDAL.CustomerInfoDAL
            string classNamespace = assemblyPath + "." + className;
            // CreateObject()根据程序集名称和某个DAL完整的命名空间来创建DAL实例的。
            object objType = CreateObject(assemblyPath, classNamespace);
            // 强转成某个DAL实现的接口类型。
            return (T)objType;
        }
        #endregion

    }
}
