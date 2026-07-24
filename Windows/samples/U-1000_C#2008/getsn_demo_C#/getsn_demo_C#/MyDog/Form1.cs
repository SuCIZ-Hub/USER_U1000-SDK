using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;


/*
		GetSn(unsigned long* pSn, unsigned long* pulCount);

	*** 功能说明：
    *** 此函数用于获得机器上的加密锁的序列号, 可在InitiateLock之前使用
	*** 参数说明：
    *** pSn：指向获取序列号的ULONG数组(如果在C#中，则数据类型对应为int或uint);
	*** pulCount：pSn数组的大小;

	*** 当pSn == NULL时, 如果函数成功,pulCount返回存放序列号时pSn数组需要的大小;
	*** 当pSn != NULL时, 如果函数失败，且返回 LYF_BUFFER_TOO_SMALL, 表示pSn过小，pulCount返回pSn需要的数组大小;
	*** 如果函数成功，pSn获得机器上存在的加密锁序列号的数组;
	*** 返回值：
    *** 返回值非0表示函数执行成功，否则参考错误列表。LYFGetLastError()返回错误号
*/





namespace MyDog
{
    public partial class Form1 : Form
    {
       
        public Form1()
        {
            InitializeComponent();
            uint Serial, mini = 1;//管理密码的情况下mini先给任意值  
            ulong rett;
			// ulong SerialNum=0;
			uint[] SerialNum = new uint[10];
			ulong SerialCount = 10;

            unsafe
            {
                //多个加密狗同时存在时，现在想要分别取出多个加密狗的序列号,如 “20050304”这种格式的序列号
                rett = class_newcdllt.GetSn(ref SerialNum[0],ref SerialCount);
				for (ulong i=0; i < SerialCount; i++)
				{
					textBox1.AppendText(SerialNum[i].ToString() + System.Environment.NewLine);
//					textBox1.AppendText(SerialNum[i].ToString() + "\r\n");

				}


			}
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
