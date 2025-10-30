using System.IO;

namespace Ex_8_3
{
    class Ex_83
    {
        private static void File_Found()
        {
            Console.Write("Введите имя файла (с расширением), находящегося в папке Data: ");
            string fileName = Console.ReadLine();

            // Относительный путь к папке Data относительно текущей директории запуска программы
            string relativePath = Path.Combine("Data", fileName);

            if (!File.Exists(relativePath))
            {
                Console.WriteLine("Файл не найден. Программа завершает работу.");
                return;
            }

            try
            {
                string content = File.ReadAllText(relativePath);
                string upperContent = content.ToUpper();

                // Имя выходного файла с суффиксом _upper
                string outputFileName = Path.GetFileNameWithoutExtension(fileName) + "_upper" + Path.GetExtension(fileName);
                string outputPath = Path.Combine("Data", outputFileName);

                File.WriteAllText(outputPath, upperContent);

                Console.WriteLine($"Содержимое файла записано в {outputPath} заглавными буквами.");

                string outputContent = File.ReadAllText(outputPath);
                Console.WriteLine(outputContent);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при работе с файлом: {ex.Message}");
            }
        }

        public static void Ex_8_3()
        {
            Console.WriteLine("\n\tЗадание 8.3\n");
            Ex_83.File_Found();
        }
    }

}