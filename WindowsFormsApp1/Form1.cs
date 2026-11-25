using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// Loads the G代码.NC file from the application's current directory and displays its content in the text box.
        /// </summary>
        /// <param name="sender">The object that raised the click event.</param>
        /// <param name="e">The event data associated with the click.</param>
        private void button1_Click(object sender, EventArgs e)
        {
            //  Environment.CurrentDirectory定位到当前项目bin\Debug文件夹
            string path = Environment.CurrentDirectory + @"\G代码.NC";
            //每个组件就是一个类，Name是其中一个属性，值为textBox1
            textBox1.Text = File.ReadAllText(path);
            textBox3.Text = sender.ToString();
        }
        /// <summary>
        /// 显示X和Y按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
            MatchCollection collection = Regex.Matches(textBox1.Text, @"[X|Y]-?\d+\.\d+");
            foreach (Match item in collection)
            {
                textBox2.AppendText(item.Value + "\r\n");
            }
            textBox3.Text = sender.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
