using System;
using System.Collections.Generic;
using System.Linq;

namespace Basic07_LINQ
{
    //LINQ
    internal class Program
    {
        static void Main(string[] args)
        {
            //new Keyword_yield();

            #region Linq（语言集成查询）
            //Linq查询技术针对的对象：1、对象集合 2、数据库 3、XML
            //Linq有两种形式：1、查询表达式（看起来像SQL）2、查询方法（扩展方法）

            /*#region 匿名类（好比数据库查询出来的数据生成的临时表，一张表的部分信息或者多个表的组合信息）
            string name = "张三";
            var zs = new { Name = name, Age = 20, Salary = 4500 };
            var employ = new[]
            {
                new { Name = name, Age = 20, Salary = 4500 },
                new { Name = "李四", Age = 35, Salary = 4500 },
                new { Name = "王五", Age = 20, Salary = 4500 },
            };
            foreach (var item in employ)
            {
                Console.WriteLine(item.Name);
            }
            #endregion*/

            /*  查询语法类似于数据库的SQL（结构化查询语言）
             * from <range variable> in <IEnumerable<T> or IQueryable<T> Collection>
             * <Standard Query Operators> <lambda expression>
             * <select or groupBy operator> <result formation>
             */

            #region 示例
            //// 字符串集合
            //IList<string> stringList = new List<string>() {
            //    "C# Tutorials",
            //    "VB.NET Tutorials",
            //    "Learn C++",
            //    "MVC Tutorials" ,
            //    "Java"
            //};

            //// LINQ查询语法，查询表达式根据yield知识点，延迟执行
            //var result = from s in stringList
            //             where s.Contains("Tutorials")
            //             select s;

            ////这里中途可能会对stringList数据修改处理

            //foreach (var item in result) //这里才执行
            //{
            //    Console.WriteLine(item);
            //}
            ////方法语法（把查询表达式换成方法表达式）
            //var result2 = stringList.Where(s => s.Contains("Tutorials"));
            #endregion

            #region 示例2
            // 学生集合
            IList<Student> studentList = new List<Student>() {
                new Student() { StudentID = 1, StudentName = "John", Age = 13} ,
                new Student() { StudentID = 2, StudentName = "Moin",  Age = 21 } ,
                new Student() { StudentID = 3, StudentName = "Bill",  Age = 18 } ,
                new Student() { StudentID = 4, StudentName = "Ram" , Age = 20} ,
                new Student() { StudentID = 5, StudentName = "Ron" , Age = 15 }
            };
            // LINQ查询语法找出青少年学生
            var teenAgerStudent = from s in studentList
                                  where s.Age > 12 && s.Age < 20
                                  select s;
            // LINQ方法语法找出青少年学生
            var teenAgerStudents = studentList.Where(s => s.Age > 12 && s.Age < 20)
                                              .ToList<Student>();// ToList立即执行
            teenAgerStudents.ForEach(s => s.showInfo());
            #endregion

            #region 示例3——let关键字，from嵌套
            IList<Student2> studentList2 = new List<Student2>() {
                new Student2() { StudentID = 1, StudentName = "John", Scores =new double[] { 99,56,70} } ,
                new Student2() { StudentID = 2, StudentName = "Moin",  Scores =new double[] { 39,56,74} } ,
                new Student2() { StudentID = 3, StudentName = "Bill",  Scores =new double[] { 92,26,70} } ,
                new Student2() { StudentID = 4, StudentName = "Ram" , Scores =new double[] { 79,56,83} } ,
                new Student2() { StudentID = 5, StudentName = "Ron" , Scores =new double[] { 19,56,71} }
            };
            var result5 = from stu in studentList2
                          from score in stu.Scores //类似于foreach嵌套
                          where score > 90
                          select new { Name = stu.StudentName, Score = score };
            foreach (var item in result5)
            {
                Console.WriteLine($"{item.Name}---{item.Score}");
            }
            var result6 = from stu in studentList2
                          let Average = stu.Scores.Average() //let将其声明为新的变量
                          where Average >= 30
                          select new
                          {
                              stu.StudentName,
                              Average,
                              Level = Average > 60 ? "良好" : Average > 30 ? "及格" : "不及格"
                          };
            foreach (var item in result6)
            {
                Console.WriteLine($"{item.StudentName}---{item.Average}---{item.Level}");
            }
            #endregion

            #region 分组 group by
            IList<Student3> studentList3 = new List<Student3>() {
                new Student3() { StudentID = 1, StudentName = "John", Scores =new double[] { 99,56,70} , Major = "自动化"} ,
                new Student3() { StudentID = 2, StudentName = "Moin",  Scores =new double[] { 39,56,74} , Major = "上位机"} ,
                new Student3() { StudentID = 3, StudentName = "Bill",  Scores =new double[] { 92,26,70} , Major = "软件工程"} ,
                new Student3() { StudentID = 6, StudentName = "David",  Scores =new double[] { 92,26,70} , Major = "软件工程"} ,
                new Student3() { StudentID = 4, StudentName = "Ram" , Scores =new double[] { 79,56,83} , Major = "物流"} ,
                new Student3() { StudentID = 5, StudentName = "Ron" , Scores =new double[] { 19,56,71},Major = "机械"},
                new Student3() { StudentID = 8, StudentName = "Amy" , Scores =new double[] { 79,86,91},Major = "机械"}
            };
            var result7 = from stu in studentList3
                          group stu by stu.Major;
            foreach (var group in result7)
            {
                Console.WriteLine(group.Key);//类似键值对
                foreach (var item in group)
                {
                    item.showInfo();
                }
            }
            var result8 = studentList3.GroupBy(stu => stu.Major);
            foreach (var group in result8)
            {
                Console.WriteLine(group.Key);//类似键值对
                foreach (var item in group)
                {
                    item.showInfo();
                }
            }
            var result9 = from stu in studentList3
                          let Average = stu.Scores.Average() //let将其声明为新的变量
                          let Level = Average > 60 ? "良好" : Average > 30 ? "及格" : "不及格"
                          group stu by Level into stugroups
                          from stugroup in stugroups
                          select stugroup;
            foreach (var item in result9)
            {
                Console.Write($"结果：");
                item.showInfo();
            }
            var result10 = from stu in studentList3
                           group stu by stu.Major into gps
                           let Count = gps.Count()
                           where Count > 2
                           select gps;


            #endregion

            #region orderby子句排序 descending:降序   ascending：升序（默认）
            IList<Student3> studentList4 = new List<Student3>() {
                new Student3() { StudentID = 1, StudentName = "John", Scores =new double[] { 99,56,70} , Major = "自动化"} ,
                new Student3() { StudentID = 2, StudentName = "Moin",  Scores =new double[] { 39,56,74} , Major = "上位机"} ,
                new Student3() { StudentID = 3, StudentName = "Bill",  Scores =new double[] { 92,26,70} , Major = "软件工程"} ,
                new Student3() { StudentID = 6, StudentName = "David",  Scores =new double[] { 92,26,70} , Major = "软件工程"} ,
                new Student3() { StudentID = 4, StudentName = "Ram" , Scores =new double[] { 79,56,83} , Major = "物流"} ,
                new Student3() { StudentID = 5, StudentName = "Ron" , Scores =new double[] { 19,56,71},Major = "机械"},
                new Student3() { StudentID = 8, StudentName = "Amy" , Scores =new double[] { 79,86,91},Major = "机械"}
            };
            var result11 = from stu in studentList4
                           orderby stu.Scores.Sum() descending
                           select stu;
            var result12 = studentList4.OrderByDescending(stu => stu.Scores.Sum());
            foreach (var item in result11)
            {
                Console.WriteLine($"{item.StudentName}---{item.Scores.Sum()}");
            }
            #endregion

            #region from子句
            /*char[] UpperCase = { 'A', 'B', 'C' };
            char[] LowerCase = { 'a', 'b', 'c' };
            //模拟多表查询
            var result3 = from u in UpperCase
                          from l in LowerCase
                          where char.ToLower(u) == l
                          select new { Upper = u, Lower = l };//生成匿名类
            foreach (var item in result3)
            {
                Console.WriteLine($"{item.Upper}---{item.Lower}");
            }*/
            #endregion

            #region 常用扩展方法
            int[] dousl = { 2, 4, 66, 7, 2, 23, 4, 5 };
            var r1 = dousl.Sum(x => x * 2);
            var r2 = dousl.Count(x => x % 2 == 0);//满足偶数的个数
            var r3 = dousl.Where(x => x > 6).Count();
            var r4 = dousl.Any(x => x > 20);//只要有一个元素满足条件，返回true
            var r5 = dousl.All(x => x > 0);//判断每个元素是否全都满足条件
            var r6 = dousl.Where(x => x > 19).FirstOrDefault();//有就返回第一个，没有就类型默认值
            var r7 = dousl.Skip(2);//跳过2个元素
            var r8 = dousl.Skip(1).Take(3).OrderBy(x => x);
            //用Skip和Take对数据库结果进行分页查询
            //假设每页10个元素，要求跳过2页进入第三页
            int currentPage = 3, perPageNum = 10;
            var r9 = dousl.Skip(perPageNum * (currentPage - 1))//跳过前2页
                .Take(perPageNum);//取perPageNum个元素
            var r10 = dousl.Distinct();//去重
            #endregion
            #endregion
        }
    }

    class Student
    {
        public int StudentID { get; set; }
        public string StudentName { get; set; }
        public int Age { get; set; }
        public void showInfo() => Console.WriteLine($"学号{StudentID}，" +
            $"姓名{StudentName}，年龄{Age}");
    }
    class Student2
    {
        public int StudentID { get; set; }
        public string StudentName { get; set; }
        public double[] Scores { get; set; }
        public void showInfo() => Console.WriteLine($"学号{StudentID}，" +
            $"姓名{StudentName}，成绩{Scores}");
    }
    class Student3
    {
        public int StudentID { get; set; }
        public string StudentName { get; set; }
        public double[] Scores { get; set; }
        public string Major { get; set; }
        public void showInfo() => Console.WriteLine($"学号{StudentID}，" +
            $"姓名{StudentName}，专业{Major}");
    }
}
