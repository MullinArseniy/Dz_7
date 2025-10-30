namespace Ex_8_2
{
    class Ex_82
    {
        private static string Invert(string a)
        {
            if (string.IsNullOrEmpty(a))
            {
                return a;
            }

            char[] charArray = a.ToCharArray();

            Array.Reverse(charArray);

            return new string(charArray);
        }

        public static void Ex_8_2()
        {
            Console.WriteLine("\n\tЗадание 8.2\n");
            string testString = "АБВГД";
            string reversed = Invert(testString);
            Console.WriteLine($"Исходная строка: {testString}");
            Console.WriteLine($"Обратная строка: {reversed}");
        }
    }

}