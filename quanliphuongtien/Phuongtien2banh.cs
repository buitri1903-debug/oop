using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanliphuongtien
{
    internal class Phuongtien2banh : phuongtien
    {
        public int Dungtichdongco {  get; set; }
        
        public override void HienThiThongTin()
        {
            base.HienThiThongTin();
            Console.WriteLine($"Dung tích động cơ: {Dungtichdongco}cc");

        }
        public override double chiphi()
        {
            return SoKmDaDi * 50000;
        }
    }
}
