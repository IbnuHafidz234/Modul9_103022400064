
using System.Numerics;
using static Modul9_103022400064.Transfer;

namespace Modul9_103022400064
{
    class Program
    {
        static void Main(string[] args)
        {
            BankTransferConfig BankTransfer = new BankTransferConfig();

            Config currentConf = BankTransfer.conf;
            if (currentConf.lang == "en")
            {
                Console.Write("Please insert the amount of money to transfer: ");
            }
            else if (currentConf.lang == "id")
            {
                Console.Write("Masukkan jumlah uang yang akan di transfer: ");
            }
            int transferAmount = int.Parse(Console.ReadLine());
            int transferFee = 0;
            if (transferAmount < currentConf.transfer.threshold)
            {
                transferFee = currentConf.transfer.low_fee;
            }
            else
            {
                transferFee = currentConf.transfer.high_fee;
            }
            int transferTotal = transferAmount + transferFee;

            if (currentConf.lang == "en")
            {
                Console.WriteLine($"Transfer fee = {transferFee}");
                Console.WriteLine($"Total Amount = {transferTotal}");
                Console.WriteLine($"Select transfer method:");
            }
            else if (currentConf.lang == "id")
            {
                Console.WriteLine($"Biaya Transfer = {transferFee}");
                Console.WriteLine($"Total Biaya = {transferTotal}");
                Console.WriteLine($"Pilih metode transfer:");
            }

            // Ngeprint pilihan
            for (int i = 0; i < currentConf.methods.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {currentConf.methods[i]}");
            }
            int pilihan = int.Parse(Console.ReadLine()) - 1;
            string transferMethod = currentConf.methods[pilihan];

            if (currentConf.lang == "en")
            {
                Console.Write($"Please type '{currentConf.confirmation.en}' to confirm the transaction: ");
                string konfirmasi = Console.ReadLine();
                if (konfirmasi == currentConf.confirmation.en)
                {
                    Console.WriteLine($"The transfer is completed using {transferMethod}");
                }
                else
                {
                    Console.WriteLine("Transfer is cancelled");
                }
            }
            else if (currentConf.lang == "id")
            {
                Console.Write($"Ketik '{currentConf.confirmation.id}' untuk mengkonfirmasi transaksi: ");
                string konfirmasi = Console.ReadLine();
                if (konfirmasi == currentConf.confirmation.id)
                {
                    Console.WriteLine($"Proses transfer berhasil menggunakan {transferMethod}");
                }
                else
                {
                    Console.WriteLine("Transfer Dibatalkan");
                }
            }
        }
    }
}