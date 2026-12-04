# Laporan Pemenuhan System Requirement

Dokumen ini memeriksa apakah setiap **requirement teknis** yang diwajibkan sudah diimplementasikan di dalam proyek **eCommerce Console**, beserta lokasi (class/method) implementasinya. Requirement yang belum diimplementasikan ditandai **"Belum"** beserta penjelasan singkatnya.

## Ringkasan Status

| No | Requirement Teknis | Status | Lokasi Implementasi |
|----|--------------------|--------|---------------------|
| 1 | Three parallel arrays | ✅ Sudah | `Users`, `Products`, `Cart`, `Transaction` |
| 2 | One jagged array | ✅ Sudah | `Report.ShowUserReport` (`int[][]`, `double[][]`) |
| 3 | One two-dimensional array | ✅ Sudah | `Users.Login` (`string[,] loginAttempts`) |
| 4 | Linear search | ✅ Sudah | `Users.getIndexUserByName`, `Products.getIndexProductByID`, dst. |
| 5 | Binary search | ✅ Sudah | `Products.BinSearch` (`Products.cs:44-66`) |
| 6 | One hand-written sort | ✅ Sudah | `Catalog.menuProduct` (bubble sort), `Report` (bubble sort) |
| 7 | Two text files | ✅ Sudah | `Constant.cs` (4 file `.txt`) |
| 8 | Twelve or more methods | ✅ Sudah | 47 method (lihat `FUNGSI.md`) |
| 9 | Three exception types | ✅ Sudah | `DataFile.cs`, `Products.cs`, `Checkout.cs` (6+ jenis exception) |

**Total: 9 dari 9 requirement sudah terpenuhi.**

---

## 1. Three Parallel Arrays — ✅ Sudah

Array paralel (beberapa array yang indeksnya merepresentasikan record yang sama) diimplementasikan pada setiap entity.

| Class | File | Array Paralel |
|-------|------|---------------|
| `Users` | `Users.cs:5-13` | `userId[]`, `userName[]`, `userPassword[]`, `role[]` |
| `Products` | `Products.cs:6-13` | `productId[]`, `name[]`, `price[]`, `cost[]`, `category[]`, `stock[]` |
| `Cart` | `Cart.cs:5-8` | `userId[]`, `productId[]`, `productQty[]` |
| `Transaction` | `Transaction.cs:4-14` | `date[]`, `transactionId[]`, `userId[]`, `productId[]`, `quantity[]`, `discount[]`, `cost[]`, `retail[]`, `totalPrice[]` |

> Indeks yang sama pada tiap array mewakili satu record. Pola ini juga dieksploitasi oleh `DataFile` (melalui `Array[] kolom*`) untuk membaca/menulis record ke file teks.

---

## 2. One Jagged Array — ✅ Sudah

Array **jagged** (array-of-array) diimplementasikan pada method `Report.ShowUserReport`.

| Deklarasi | File & Baris | Keterangan |
|-----------|--------------|------------|
| `int[][] trxIdUser = new int[Users.userCount][];` | `Report.cs:172` | Tiap user punya array ID transaksinya sendiri. |
| `double[][] trxTotalUser = new double[Users.userCount][];` | `Report.cs:173` | Tiap user punya array total belanja per transaksinya sendiri. |

Panjang sub-array tiap user ditentukan oleh jumlah transaksi milik user tersebut, sehingga panjang antar sub-array dapat berbeda-beda (karakteristik khas jagged array).

> Catatan: `DataFile.cs:4-37` mendeklarasikan `Array[] kolomUser`, `kolomProduct`, dll. Namun `Array[]` (array satu dimensi bertipe base class `System.Array`) **bukan** jagged array. Jagged array secara teknis adalah array-of-array yang tiap elemennya berupa array (mis. `int[][]`), seperti pada `Report.ShowUserReport` di atas.

---

## 3. One Two-Dimensional Array — ✅ Sudah

Array **dua dimensi persegi panjang** (rectangular) diimplementasikan pada method `Users.Login`.

| Deklarasi | File & Baris | Keterangan |
|-----------|--------------|------------|
| `string [,] loginAttempts = new string[MAX_LOGIN_FAIL, 2];` | `Users.cs:78` | Mencatat maksimal 3 percobaan login gagal: kolom 0 = waktu percobaan, kolom 1 = username yang dicoba. |

Jika user gagal login sebanyak 3 kali, isi array dua dimensi ini ditampilkan kembali sebagai rekap semua percobaan sebelum kembali ke menu awal.

> Catatan: `DataFile.cs:4-37` mendeklarasikan `Array[] kolomUser`, `kolomProduct`, dll. Namun `Array[]` (array satu dimensi bertipe base class `System.Array`) **bukan** jagged array maupun array dua dimensi; requirement two-dimensional array dipenuhi oleh `string[,]` di atas.

---

## 4. Linear Search — ✅ Sudah

Pencarian sekuensial (linear) diimplementasikan pada beberapa method berikut:

