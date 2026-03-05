namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            #region  Part 01 : Theoretical Questions

            #region Q1 
            //a) A University has Departments. If the university is closed, the departments no longer exist
            //  Composition

            //b) A Driver uses a Car. The driver does not own the car.
            //  Association

            //c) A Dog is an Animal.
            //  Inheritance

            //d) A Team has Players. If the team is deleted, the players still exist.
            //  Aggregation

            //e) A method receives a Logger as a parameter and calls it inside the method only.
            //  Dependency
            #endregion


            #region Q2
            // a) protected field :
            // accessible in child class even if it is in another assembly
            // not accessible from outside using an object instance


            // b) protected internal : accessible from same assembly and from derived classes in other assemblies
            // private protected : accessible from same assembly and from derived classes in same assembly

            // c) sealed class : prevents inheritance
            // sealed method ": prevents overriding in child classes


            // d) yes , you can create objects from sealed classes because sealed only prevents inheritance not object creation
            #endregion


            #endregion
        }
    }
}
