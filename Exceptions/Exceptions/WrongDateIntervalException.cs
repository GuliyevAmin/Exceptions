namespace Exceptions.Exceptions
{
    public class WrongDateIntervalException : ApplicationException
    {
        public WrongDateIntervalException(string message) : base(message)
        {
            
        }
        public WrongDateIntervalException() : base("Invalid Wrong Date Interval")
        {
            
        }
    }
}
