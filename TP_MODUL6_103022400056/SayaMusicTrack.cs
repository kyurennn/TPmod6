using System;
using System.Diagnostics; 

namespace TP_MODUL6_103022400056
{
    public class SayaMusicTrack
    {
        private int id;
        private int playCount;
        private string title;

        public SayaMusicTrack(string title)
        {
            Debug.Assert(title != null, "Judul track tidak boleh null");
            Debug.Assert(title.Length <= 100, "Judul track maksimal 100 karakter");

            this.title = title;
            Random rnd = new Random();
            this.id = rnd.Next(10000, 100000);
            this.playCount = 0;
        }

        public void IncreasePlayCount(int count)
        {
            Debug.Assert(count <= 10000000, "Input penambahan maksimal 10.000.000");

            try
            {
                checked
                {
                    this.playCount += count;
                }
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"[ERROR] Penambahan gagal karena Integer Overflow: {ex.Message}");
            }
        }

        public void PrintTrackDetails()
        {
            Console.WriteLine($"Track ID   : {id}");
            Console.WriteLine($"Title      : {title}");
            Console.WriteLine($"Play Count : {playCount}");
            Console.WriteLine("---------------------------------------");
        }
    }
}