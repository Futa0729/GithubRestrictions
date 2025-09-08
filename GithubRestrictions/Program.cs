using System;
class Playlist
{
    public void ThisAddsASong(string songTitle)
    {
        Console.WriteLine("Added: " + songTitle); 
    }
}

class program
{
    static void Main()
    {
        Playlist playList = new Playlist()
        playList.ThisAddsASong("Song A");
    }
}