using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanliphuongtien
{
    class Program
    {
        public static void TestPhuongtien4banh()
        {
            
            phuongtien4banh xe4cho = new phuongtien4banh()
            {
                Id = "Z001",
                Hangxe = "Ferrary",
                Color = "Đen",
                namsanxuat = new DateTime(2020, 1, 1),
                tinhtrangxe = "Đang sử dụng",
                SoKmDaDi = 2000,    
                Sochongoi = 4
            };

            
            phuongtien4banh xe7cho = new phuongtien4banh()
            {
                Id = "O002",
                Hangxe = "Kia",
                Color = "Trắng",
                namsanxuat = new DateTime(2019, 1, 1),
                tinhtrangxe = "Đang sử dụng",
                SoKmDaDi = 1500,
                Sochongoi = 7
            };

            Console.WriteLine("=== THÔNG TIN XE Ô TÔ XỊN ===");
            xe4cho.HienThiThongTin();
            Console.WriteLine($"Chi phí: {xe4cho.chiphi()} VND\n");

            Console.WriteLine("=== THÔNG TIN XE Ô TÔ CHƯA XỊN ===");
            xe7cho.HienThiThongTin();
            Console.WriteLine($"Chi phí: {xe7cho.chiphi()} VND\n");


        }
        public static void TestPhuongtien2banh()
        {
            Phuongtien2banh xemay1 = new Phuongtien2banh()
            {
                Id = "S011",
                Hangxe = "Honda",
                Color = "Tím",
                namsanxuat = new DateTime(2021, 6, 20),
                tinhtranghdxe = "Đang hoạt động",
                tinhtrangxe = "Cần bảo dưỡng",
                SoKmDaDi = 120,
                Dungtichdongco = 30

            };
            Phuongtien2banh xemay2 = new Phuongtien2banh()
            {
                Id = "S036",
                Hangxe = "Vespa",
                Color = "Đen",
                namsanxuat = new DateTime(2024, 6, 18),
                tinhtranghdxe = "Đang hoạt động",
                tinhtrangxe = "Hư hỏng nặng",
                SoKmDaDi = 120,
                Dungtichdongco = 110
            };
            Console.WriteLine("=== THÔNG TIN XE MÁY HONDA ===");
            xemay1.HienThiThongTin();
            Console.WriteLine($"Chi phí: {xemay1.chiphi()} VND\n");

            Console.WriteLine("=== THÔNG TIN XE MÁY VESPA ===");
            xemay2.HienThiThongTin();
            Console.WriteLine($"Chi phí: {xemay2.chiphi()} VND\n");


        }
        public static void TestPhuongTienNuoc()
        {
            phuongtiennuoc thuyenChoHang = new phuongtiennuoc()
            {
                Id = "T001",
                Hangxe = "Vinashin",
                Color = "Xanh",
                namsanxuat = new DateTime(2015, 5, 20),
                tinhtranghdxe = "Đang hoạt động",
                tinhtrangxe = "Cần bảo dưỡng",
                SoKmDaDi = 120,
                LoaiThuyen = "chở hàng"
            };

            phuongtiennuoc thuyenDuLich = new phuongtiennuoc()
            {
                Id = "T002",
                Hangxe = "SaigonTourist",
                Color = "Trắng",
                namsanxuat = new DateTime(2018, 1, 1),
                tinhtranghdxe = "Đang hoạt động",
                tinhtrangxe= "Nguyên vẹn",
                SoKmDaDi = 80,
                LoaiThuyen = "du lịch"
            };

            Console.WriteLine("=== THÔNG TIN THUYỀN CHỞ HÀNG ===");
            thuyenChoHang.HienThiThongTin();
            Console.WriteLine($"Chi phí: {thuyenChoHang.chiphi()} VND\n");

            Console.WriteLine("=== THÔNG TIN THUYỀN DU LỊCH ===");
            thuyenDuLich.HienThiThongTin();
            Console.WriteLine($"Chi phí: {thuyenDuLich.chiphi()} VND\n");
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("================THÔNG TIN PHƯƠNG TIỆN ĐƯỜNG THỦY================");
            TestPhuongTienNuoc();
            Console.WriteLine("==================THÔNG TIN PHƯƠNG TIỆN 2 BÁNH==================");
            TestPhuongtien2banh();
            Console.WriteLine("==================THÔNG TIN PHƯƠNG TIỆN 4 BÁNH==================");
            TestPhuongtien4banh();

        }
    }
}
