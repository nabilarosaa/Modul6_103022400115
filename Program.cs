// See https://aka.ms/new-console-template for more information
using System;

namespace Modul6_103022400115
{
    class Program
    {
        public static void Main(string[] args)
        {
            SayaMusicUser user = new SayaMusicUser("Nabila");

            SayaMusicTrack lagu1 = new SayaMusicTrack("Summer");
            SayaMusicTrack lagu2 = new SayaMusicTrack("Love Yourself");
            SayaMusicTrack lagu3 = new SayaMusicTrack("Bop Bop");
            SayaMusicTrack lagu4 = new SayaMusicTrack("Loose");
            SayaMusicTrack lagu5 = new SayaMusicTrack("The Way");
            SayaMusicTrack lagu6 = new SayaMusicTrack("Girl");
            SayaMusicTrack lagu7 = new SayaMusicTrack("Speechless");
            SayaMusicTrack lagu8 = new SayaMusicTrack("More");
            SayaMusicTrack lagu9 = new SayaMusicTrack("Go!");
            SayaMusicTrack lagu10 = new SayaMusicTrack("Under the Sea");

            lagu1.IncreasePlayCount(100);
            lagu2.IncreasePlayCount(200);
            lagu3.IncreasePlayCount(300);
            lagu4.IncreasePlayCount(400);
            lagu5.IncreasePlayCount(500);
            lagu6.IncreasePlayCount(600);
            lagu7.IncreasePlayCount(700);
            lagu8.IncreasePlayCount(800);
            lagu9.IncreasePlayCount(900);
            lagu10.IncreasePlayCount(1000);

            user.AddTrack(lagu1);
            user.AddTrack(lagu2);
            user.AddTrack(lagu3);
            user.AddTrack(lagu4);
            user.AddTrack(lagu5);
            user.AddTrack(lagu6);
            user.AddTrack(lagu7);
            user.AddTrack(lagu8);
            user.AddTrack(lagu9);
            user.AddTrack(lagu10);

            user.PrintAllTracks();


        }
    }
}