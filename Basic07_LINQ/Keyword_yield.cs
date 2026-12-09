using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic07_LINQ
{
    //yield关键字
    internal class Keyword_yield
    {
        //yield两种形式
        /*
         * yield return expr;  // 产出一个元素，然后"暂停"
         * yield break;        // 提前结束整个迭代
         */

        //含 yield 的方法叫迭代器方法，它的返回类型必须是以下之一：
        //IEnumerable / IEnumerable<T>
        //IEnumerator / IEnumerator<T>

        public static IEnumerable<int> numbers()
        {
            Console.WriteLine("开始执行");
            yield return 1; //暂停点，第一次暂停。后面的不执行
            Console.WriteLine("第一次恢复");//恢复后从这里开始执行
            yield return 2; //  然后继续暂停
            Console.WriteLine("第二次恢复");//第二次恢复后从这里开始执行
            yield return 3; // 然后第三次暂停
            //迭代器第4次MoveNext()恢复，执行这一行
            Console.WriteLine("执行结束"); 
        }

        public Keyword_yield()
        {
            //这里调用了迭代器方法但 != 执行了方法体
            var seq = numbers(); //什么都没执行，方法体没跑
            //Console.WriteLine(seq.Count()); //如果使用了Count、ToList这种方法，本身是会遍历的
            int time = 0;
            foreach (var item in seq) //这里才开始执行numbers方法体
            {// 代码第四次恢复的时候MoveNext()已经没有下一个元素了，返回false
                time++; //所以循环体内的代码不再执行，最终是3
                Console.WriteLine(item);
            }
            Console.WriteLine($"迭代次数{time}"); //所以这里是3
        }
    }
}
