using System.Diagnostics.Metrics;
using System.Globalization;
using System.Linq.Expressions;
using NLog;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

string file = "mario.csv";
// make sure movie file exists
if (!File.Exists(file))
{
    logger.Error("File does not exist: {File}", file);
}
else
{
    // create list of characters
    // lists are used since we do not know number of lines of data
    List<Character> characters = [];
    // to populate the lists with data, read from the data file
    try
    {
        StreamReader sr = new(file);
        // first line contains column headers
        sr.ReadLine();
        while (!sr.EndOfStream)
        {
            string? line = sr.ReadLine();
            if (line is not null)
            {
                Character character = new();

                string[] characterDetails = line.Split(',');

                character.Id = UInt64.Parse(characterDetails[0]);
                character.Name = characterDetails[1] ?? string.Empty;
                character.Description = characterDetails[2] ?? string.Empty;
                character.species = characterDetails[3] ?? string.Empty;
                character.First_Apperance = characterDetails[4] ?? string.Empty;
                character.Year_Created = characterDetails[5] ?? string.Empty;
                characters.Add(character);
            }
        }
        sr.Close();
    }
    catch (Exception ex)
    {
        logger.Error(ex.Message);
    }
    string? choice;
    do
    {
        // display choices to user
        Console.WriteLine("1) Add Character");
        Console.WriteLine("2) Display All Characters");
        Console.WriteLine("Enter to quit");

        // input selection
        choice = Console.ReadLine();
        logger.Info("User choice: {Choice}", choice);

        if (choice == "1")
        {
            // Add Character
            Character character = new();
            Console.WriteLine("Enter new character name: ");
            character.Name = Console.ReadLine() ?? string.Empty;
            if (!string.IsNullOrEmpty(character.Name))
            {
                // check for duplicate name
                List<string> LowerCaseNames = characters.ConvertAll(character => character.Name.ToLower());
                if (LowerCaseNames.Contains(character.Name.ToLower()))
                {
                    logger.Info($"Duplicate name {character.Name}");
                }
                else
                {
                    // generate id - use max value in Ids + 1
                    character.Id = characters.Max(character => character.Id) + 1;
                    // input character description
                    Console.WriteLine("Enter description:");
                    character.Description = Console.ReadLine() ?? string.Empty;
                    Console.WriteLine("Enter species:");
                    character.species = Console.ReadLine() ?? string.Empty;
                    Console.WriteLine("Enter first apperance:");
                    character.First_Apperance = Console.ReadLine() ?? string.Empty;

                    int j = 1;
                    for (int i = 0; i < j; i++)
                    {
                        Console.WriteLine("Enter the numeric year created:");
                        character.Year_Created = Console.ReadLine();
                        try
                        {
                            int.Parse(character.Year_Created);
                        }
                        catch
                        {
                            Console.WriteLine("For example: 1994, 2026, ect.");
                            j++;
                        }
                    }

                    // create file from data
                    StreamWriter sw = new(file, true);
                    sw.WriteLine($"{character.Id},{character.Name},{character.Description},{character.species},{character.First_Apperance},{character.Year_Created}");
                    sw.Close();
                    // add new character details to Lists
                    characters.Add(character);
                    // log transaction
                    logger.Info($"Character id {character.Id} added");
                }
            }
            else
            {
                logger.Error("You must enter a name");
            }
        }
        else if (choice == "2")
        {
            // Display All Characters
            // loop thru Lists
            foreach(Character character in characters)
            {
                // display character details
                Console.WriteLine(character.Display());
                Console.WriteLine();
            }
        }
    } while (choice == "1" || choice == "2");
}

logger.Info("Program ended");