using System;

abstract class TiketWisata
{
    private string namaPengunjung;
    private string idTiket;
    private string WahanaUtama;

    {
        this.namaPengunjung = namaPengunjung;
        this.idTiket = idTiket;
        this.WahanaUtama = WahanaUtama;
    }

public string NamaPengunjung
    {
        get { return namaPengunjung; }
        set { namaPengunjung = value; }
    }

    public string idTiket
    {
        get { return idTiket; }
        set { idTiket = value; }
    }

    public string WahanaUtama
    {
        get { return WahanaUtama; }
        set { WahanaUtama = value; }
    }
public void TampilInfo()
{
    Console.WriteLine("Pengunjung: " + namaPengunjung +
                      " | Tiket: " + idTiket +
                      " | Wahana: " + WahanaUtama);
}

public abstract double HitungTotalTiket(int HargaMasuk);



