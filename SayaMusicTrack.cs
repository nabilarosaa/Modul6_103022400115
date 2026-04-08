using System;

public class SayaMusicTrack
{
	private int id;
	public string title;
	private int playCount;

	public SayaMusicTrack(string title)
	{
		if(title == null)
		{
			throw new ArgumentNullException("Judul track tidak boleh null");
		} 
		if (title.Length > 200)
		{
			throw new ArgumentException("Judul track maksimal 200");
		}

		this.title = title;
        Random random = new Random();
        this.id = random.Next(10000, 99999);

		this.playCount = 0;
    }

	public void IncreasePlayCount(int count)
	{
        if (count > 25000000)
		{
			throw new ArgumentException("Play Count maksimal penambahan 25000000");
		}
		if (count < 0)
		{
			throw new ArgumentException("Play Count tidak boleh negatif");
		}

		try
		{
			checked
			{
				playCount += count;
			}
		}
		catch (OverflowException) {
			Console.WriteLine("Terjadi Overflow pada Play Count");
		}
  //      int temp = playCount;
		//temp += count;
		//playCount = temp;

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
