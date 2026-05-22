using System:

    public void CetakRiwayat()
    {
        Console.WriteLine("1. " + JenisTiket +
                          " | " + JumlahTiket + "jumlah" +
                          " | " + tanggalKunjungan);
    }
}
 
list<string> RiwayatTiket = new List<string>();

class Program
{
    static void Main(string[] args)
    {
        TiketWeekend weekend = new TiketWeekend(
            "Feri",
            "TW001",
            "Roller Coaster",
            225000,
            500000
        );

        tiket.TampilInfo();

        Console.WriteLine("Total Tiket: Rp " +
            tiket.HitungTotalTiket(4));

        RiwayatTiket riwayat = new RiwayatTiket(
            "Weekend",
            4,
            "19-10-2025"
        );

        riwayat.CetakRiwayat();
    }
}