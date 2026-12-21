namespace Services
{
    public class OrderTotalMismatchException : Exception
    {
        public OrderTotalMismatchException()
            : base("The order total does not match the product prices") { }
    }
}
