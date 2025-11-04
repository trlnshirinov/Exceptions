using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exceptions.Exceptions;


namespace Exceptions
{
    public class MeetingSchedules
    {
        public Meeting[] Meetings = new Meeting[0];
        
        public void SetMeeting(string fullName, DateTime fromDate, DateTime toDate)
        {
            if (fromDate > toDate)
            {
                throw new WrongDateIntervalException("Baslama tarixi bitme tarixinden evvel olmalidir.");
            }

            foreach (var meeting in Meetings)
            {
                if (fromDate < meeting.ToDate && toDate >meeting.FromDate)
                {
                    throw new ReservedDateIntervalException($"{fullName} ile eyni vaxtda gorus var");
                }
            }
            Array.Resize(ref Meetings, Meetings.Length + 1);
            Meetings[Meetings.Length - 1] = new Meeting(fullName, fromDate, toDate);

            Console.WriteLine($"{fullName} ucun yeni gorus teyin edildi {fromDate} - {toDate}");
        }


        public void GetInfo()
        {
            if (Meetings.Length == 0)
            {
                Console.WriteLine("Hec bir gorus teyin edilmemisdir");
                return;
            }
            else
            {
                foreach (var meeting in Meetings)
                {
                    Console.WriteLine($"{meeting.FullName} {meeting.FromDate}-{meeting.ToDate}");
                }
            }
        }
    }
}
