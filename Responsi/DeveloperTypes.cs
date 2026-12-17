namespace Responsi
{
    // POLYMORPHISM: every class below overrides the same two methods,
    // but each one calculates score and salary in its own way.

    // Permanent: score = features x 10 - bugs x 5
    //            salary = Rp 8.000.000 + score x Rp 20.000
    internal class PermanentDeveloper : Developer
    {
        public override string ContractStatus => "Permanent";

        public override int CalculateScore()
        {
            return ScoreFormula(10, 5);
        }

        public override decimal CalculateSalary()
        {
            return 8000000m + CalculateScore() * 20000m;
        }
    }

    // Contract: score = features x 12 - bugs x 6
    //           salary = Rp 6.000.000 + score x Rp 25.000
    internal class ContractDeveloper : Developer
    {
        public override string ContractStatus => "Contract";

        public override int CalculateScore()
        {
            return ScoreFormula(12, 6);
        }

        public override decimal CalculateSalary()
        {
            return 6000000m + CalculateScore() * 25000m;
        }
    }

    // Freelance: score = features x 15 - bugs x 8
    //            salary = score x Rp 60.000 (no base salary)
    internal class FreelanceDeveloper : Developer
    {
        public override string ContractStatus => "Freelance";

        public override int CalculateScore()
        {
            return ScoreFormula(15, 8);
        }

        public override decimal CalculateSalary()
        {
            return CalculateScore() * 60000m;
        }
    }

    // Intern: score = features x 8 - bugs x 2
    //         salary = Rp 2.500.000 + score x Rp 10.000
    internal class InternDeveloper : Developer
    {
        public override string ContractStatus => "Intern";

        public override int CalculateScore()
        {
            return ScoreFormula(8, 2);
        }

        public override decimal CalculateSalary()
        {
            return 2500000m + CalculateScore() * 10000m;
        }
    }
}
