using System.IO;

namespace Ex_8_5
{
    class Ex_85
    {
        public static void SearchMail(ref string s)
        {
            var parts = s.Split('#');
            if (parts.Length == 2)
            {
                s = parts[1].Trim();
            }
            else
            {
                s = string.Empty; // если формат некорректный
            }
        }

        public static void Ex_8_5()
        {
            Console.WriteLine("\n\tЗадание 8.5\n");
            string inputFile = @"Data\Hw_1.txt";    // входной файл с ФИО#почта
            string outputFile = @"emails.txt";  // выходной файл с почтами

            if (!File.Exists(inputFile))
            {
                Console.WriteLine("Входной файл не найден.");
                return;
            }

            string[] lines = File.ReadAllLines(inputFile);
            for (int i = 0; i < lines.Length; i++)
            {
                SearchMail(ref lines[i]);
            }

            File.WriteAllLines(outputFile, lines);

            Console.WriteLine($"Список email-адресов записан в файл {outputFile}.");

            string outputContent = File.ReadAllText(outputFile);
            Console.WriteLine(outputContent);
        }
    }
        
     
}


