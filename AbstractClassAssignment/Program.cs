namespace AbstractClassAssignment
{
    class program
    {
        static void Main(string[] args) {
            // Create an instance of the Employee class and set properties
            Employee employee = new Employee();
            employee.FirstName = "Sample";
            employee.LastName = "Student";
            employee.SayName();
            Console.ReadLine();
        }
    }
}