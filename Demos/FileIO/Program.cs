using System.IO;

namespace FileIO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string FilePath = "data.txt";
            if (File.Exists("austin.txt"))
            {
                Console.WriteLine("Yep that is there!");
            }


            StreamReader reader = null;
            try
            {
                reader = new StreamReader(FilePath);
                string line = "";
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading: " + ex.Message);
            }
            if(reader != null)
            {
                reader.Close();
            }


            //StreamWriter writer = null;
            //try
            //{
            //    writer = new StreamWriter(FilePath);
            //
            //    writer.Write("Hello ");
            //    writer.WriteLine("File!");
            //    writer.WriteLine("New line!");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("Error writing: " + ex.Message);
            //}
            //
            //if(writer != null)
            //{
            //    writer.Close();
            //}

        }
    }
}
