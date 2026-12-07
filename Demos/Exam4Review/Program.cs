using System.IO;

namespace Exam4Review
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Can't create a character, because character class is abstract
            //Character myCharacter = new Character(10, 20, "Austin");

            Player myPlayer = new Player("Cortland");
            myPlayer.Print();
            myPlayer.Attack();

            Enemy myEnemy = new Enemy(5, 10, "Zombie", 5);
            
            List<Character> characters = new List<Character>();
            characters.Add(myPlayer);
            characters.Add(myEnemy);
            characters.Add(new Enemy(2, 6, "Bat", 1));
            
            for(int i = 0; i < characters.Count; i++)
            {
                characters[i].Attack();
            
                if (characters[i] is Player)
                {
                  //Player tempPlayer = (Player)characters[i];
                  //tempPlayer.Print();
            
                  ((Player)characters[i]).Print();
                }
                else if (characters[i] is Enemy)
                {
                    Console.WriteLine("Enemy doesn't have a print!");
                }
            }


            //File IO
            //StreamReader = for reading files into our program
            //StreamWriter = for writing files from our program

            //This uses a relative file path from the .exe location
            //StreamWriter output = null;
            //
            //try
            //{
            //    output = new StreamWriter("../../../testing.txt");
            //    output.WriteLine("Hello World!");
            //    output.WriteLine("This is a file!");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Error! {ex.Message}");
            //}
            //
            //if(output != null)
            //{
            //    output.Close();
            //}

            StreamReader input = null;

            try
            {
                input = new StreamReader("../../../other.txt");

                string line = null;
                while((line = input.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            } 
            catch(Exception ex)
            {
                Console.WriteLine($"Error! {ex.Message}");
            }

            if (input != null)
            {
                input.Close();
            }
        }
    }
}
