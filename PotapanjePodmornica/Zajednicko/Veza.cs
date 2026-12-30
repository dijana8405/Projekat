using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.Serialization.Formatters.Binary;

namespace Zajednicko
{  
    public class Veza
    {
        private readonly List<byte> primljeno = new List<byte>();

        public Socket Uticnica { get; }
        public bool Prekinuta { get; private set; }

        public Veza(Socket uticnica)
        {
            Uticnica = uticnica;
            Uticnica.Blocking = false;
        }

        public void Posalji(Poruka poruka)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                new BinaryFormatter().Serialize(ms, poruka);
                byte[] duzina = BitConverter.GetBytes((int)ms.Length);
                try
                {
                    Uticnica.Send(duzina.Concat(ms.ToArray()).ToArray());
                }
                catch (SocketException)
                {
                    Prekinuta = true;
                }
            }
        }

        // Poziva se tek kada Select ili Poll jave da ima podataka
        public List<Poruka> Primi()
        {
            byte[] bafer = new byte[4096];
            try
            {
                int brojBajtova = Uticnica.Receive(bafer);
                if (brojBajtova == 0) // druga strana je zatvorila konekciju
                    Prekinuta = true;
                primljeno.AddRange(bafer.Take(brojBajtova));
            }
            catch (SocketException ex)
            {
                if (ex.SocketErrorCode != SocketError.WouldBlock)
                    Prekinuta = true;
            }

            List<Poruka> poruke = new List<Poruka>();
            while (primljeno.Count >= 4)
            {
                byte[] podaci = primljeno.ToArray();
                int duzina = BitConverter.ToInt32(podaci, 0);
                if (podaci.Length < 4 + duzina) // poruka jos nije stigla cela
                    break;
                using (MemoryStream ms = new MemoryStream(podaci, 4, duzina))
                    poruke.Add((Poruka)new BinaryFormatter().Deserialize(ms));
                primljeno.RemoveRange(0, 4 + duzina);
            }
            return poruke;
        }
    }
}
