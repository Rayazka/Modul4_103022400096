using System;
using System.Collections.Generic;
using System.Text;

namespace MD4_103022400096_RWB
{
    class Program
    {
        static void Main(string[] args)
        {
            KodePaket kp = new KodePaket();
            Console.WriteLine("Kode Paket Basic: " + kp.getKodePaket("Basic"));
            Console.WriteLine("Kode Paket Standart: " + kp.getKodePaket("Standart"));
            Console.WriteLine("Kode Paket Premium: " + kp.getKodePaket("Premium"));
            Console.WriteLine("Kode Paket Unlimited: " + kp.getKodePaket("Unlimited"));
            Console.WriteLine("Kode Paket Gaming: " + kp.getKodePaket("Gaming"));
            Console.WriteLine("Kode Paket Streaming: " + kp.getKodePaket("Streaming"));
            Console.WriteLine("Kode Paket Family: " + kp.getKodePaket("Family"));
            Console.WriteLine("Kode Paket Business: " + kp.getKodePaket("Business"));
            Console.WriteLine("Kode Paket Student: " + kp.getKodePaket("Student"));
            Console.WriteLine("Kode Paket Traveler: " + kp.getKodePaket("Traveler"));
            Console.WriteLine("Kode Paket Test: " + kp.getKodePaket("Test"));
            Console.WriteLine();

            MesinKopi mk = new MesinKopi();
            mk.changeState(MesinKopi.Status.POWER_ON);
            mk.changeState(MesinKopi.Status.START_BREW);
            mk.changeState(MesinKopi.Status.FINISH_BREW);
            mk.changeState(MesinKopi.Status.START_MAINTENANCE);
            mk.changeState(MesinKopi.Status.STOP_MAINTENANCE);
            mk.changeState(MesinKopi.Status.POWER_OFF);
            mk.changeState(MesinKopi.Status.START_MAINTENANCE);
        }
    }
}
