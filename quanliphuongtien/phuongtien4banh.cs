using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanliphuongtien
{
    internal class phuongtien4banh : phuongtien
    {
        public int Sochongoi { get; set; }
        public override void HienThiThongTin()
        {
            base.HienThiThongTin();
            Console.WriteLine($"Số chỗ ngồi của xe là: {Sochongoi}");

        }
        public override double chiphi()
        {
            double dongia = 0;
            if (Sochongoi == 4)
            {
                dongia = 65000;
            }
            else if (Sochongoi > 4)
            {
                dongia = 70000;
            }
            return  (SoKmDaDi * 75000 + dongia);
        }

    }
}
