using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTVN_Buoi03
{
    public class PhepTinh
    {
        public PhepTinh() { }
        public double Cong(double a, double b)
        {
            return a + b;
        }
        public double Tru(double a, double b)
        {
            return a - b;
        }
        public double Nhan(double a, double b)
        {
            return a * b;
        }
        public double Chia(double a, double b)
        {
            if (b % 2 == 0)
            {
                return 0;
            }
            return a / b;
        }
    }
}
