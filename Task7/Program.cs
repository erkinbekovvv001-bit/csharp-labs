using System;

struct STUDENT
{
    public string FullName;
    public string GroupNumber;
    public int[] Grades;
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        STUDENT[] students = new STUDENT[5];

        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine($"\n--- {i + 1}-студент ---");

            if (i == 0)
            {
                // 1-жазба: міндетті түрде өзіңіз туралы
                students[i].FullName = "Еркінбек Алмахан";
                Console.WriteLine($"Аты-жөні (автоматты): {students[i].FullName}");

                Console.Write("Топ нөміріңізді енгізіңіз: ");
                students[i].GroupNumber = Console.ReadLine() ?? "";
            }
            else
            {
                Console.Write("Аты-жөні: ");
                students[i].FullName = Console.ReadLine() ?? "";

                Console.Write("Топ нөмірі: ");
                students[i].GroupNumber = Console.ReadLine() ?? "";
            }

            students[i].Grades = new int[5];
            for (int j = 0; j < 5; j++)
            {
                int grade;
                Console.Write($"  {j + 1}-баға (1-5): ");
                while (!int.TryParse(Console.ReadLine(), out grade))
                {
                    Console.Write("  Қате! Сан енгізіңіз: ");
                }
                students[i].Grades[j] = grade;
            }
        }

        Console.WriteLine("\n================ СТУДЕНТТЕР КЕСТЕСІ ================");
        Console.WriteLine($"{"№",-3} | {"Аты-жөні",-25} | {"Топ",-12} | {"5 баға"}");
        Console.WriteLine(new string('-', 65));

        for (int i = 0; i < students.Length; i++)
        {
            string gradesStr = string.Join(", ", students[i].Grades);
            Console.WriteLine($"{i + 1,-3} | {students[i].FullName,-25} | {students[i].GroupNumber,-12} | {gradesStr}");
        }
    }
}