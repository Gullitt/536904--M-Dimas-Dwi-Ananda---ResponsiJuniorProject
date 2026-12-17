namespace Responsi
{
    // INHERITANCE: Developer inherits Name from Person
    internal abstract class Developer : Person
    {
        // ENCAPSULATION: private fields with validation in the properties
        private int featuresCompleted;
        private int bugsFound;

        public string Id { get; set; } = "";
        public string ProjectId { get; set; } = "";
        public abstract string ContractStatus { get; }

        public int FeaturesCompleted
        {
            get { return featuresCompleted; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Features done cannot be negative.");
                featuresCompleted = value;
            }
        }

        public int BugsFound
        {
            get { return bugsFound; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Bugs found cannot be negative.");
                bugsFound = value;
            }
        }

        // Shared helper for the child classes: score can never go below 0
        protected int ScoreFormula(int pointPerFeature, int penaltyPerBug)
        {
            int score = FeaturesCompleted * pointPerFeature - BugsFound * penaltyPerBug;
            return score < 0 ? 0 : score;
        }

        // Creates the right child class from the contract status
        public static Developer Create(string contractStatus)
        {
            switch (contractStatus)
            {
                case "Permanent": return new PermanentDeveloper();
                case "Contract": return new ContractDeveloper();
                case "Freelance": return new FreelanceDeveloper();
                case "Intern": return new InternDeveloper();
                default: throw new ArgumentException("Unknown contract status: " + contractStatus);
            }
        }
    }
}
