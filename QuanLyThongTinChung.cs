using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class QuanLyThongTinChung
    {
        public string ten { get; set; }
        public string nhaPhatTrien { get; set; }
        public double phiDuyTri { get; set; }

        public QuanLyThongTinChung() { }

        public QuanLyThongTinChung(string ten, string nhaPhatTrien, double phiDuyTri)
        {
            this.ten = ten;
            this.nhaPhatTrien = nhaPhatTrien;
            this.phiDuyTri = phiDuyTri;
        }

        public double TinhNguyenGia( int sothang)
        {
            return phiDuyTri * sothang;
        }

        public double ApDungGiamGia(int soThang, double phanTramGiam)
        {
            double tong = phiDuyTri * soThang;
            return tong - (tong * phanTramGiam / 100);
        }

        public virtual void InThongTin()
        {
            Console.WriteLine($"Ten: {ten}\n" +
                              $"Nha Phat Trien: {nhaPhatTrien} \n" +
                              $"Phi Duy Tri: {phiDuyTri}");
        }
    }
}
