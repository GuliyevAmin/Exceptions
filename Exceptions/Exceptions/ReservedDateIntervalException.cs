namespace Exceptions.Exceptions
{
    public class ReservedDateIntervalException : ApplicationException
    {
        public ReservedDateIntervalException(string message) : base(message)
        {
        }
        public ReservedDateIntervalException() : base("Invalid Reserved Date Interval")
        {
        }
    }

}
