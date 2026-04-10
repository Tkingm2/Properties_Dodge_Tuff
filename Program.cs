namespace Properties_Dodge_Tuff
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car(); /// Makes and object from the class
            car.Make = "Dodge"; //  sets the get for the Make
            car.Model = "Ram 1500"; //  sets the set for the Model

            Console.WriteLine($"Make: {car.Make}, Model: {car.Model}"); // writes the Make and the Model to console  


            Car car2 = new Car(); // Makes and object from the class
            car2.Make = "Ford"; //  sets the get for the second get
            car2.Model = "Camero"; // sets the set for the second set 

            Console.WriteLine($"Make: {car2.Make}, Model: {car2.Model}"); // Writes the make and the model to console 

        }
    }
}
