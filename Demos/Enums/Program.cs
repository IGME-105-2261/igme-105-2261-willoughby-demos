namespace Enums
{        
    enum DamageType
    {
        Fire,
        Poison,
        Slashing,
        Cold,
        Acid
    }

    internal class Program
    {
        //const int Fire = 1;
        //const int Poison = 2;
        //const int Slashing = 3;
        //const int Cold = 4;

        static void Main(string[] args)
        {
            string userInput;

            DamageType typeOfDamage = DamageType.Fire;

            DealDamage(typeOfDamage);

            DealDamage(DamageType.Poison);

            Console.Write("What type of damage? (Fire, Posion, Slashing, Cold, Acid): ");
            userInput = Console.ReadLine().Trim();
            while(!Enum.TryParse<DamageType>(userInput, true, out typeOfDamage) ||
                !Enum.IsDefined(typeof(DamageType), typeOfDamage))
            {
                Console.Write("Not a valid type, try again!: ");
                userInput = Console.ReadLine().Trim();
            }

            DealDamage(typeOfDamage);
        }

        /// <summary>
        /// Prints a message based on damage type
        /// </summary>
        /// <param name="type">Type of damage to be dealt</param>
        static void DealDamage(DamageType type)
        {
            switch(type)
            {
                case DamageType.Fire:
                    Console.WriteLine("You deal fire damage! It's hot!");
                    break;

                case DamageType.Poison:
                    Console.WriteLine("The room fills with deadly gas!");
                    break;

                case DamageType.Slashing:
                    Console.WriteLine("Spinning blades come out of the wall!");
                    break;

                case DamageType.Cold:
                    Console.WriteLine("You are transported to Rochester NY in February!");
                    break;

                default:
                    Console.WriteLine("That shouldn't happen...");
                    break;
            }
        }
    }
}
