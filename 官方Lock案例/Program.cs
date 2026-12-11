using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 官方Lock案例
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var account = new Account(1000);//初始余额1000
            var tasks = new Task[100];//开100个线程并发操作余额
            for (int i = 0; i < tasks.Length; i++)
            {
                tasks[i] = Task.Run(() => Update(account));//每次执行完余额+10
            }
            Task.WaitAll(tasks);//等待100个线程全部执行完成
            Console.WriteLine($"Account's balance is {account.GetBalance()}");
            // Output:确保余额不会因为竞态并发而导致可能数据丢失
            // Account's balance is 2000 
        }

        static void Update(Account account)
        {
            decimal[] amounts = { 0, 2, -3, 6, -2, -1, 8, -5, 11, -6 };
            foreach (var amount in amounts)
            {
                if (amount >= 0)
                {
                    account.Credit(amount);
                }
                else
                {
                    account.Debit(Math.Abs(amount));
                }
            }
        }
    }
    public class Account
    {
        // Use `object` in versions earlier than C# 13
        private readonly object _balanceLock = new object();
        private decimal _balance;

        public Account(decimal initialBalance) => _balance = initialBalance;

        public decimal Debit(decimal amount)
        {
            if (amount < 0)
            {   //借记方金额不能为负数
                throw new ArgumentOutOfRangeException(nameof(amount), "The debit amount cannot be negative.");
            }

            decimal appliedAmount = 0;
            //lock 语句 - 确保对共享资源的独占访问
            lock (_balanceLock) //每次线程走到这先看里面是否已经有线程
            {
                //如果没人就上锁执行，有人就排队等待
                if (_balance >= amount)
                {
                    _balance -= amount;
                    appliedAmount = amount;
                }
            }//大括号执行结束，开锁，后面的线程进来
            return appliedAmount;
        }

        public void Credit(decimal amount)
        {
            if (amount < 0)
            {
                //授信金额不能为负数。
                throw new ArgumentOutOfRangeException(nameof(amount), "The credit amount cannot be negative.");
            }

            lock (_balanceLock)
            {
                _balance += amount;
            }
        }

        public decimal GetBalance()
        {
            lock (_balanceLock)
            {
                return _balance;
            }
        }
    }
}