| Method | File & Baris | Keterangan |
|--------|--------------|------------|
| `Users.getIndexUserByName` | `Users.cs:35-49` | Mencari user berdasarkan nama. |
| `Users.Login` | `Users.cs:88` | Memeriksa kecocokan password dengan `userPassword[foundIndex]`. |
| `Products.getIndexProductByID` | `Products.cs:68-82` | Mencari produk berdasarkan ID (via binary search, lihat bagian 5). |
| `Transaction.getIndexTrxById` | `Transaction.cs:32-46` | Mencari transaksi berdasarkan ID. |
| `Cart.AddToCart` | `Cart.cs:9-27` | Menelusuri item keranjang untuk cek produk sudah ada. |
| `Catalog.byCategory` | `Catalog.cs:37-55` | Menelusuri kategori unik secara sekuensial. |
| `Catalog.search` | `Catalog.cs:178-186` | Mencari produk berdasarkan kata kunci. |

---

## 5. Binary Search — ✅ Sudah

Pencarian biner diimplementasikan pada method `Products.BinSearch` dan dipakai oleh `Products.getIndexProductByID`.

| Method | File & Baris | Keterangan |
|--------|--------------|------------|
| `Products.BinSearch` | `Products.cs:44-65` | Binary search pada array terurut `productId`, mengembalikan indeks atau `Constant.KOSONG` (-1). |
| `Products.getIndexProductByID` | `Products.cs:68-82` | Memanggil `BinSearch(productId, id, productCount)` untuk mencari produk berdasarkan ID. |

---

## 6. One Hand-Written Sort — ✅ Sudah

Sorting yang ditulis tangan (bukan memakai `Array.Sort`) berupa **bubble sort** diimplementasikan pada:

| Method | File & Baris | Algoritma |
|--------|--------------|-----------|
| `Catalog.menuProduct` | `Catalog.cs:271-283` | Bubble sort, mengurutkan indeks produk berdasarkan nama. |
| `Report.ShowUserReport` | `Report.cs:231-246` | Bubble sort, mengurutkan user dari yang paling sering bertransaksi (tie-break: total belanja). |
| `Report.ShowProductReport` | `Report.cs:303-318` | Bubble sort, mengurutkan produk dari yang paling sering dibeli (tie-break: jumlah pcs terjual). |

---

## 7. Two Text Files — ✅ Sudah

Program membaca dan menulis **4 file teks** (lebih dari cukup memenuhi minimal 2 file). Path file dideklarasikan di `Constant.cs:5-8`.

| No | Konstanta | Path File |
|----|-----------|-----------|
| 1 | `Constant.FILE_USERS` | `./data/users.txt` |
| 2 | `Constant.FILE_PRODUCTS` | `./data/products.txt` |
| 3 | `Constant.FILE_TRANSACTION` | `./data/transaction.txt` |
| 4 | `Constant.FILE_CART` | `./data/cart.txt` |

File-file tersebut dibaca via `DataFile.loadData` dan ditulis via `DataFile.saveData`.

---

## 8. Twelve or More Methods — ✅ Sudah

Terpenuhi. Total terdapat **47 method** di seluruh class (lihat `FUNGSI.md` untuk rincian lengkap).

| Class | Jumlah Method |
|-------|---------------|
| `Program` | 3 |
| `Users` | 7 |
| `Products` | 9 |
| `Catalog` | 4 |
| `Cart` | 5 |
| `Checkout` | 2 |
| `Transaction` | 2 |
| `Report` | 9 |
| `DataFile` | 6 |
| **Total** | **47** |

---

## 9. Three Exception Types — ✅ Sudah

Penanganan **exception** sudah diimplementasikan menggunakan `try/catch` dengan lebih dari tiga jenis exception yang berbeda, tersebar di `DataFile.cs`, `Products.cs`, dan `Checkout.cs`.

### Jenis Exception yang Ditangani

| No | Jenis Exception | Lokasi | Keterangan |
|----|-----------------|--------|------------|
| 1 | `DirectoryNotFoundException` | `DataFile.cs:120` | Folder tujuan tidak ditemukan (saveData). |
| 2 | `UnauthorizedAccessException` | `DataFile.cs:126, 181` | Tidak ada izin baca/tulis file atau file read-only. |
| 3 | `IOException` | `DataFile.cs:132, 174` | Gagal baca/tulis file (file sedang dipakai, disk penuh). |
| 4 | `ArgumentException` | `DataFile.cs:138` | Nama/path file tidak valid. |
| 5 | `FormatException` | `Products.cs:113, 131` | Input ID produk bukan angka bulat. |
| 6 | `Exception` | `DataFile.cs:144, 188`, `Products.cs:118, 136`, `Checkout.cs:118` | Catch-all sebagai pengaman terakhir. |

> Requirement "three exception types" **terpenuhi**, bahkan melebihi — total terdapat **5 jenis exception spesifik** (`DirectoryNotFoundException`, `UnauthorizedAccessException`, `IOException`, `ArgumentException`, `FormatException`; belum termasuk `Exception` sebagai catch-all) yang ditangani secara eksplisit, tersebar di `DataFile.cs`, `Products.cs`, dan `Checkout.cs`.

---

## Kesimpulan

Dari **9 requirement teknis** yang diwajibkan, **semua (9) requirement sudah terpenuhi**.

| Status | Requirement |
|--------|-------------|
| ✅ Sudah | Parallel arrays, jagged array, two-dimensional array, linear search, binary search, hand-written sort, text files, 12+ methods, exception handling |