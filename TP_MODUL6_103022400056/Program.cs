using System;

namespace TP_MODUL6_103022400056
{
    class Program
    {
        static void Main(string[] args)
        {
            
            SayaMusicTrack track1 = new SayaMusicTrack("XXL");
            track1.PrintTrackDetails();

            track1.IncreasePlayCount(86715337);
            track1.PrintTrackDetails();
        }
    }
}