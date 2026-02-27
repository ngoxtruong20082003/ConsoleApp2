namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Manager manager = new Manager();
            int choice;

            do
            {
                Console.WriteLine("____________Quan Ly Thong Tin_______________");
                Console.WriteLine("1. Them pham mem thiet ke");
                Console.WriteLine("2. Them cong cu / pham mem");
                Console.WriteLine("3. Hien thi toan bo kho pham mem");
                Console.WriteLine("4. Tim kiem theo ten");
                Console.WriteLine("5. Loc pham mem theo Vram");
                Console.WriteLine("6. Tinh chi phi thue pham mem");
                Console.WriteLine("0. Thoat");
                Console.WriteLine("_____________________________________________\n");
                Console.WriteLine("Nhap lua chon: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Ten: ");
                        string ten1 = Console.ReadLine();

                        Console.Write("Nha phat trien: ");
                        string npt1 = Console.ReadLine();

                        Console.Write("Phi duy tri / thang: ");
                        if(!double.TryParse(Console.ReadLine(), out double phi1))
                        {
                            break;
                        }
                        Console.WriteLine("Nhap khong hop le!");

                        Console.Write("Phien ban: ");
                        string pb = Console.ReadLine();

                        Console.Write("Ho tro luu tru dam may (true/false): ");
                        bool cloud = bool.Parse(Console.ReadLine());

                        manager.Add(new PhanMemThietKe(ten1, npt1, phi1, pb, cloud));

                        break;

                    case 2:
                        Console.Write("Ten: ");
                        string ten2 = Console.ReadLine();
                        Console.Write("Nha phat trien: ");
                        string npt2 = Console.ReadLine();

                        Console.Write("Phi duy tri / thang: ");
                        if (!double.TryParse(Console.ReadLine(), out double phi2))
                        {
                            break;
                        }
                        Console.WriteLine("Nhap khong hop le!");

                        Console.Write("Loai mo hinh: ");
                        string loai = Console.ReadLine();

                        Console.Write("VRAM toi thieu: ");
                       
                        if(!int.TryParse(Console.ReadLine(),out int vram))
                        {
                            return;
                        }
                        Console.WriteLine("Nhap khong hop le!");

                        manager.Add(new CongCu(ten2, npt2, phi2, loai, vram));
                        break;

                    case 3:
                        manager.ShowAll();
                        break;

                    case 4:
                        Console.Write("Nhap ten can tim: ");
                        string key = Console.ReadLine();
                        var ketQua = manager.TimTheoTen(key);
                        foreach (var pm in ketQua)
                        { pm.InThongTin(); }
                        break;

                    case 5:
                        Console.Write("Nhap VRAM may: ");
                        if(!int.TryParse(Console.ReadLine(), out int myVram))
                        {
                            return;
                        }
                        Console.WriteLine("Nhap khong hop le!");

                        var ds = manager.LocTheoVram(myVram);
                        foreach (var c in ds)
                        { c.InThongTin(); }
                        break;

                    case 6:
                        XuLyTinhChiPhi(manager);
                        break;

                    case 0:
                        return;
                        break;

                }


            } while (choice != 0);
        }

        static void XuLyTinhChiPhi(Manager manager)
        {
            int soThang;

            while (true)
            {
                Console.Write("Nhap so thang: ");
                if (int.TryParse(Console.ReadLine(), out soThang) && soThang > 0 )
                    break;

                Console.WriteLine("So thang khong hop le!");
            }

            while (true)
            {
                Console.WriteLine("1. Tong phi khong giam gia");
                Console.WriteLine("2. Tong phi co giam gia");
                Console.Write("Chon: ");

                int luaChon;

                if (!int.TryParse(Console.ReadLine(), out luaChon))
                {
                    Console.WriteLine("Lua chon khong hop le!");
                    continue;
                }

                switch (luaChon)
                {
                    case 1:
                        double tong1 = manager.TinhTongChiPhi(soThang);
                        Console.WriteLine("Tong phi: " + tong1 + " VND");
                        return;

                    case 2:
                        double giamGia;

                        while (true)
                        {
                            Console.Write("Nhap muc giam gia (0-100%): ");
                            if (double.TryParse(Console.ReadLine(), out giamGia)
                                && giamGia >= 0 && giamGia <= 100)
                                break;

                            Console.WriteLine("Giam gia khong hop le!");
                        }

                        double tong2 = manager.TinhTongChiPhiGiamGia(soThang, giamGia);
                        Console.WriteLine("Tong phi sau giam: " + tong2 + " VND");
                        return;

                    default:
                        Console.WriteLine("Lua chon khong hop le!");
                        break;
                }
            }
        }
    }
}
