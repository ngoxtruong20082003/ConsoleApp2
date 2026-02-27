using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class PhanMemThietKe : QuanLyThongTinChung
    {
        public string phienBan { get; set; }
        public bool luuTruDamMay { get; set; }

        public PhanMemThietKe(string ten, string nhaPhatTrien, double phiDuyTri, string PhienBan, bool LuutruDamMay) : base(ten, nhaPhatTrien, phiDuyTri)
        {
            phienBan = PhienBan;
            luuTruDamMay = LuutruDamMay;
        }

        public override void InThongTin()
        {
            base.InThongTin();
            Console.WriteLine($"Phien Ban: {phienBan} \n" +
                              $"Luu tru dam may: {(luuTruDamMay ? "Yes" : "No")}");
            Console.WriteLine("_________________________________");
        }
    }
}
