using System;
using System.Globalization;
using Exceptions;

MeetingSchedule schedule = new MeetingSchedule();
while (true)
{
    try
    {
        Console.Write("Enter Fullname: ");
        string fullname = Console.ReadLine();

        Console.Write("Enter From date (dd.mm.yyyy HH:mm): ");
        string fromInput = Console.ReadLine();

        Console.Write("Enter To date (dd.mm.yyyy HH:mm): ");
        string toInput = Console.ReadLine();

        DateTime from = DateTime.Parse(fromInput);
        DateTime to = DateTime.Parse(toInput);

        schedule.SetMeeting(fullname, from, to);
        Console.WriteLine("Meeting added successfully!");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"{ex.Message}");
    }

    Console.Write("\nAdd another meeting? (yes/no): ");

    string answer = Console.ReadLine().ToLower();

    if (answer != "yes")
    {
        Console.WriteLine("\nMeetings:");
        foreach (var m in schedule.Meetings)
        {
            Console.WriteLine($"{m.Fullname}, from {m.FromDate} to {m.ToDate}");
        }
        break;
    }
}