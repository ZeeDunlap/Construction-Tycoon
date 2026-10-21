using System;
    public class PlayerData
    {
        public int Level;
        public int LevelXp;
        public int Money;
        
        private const int MinimumLevelXp = 50;
        private const double LevelIncrease = 1.8;

        /**
         * Returns the amount of XP required for the current Level
         */
        private int GetRequiredExperience()
        {
            return MinimumLevelXp + (int) Math.Floor(Math.Pow(Level, LevelIncrease));
        }
        
        /**
         * Returns the amount of XP required for the specified Level
         */
        private int GetRequiredExperience(int level)
        {
            return MinimumLevelXp + (int) Math.Floor(Math.Pow(level, LevelIncrease));
        }

        /**
         * Add Experience to the Player, Leveling up is handled
         */
        public void AddExperience(int experience)
        {
            while (true)
            {
                var requiredExperience = GetRequiredExperience();
                if (LevelXp + experience >= requiredExperience)
                {
                    var excessXp = (LevelXp + experience) - requiredExperience;
                    // Level up
                    LevelXp = 0;
                    Level++;
                    experience = excessXp;
                    continue;
                }
                LevelXp += experience;
                break;
            }
        }

        /**
         * Adds money to the players bank
         */
        public void addMoney(int deposit)
        {
            Money += deposit;
        }

        /**
         * Returns true if the cost has been removed from the player's money, else return false
         */
        public bool removeMoney(int cost)
        {
            if (Money >= cost)
            {
                Money -= cost;
                return true;
            }
            return false;
        }
        
    }