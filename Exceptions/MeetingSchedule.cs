using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
    public class MeetingSchedule
    {
        public Meeting[] Meetings = [];
        public void SetMeeting(string fullname, DateTime from, DateTime to)
        {
            if (fullname.Any(char.IsDigit) && string.IsNullOrEmpty(fullname)){
                throw new ArgumentException("WrongNameFormat");
            }

            else if (from >= to)
            {
                throw new ArgumentException("WrongDateInterval");
            }

            foreach (Meeting meeting in Meetings)
            {
                if (from < meeting.ToDate && to > meeting.FromDate)
                {
                    throw new ArgumentException("ReservedDateInterval");

                }

            }

            Meeting newMeeting = new Meeting(fullname, from, to);

            Meeting[] newArray = new Meeting[Meetings.Length + 1];

            for (int i = 0; i < Meetings.Length; i++)
            {
                newArray[i] = Meetings[i];


            }

            newArray[newArray.Length - 1] = newMeeting;

            Meetings = newArray;

            Console.WriteLine("All Meetings:");
            foreach (var m in Meetings)
            {
                Console.WriteLine($"{m.Fullname} — from {m.FromDate} to {m.ToDate}");
            }

        }
    }
}
