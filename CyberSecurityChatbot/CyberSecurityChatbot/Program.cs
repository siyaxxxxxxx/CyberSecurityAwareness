// See https://aka.ms/new-console-template for more information
using System;
using System.Media;
using System.Diagnostics;

//initial version of the chatbot, includes a voice greeting, ascii logo, and basic UI with cybersecurity responses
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
    }
    //added voice greeting feature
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
            if (input == "exit")
            {
                BotMessage($"Goodbye, {name}! Stay safe online ");
                break;
            }
            {
                BotMessage($"Goodbye, {name}! Stay safe online");
                    break;
            }
                   
            // Processes the user's message
            ProcessInput(input, name);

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

    // Processes the user's input and sends it to the chatbot response system
    static void ProcessInput(string input, string name)
    {
        // Handles empty input
        if (string.IsNullOrWhiteSpace(input))
        {
            BotMessage("Please type something.");
            return;
        }

        // Sends input to the response handler
        Respond(input.ToLower(), name);
    }


    // Random object for selecting random responses
    static Random random = new Random();

    // Stores multiple password safety responses
    static string[] passwordTips =
    {
"Use strong passwords with uppercase, lowercase, numbers, and symbols.",
"Avoid using personal information like birthdays in passwords.",
"Never reuse the same password across multiple accounts."
};

    // Stores multiple phishing awareness responses
    static string[] phishingTips =
    {
"Phishing scams often use fake emails to steal information.",
"Never click suspicious links from unknown senders.",
"Always verify website URLs before entering personal information."
};

    // Stores multiple safe browsing responses
    static string[] safeBrowsingTips =
    {
"Only visit secure websites that use HTTPS.",
"Avoid downloading files from untrusted websites.",
"Keep your browser and antivirus software updated."
};
    // Stores multiple scam responses
    static string[] scamTips =
{
"Scammers often pretend to be trusted companies.",
"Never share banking details with strangers online.",
"Be cautious of messages creating urgency or panic."
};
    // Stores multiple malware responses  

    static string[] malwareTips =
    {
"Install antivirus software to help protect your device.",
"Avoid downloading files from suspicious websites.",
"Keep your software updated to reduce security risks."
    };
// Stores all cybersecurity topics the user is interested in
static List<string> userInterests = new List<string>();
    static string favouriteTopic = "";

    // Stores cybersecurity tasks that users can try
    static string[] securityTasks =
    {
"Review your social media privacy settings today.",
"Update one weak password to a stronger password.",
"Enable two-factor authentication on an important account.",
"Check your device for software updates."
};

    // Stores a simple cybersecurity quiz question
    static string quizAnswer = "";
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
                favouriteTopic = "password";

                if (!userInterests.Contains("password"))
                {
                    userInterests.Add("password");
                }

                BotMessage(passwordTips[random.Next(passwordTips.Length)]);
            
        }

            else if (input.Contains("phishing"))
            {
                favouriteTopic = "phishing";
                if (!userInterests.Contains("phishing"))
                {
                    userInterests.Add("phishing");
                }
                BotMessage(phishingTips[random.Next(phishingTips.Length)]);
            }
            else if (input.Contains("safe browsing"))
            {
                BotMessage(safeBrowsingTips[random.Next(safeBrowsingTips.Length)]);
            }

            else if (input.Contains("privacy"))
            {
                favouriteTopic = "privacy";
                if (!userInterests.Contains("privacy"))
                {
                    userInterests.Add("privacy");
                }


                BotMessage("Great! I'll remember that you're interested in privacy and online protection.");
            }

            else if (input.Contains("tell me more"))
            {
                if (favouriteTopic == "privacy")
                {

                    BotMessage("Since you're interested in privacy, remember to review your social media privacy settings regularly.");
                }
                else if (favouriteTopic == "password")

                {
                    BotMessage("A password manager can help you create and store secure passwords safely.");
                }
                else if (favouriteTopic == "phishing")
                {
                    BotMessage("Be cautious of urgent emails asking for personal or banking information.");
                }
                else
                {
                    BotMessage("Can you tell me which cybersecurity topic you'd like to learn more about?");
                }
               
            }
            
                    else if (input.Contains("what can i ask"))
            {
                BotMessage("You can ask about passwords, phishing, safe browsing, scams, malware, privacy, safe browsing or request a cybersecurity activity.");
            }

            else if (input.Contains("scam"))
            {
                favouriteTopic = "scam";
                if (!userInterests.Contains("scam"))
                {
                    userInterests.Add("scam");
                }

                BotMessage(scamTips[random.Next(scamTips.Length)]);
            }

            else if (input.Contains("malware") || input.Contains("virus"))
            {
                favouriteTopic = "malware";
                if (!userInterests.Contains("malware"))
                {
                    userInterests.Add("malware");
                }

                BotMessage(malwareTips[random.Next(malwareTips.Length)]);
            }

            else if (input.Contains("worried") || input.Contains("scared"))
            {
                BotMessage("I understand your concern. Online threats can feel overwhelming sometimes.");

                BotMessage("Remember to avoid suspicious links and protect your personal information online.");
            }

else if (input.Contains("confused") || input.Contains("frustrated"))
            {
                BotMessage("That's okay. Cybersecurity can be confusing at first.");

                BotMessage("Take your time and always verify information before clicking suspicious links.");
            }

            // standard default text for any unkown input

            // Allows the chatbot to recall the user's interests
            else if (input.Contains("what do you remember"))
            {
                if (userInterests.Count > 0)
                {
                    BotMessage($"You have shown interest in: {string.Join(", ", userInterests)}.");
                }
                else
                {
                    BotMessage("I haven't learned your interests yet.");
                }
            }

            // Provides a cybersecurity awareness activity
            else if (input.Contains("activity") || input.Contains("task") || input.Contains("challenge"))
            {
                BotMessage(securityTasks[random.Next(securityTasks.Length)]);
            }

            // Starts a cybersecurity quiz
            else if (input.Contains("quiz"))
            {
                quizAnswer = "phishing";

                BotMessage("Quiz Time!");
                BotMessage("What type of cyberattack uses fake emails to trick users into revealing personal information?");
            }

            
// Checks the user's quiz answer
else if (quizAnswer != "")
            {
                if (input.Contains(quizAnswer))
                {
                    BotMessage("Correct! Well done.");

                    quizAnswer = "";
                }
                else
                {
                    BotMessage("Not quite. The correct answer was phishing.");

                    quizAnswer = "";
                }
            }
            else
                {
                    BotMessage("I’m not sure I understand.");

                    BotMessage("Try asking about passwords, phishing, scams, malware, privacy, or safe browsing.");
                }
            }
            //added interactive response handling based on what the user types in
    }
}
