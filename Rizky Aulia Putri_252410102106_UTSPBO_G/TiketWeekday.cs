using System;

    public abstract double HitungTotalTiket(int HargaMasuk);
}

class TiketWeekday : TiketWisata
{
    private double HargaMasuk;

    public TiketWeekday(string namaPengunjung,
                       string idTiket,
                       string WahanaUtama,
                       double JumlahTiket)
        : base(namaPengunjung, idTiket, WahanaUtama)
    {
        this.HargaMasuk = HargaMasuk;
    }

    public override double HitungTotalTiket(int HargaMasuk)
    {
        return JumlahTiket * HargaMasuk;
    }
}





