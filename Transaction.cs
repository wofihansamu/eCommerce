class Transaction {
    
    const int MAX_TRX_COUNT = 100;
    public static string[] date = new string[MAX_TRX_COUNT];
    public static int[] transactionId = new int[MAX_TRX_COUNT];
    public static int[] userId = new int[MAX_TRX_COUNT];
    public static int[] productId = new int[MAX_TRX_COUNT];
    public static int[] quantity = new int[MAX_TRX_COUNT];
    public static double[] discount = new double[MAX_TRX_COUNT];
    public static double[] cost = new double[MAX_TRX_COUNT];
    public static double[] retail = new double[MAX_TRX_COUNT];
    public static double[] totalPrice = new double[MAX_TRX_COUNT];

    public static int transactionCount = 0;


    public static void addTransaction(int trxId, int trxUserId, int trxProductId, int trxQty, double trxDiscount, double trxCost, double trxRetail, double trxTotal)
    {
        DateTime now = DateTime.Now;
        date[transactionCount] = now.ToString();
        transactionId[transactionCount] = trxId;
        userId[transactionCount] = trxUserId;
        productId[transactionCount] = trxProductId;
        quantity[transactionCount] = trxQty;
        discount[transactionCount] = trxDiscount;
        cost[transactionCount] = trxCost;
        retail[transactionCount] = trxRetail;
        totalPrice[transactionCount] = trxTotal;
        transactionCount++;
    }

    public static int getIndexTrxById(int trxId)
    {
        if (transactionCount > 0)
        {
            for (int i = 0; i < transactionCount; i++)
            {
                if (transactionId[i] == trxId)
                {
                    return i;
                }
            }

        }
        return Constant.KOSONG;
    }

    public static void Riwayattransaksi()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("==== Riwayat Transaksi ====");

            // Array sementara untuk menyimpan ID transaksi unik milik user yang login
            int[] userTrxIds = new int[MAX_TRX_COUNT];
            string[] userTrxDates = new string[MAX_TRX_COUNT];
            int userTrxCount = 0;

            for (int i = 0; i < transactionCount; i++)
            {
                if (userId[i] == Users.sessionUserId)
                {
                    // Cek apakah transactionId ini sudah masuk ke daftar unik
                    bool isExist = false;
                    for (int j = 0; j < userTrxCount; j++)
                    {
                        if (userTrxIds[j] == transactionId[i])
                        {
                            isExist = true;
                            break;
                        }
                    }

                    if (!isExist)
                    {
                        userTrxIds[userTrxCount] = transactionId[i];
                        userTrxDates[userTrxCount] = date[i];
                        userTrxCount++;
                    }
                }
            }

            if (userTrxCount == 0)
            {
                Console.WriteLine("Belum ada riwayat transaksi.");
                Console.WriteLine("\nTekan Enter untuk kembali...");
                Console.ReadLine();
                return;
            }

            // Menampilkan nomor urut dan tanggal transaksi
            for (int i = 0; i < userTrxCount; i++)
            {
                Console.WriteLine($"{i + 1}. Tanggal Transaksi: {userTrxDates[i]} (ID: TRX{userTrxIds[i]:D3})");
            }

            Console.WriteLine("0. Kembali");
            Console.Write("\nPilih nomor urut transaksi untuk melihat detail: ");
            int pilih = int.TryParse(Console.ReadLine(), out int pil) ? pil : -1;

            if (pilih == 0)
            {
                return;
            }
            else if (pilih >= 1 && pilih <= userTrxCount)
            {
                int selectedTrxId = userTrxIds[pilih - 1];
                string selectedDate = userTrxDates[pilih - 1];
                TampilkanDetailTransaksi(selectedTrxId, selectedDate);
            }
            else
            {
                Console.WriteLine("Nomor urut tidak valid!");
                Console.ReadLine();
            }
        }
    }

    private static void TampilkanDetailTransaksi(int trxId, string trxDate)
    {
        Console.Clear();
        Console.WriteLine("==== Detail Transaksi ====");
        Console.WriteLine($"ID Transaksi : TRX{trxId:D3}");
        Console.WriteLine($"Tanggal      : {trxDate}");
        Console.WriteLine("-----------------------------------------");

        double totalBelanja = 0;
        double totalDiskon = 0;

        for (int i = 0; i < transactionCount; i++)
        {
            if (transactionId[i] == trxId && userId[i] == Users.sessionUserId)
            {
                int prodIdx = Products.getIndexProductByID(productId[i]);
                string namaProduk = prodIdx != Constant.KOSONG ? Products.name[prodIdx] : "(Produk dihapus)";

                Console.WriteLine($"- {namaProduk}");
                Console.WriteLine($"  Qty: {quantity[i]} x Rp{retail[i]:N0} = Rp{totalPrice[i]:N0}");
                if (discount[i] > 0)
                {
                    Console.WriteLine($"  Diskon item: -Rp{discount[i]:N0}");
                }

                totalBelanja += totalPrice[i];
                totalDiskon += discount[i];
            }
        }

        double totalAkhir = totalBelanja - totalDiskon;
        Console.WriteLine("-----------------------------------------");
        Console.WriteLine($"Total Belanja : Rp{totalBelanja:N0}");
        Console.WriteLine($"Total Diskon  : Rp{totalDiskon:N0}");
        Console.WriteLine($"Total Bayar   : Rp{totalAkhir:N0}");
        Console.WriteLine("\nTekan Enter untuk kembali ke daftar riwayat...");
        Console.ReadLine();
    }
}