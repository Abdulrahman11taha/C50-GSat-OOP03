namespace C50_GSat_OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region P01 Q1
            //    Q1  Overloading, Overriding, and Binding 
            //a)  What is the difference between Method Overloading and Method Overriding?
            //- Method Overloading: Having multiple methods with the same name but different parameters in the same class.
            // -Method Overriding: A child class provides its own implementation of a method inherited from the parent class using override
            //b)  What is the difference between Static Binding and Dynamic Binding?
            //- Static Binding: The method to be executed is determined at compile time.
            //-Dynamic Binding: The method to be executed is determined at runtime depending on the actual object type.
            #endregion

            #region P01 Q2
            //Q2 Sealed Classes and Methods
            //a)  What is the purpose of the sealed keyword when applied to a class? 
            //- The sealed keyword prevents other classes from inheriting from that class.
            //b)  What is the difference between a sealed class and a sealed method?
            //- Sealed Class: Prevents inheritance from the entire class.
            // -Sealed Method: Prevents further overriding of a specific overridden method.
            //c)  Can a sealed method be overridden? Why?
            //- No, a sealed method cannot be overridden again because it prevents further overriding in derived classes.
            #endregion

        }
    }
}
