namespace Responsi
{
    // ABSTRACTION: Person is a general idea of a worker.
    // It cannot be created with "new Person()", it only defines
    // what every child class must be able to do.
    public abstract class Person
    {
        // ENCAPSULATION: the field is private, access goes through the property
        private string name = "";

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be empty.");
                name = value.Trim();
            }
        }

        // Every child class MUST write its own version of these methods
        public abstract int CalculateScore();
        public abstract decimal CalculateSalary();
    }
}
