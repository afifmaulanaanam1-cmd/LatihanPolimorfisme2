

Console.WriteLine("----- SIMULASI CHECKOUT -----");
Console.WriteLine("Pilih Metode : ");
Console.WriteLine("1. Bank Transfer \n2. E-Wallet \n3. Kartu Kredit");
Console.Write("Pilihan Anda (1/2/3) : ");
string pilihan = Console.ReadLine();

switch (pilihan)
{
    case "1":
        BankTransfer banktransfer = new BankTransfer();
        banktransfer.Bayar(100000);
        break;
    case "2":
        EWallet ewallet = new EWallet();
        ewallet.Bayar(100000);
        break;
    case "3":
        KartuKredit kartuKredit = new KartuKredit();
        kartuKredit.Bayar(100000);
        break;
    default:
        Console.WriteLine("Pilihan Invalid!!!");
        break;
}

class MetodePembayaran
{
    public virtual void Bayar(int jumlah)
    {
        Console.WriteLine($"Segera lakukan pembayaran sebesar Rp {jumlah}");
    }
}

class BankTransfer : MetodePembayaran
{
    public override void Bayar(int jumlah)
    {
        Console.WriteLine($"Silahkan transfer sejumlah {jumlah} ke nomor rekening 1212");
    }
}

class EWallet : MetodePembayaran
{
    public override void Bayar(int jumlah)
    {
        Console.WriteLine($"Saldo terpotong sejumlah Rp {jumlah}");
    }
}

class KartuKredit : MetodePembayaran
{
    public override void Bayar(int jumlah)
    {
        Console.WriteLine($"Transaksi sejumlah Rp {jumlah} berhasil dilakukan");
    }
}









































