using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Modul9_103022400064
{
    public class Transfer
    {
        public int threshold { get; set; }
        public int low_fee { get; set; }
        public int high_fee { get; set; }
        public Transfer(int threshold, int low_fee, int high_fee)
        {
            this.threshold = threshold;
            this.low_fee = low_fee;
            this.high_fee = high_fee;
        }
        public class Confirmation
        {
            public string en { get; set; }
            public string id { get; set; }
            public Confirmation(string en, string id)
            {
                this.en = en;
                this.id = id;
            }
        }
        public class Config
        {
            public string lang { get; set; }
            public Transfer transfer { get; set; }
            public List<string> methods { get; set; }
            public Confirmation confirmation { get; set; }
            public Config(string lang, Transfer transfer, List<string> methods, Confirmation confirmation)
            {
                this.lang = lang;
                this.transfer = transfer;
                this.methods = methods;
                this.confirmation = confirmation;
            }
        }
        public class BankTransferConfig
        {
            public Config conf;
            private const string filePath = "D:\\Modul9_103022400064\\Modul9_103022400064\\bank_transfer_config.json";
            public BankTransferConfig()
            {
                try
                {
                    string jsonString = File.ReadAllText(filePath);
                    conf = JsonSerializer.Deserialize<Config>(jsonString);
                }
                catch
                {
                    conf = new Config("en", new Transfer(25000000, 6500, 15000), new List<string> { "BTO (real-time)", "SKN", "RTGS", "BI FAST" }, new Confirmation("yes", "ya"));

                    JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
                    string jsonString = JsonSerializer.Serialize(conf, options);
                    File.WriteAllText(filePath, jsonString);
                }
            }

        }
    }
}
