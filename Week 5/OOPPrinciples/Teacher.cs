namespace OOPPrinciples
{
    public class Teacher
    {
        public string Name = "";

        // virtual: child le badalna paucha
        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        // virtual chaina: child le override garna paudaina
        public void SalaryInfo()
        {
            Console.WriteLine($"{Name}: salary information cannot be overridden by child classes.");
        }
    }

    public class NepaliTeacher : Teacher
    {
        public override void Teaching()
        {
            Console.WriteLine("NepaliTeacher teaches in Nepali");
        }
    }

    public class EnglishTeacher : Teacher
    {
        // Teaching() override gareko chaina, parent kai chalcha
    }
}