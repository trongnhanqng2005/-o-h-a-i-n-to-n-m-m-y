using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTVN_Buoi03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        double a;
        double b;
        double kq = 0;
        char dau;

        private void btn_1_Click(object sender, EventArgs e)
        {
            txt_ketQua.Text += "1";
        }

        private void btn_2_Click(object sender, EventArgs e)
        {
            txt_ketQua.Text += "2";
        }

        private void btn_3_Click(object sender, EventArgs e)
        {
            txt_ketQua.Text += "3";
        }

        private void btn_4_Click(object sender, EventArgs e)
        {
            txt_ketQua.Text += "4";
        }

        private void btn_5_Click(object sender, EventArgs e)
        {
            txt_ketQua.Text += "5";
        }

        private void btn_6_Click(object sender, EventArgs e)
        {
            txt_ketQua.Text += "6";
        }

        private void btn_7_Click(object sender, EventArgs e)
        {
            txt_ketQua.Text += "7";
        }

        private void btn_8_Click(object sender, EventArgs e)
        {
            txt_ketQua.Text += "8";
        }

        private void btn_9_Click(object sender, EventArgs e)
        {
            txt_ketQua.Text += "9";
        }

        private void btn_0_Click(object sender, EventArgs e)
        {
            txt_ketQua.Text += "0";
        }

        private void btn_dauCong_Click(object sender, EventArgs e)
        {
            dau = '+';
            a = double.Parse(txt_ketQua.Text);
            txt_ketQua.Clear();
        }

        private void btn_dauTru_Click(object sender, EventArgs e)
        {
            dau = '-';
            a = double.Parse(txt_ketQua.Text);
            txt_ketQua.Clear();
        }

        private void btn_dauNhan_Click(object sender, EventArgs e)
        {
            dau = '*';
            a = double.Parse(txt_ketQua.Text);
            txt_ketQua.Clear();
        }

        private void btn_dauChia_Click(object sender, EventArgs e)
        {
            dau = '/';
            a = double.Parse(txt_ketQua.Text);
            txt_ketQua.Clear();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            txt_ketQua.Clear();
        }

        private void btn_dauBang_Click(object sender, EventArgs e)
        {
            PhepTinh pt = new PhepTinh();
            b = double.Parse(txt_ketQua.Text);
            if (dau == '+')
            {
                kq = pt.Cong(a, b);
            }
            else
            {
                if(dau == '-')
                {
                    kq = pt.Tru(a, b);
                }    
                else
                {
                    if (dau == '*')
                    {
                        kq = pt.Nhan(a, b);
                    }    
                    else
                    {
                        if(dau == '/')
                        {
                            kq = pt.Chia(a, b);
                        }    
                        else
                        {
                            MessageBox.Show("Vui lòng nhập dấu");
                        }    
                    }    
                }    
            }
            txt_ketQua.Text = kq.ToString();
        }
    }
}
