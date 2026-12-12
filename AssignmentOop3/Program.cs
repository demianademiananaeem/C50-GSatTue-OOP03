namespace AssignmentOop3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            #region Part01 Q1
            /* a)
             * -Overloading:
             * It means having multiple methods with the same name 
             * but differet parameters (number or type) in the same class
             * -Overriding:
             * It mean redefining a method in a derived class that exists 
             * in the base class using the override keyword
             */
            /*b)
             *-Static Binding:
             *the method call is resolved at compile time like method overloading
             *-Dynamic Binding:
             *the method call is resolved at runtime like method overriding
             */
            #endregion

            #region Part01 Q2
            /* a)
             * It stops the inheritance chain completely.
             * b)
             * A sealed class cannot be inherited 
             * A sealed method cannot be overridden in derived  classes
             * c)
             * no, a sealed method cannot be overridden because the sealed 
             * keyword prevents further overriding in derived classes
             */
            #endregion

            #region part02 Q5
            /*Aggregation :weak relationship and Drived can live without DeliveryCenter 
             * Composition :Strong relationship and DeliveryAddress outlive its shipment.
             */
            #endregion


        }
    }
}
