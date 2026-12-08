using System;
using System.Collections.Generic;
using System.Linq;

namespace Basic04_Function
{
    //拓展方法知识点
    //目的：在不侵入原类型的前提下为其增加调用形式上的实例方法
    //只有在using对应的namespace后才可见，否则调用不到。
    //所以一般建议放在专门的命名空间
    internal class Function_Extensions
    {
    }
    //要点：静态类的静态方法
    //方法第一个参数使用 this 修饰表示拓展的目标类型
    public static class DateTimeExtensions // 给DateTime做一个拓展
    {
        /// <summary>
        /// 日期汉化拓展方法
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static string ToChineseDate(this DateTime dateTime)
            => dateTime.ToString("yyyy年-MM月-dd日");

        /*Main方法中调用示例
         * DateTime.Now.ToChineseDate();
         */


        public static IEnumerable<T> MyWhere<T>(this IEnumerable<T> values, Func<T, bool> func)
        {
            IEnumerable<T> values1 = (IEnumerable<T>)values.ToArray().Clone();
            foreach (var item in values1)
            {
                if (func?.Invoke(item) ?? true)
                {
                    //yield
                }
            }
            return values1;
        }
    }


}
