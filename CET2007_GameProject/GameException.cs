using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    internal class GameException
    {
        // Custom exception for invalid character selection for out of bounds menu index
        public class InvalidCharacterSelectionException : Exception
        {
            public int AttemptedIndex { get; }

            public InvalidCharacterSelectionException(string message, int attemptedIndex) : base(message)
            {
                AttemptedIndex = attemptedIndex;
            }
        }

        // Custom exception for illegal actions during combat
        public class InvalidBattleActionException : Exception
        {
            public InvalidBattleActionException(string message) : base(message)
            {
            }
        }
    }
}
}
