using System;
using System.Collections.Generic;
using System.Text;

namespace MD4_103022400096_RWB
{
    public class KodePaket
    {
        private static readonly Dictionary<string, string> tablePaket = new Dictionary<string, string>
    {
        { "Basic", "P201"},
        { "Standart", "P202"},
        { "Premium", "P203"},
        { "Unlimited", "P204"},
        { "Gaming", "P205"},
        { "Streaming", "P206"},
        { "Family", "P207"},
        { "Business", "P208"},
        { "Student", "P209"},
        { "Traveler", "P210"},
    };

        public string getKodePaket(string namaPaket)
        {
            if (tablePaket.ContainsKey(namaPaket))
            {
                return tablePaket[namaPaket];
            }
            else
            {
                return "Kode paket tidak ditemukan.";
            }
        }
    }
}
