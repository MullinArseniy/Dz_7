namespace Ex_8_6
{
    public class Song
    {
        private string name;
        private string author;
        private Song prev;

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Название песни не может быть пустым");
                }
                else
                {
                    name = value;
                }
            }
        }

        public string Author
        {
            get { return author; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Автор песни не может быть пустым");
                }
                else
                {
                    author = value;
                }
            }
        }

        public Song Prev
        {
            get { return prev; }
            set
            {
                prev = value; 
            }
        }

        public string PrintInfo()
        {
            return $"\"{name}\" - {author}";
        }

        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is Song))
                return false;

            Song other = (Song)obj;
            return this.name == other.name && this.author == other.author;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(name, author);
        }
    }

    public class Ex_86
    {
        public static void Ex_8_6()
        {
            Console.WriteLine("\n\tЗадание 8.6\n");

            // Создание песен с использованием свойств
            Song song1 = new Song();
            song1.Name = "Clown";  
            song1.Author = "Korn"; 

            Song song2 = new Song();
            song2.Name = "Risk";     
            song2.Author = "Deftones";   
            song2.Prev = song1;         

            Song song3 = new Song();
            song3.Name = "Left Behind";     
            song3.Author = "Slipknot"; 
            song3.Prev = song2;      

            Song song4 = new Song();
            song4.Name = "Floods";   
            song4.Author = "Pantera"; 
            song4.Prev = song3;       

            Song[] songs = { song1, song2, song3, song4 };

            
            foreach (var song in songs)
            {
                Console.WriteLine(song.PrintInfo()); 
            }

            // Сравнение первой и второй песни
            Console.WriteLine("\nСравнение первой и второй песни:");
            if (song1.Equals(song2))
                Console.WriteLine("Песни одинаковы");
            else
                Console.WriteLine("Песни разные");
        }
    }
}