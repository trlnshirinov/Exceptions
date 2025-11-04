using Exceptions.Exceptions;

namespace Exceptions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MeetingSchedules schedules = new MeetingSchedules();


            try
            {
                schedules.SetMeeting("Terlan", new DateTime(2025,12,15,10,0,0), new DateTime(2025,12,15,12,30,0));
                schedules.SetMeeting("Amin", new DateTime(2025 ,12, 15, 10 , 30, 0 ), new DateTime(2025,12,15,11,30,0));
                schedules.SetMeeting("Fexri", new DateTime(2025, 12, 15, 14, 0, 0), new DateTime(2025, 12, 15, 15, 0, 0));

            }
            catch(WrongDateIntervalException ex)
            {
                Console.WriteLine("" + ex.Message);
            }
            catch (ReservedDateIntervalException ex)
            {
                Console.WriteLine("" + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("xeta bas verdi! " + ex.Message);
            }


            schedules.GetInfo();

            
        }
    }
}
