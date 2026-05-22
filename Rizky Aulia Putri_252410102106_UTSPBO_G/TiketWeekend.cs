using System;

class TiketWeekend : TiketWisata
{
    private double biayaTerusanWahana;
    private double JumlahTiket;

    public TiketWeekend(string namaPengunjung,
                       string idTiket,
                       string WahanaUtama,
                       double biayaTerusanWahana,
                       double JumlahTiket)
        : base(namaPengunjung, idTiket, WahanaUtama)
    {
        this.biayaTerusanWahana = biayaTerusanWahana;
        this.JumlahTiket = JumlahTiket;
    }

    public override double HitungTotalTiket(int HargaMasuk)
    {
        return ( JumlahTiket * HargaMasuk) + biayaTerusanWahana;
    }
}
