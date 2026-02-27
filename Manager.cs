using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Manager
    {
        public List<QuanLyThongTinChung> danhsach = new List<QuanLyThongTinChung>();

        public void Add(QuanLyThongTinChung quanLyThongTin)
        {
            danhsach.Add(quanLyThongTin);
        }

        public void ShowAll()
        {
            foreach(QuanLyThongTinChung quanLyThongTin in danhsach)
            {
                quanLyThongTin.InThongTin();
            }
        }

        public List<QuanLyThongTinChung> TimTheoTen(string name)
        {
            List<QuanLyThongTinChung> ketqua = new List<QuanLyThongTinChung>();
            
            foreach(QuanLyThongTinChung quanLyThongTin in danhsach)
            {
                if(quanLyThongTin.ten.ToLower().Contains(name.ToLower()))
                {
                    ketqua.Add(quanLyThongTin);
                }
            }
            return ketqua;
        }

        public List<CongCu> LocTheoVram(int vram)
        {
            List<CongCu> ketqua = new List<CongCu>();

            foreach(QuanLyThongTinChung quanLyThongTin in danhsach)
            {
                if(quanLyThongTin is CongCu)
                {
                    CongCu congCu = (CongCu)quanLyThongTin;

                    if(congCu.vRam <=  vram)
                    {
                        ketqua.Add(congCu);
                    }
                }
            }
            return ketqua;
        }

        public double TinhTongChiPhi(int soThang)
        {
            double tong = 0;

            foreach (QuanLyThongTinChung quanLyThongTin in danhsach)
            {
                tong += quanLyThongTin.TinhNguyenGia(soThang);
            }

            return tong;
        }

        public double TinhTongChiPhiGiamGia(int soThang, double giam)
        {
            double tong = 0;

            foreach (QuanLyThongTinChung quanLyThongTin in danhsach)
            {
                tong += quanLyThongTin.ApDungGiamGia(soThang, giam);
            }

            return tong;
        }
    }
}
