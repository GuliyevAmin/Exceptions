using Exceptions;
using Exceptions.Exceptions;

class Program
{
    public static void Main(string[] args)
    {
        MeetingSchedule schedule = new MeetingSchedule();
        try
        {
            schedule.SetMeeting("Ekber Sadiqov", new DateTime(2025, 5, 11), new DateTime(2025, 5, 15));
            schedule.SetMeeting("Ramazan Bayramov", new DateTime(2025, 6, 11), new DateTime(2025, 6, 15));

            schedule.SetMeeting("Eli Ekberli", new DateTime(2025, 5, 12), new DateTime(2025,5, 13));
        }
        catch (WrongDateIntervalException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (ReservedDateIntervalException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch(Exception ex)
        {
            Console.WriteLine("Xeta bas verdi");
        }
        finally
        {
            Console.WriteLine("Son");
        }

    }
}