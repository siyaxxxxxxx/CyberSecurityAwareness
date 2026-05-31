// See https://aka.ms/new-console-template for more information
using System;
using System.Media;
using System.Diagnostics;

//initial version of the chatbot, includes a voice greeting, ascii logo, and basic user interaction with cybersecurity responses
class Program
{
    //Main method start of the program
    //calls all of the main features of the chatbot in line
    static void Main(string[] args)
    {
        PlayGreeting(); //plays the voice greeting at the beginning
        ShowLogo(); //shows the ascii logo and title
        StartChat(); //starts the user interaction and the chatbot loop
    }


    //plays the voice greeting
    //use system`s default media player to play the audio
    
    static void PlayGreeting()
    {
        {
            //try-catch block is there to sort out errors
            try
            {
                string path = AppDomain.CurrentDomain.BaseDirectory + "greeting.wav";

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = path,
                    UseShellExecute = true
                };

                Process.Start(psi);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Audio error: " + ex.Message);
            }
        }
    } //added voice greeting feature
    //shows the chatbot title and ascii style interface
    //uses colours to make it more cool and interesting for the user
    static void ShowLogo()
    {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==============================================");
            Console.WriteLine(" CYBERSECURITY AWARENESS BOT ");
            Console.WriteLine("==============================================");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Your digital safety assistant\n");
            Console.ResetColor();
        } //added ascii logo feature


    //handles user interaction
    //asks or prompts the user for their name and starts the chat loop
    //includes input validation and exit condition
    static void StartChat()
    {
   
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Enter your name: ");
            Console.ResetColor();

            string name = Console.ReadLine();
        //makes sure that the user  enters a proper valid name
            while (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty. Please enter your name:");
                name = Console.ReadLine();
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nWelcome, {name}! ");
            Console.WriteLine("Ask me about passwords, phishing, or safe browsing.");
            Console.WriteLine("Type 'exit' to quit.\n");
            Console.ResetColor();
        // infinite loop to keep the chatbot running
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("You: ");
                Console.ResetColor();

                string input = Console.ReadLine()?.ToLower();
            //handles empty input
                if (string.IsNullOrWhiteSpace(input))
                {
                    BotMessage("Please type something.");
                    continue;
                }
             //exit condition
                if (input == "exit")
                {
                    BotMessage($"Goodbye, {name}! Stay safe online ");
                    break;
                }
                //sends input to response handler
                Respond(input, name);
        }//end of the chat loop
    }
    
    //displays the chatbot responses in a stled format
    //adds a typing effect to simulate a real life chatbot 
    static void BotMessage(string message)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("Bot: ");
        Console.ResetColor();
        //typing animated effect
        foreach (char c in message)
        {
            Console.Write(c);
            System.Threading.Thread.Sleep(10);
        }
        Console.WriteLine();
    } //added chatbot structure
    //handles the chatbot responses based on user input
    // this method processes users input and provides appropriate cybersecurity responses 
    // uses keyword matching to find the correct response
    static void Respond(string input, string name)
    {
        {
            if (input.Contains("how are you"))
            {
                BotMessage($"I'm doing great, {name}! Ready to keep you safe online.");
            }
            else if (input.Contains("purpose") || input.Contains("what do you do"))
            {
                BotMessage("I help you understand cybersecurity and avoid online threats.");
            }
            else if (input.Contains("password"))
            {
                BotMessage("Use strong passwords with uppercase, lowercase, numbers, and symbols. Never reuse passwords.");
            }
            else if (input.Contains("phishing"))
            {
                BotMessage("Phishing is when scammers trick you into giving personal info through fake emails or links.");
            }
            else if (input.Contains("safe browsing"))
            {
                BotMessage("Always use secure websites (https), avoid suspicious downloads, and keep your browser updated.");
            }
            else if (input.Contains("what can i ask"))
            {
                BotMessage("You can ask about passwords, phishing, safe browsing, and online safety tips.");
            }
            else
            {
                // standard default text for any unkown input
                BotMessage("I didn’t understand that. Try asking about cybersecurity topics.");
            }
        }//added interactive response handling based on what the user types in
    }
}
