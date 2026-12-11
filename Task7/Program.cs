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

 // 2. Бастапқы кесте
        Console.WriteLine("\n===== БАСТАПҚЫ КЕСТЕ =====");
        PrintStudents(students);

        // 3. Bubble Sort
        for (int i = 0; i < students.Length - 1; i++)
        {
            for (int j = 0; j < students.Length - 1 - i; j++)
            {
                if (string.Compare(
                    students[j].GroupNumber,
                    students[j + 1].GroupNumber,
                    StringComparison.OrdinalIgnoreCase) > 0)
                {
                    STUDENT temp = students[j];
                    students[j] = students[j + 1];
                    students[j + 1] = temp;
                }
            }
        }

        // 4. Сұрыпталған кесте
        Console.WriteLine("\n===== СҰРЫПТАЛҒАН КЕСТЕ =====");
        PrintStudents(students);

        // 5. Орташа баллы 4.0-ден жоғары студенттерді іздеу
        Console.WriteLine("\n===== ІЗДЕУ НӘТИЖЕСІ =====");

        bool found = false;

        for (int i = 0; i < students.Length; i++)
        {
            double average = GetAverage(students[i]);

            if (average > 4.0)
            {
                Console.WriteLine(
                    $"{students[i].FullName} | " +
                    $"{students[i].GroupNumber} | " +
                    $"Орташа балл: {average:F2}");

                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Табылмады");
        }

        Console.WriteLine("\nБағдарлама аяқталды.");
    }

    // Орташа балды есептеу
    static double GetAverage(STUDENT student)
    {
        int sum = 0;

        for (int i = 0; i < student.Grades.Length; i++)
        {
            sum += student.Grades[i];
        }

        return (double)sum / student.Grades.Length;
    }

    // Студенттер кестесін шығару
    static void PrintStudents(STUDENT[] students)
    {
        Console.WriteLine(
            $"{"Аты-жөні",-25} {"Топ нөмірі",-15} {"Бағалар",-20} {"Орташа балл"}");

        Console.WriteLine(new string('-', 80));

        for (int i = 0; i < students.Length; i++)
        {
            string grades = string.Join(", ", students[i].Grades);

            Console.WriteLine(
                $"{students[i].FullName,-25} " +
                $"{students[i].GroupNumber,-15} " +
                $"{grades,-20} " +
                $"{GetAverage(students[i]):F2}");
        }
    }
}
