using System;
using System.Collections.Generic;
using System.Linq;

namespace WordleApp.Core
{
    public enum LetterState
    {
        Empty,
        Checking,
        Correct,       // Acertada (verde)
        Misplaced,     // En otro sitio (amarillo)
        Incorrect      // No esta (gris)
    }

    public class GuessResult
    {
        public char Letter { get; set; }
        public LetterState State { get; set; }
    }

    public class GameStats
    {
        public int GamesPlayed { get; set; }
        public int Wins { get; set; }
        public int CurrentStreak { get; set; }
        public int MaxStreak { get; set; }
        
        // Guardo los cuadrados que se pegan al portapapeles cuando se da a compartir
        public string LastGameShareGrid { get; set; } = string.Empty;
    }

    public class WordleGame
    {
        public const int MaxGuesses = 6;
        public const int WordLength = 5;

        private string targetWord;
        private List<string> guesses;
        private string currentGuess;

        public GameStats Stats { get; private set; }

        public bool IsGameOver { get; private set; }
        public bool IsGameWon { get; private set; }
        public int CurrentAttempt => guesses.Count;
        public string CurrentGuess => currentGuess;
        public bool IsInitialized => !string.IsNullOrEmpty(targetWord) && targetWord.Length == WordLength;

        public WordleGame(GameStats sharedStats)
        {
            Stats = sharedStats ?? new GameStats();
            guesses = new List<string>();
            currentGuess = string.Empty;
            targetWord = string.Empty;
        }

        public void StartNewGame(string word)
        {
            targetWord = word.ToUpper();
            guesses.Clear();
            currentGuess = string.Empty;
            IsGameOver = false;
            IsGameWon = false;
        }

        public bool AddLetter(char c)
        {
            if (IsGameOver) return false;
            if (currentGuess.Length < WordLength)
            {
                currentGuess += char.ToUpper(c);
                return true;
            }
            return false;
        }

        public bool RemoveLetter()
        {
            if (IsGameOver) return false;
            if (currentGuess.Length > 0)
            {
                currentGuess = currentGuess.Substring(0, currentGuess.Length - 1);
                return true;
            }
            return false;
        }

        public GuessResult[]? SubmitGuess()
        {
            if (IsGameOver || currentGuess.Length < WordLength)
            {
                return null;
            }

            GuessResult[] results = new GuessResult[WordLength];
            char[] targetChars = targetWord.ToCharArray();
            bool[] targetUsed = new bool[WordLength];

            // por defecto todas son incorrectas
            for (int i = 0; i < WordLength; i++)
            {
                results[i] = new GuessResult { Letter = currentGuess[i], State = LetterState.Incorrect };
            }

            // Busco las exactas
            for (int i = 0; i < WordLength; i++)
            {
                if (currentGuess[i] == targetChars[i])
                {
                    results[i].State = LetterState.Correct;
                    targetUsed[i] = true;
                }
            }

            // Ahora busco las que estan, pero en otro sitio
            for (int i = 0; i < WordLength; i++)
            {
                if (results[i].State == LetterState.Correct) continue;

                for (int j = 0; j < WordLength; j++)
                {
                    if (!targetUsed[j] && currentGuess[i] == targetChars[j])
                    {
                        results[i].State = LetterState.Misplaced;
                        targetUsed[j] = true;
                        break;
                    }
                }
            }

            guesses.Add(currentGuess);
            
            // Comprobar si se ha ganado
            if (currentGuess == targetWord)
            {
                IsGameOver = true;
                IsGameWon = true;
                UpdateStats(true);
            }
            else if (guesses.Count >= MaxGuesses)
            {
                IsGameOver = true;
                IsGameWon = false;
                UpdateStats(false);
            }

            currentGuess = string.Empty;
            return results;
        }

        private void UpdateStats(bool won)
        {
            Stats.GamesPlayed++;
            if (won)
            {
                Stats.Wins++;
                Stats.CurrentStreak++;
                if (Stats.CurrentStreak > Stats.MaxStreak)
                {
                    Stats.MaxStreak = Stats.CurrentStreak;
                }
            }
            else
            {
                Stats.CurrentStreak = 0;
            }
        }
    }
}
