using Modul6_103022400115;
using System;

public class SayaMusicUser
{
    private int id;
    public string Username;
    private List<SayaMusicTrack> uploadedTracks;

    public SayaMusicUser(string Username)
    {
        this.Username = Username;
        Random random = new Random();
        this.id = random.Next(10000, 99999);

        this.uploadedTracks = new List<SayaMusicTrack>();
    }

    public int GetTotalPlayCount()
    {
       int totalPlayCount = 0;
        foreach (var track in uploadedTracks)
        {
            totalPlayCount += track.GetPlayCount();
        }
        return totalPlayCount;
    }

    public void AddTrack(SayaMusicTrack track)
    {
        uploadedTracks.Add(track);
    }

    public void PrintAllTracks()
    {
        Console.WriteLine("User: " + Username);

        for (int i = 1; i < 9; i++)
        {
            Console.WriteLine("Track " + i + " judul: " + uploadedTracks[i]);
        }

        Console.WriteLine("dst.");
    }
}
