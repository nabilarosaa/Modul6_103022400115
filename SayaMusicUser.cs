using Modul6_103022400115;
using System;

public class SayaMusicUser
{
    private int id;
    public string Username;
    private List<SayaMusicTrack> uploadedTracks;

    public SayaMusicUser(string Username)
    {
        if(Username.Length > 100)
        {
            throw new ArgumentException("Username tidak boleh lebih dari 100");
        }
        if(Username == null)
        {
            throw new ArgumentException("Username tidak boleh kosong");
        }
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
        if(track.GetPlayCount() == int.MaxValue)
        {
            throw new ArgumentException("Play Count melebihi batas integer");
        }
        if (track == null)
        {
            throw new ArgumentException("Track tidak boleh kosong");
        }
        uploadedTracks.Add(track);
    }

    public void PrintAllTracks()
    {
        Console.WriteLine("User: " + Username);

        int max = uploadedTracks.Count > 8 ? 8 : uploadedTracks.Count;

        for (int i = 1; i < max; i++)
        {
            Console.WriteLine("Track " + i + " judul: " + uploadedTracks[i]);
        }

        Console.WriteLine("dst.");
    }
}
