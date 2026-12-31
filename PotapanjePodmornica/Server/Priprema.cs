using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Zajednicko;

namespace Server
{
    public static class Priprema
    {

        public static int UnesiBroj(string opis, int najmanje)
        {
            int broj;
            do Console.Write($"{opis} (najmanje {najmanje}): ");
            while (!int.TryParse(Console.ReadLine(), out broj) || broj < najmanje);
            return broj;
        }

        public static List<Veza> PoveziIgrace(int brojIgraca)
        {
            Socket tcp = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            tcp.Bind(new IPEndPoint(IPAddress.Any, 15002));
            tcp.Listen(brojIgraca);

            Socket udp = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            udp.Bind(new IPEndPoint(IPAddress.Any, 15001));
            List<EndPoint> prijavljeni = PrimiPrijave(udp, brojIgraca);

            IPAddress adresa = Dns.GetHostAddresses(Dns.GetHostName()).First(a => a.AddressFamily == AddressFamily.InterNetwork);
            byte[] odgovor = Encoding.UTF8.GetBytes($"{adresa}|{15002}");
            List<Veza> veze = new List<Veza>();
            foreach (EndPoint igrac in prijavljeni)
            {
                udp.SendTo(odgovor, igrac);
                veze.Add(new Veza(tcp.Accept()));
                Console.WriteLine($"Igrac {veze.Count} je povezan: {veze.Last().Uticnica.RemoteEndPoint}");
            }

            udp.Close();
            tcp.Close();
            return veze;
        }

        public static void PosaljiPocetak(List<Veza> veze, int dimenzija, int promasaji)
        {
            string tekst = $"Velicina table je {dimenzija}x{dimenzija}, posaljite brojevne vrednosti koje predstavljaju polja " +
                           $"vasih podmornica (1 - {dimenzija * dimenzija}). Dozvoljen broj uzastopnih promasaja: {promasaji}";
            for (int i = 0; i < veze.Count; i++)
                veze[i].Posalji(new Poruka { Tip = TipPoruke.Pocetak, Broj = i + 1, Dimenzija = dimenzija, Tekst = tekst });
        }

        private static List<EndPoint> PrimiPrijave(Socket udp, int brojIgraca)
        {
            List<EndPoint> prijavljeni = new List<EndPoint>();
            byte[] bafer = new byte[256];
            while (prijavljeni.Count < brojIgraca)
            {
                EndPoint posiljalac = new IPEndPoint(IPAddress.Any, 0);
                int primljeno = udp.ReceiveFrom(bafer, ref posiljalac);
                if (Encoding.UTF8.GetString(bafer, 0, primljeno) != "PRIJAVA" || prijavljeni.Contains(posiljalac))
                    continue;
                prijavljeni.Add(posiljalac);
                Console.WriteLine($"Prijava {prijavljeni.Count}/{brojIgraca}: {posiljalac}");
            }
            return prijavljeni;
        }
    }
}
