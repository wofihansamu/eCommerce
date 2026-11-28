class Program
{

    public static string lines35 = new String('=',35);
    static void Main(string[] args)
    {
        if (!Directory.Exists(Constant.DIR_DATA))
        {
            Directory.CreateDirectory(Constant.DIR_DATA);
        }
        DataFile.LoadAllData();
        while (true) {
            MenuAwal();
        }
    }

    public static void MenuAwal(){
        DataFile.SaveAllData();
        Console.Clear();
        Console.WriteLine("=== Menu Awal ===");
        Console.WriteLine(lines35);
        Console.WriteLine($"= {"1. Login",-31} =");
        Console.WriteLine($"= {"2. Register",-31} =");
        Console.WriteLine($"= {"0. Keluar",-31} =");
        Console.WriteLine(lines35);
        Console.Write("Pilih menu: ");
        int choose = int.TryParse(Console.ReadLine(), out int result) ? result : -1;
        switch (choose){
            case 1:
                Users.Login();
                break;
            case 2:
                Users.Register();
                break;
            case 0:
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine("Pilihan tidak valid. Silakan coba lagi.");
                Console.ReadKey();
                MenuAwal();
                break;
        }
    }

    public static void MenuUtama(){
        DataFile.SaveAllData();
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Menu Utama ===");
            Console.WriteLine(lines35);
            Console.WriteLine($"= {"1. Lihat Produk",-31} =");
            Console.WriteLine($"= {"2. Keranjang",-31} =");
            Console.WriteLine($"= {"3. Checkout",-31} =");
            Console.WriteLine($"= {"4. Riwayat Transaksi",-31} =");
            if(Users.sessionRole=="admin") Console.WriteLine($"= {"5. Kelola Produk (Admin)",-31} =");
            if(Users.sessionRole=="admin") Console.WriteLine($"= {"6. Laporan Penjualan (Admin)",-31} =");
            Console.WriteLine($"= {"0. Logout/Keluar",-31} =");
            Console.WriteLine(lines35);
            Console.Write("Pilih menu: ");
            int choose = int.TryParse(Console.ReadLine(), out int result) ? result : -1;
            switch (choose){
                case 0:
                    MenuAwal();
                    break;
                case 1:
                    Catalog.daftarMenu();
                    break;
                case 2:
                    Cart.List();
                    break;
                case 3:
                    Checkout.Process();
                    break;
                case 4:
                    Transaction.Riwayattransaksi();
                    break;

                case 5:
                    Products.menuProduct();
                    break;
                case 6:
                    Report.GenerateSalesReport();
                    break;
                default:
                    Console.WriteLine("Pilihan tidak valid. Silakan coba lagi.");
                    Console.ReadKey();
                    MenuUtama();
                    break;
            }
        }
    }
}