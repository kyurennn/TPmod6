using System;

namespace TP_MODUL6_103022400056
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== PENGUJIAN EXCEPTION (OVERFLOW) ===");
            SayaMusicTrack track2 = new SayaMusicTrack("XXL");


            for (int i = 0; i < 250; i++)
            {
                track2.IncreasePlayCount(10000000);
            }

            track2.PrintTrackDetails();
        }
    }
}