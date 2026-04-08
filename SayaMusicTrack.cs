using System;

public class SayaMusicTrack
{
	private int id;
	public string title;
	private int playCount;

	public SayaMusicTrack(string title)
	{
		this.title = title;
        Random random = new Random();
        this.id = random.Next(10000, 99999);

		this.playCount = 0;
    }

	public void IncreasePlayCount(int count)
	{
		int temp = playCount;
		temp += count;
		playCount = temp;
	}

	public int GetPlayCount()
	{
		return playCount;
	}

	public void PrintTrackDetails()
	{
		Console.WriteLine(id);
		Console.WriteLine(title);
		Console.WriteLine(playCount);
	}
}
