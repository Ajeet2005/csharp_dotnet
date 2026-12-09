namespace OOPPrinciples
{
    public class Teacher
    {
        public string Name { get; set; } = string.Empty;

        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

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
    }
}
