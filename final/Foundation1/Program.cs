using System;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video("How to Make Fire Slime", "TSlice", 125);
        Video video2 = new Video("Opening Advent Calanders Everday Before Christmas pt. 8", "Mirandas Makes Magic", 4563);
        Video video3 = new Video("My Kids Touched the Elf on The Shelf Again!", "Crazy Mom of 6", 5214);

        video1.AddComment("haydaycountry", "I cant wait to make this with my kids!");
        video1.AddComment("Jester9000", "Mine turned out too sticky, what is the solution to make it less sticky?");
        video1.AddComment("WonderBug34","Can you please make a video about making cloud slime!");

        video2.AddComment("MakeisLess", "Love this trend!");
        video2.AddComment("ChristyChristmas", "Where did you buy all of these advent calanders? The Hersheys one is so cute!");
        video2.AddComment("bunnyStylez2","My family does this every year for Christmas!");

        video3.AddComment("BrotherGoddridge1","That dang Elf on the Shelf, what the blazes.");
        video3.AddComment("Brother_Goddridge2", "I was the best at hiding the Elf on the Shelf the kids gave up and forgot about it!");
        video3.AddComment("Br0ther-G0ddr1dge3", "Always loved it when my kids found the Elf on the Shelf.");

        List<Video> videos = new List<Video>();

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);

        foreach (Video v in videos)
        {
            v.DisplayVideo();
        }
    }
}