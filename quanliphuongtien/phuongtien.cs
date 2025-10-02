using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanliphuongtien
{
    internal abstract class phuongtien
    {
        public string Id { get; set; }
        public string Hangxe { get; set; }
        public string Color {  get; set; }
        public DateTime namsanxuat {  get; set; }
        public string tinhtranghdxe { get; set; }
        public string tinhtrangxe {  get; set; }
        public double SoKmDaDi { get; set; }
        public virtual void HienThiThongTin()
        {
            Console.WriteLine($"ID: {Id}, Hãng: {Hangxe}, Màu: {Color}, Năm SX: {namsanxuat.Year},Tình trạng hoạt động của xe: {tinhtranghdxe} , Tình trạng: {tinhtrangxe}");
        }
        public virtual void kthoatdongxe()
        {
            Console.WriteLine($"Tình trạng hoạt động của xe: {tinhtranghdxe}!");        
        }
        public virtual void kttinhtrangxe()
        {
            Console.WriteLine($"Tình trạng bảo dưỡng của xe {tinhtrangxe}!");
        }
        public abstract double chiphi();

        
    }


}

