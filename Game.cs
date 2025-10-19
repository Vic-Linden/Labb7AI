using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb7AI
{
    internal class Game
    {
        private string[] words = {"aldor", "victoria", "chas", "castle", "leopard", "university"};
        private Random random = new Random();
        private string chosenWord;
        private string shuffledWord;

        public void Start() 
        {
            //chooses a random word from the array/list.
            chosenWord = words[random.Next(words.Length)];

            //Convert the word to a char array.
            char[] letters = chosenWord.ToCharArray(); 

            //This for-loop was the most challenging for me. i learned to make a loop with Random to shuffle the letters in an array.
            //By using a variable (temp) i was able to swith 2 letters without losing any data.
            //It helped me to understand better of how arrays and index works.
            for (int i = 0; i < letters.Length; i++) //Loops through every letter in the word.
            {
                int randomIndex = random.Next(letters.Length); //chooses a random index in the array.
                char temp = letters[i]; //Temporarily stores the current letter.
                letters[i] = letters[randomIndex]; //Replaces the current letter with a random chosen one.
                letters[randomIndex] = temp; //Moves the stored letter to the random position.
            }

            //turn the shuffle word back into a string.
            shuffledWord = new string(letters);
            //Print out on the console the random word plus it will be shuffled.
            Console.WriteLine("Random word: " + shuffledWord);
            GuessWord();
        }

        int attempts = 0;
        bool guessWin = false;
        public void GuessWord() 
        {
            while (attempts < 3 && !guessWin) //The user has attempts left and hasent guess correct.
            {
                Console.Write("Guess your word: ");
                string guess = Console.ReadLine();
                attempts++; //Increases the number of attempts.

                if (guess == chosenWord) //if the user answers correct.
                {
                    Console.WriteLine("Correct!!");
                    guessWin = true; //Ends the loop by setting GuessWin to true.
                }
                else 
                {
                    //Print out a message and shows how many attempts remains.
                    Console.WriteLine("Wrong guess, try again! You have " + (3 - attempts) + " attempts left!");
                }                  
            }
            if (!guessWin) //Prints out if all the attempts are used.
            {
                Console.WriteLine("Game over! The correct word was " + chosenWord);
            }
        }




    }
}
