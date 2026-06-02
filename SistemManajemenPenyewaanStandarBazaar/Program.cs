List<Stand> stands = new List<Stand>
{
    new StandOutdoor ("Outdoor 1", 450000),
    new StandOutdoor ("Outdoor 2", 500000),
    new StandIndoor ("Indoor 1 ", 600000),
    new StandIndoor ("Indoor 2 ", 700000),
    new StandPremium ("Premium 1", 1800000),
    new StandPremium ("Premium 2", 2000000)
};

while (true)
{
    Console.Clear();

    Console.WriteLine("=== Moklet Expo Management Center ===");
    Console.WriteLine("Daftar Stand Tersedia");

    foreach (Stand stand in stands)
    {
        if (stand.IsAvailable == true)
        {
            stand.DisplayInfo();
        }
        
    }

    Console.WriteLine("\nPilih menu: ");
    Console.WriteLine("1. Sewa Stand\n2. Akhiri Sewa Stand\n3. Keluar");
    Console.Write("Pilih Menu: ");
    string pilihan = Console.ReadLine();

    if (pilihan == "1")
    {
        Console.Write("Masukan nama stand: ");
        string nama_stand = Console.ReadLine();

        var cariStand = stands.FirstOrDefault(cs => string.Equals(cs.NamaStand, nama_stand, StringComparison.OrdinalIgnoreCase));
        if (cariStand == null)
        {
            Console.WriteLine("Stand tidak ditemukan.");
        }

        else if (!cariStand.IsAvailable)
        {
            Console.WriteLine("Stand sedang tidak tersedia");
        }

        else
        {
            Console.Write("Masukan jumlah hari: ");
            int hari = int.Parse(Console.ReadLine());

            Console.WriteLine();

            double totalSewa = cariStand.HitungTotal(hari);

            Console.WriteLine($"Total biaya = {totalSewa}");

            Console.WriteLine();

            cariStand.UbahStatus();

            Console.WriteLine($"Stand {nama_stand} berhasil disewakan selama {hari} hari");

            Console.WriteLine();

            

        }
    }

    else if (pilihan == "2")
    {
        Console.WriteLine("\nDaftar Stand yang Sedang Disewakan");

        var standDisewa = stands.Where(s => !s.IsAvailable);

        foreach (var stand in standDisewa)
        {
            stand.DisplayInfo();
        }

        Console.Write("Masukan nama stand: ");
        string nama_stand = Console.ReadLine();

        var cariStand = stands.FirstOrDefault(cs => string.Equals(cs.NamaStand, nama_stand, StringComparison.OrdinalIgnoreCase));
        if (cariStand == null)
        {
            Console.WriteLine("Stand tidak ditemukan.");
        }

        else if (!cariStand.IsAvailable)
        {
            Console.WriteLine($"Stand ditemukan: {cariStand.NamaStand} | Rp {cariStand.HargaSewaPerHari:N0} / hari");

            Console.WriteLine();

            cariStand.UbahStatus();
            Console.WriteLine($"Sewa stand {nama_stand} berhasil diakhiri");
        }

        else 
        {
            Console.WriteLine("Stand masih kosong");
        }
    }

    else if (pilihan == "3")
    {
        Console.WriteLine("Terima kasih...");
        break;
    }

    else
    {
        Console.WriteLine("Pilihan tidak valid");
    }

    Console.WriteLine("Tekan ENTER...");
    Console.ReadLine();
}

class Stand
{
    protected string _namaStand;
    protected double _hargaSewaPerHari;
    protected bool _isAvailable;
    

    public Stand(string namaStand, double hargaSewaPerHari)
    {
        _namaStand = namaStand;
        _hargaSewaPerHari = hargaSewaPerHari;
        _isAvailable = true;
    }

    public string NamaStand
    {

        get { return _namaStand; }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                Console.WriteLine("Nama tidak boleh kosong");
            }

            else
            {
                _namaStand = value;
            }
        }
    }

    public double HargaSewaPerHari
    {
        get { return _hargaSewaPerHari; }
        set
        {
            if (_hargaSewaPerHari > 0)
            {
                _hargaSewaPerHari = value;
            }

            else
            {
                Console.WriteLine("Nilai harus lebih besar dari 0");
            }
        }
    }

    public bool IsAvailable
    {
        get { return _isAvailable; }
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"{_namaStand}      | Rp {_hargaSewaPerHari:N0} / hari     | {(_isAvailable ? "Tersedia" :"Tidak Tersedia")}");
    }

    public void UbahStatus()
    {
        _isAvailable = !_isAvailable;
    }

    public virtual double HitungTotal(int jumlahHari)
    {
        return HargaSewaPerHari * jumlahHari;
    }
}

class StandOutdoor : Stand
{
    protected double _biayaTenda;

    public StandOutdoor(string namaStand, double hargaSewaPerHari) : base(namaStand, hargaSewaPerHari)
    {
        _biayaTenda = 75000;
    }

    public double BiayaTenda
    {
        get { return _biayaTenda; }
    }

    public override double HitungTotal(int jumlahHari)
    {
        return base.HitungTotal(jumlahHari) + (BiayaTenda * jumlahHari);
    }
}

class StandIndoor : Stand
{
    protected double _biayaListrik;

    public StandIndoor(string namaStand, double hargaSewaPerHari) : base(namaStand, hargaSewaPerHari)
    {
        _biayaListrik = 100000;
    }

    public double Listrik
    {
        get { return _biayaListrik; }
    }

    public override double HitungTotal(int jumlahHari)
    {
        return base.HitungTotal(jumlahHari) + (Listrik * jumlahHari);
    }
}

class StandPremium : Stand
{
    protected double _biayaKeamanan;

    public StandPremium(string namaStand, double hargaSewaPerHari) : base(namaStand, hargaSewaPerHari)
    {
        _biayaKeamanan = 300000;
    }

    public double BiayaKeamanan
    {
        get { return _biayaKeamanan; }
    } 

    public override double HitungTotal(int jumlahHari)
    {
        return base.HitungTotal(jumlahHari) + BiayaKeamanan;
    }
}