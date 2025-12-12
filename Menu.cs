using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace ALIMS___Final_Project
{

    internal class UserOptions
    {
        private int SelectedIndex;
        private string[] Options;
        private string Prompt;

        public UserOptions(string prompt, string[] options)
        {
            Prompt = prompt;
            Options = options;
            SelectedIndex = 0;
        }


        public static void title()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("===================================================================================================================================================================================================================");
            Console.WriteLine(@"                                                     
                                           _____       _ _               _     _ _                                       _                 ___   _     ________  ___ _____ 
                                          |  _  |     | (_)             | |   (_) |                                     (_)               / _ \ | |   |_   _|  \/  |/  ___|
                                          | | | |_ __ | |_ _ __   ___   | |    _| |__  _ __ __ _ _ __ _   _    _   _ ___ _ _ __   __ _   / /_\ \| |     | | | .  . |\ `--. 
                                          | | | | '_ \| | | '_ \ / _ \  | |   | | '_ \| '__/ _` | '__| | | |  | | | / __| | '_ \ / _` |  |  _  || |     | | | |\/| | `--. \
                                          \ \_/ / | | | | | | | |  __/  | |___| | |_) | | | (_| | |  | |_| |  | |_| \__ \ | | | | (_| |  | | | || |_____| |_| |  | |/\__/ /
                                           \___/|_| |_|_|_|_| |_|\___|  \_____/_|_.__/|_|  \__,_|_|   \__, |   \__,_|___/_|_| |_|\__, |  \_| |_/\_____/\___/\_|  |_/\____/ 
                                                                                                       __/ |                      __/ |                                    
                                                                                                      |___/                      |___/                                      ");
            Console.WriteLine("===================================================================================================================================================================================================================\n");

            Console.ResetColor();
        }
       
        private void DisplayOptions()
        {
            WriteLine(Prompt);
            for (int i = 0; i < Options.Length; i++)
            {
                string currentOption = Options[i];
                string prefix;

                if (i == SelectedIndex)
                {
                    prefix = ">";
                    ForegroundColor = ConsoleColor.Black;
                    BackgroundColor = ConsoleColor.White;
                }
                else
                {
                    prefix = " ";
                    ForegroundColor = ConsoleColor.White;
                    BackgroundColor = ConsoleColor.Black;
                }

                    WriteLine($"{prefix} << {currentOption} >>");
            }
            ResetColor();
        }

        public int Run()
        {
            ConsoleKey keyPressed;
            do
            {
                Clear();    
                title();
                DisplayOptions();
                ConsoleKeyInfo keyInfo = ReadKey(true);
                keyPressed = keyInfo.Key;


                if (keyPressed == ConsoleKey.UpArrow)
                {
                    SelectedIndex--;     
                    if (SelectedIndex == -1)
                    {
                        SelectedIndex = Options.Length - 1;
                    }
                }
                else if (keyPressed == ConsoleKey.DownArrow)
                {
                    SelectedIndex++;
                    if (SelectedIndex == Options.Length)
                    {
                        SelectedIndex = 0;
                    }
                }
            } while (keyPressed != ConsoleKey.Enter);
              
            return SelectedIndex;
        }
                      
    }
}
