namespace Ex_8_4
{
    class Ex_84
    {
        private static bool ObjectsIFormattable(object obj)
        {

            if (obj is IFormattable)
            {
                return true;
            }

            return obj as IFormattable != null;
        }

        public static void Ex_8_4()
        {
            Console.WriteLine("\n\tЗадание 8.4\n");
            object test1 = 123; 
            object test2 = new DateTime(); 
            object test3 = "строка"; 
            object test4 = new object(); 

            Console.WriteLine($"{test1} - {Ex_84.ObjectsIFormattable(test1)}");
            Console.WriteLine($"{test2} - {Ex_84.ObjectsIFormattable(test2)}");
            Console.WriteLine($"{test3} - {Ex_84.ObjectsIFormattable(test3)}");
            Console.WriteLine($"{test4} - {Ex_84.ObjectsIFormattable(test4)}");

        }
    }

}