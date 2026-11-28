using System;
class Report
{
    // Transaction hanya menyimpan userId & productId (angka), jadi nama dicari manual lewat loop
    static string getUserNameById(int id)
    {
        for (int i = 0; i < Users.userCount; i++)
        {
            if (Users.userId[i] == id)
            {
                return Users.userName[i];
            }
        }
        return "-";
    }

    static int getUserIndexById(int id)
    {
        for (int i = 0; i < Users.userCount; i++)
        {
            if (Users.userId[i] == id)
            {
                return i;
            }
        }
        return -1;
    }

    static string getProductName(int id)
    {
        int idx = Products.getIndexProductByID(id);
        if (idx == -1)
        {
            return "(produk tidak ada)";
        }
        return Products.name[idx];
    }

    static string getStatus(double profit)
    {
        if (profit > 0) return "Untung";
        if (profit < 0) return "Rugi";
        return "Impas";
    }

    // Menu 6 (Admin): pilihan laporan
    public static void GenerateSalesReport()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Menu Laporan ===");
            Console.WriteLine(Program.lines35);
            Console.WriteLine($"= {"1. Report User",-31} =");
            Console.WriteLine($"= {"2. Report Barang",-31} =");
            Console.WriteLine($"= {"3. Riwayat & Untung/Rugi",-31} =");
            Console.WriteLine($"= {"0. Kembali",-31} =");
            Console.WriteLine(Program.lines35);
            Console.Write("Pilih menu: ");
            int choose = int.TryParse(Console.ReadLine(), out int result) ? result : -1;
            switch (choose)
            {
                case 1:
                    ShowUserReport();
                    Console.ReadLine();
                    break;
                case 2:
                    ShowProductReport();
                    Console.ReadLine();
                    break;
                case 3:
                    ShowTransactionHistory();
                    Console.ReadLine();
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Pilihan tidak valid. Silakan coba lagi.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    // Riwayat transaksi semua pembeli + untung/rugi tiap transaksi
    public static void ShowTransactionHistory()
    {
        Console.Clear();
        Console.WriteLine("=== Riwayat Transaksi & Untung/Rugi ===");
        Console.WriteLine(Program.lines35);

        if (Transaction.transactionCount == 0)
        {
            Console.WriteLine("Belum ada transaksi.");
            return;
        }

        double grandTotal = 0;
        double grandCost = 0;
        int trxCount = 0;
        int i = 0;

        // Satu transaksi bisa punya beberapa baris (1 baris = 1 produk),
        // semua baris dengan transactionId yang sama dihitung sebagai satu transaksi
        while (i < Transaction.transactionCount)
        {
            int trxId = Transaction.transactionId[i];
            Console.WriteLine($"\nTransaksi #{trxId} | {Transaction.date[i]} | Pembeli: {getUserNameById(Transaction.userId[i])}");

            double trxTotal = 0;
            double trxCost = 0;

            while (i < Transaction.transactionCount && Transaction.transactionId[i] == trxId)
            {
                // totalPrice = uang yang dibayar, modal = cost per unit x jumlah
                double lineCost = Transaction.cost[i] * Transaction.quantity[i];
                double lineProfit = Transaction.totalPrice[i] - lineCost;

                Console.WriteLine($"  - {getProductName(Transaction.productId[i])} x{Transaction.quantity[i]} | Jual: Rp{Transaction.totalPrice[i]:N0} | Modal: Rp{lineCost:N0} | {getStatus(lineProfit)}: Rp{Math.Abs(lineProfit):N0}");

                trxTotal += Transaction.totalPrice[i];
                trxCost += lineCost;
                i++;
            }

            double trxProfit = trxTotal - trxCost;
            Console.WriteLine($"  Total: Rp{trxTotal:N0} | {getStatus(trxProfit)}: Rp{Math.Abs(trxProfit):N0}");

            grandTotal += trxTotal;
            grandCost += trxCost;
            trxCount++;
        }

        double grandProfit = grandTotal - grandCost;
        Console.WriteLine();
        Console.WriteLine(Program.lines35);
        Console.WriteLine($"Jumlah transaksi : {trxCount}");
        Console.WriteLine($"Total pendapatan : Rp{grandTotal:N0}");
        Console.WriteLine($"Total modal      : Rp{grandCost:N0}");
        Console.WriteLine($"{getStatus(grandProfit)} bersih     : Rp{Math.Abs(grandProfit):N0}");
    }

    // Laporan per user: diurutkan dari yang paling sering transaksi.
    // Memakai array dalam array (jagged array): tiap user punya array transaksinya sendiri.
    public static void ShowUserReport()
    {
        Console.Clear();
        Console.WriteLine("=== Laporan Per User ===");
        Console.WriteLine(Program.lines35);

        // index array = index user di Users
        int[] trxPerUser = new int[Users.userCount];

        // Tahap 1: hitung jumlah transaksi tiap user (dipakai untuk menentukan panjang array di tahap 2)
        int i = 0;
        while (i < Transaction.transactionCount)
        {
            int trxId = Transaction.transactionId[i];
            int u = getUserIndexById(Transaction.userId[i]);
            if (u != -1) trxPerUser[u]++;

            // lewati semua baris yang transactionId-nya sama (1 transaksi = beberapa baris)
            while (i < Transaction.transactionCount && Transaction.transactionId[i] == trxId)
            {
                i++;
            }
        }

        // Array dalam array:
        // trxIdUser[u]    = array id transaksi milik user u
        // trxTotalUser[u] = array total belanja tiap transaksi milik user u
        int[][] trxIdUser = new int[Users.userCount][];
        double[][] trxTotalUser = new double[Users.userCount][];
        for (int u = 0; u < Users.userCount; u++)
        {
            trxIdUser[u] = new int[trxPerUser[u]];
            trxTotalUser[u] = new double[trxPerUser[u]];
        }

        // Tahap 2: isi array dalam array tersebut
        int[] terisi = new int[Users.userCount]; // jumlah transaksi yang sudah masuk ke array tiap user
        i = 0;
        while (i < Transaction.transactionCount)
        {
            int trxId = Transaction.transactionId[i];
            int u = getUserIndexById(Transaction.userId[i]);
            double trxTotal = 0;

            while (i < Transaction.transactionCount && Transaction.transactionId[i] == trxId)
            {
                trxTotal += Transaction.totalPrice[i];
                i++;
            }

            if (u != -1)
            {
                trxIdUser[u][terisi[u]] = trxId;
                trxTotalUser[u][terisi[u]] = trxTotal;
                terisi[u]++;
            }
        }

        // Total belanja tiap user = jumlah isi array transaksinya
        double[] spendPerUser = new double[Users.userCount];
        for (int u = 0; u < Users.userCount; u++)
        {
            for (int t = 0; t < trxTotalUser[u].Length; t++)
            {
                spendPerUser[u] += trxTotalUser[u][t];
            }
        }

        // kumpulkan index user yang pernah bertransaksi
        int[] urut = new int[Users.userCount];
        int jumlah = 0;
        for (int u = 0; u < Users.userCount; u++)
        {
            if (trxTotalUser[u].Length > 0)
            {
                urut[jumlah] = u;
                jumlah++;
            }
        }

        if (jumlah == 0)
        {
            Console.WriteLine("Belum ada transaksi.");
            return;
        }

        // bubble sort: transaksi terbanyak di depan, kalau sama yang total belanjanya lebih besar
        for (int a = 0; a < jumlah - 1; a++)
        {
            for (int b = 0; b < jumlah - 1 - a; b++)
            {
                int x = urut[b];
                int y = urut[b + 1];
                bool tukar = trxTotalUser[y].Length > trxTotalUser[x].Length ||
                             (trxTotalUser[y].Length == trxTotalUser[x].Length && spendPerUser[y] > spendPerUser[x]);
                if (tukar)
                {
                    urut[b] = y;
                    urut[b + 1] = x;
                }
            }
        }

        for (int n = 0; n < jumlah; n++)
        {
            int u = urut[n];
            Console.WriteLine($"  {n + 1}. {Users.userName[u],-12} | {trxTotalUser[u].Length} transaksi | Total belanja: Rp{spendPerUser[u]:N0}");

            // isi array di dalam array: rincian tiap transaksi milik user ini
            for (int t = 0; t < trxTotalUser[u].Length; t++)
            {
                Console.WriteLine($"       - Transaksi #{trxIdUser[u][t]} : Rp{trxTotalUser[u][t]:N0}");
            }
        }

        Console.WriteLine($"\nPaling sering transaksi: {Users.userName[urut[0]]} ({trxTotalUser[urut[0]].Length}x)");
    }

    // Laporan per barang: diurutkan dari yang paling sering dibeli
    public static void ShowProductReport()
    {
        Console.Clear();
        Console.WriteLine("=== Laporan Per Barang ===");
        Console.WriteLine(Program.lines35);

        // index array = index produk di Products
        int[] timesBought = new int[Products.productCount];
        int[] qtySold = new int[Products.productCount];
        double[] totalSold = new double[Products.productCount];

        for (int i = 0; i < Transaction.transactionCount; i++)
        {
            int p = Products.getIndexProductByID(Transaction.productId[i]);
            if (p == -1) continue;

            timesBought[p]++;
            qtySold[p] += Transaction.quantity[i];
            totalSold[p] += Transaction.totalPrice[i];
        }

        // kumpulkan index produk yang pernah terjual
        int[] urut = new int[Products.productCount];
        int jumlah = 0;
        for (int p = 0; p < Products.productCount; p++)
        {
            if (timesBought[p] > 0)
            {
                urut[jumlah] = p;
                jumlah++;
            }
        }

        if (jumlah == 0)
        {
            Console.WriteLine("Belum ada barang terjual.");
            return;
        }

        // bubble sort: paling sering dibeli di depan, kalau sama yang jumlah terjualnya lebih banyak
        for (int a = 0; a < jumlah - 1; a++)
        {
            for (int b = 0; b < jumlah - 1 - a; b++)
            {
                int x = urut[b];
                int y = urut[b + 1];
                bool tukar = timesBought[y] > timesBought[x] ||
                             (timesBought[y] == timesBought[x] && qtySold[y] > qtySold[x]);
                if (tukar)
                {
                    urut[b] = y;
                    urut[b + 1] = x;
                }
            }
        }

        double grandTotal = 0;
        for (int n = 0; n < jumlah; n++)
        {
            int p = urut[n];
            Console.WriteLine($"  {n + 1}. {Products.name[p],-20} | Harga: Rp{Products.price[p]:N0} | dibeli {timesBought[p]}x | terjual {qtySold[p]} pcs | Total: Rp{totalSold[p]:N0}");
            grandTotal += totalSold[p];
        }

        int top = urut[0];
        Console.WriteLine($"\nTotal penjualan semua barang: Rp{grandTotal:N0}");
        Console.WriteLine($"Paling sering dibeli: {Products.name[top]} ({timesBought[top]}x, terjual {qtySold[top]} pcs, Total: Rp{totalSold[top]:N0})");
    }
}