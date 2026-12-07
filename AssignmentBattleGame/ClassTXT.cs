using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;


namespace AssignmentBattleGame
{
    class ClassTXT
    {
        //Called after both turns are done to prevent mid-turn printing of text or mid-turn quitting of the game
        private string STxTString = "";
        private int Turns = 0;

        public ClassTXT()
        {
        }

        public void LogChoices(string PlayerName, int PlayerChoice, int Inflicted, int EnemyChoice, int EnemyInflicted)
        {
            Turns++;
            string Choice = PlayerChoice == 1 ? "attack" : PlayerChoice == 2 ? "defend" : "special move";
            string EnemyChoiceString = EnemyChoice == 1 ? "attack" : "defend";

            STxTString += "\n";
            STxTString += "Turn " + Turns + "\n";
            STxTString += PlayerName + " chose to " + Choice;
            if (PlayerChoice == 1)
            {
                STxTString += "\nDealt " + Inflicted + " damage to the enemy";
            }
            else if (PlayerChoice == 3)
            {
                STxTString += "\nUsed special move to deal " + Inflicted + " damage to the enemy";

            }
            STxTString += "\nEnemy chose to" + EnemyChoiceString;
            if (EnemyChoice == 1)
            {
                STxTString += "\nDealt " + EnemyInflicted + " damage to the enemy";
                if (PlayerChoice == 1)
                    STxTString += "\nBut it was blocked reducing " + Inflicted + " damage from the enemy";
            }
            else
            {
                if (PlayerChoice == 2)
                    STxTString += "\nWhich does nothing as both fighters defended";
                else
                    STxTString += "\nreducing " + Inflicted + " damage from " + PlayerName;
            }
        }

        public void LogChoices(string PlayerName, int PlayerChoice, int Inflicted, int EnemyChoice, int EnemyInflicted, int Winner)
        {
            Turns++;
            string Choice = PlayerChoice == 1 ? "attack" : PlayerChoice == 2 ? "defend" : "special move";
            string EnemyChoiceString = EnemyChoice == 1 ? "attack" : "defend";
            STxTString += "\n";
            STxTString += "Turn " + Turns + "\n";
            STxTString += PlayerName + " chose to " + Choice;
            if (PlayerChoice == 1)
            {
                STxTString += "\nDealt " + Inflicted + " damage to the enemy";
            }
            else if (PlayerChoice == 3)
            {
                STxTString += "\nUsed special move to deal " + Inflicted + " damage to the enemy";
            }
            STxTString += "\nEnemy chose to" + EnemyChoiceString;
            if (EnemyChoice == 1)
            {
                STxTString += "\n Dealt " + EnemyInflicted + " damage to the enemy";
                if (PlayerChoice == 1)
                    STxTString += "\nBut it was blocked reducing " + Inflicted + " damage from the enemy";
            }
            else
            {
                if (PlayerChoice == 2)
                    STxTString += "\nWhich does nothing as both fighters defended";
                else
                    STxTString += "\nreducing " + Inflicted + " damage from " + PlayerName;
            }
            if (Winner == 1)
            {
                STxTString += $"\n{PlayerName} dealt the final damage and won the battle!";
            }
            else if (Winner == 2)
            {
                STxTString += "\nThe enemy has won the battle!";
            }
        }

        public void AddWinner(string Choice)
        {
            STxTString += "\n" + Choice;
        }

        //DOWN HERE IS THE FILE CREATION AND APPENDING CODE
        public void PrintTxT()
        {
            Console.WriteLine("What is the filename?");
            string fileName = Console.ReadLine();
            if (fileName == "")
            {
                Console.WriteLine("No filename entered, defaulting to 'GameLog.txt'");
                fileName = "GameLog.txt";
            }
            //Creates a new textfile with the name stated
            CreateFile(fileName);
            //Accesses the new file and adds the text
            AppendTextToFile(fileName, STxTString);
        }

        public void CreateFile(string PFileName)
        {
            //Sets up a file stream in a variable
            StreamWriter sw;

            // This text is added only once to the file.
            if (!File.Exists(PFileName))
            {
                //Create a file to write to.
                sw = File.CreateText(PFileName);
                sw.Flush();
                sw.Close();
            }
            else
                FileMessage(1, PFileName);
        }

        public void AppendTextToFile(string PFileName, string PText)
        {
            //Sets up a file stream in a variable
            StreamWriter sw;
            //This text is always added, making the file longer over time
            if (File.Exists(PFileName) == true)
            {
                sw = File.AppendText(PFileName);
                sw.WriteLine(PText);
                sw.Flush();
                sw.Close();
            }
            else
                FileMessage(2, PFileName);
        }

        public void FileMessage(int PMsgCode, string PFileName)
        {
            Console.Clear();
            switch (PMsgCode)
            {
                case 1:
                    Console.WriteLine("file " + PFileName + " already exists");
                    PrintTxT();
                    break;
                case 2:
                    Console.WriteLine("file " + PFileName + " does not exists");
                    break;
                default:
                    Console.WriteLine("unknown error code?");
                    break;
            }

        }

    }
}
