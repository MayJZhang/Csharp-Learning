using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Basic03_KeyWordStatement
{
    //  正则表达式。为了从字符串中找出需要的数据，而string提供的方法不够用的时候
    internal class Regular_Expression
    {
        //基础语法常用元字符
        /*  符号	    含义	
         *  .	    任意字符（单行模式含换行）	
         *  \d	数字，等价于 [0-9]	
         *  \D	非数字的字符，等价于 [^0-9]，字符集取反
         *  \w	字母、数字、下划线	
         *  \W	非单词字符	
         *  \s	空白（空格、tab、换行）	
         *  \S	非空白	
         *  ^	字符串开头（多行模式：行开头）	
         *  $	字符串结尾（多行模式：行结尾）	
         *  *	0 次或多次	
         *  +	1 次或多次	
         *  ?	0 次或 1 次；紧跟在 *+ 后面 = 非贪婪	{n}	恰好 n 次	
         *  {n,}	至少 n 次	
         *      \d{3,} 3个及以上的数字 
         *  {n,m}	n~m 次，尽可能多的匹配（贪婪的）
         *      \d{3,6} 3到6位数字
         *  ()	捕获分组	
         *  (?:)	非捕获分组，只分组不捕获	
         *  []	字符集 [abc]，匹配其中任意一个元素 a/b/c	
         *  |   或 a(b|d)c   abc或adc
        ************************************************/
        /*  贪婪 vs 非贪婪：
         * "<a>1</a><b>2</b>"
         *  <.+> → 贪婪，匹配全部 <a>1</a><b>2</b>
         *  <.+?> → 非贪婪，依次匹配 <a>1</a>、<b>2</b>
         **********************************************/
        /*  特殊元字符：. \ + * ? [ ] ( ) { } | ^ $，这些不能直接匹配，需要加反斜杠转义 “\”
         *  示例：想要匹配一个点 “.”，正则写 \.，C# 字符串：@"\."
         */

        public Regular_Expression()
        {
            /*while (true)
            {
                Console.WriteLine("请输入一串字符");
                string input = Console.ReadLine();
                bool isNoNumber = Regex.IsMatch(input, @"^H[^0-9]+$");//H开头且从头到尾不能有数字,+表示至少匹配一次
                bool isTelephone = Regex.IsMatch(input, @"[0-9]{11}");//11位数字
                bool isAAbbb = Regex.IsMatch(input, @"A{2}b{3}");// 2个A3个b
                bool isABCBCBC = Regex.IsMatch(input, @"A(BC){3}");// ()分组
                bool isABorC3 = Regex.IsMatch(input, @"A(B|C){3}");// ()分组 |表示或 ABBB/ACCC/ABCC/ABBC/ABCB/ACBC/ACCB/ACBB
                bool is3number = Regex.IsMatch(input, @"[3-6][2-7][1-9]");//三位数字每一个的范围不一样
                bool isOK = Regex.IsMatch(input, @"[a-zA-Z0-9]");// 大小写字母+数字
                bool isSpace = Regex.IsMatch("fdsafs\ndsaf\r", @"\s"); // 匹配空白字符，空格制表换行
                Regex.IsMatch(" a ba  ab", @"\ba\b");   //  a的两边都有边界

                if (isSpace)
                {
                    Console.WriteLine("有空白字符");
                    MatchCollection collection = Regex.Matches(input, ".");
                    foreach (Match item in collection)
                    {
                        Console.WriteLine(item.Success + item.Value);
                    }
                    break;
                }
            }*/
            //练习题
            #region 练习题
            //// 匹配m开头，e结尾的单词
            //string str2 = "make maze and manage to m123e me measure mawenm it";
            //MatchCollection collection1 = Regex.Matches(str2, @"\bm[a-z]*e\b");
            //foreach (Match item in collection1)
            //{
            //    Console.WriteLine(item.Value);
            //}

            ////  替换掉多余空格 Repalce
            //string str3 = "Hello  word, My   name      is   Leo";
            //string res = Regex.Replace(str3, @"\s", " ");
            //Console.WriteLine(str3);
            //Console.WriteLine(res);

            ////  输入一个IP地址，判断是否是网址
            //// 0-255
            //while (true)
            //{
            //    Console.WriteLine("请输入一个网址");
            //    string input = Console.ReadLine();
            //    if (Regex.IsMatch(input,
            //        @"^((\d|[1-9]\d|1\d{2}|2[0-4]\d|25[0-5])\.){3}(\d|[1-9]\d|1\d{2}|2[0-4]\d|25[0-5])$"))
            //    {

            //    }
            //}

            ////  判断用户名和QQ号是否有效并给出对应的提示信息
            ////  要求：
            ////  用户名必须由字母、数字、下划线构成且长度在6-20个字符之间
            ////  QQ号是5-12位数字且首位不能为0
            //while (true)
            //{
            //    string user = Console.ReadLine();
            //    if (Regex.IsMatch(user, @"^[a-zA-Z0-9_]{6,20}$"))
            //    {

            //    }
            //}

            //while (true)
            //{
            //    string qq = Console.ReadLine();
            //    if (Regex.IsMatch(qq, @"^[1-9]\d{4,11}$"))
            //    {

            //    }
            //}
            #endregion


            //匹配指定结果 Rx success = 的结果的对应数值，把数值提取出来
            /*string[] lines = File.ReadAllLines("E:\\26034\\wexinCache\\xwechat_files\\wxid_ip3et7sexz6f22_33bb\\msg\\file\\2026-11\\新建文本文档.txt");
            foreach (var line in lines)
            {
                //Console.WriteLine("!!!");
                if (Regex.IsMatch(line, @"Rx success ="))
                {
                    Match result = Regex.Match(line, @"Rx success = (?<value>.+)");
                    Console.WriteLine(result.Groups["value"]);
                }
            }
*/
            //判断是否是合法日期格式。并且提取年 月 日的值（使用正则表达式的提取组）
            //2008-08-08、2008-8-8、2008年08月08日、2008/08/08、2008/8/8都是合法的
            // 月（1-12）日（1-31）
            while (true)
            {
                Console.WriteLine("请输入日期");
                string date = Console.ReadLine();
                Match result = Regex.Match(date,
                    @"^(?<year>[1-9]\d{3})(-|/|年)(?<month>0?[1-9]|1[0-2])(-|/|月)(?<day>0?[1-9]|[1-2]\d|3[01])日?$");
                if (result.Success)
                {
                    Console.WriteLine("年:" + result.Groups["year"]);
                    Console.WriteLine("月:" + result.Groups["month"]);
                    Console.WriteLine("日:" + result.Groups["day"]);
                    break;
                }
            }
        }
    }
}
