using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class CongCu : QuanLyThongTinChung
    {
        public string loaiMoHinh { get; set; }
        public int vRam { get; set; }

        public CongCu(string ten, string nhaPhatTrien, double phiDuyTri, string LoaiMoHinh, int Vram) : base(ten, nhaPhatTrien, phiDuyTri)
        {
            loaiMoHinh = LoaiMoHinh;
            vRam = Vram;
        }

        public override void InThongTin()
        {
            base.InThongTin();
            Console.WriteLine($"Loai mo hinh: {loaiMoHinh}\n" +
                              $"vRam toi thieu: {vRam}GB");
            Console.WriteLine("____________________________");
        }
    }
}
