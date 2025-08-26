string? choice;
string file = "courseData.txt";

do
{
    Console.WriteLine("1) Characters on file.");
    Console.WriteLine("2) Add new character.");
    Console.WriteLine("Enter any other key to exit.");

    choice = Console.ReadLine();

    if (choice == "1")
    {
        int charamount = 0;
        if (File.Exists(file))
        {
            StreamReader sr = new(file, true);
            while (!sr.EndOfStream)
            {
                string? line = sr.ReadLine();
                string[] arr = String.IsNullOrEmpty(line) ? [] : line.Split('|');

                Console.WriteLine("ID: {0}\nName: {1}\nRelationship to Mario: {2}\n", charamount + 1, arr[0], arr[1]);
                charamount++;
            }
            sr.Close();

            if (charamount == 1)
            {
                Console.WriteLine(charamount + " character saved to file\n");
            }
            else if (charamount > 1)
            {
                Console.WriteLine(charamount + " characters saved to file\n");
            }
            
        }
            else
            {
                Console.WriteLine("File does not exist");
            }
    }
    else if (choice == "2")
    {
        StreamWriter sw = new(file, true);
        for (int i = 0; i < 7; i++)
        {
            Console.Write("Character Name: ");
            string? name = Console.ReadLine();

            Console.Write("Relationship to Mario: ");
            string? relationship = Console.ReadLine();

            sw.WriteLine("{0}|{1}",name, relationship);

            Console.WriteLine("Add another character (Y/N)?");
            string? resp = Console.ReadLine()?.ToUpper();
            if (resp != "Y") { break; }
        }
        sw.Close();
    }    
} while (choice == "1" || choice == "2");