using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanliphuongtien
{
    internal class phuongtiennuoc: phuongtien
    {
        public string LoaiThuyen { get; set; }

        public override void HienThiThongTin()
        {
            base.HienThiThongTin();
            Console.WriteLine($"Loại thuyền: {LoaiThuyen}");
        }

        public override double chiphi()
        {
            double dongia = 0;

            if (LoaiThuyen.ToLower() == "chở hàng")
            {
                dongia = 50000; 
            }
            else if (LoaiThuyen.ToLower() == "du lịch")
            {
                dongia = 80000; 
            }
            else
            {
                dongia = 60000;
            }

            return (SoKmDaDi * 60000 + dongia);
        }
    }
}
