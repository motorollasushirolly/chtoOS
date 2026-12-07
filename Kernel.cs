using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Sys = Cosmos.Kernel.System;

namespace chtoOS
{

    public class Kernel : Sys.Kernel
    {


        protected override void BeforeRun()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("--------------");
            Console.WriteLine("chtoOS by chto");
            Console.WriteLine("--------------");
        }

        private void Notepad()
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("Type text: ");
            var prtxt = Console.ReadLine();
            Console.WriteLine("Typed text: " + prtxt);
            Console.WriteLine("=========================================");
        }

        private void GuessTheNumberGame()
        {
            Console.WriteLine("=============GUESS THE NUMBER=============");
            Console.WriteLine("The number is: ");
            var number = Console.ReadLine();
            Console.WriteLine("The number is: 93");
            Console.WriteLine("You typed: " + number);
            Console.WriteLine("If you don't guessed then try again later!");
            Console.WriteLine("==========================================");
        }
        private void chtoOSsetup()
        {
            Console.Clear();
            Console.WriteLine("===chtoOS graphical appearence setup===");
            Console.WriteLine("If you want to setup graphical appearence of chtoOS - type something");
            Console.WriteLine("and press Enter");
            Console.WriteLine("If you don't want to setup graphical appearence of chtoOS - restart your PC");
            Console.WriteLine("============================================================================");
            Console.ReadLine();
            Console.WriteLine("Installation has started!");
            Console.WriteLine("Username: ");
            var username = Console.ReadLine();
            Console.WriteLine("Username is: " + username);
            Console.WriteLine("Password (optional): ");
            var password = Console.ReadLine();
            Console.WriteLine("Password is: " + password);
            Console.WriteLine("Installation complete!");
            Console.WriteLine("============================================================================");
        }

        private void ClickerGame()
        {
            Console.WriteLine("====CLICKER====");
            Console.WriteLine("Press ENTER 50 times to complete the game");
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();
            Console.WriteLine("Congratulations! Now you can exit just pressing ENTER!");
            Console.ReadLine();
        }

        protected override void Run()
        {
            Console.Write("Command: ");
            var input = Console.ReadLine();
            switch (input)
            {
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Unknown command : " + input);
                    Console.WriteLine("Type command help");
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case "help":
                    Console.WriteLine("==============================================");
                    Console.WriteLine("help - Shows all commands");
                    Console.WriteLine("info - Shows information about system");
                    Console.WriteLine("clear - Clears the screen");
                    Console.WriteLine("printtxt - Types text");
                    Console.WriteLine("blackbg - Makes black background of screen");
                    Console.WriteLine("graybg - Makes gray background of screen");
                    Console.WriteLine("whitebg - Makes gray background of screen");
                    Console.WriteLine("blacktxt - Makes black text");
                    Console.WriteLine("whitetxt - Makes white text");
                    Console.WriteLine("greentxt - Makes green text");
                    Console.WriteLine("adminaccess - Gives admin access");
                    Console.WriteLine("rmvadminaccess - Removes admin access");
                    Console.WriteLine("======================THEMES=====================");
                    Console.WriteLine("normaltheme - Makes normal theme (gray and green)");
                    Console.WriteLine("blacknwhite1 - Makes black and white theme");
                    Console.WriteLine("blacknwhite2 - Other variant of the black and white theme");
                    Console.WriteLine("=================================================");
                    Console.WriteLine("=====================GAMES====================");
                    Console.WriteLine("clicker - Starts a clicker game");
                    Console.WriteLine("numberguess - Starts a Guess the Number game");
                    Console.WriteLine("==============================================");
                    Console.WriteLine("======================OTHER===================");
                    Console.WriteLine("setup - Setups graphical appeareance of chtoOS");
                    Console.WriteLine("==============================================");
                    break;
                case "info":
                    Console.WriteLine("===================");
                    Console.WriteLine("chtoOS Information");
                    Console.WriteLine("Version: 1.0");
                    Console.WriteLine("Architecture: x64");
                    Console.WriteLine("===================");
                    break;
                case "printtxt":
                    Notepad();
                    break;
                case "blackbg":
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case "graybg":
                    Console.BackgroundColor = ConsoleColor.DarkGray;
                    break;
                case "whitebg":
                    Console.BackgroundColor = ConsoleColor.White;
                    break;
                case "blacktxt":
                    Console.ForegroundColor = ConsoleColor.Black;
                    break;
                case "whitetxt":
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case "greentxt":
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case "normaltheme":
                    Console.BackgroundColor = ConsoleColor.DarkGray;
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case "blacknwhite1":
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case "blacknwhite2":
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    break;
                case "adminaccess":
                    Console.WriteLine("Admin access granted");
                    break;
                case "rmvadminaccess":
                    Console.WriteLine("Admin access is removed");
                    break;
                case "setup":
                    chtoOSsetup();
                    break;
                case "clicker":
                    ClickerGame();
                    break;
                case "numberguess":
                    GuessTheNumberGame();
                    break;
                case "clear":
                    Console.Clear();
                    break;
            }
        }
    }
}
