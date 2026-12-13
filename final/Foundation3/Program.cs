using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("742 Waffle Way", "Syrup Springs", "Vermont", "USA");
        Address address2 = new Address("18 Noodle Crescent", "Ramenville", "Ontario", "Canada");
        Address address3 = new Address("907 Marshmallow Dr", "Cocoa Falls", "Colorado", "USA");;

        Lecture lecture1 = new Lecture("How to have Grit", "Learn how to stick with your goals, bounce back from setbacks, and keep going when things get hard.", "January 19, 2027", "6:30 PM", address1, "Marcus Princeton", 50);

        Reception reception1 = new Reception("Alumni Mixer", "A casual evening to reconnect with classmates and make new contacts.", "February 19, 2027", "6:00 PM", address2, "rsvp@alumnimixer.com");

        OutdoorGathering gathering1 = new OutdoorGathering("Spring Festival", "An afternoon of food, games, and live music.", "May 15, 2027", "1:00 PM", address3, "Partly cloudy, 68°F");
    
        Console.WriteLine(lecture1.GetStandardDetails());
        Console.WriteLine(lecture1.GetFullDetails());
        Console.WriteLine(lecture1.GetShortDescription());
        Console.WriteLine();

        Console.WriteLine(reception1.GetStandardDetails());
        Console.WriteLine(reception1.GetFullDetails());
        Console.WriteLine(reception1.GetShortDescription());
        Console.WriteLine();

        Console.WriteLine(gathering1.GetStandardDetails());
        Console.WriteLine(gathering1.GetFullDetails());
        Console.WriteLine(gathering1.GetShortDescription());
        Console.WriteLine();
    }
}