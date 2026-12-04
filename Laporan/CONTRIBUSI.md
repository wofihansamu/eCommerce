# Kontribusi Anggota Kelompok

Dokumen ini memetakan kontribusi setiap anggota kelompok berdasarkan **username git** dan **class/file** yang dibuat atau dikerjakan di dalam proyek **eCommerce Console**.

## Daftar Kontributor & Class yang Dikerjakan

| No | Username Git | Class / File yang Dikerjakan |
|----|--------------|------------------------------|
| 1 | `wofihansamu` | `Program`, `Users`, `Products`, `Cart`, `DataFile`, `Constant` |
| 2 | `cardenesya` | `Catalog`, `Checkout`, `Products` (sebagian), `Program` (sebagian) |
| 3 | `zico285akbar-stack` | `Report`, `Program` (sebagian) |
| 4 | `matthewkartawijaya95-source` | `Transaction` |
| 5 | `wofi-uph` | (aktivitas merge PR, tanpa perubahan class utama) |

## Rincian Kontribusi per Class

| Class | Kontributor (Username Git) | Keterangan |
|-------|----------------------------|------------|
| `Program` | `wofihansamu`, `cardenesya`, `zico285akbar-stack` | `wofihansamu` sebagai pembuat awal & pengembang utama; `cardenesya` dan `zico285akbar-stack` turut merevisi (integrasi checkout/catalog, integrasi menu laporan). |
| `Users` | `wofihansamu` | Seluruh pengembangan class `Users` (login, register, session, seed data). |
| `Products` | `wofihansamu`, `cardenesya` | `wofihansamu` sebagai pengembang utama; `cardenesya` turut menambahkan fitur produk. |
| `Catalog` | `cardenesya`, `wofihansamu` | `cardenesya` sebagai pengembang utama (katalog, pencarian, sorting); `wofihansamu` turut merevisi. |
| `Cart` | `wofihansamu` | Seluruh pengembangan class `Cart` (add, list, edit qty, hapus). |
| `Checkout` | `cardenesya` | `cardenesya` sebagai pengembang utama (voucher, struk, trxId, try/catch pada proses checkout). |
| `Transaction` | `matthewkartawijaya95-source`, `wofihansamu` | `matthewkartawijaya95-source` sebagai pembuat awal class `Transaction` (riwayat transaksi); `wofihansamu` turut merevisi. |
| `Report` | `zico285akbar-stack`, `wofihansamu` | `zico285akbar-stack` sebagai kontributor utama class `Report` (report user & barang, riwayat & untung/rugi); `wofihansamu` melakukan rollback pada tahap awal. |
| `DataFile` | `wofihansamu` | Seluruh pengembangan class `DataFile` (load/save data ke file). |
| `Constant` | `wofihansamu` | Seluruh pengembangan class `Constant` (konstanta & path file). |

## Ringkasan Kontribusi per Anggota

| Username Git | Class/File Dikerjakan | Jumlah Class |
|--------------|-----------------------|--------------|
| `wofihansamu` | `Program`, `Users`, `Products`, `Catalog`, `Cart`, `Report`, `Transaction`, `DataFile`, `Constant` | 9 |
| `cardenesya` | `Catalog`, `Checkout`, `Products`, `Program` | 4 |
| `zico285akbar-stack` | `Report`, `Program` | 2 |
| `matthewkartawijaya95-source` | `Transaction` | 1 |
| `wofi-uph` | — | 0 |

> Catatan:
> - Identitas kontributor diidentifikasi dari **author email** pada riwayat commit git.
> - Beberapa nama author (`wofi`, `Wofi Hansamu`, `wofihansamu`) mengacu pada akun yang sama (`wofihansamu@gmail.com`), sehingga digabung menjadi satu kontributor `wofihansamu`.
> - `wofi-uph` tercatat atas aktivitas merge pull request, bukan pembuatan class secara langsung.