using System;
using System.Collections.Generic;
using System.Net.Sockets;
using Zajednicko;

namespace Server
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                List<Veza> veze = Priprema.PoveziIgrace(Priprema.UnesiBroj("Broj igraca", 2));

                int dimenzija = Priprema.UnesiBroj("Dimenzija table", 2);
                int promasaji = Priprema.UnesiBroj("Dozvoljen broj uzastopnih promasaja", 1);
                Priprema.PosaljiPocetak(veze, dimenzija, promasaji);
            }
            catch (SocketException ex)
            {
                Console.WriteLine($"Greska na serveru: {ex.Message}");
            }
        }
    }
}
