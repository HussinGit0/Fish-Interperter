using FishInterpreter.Lib.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FishInterpreter.Lib.Execution.Storage
{
    public class InstructionStorage
    {
        public Dictionary<Position, char> _fishCode;
        private int _maxWidth;
        private int _maxHeight;

        public Dictionary<Position, char> FishCode
        {
            get { return _fishCode; }
            private set { _fishCode = value; }
        }

        public int MaxWidth
        {
            get { return _maxWidth; }
            private set { _maxWidth = value; }
        }

        public int MaxHeight
        {
            get { return _maxHeight; }
            private set { _maxHeight = value; }
        }

        public InstructionStorage()
        {
            _fishCode = new Dictionary<Position, char>();
            
            // Starts with no width nor height.
            _maxHeight = -1;
            _maxWidth = -1;
        }

        public void ParseInput(string? input)
        {
            if (input == string.Empty || input == null)
                return;

            int x = 0;
            int y = 0;

            foreach (char symbol in input)
            {
                if (symbol == ' ')
                {
                    x++;
                    continue;
                }

                if (symbol == '\r')
                {
                    continue;
                }

                if (symbol == '\n')
                {
                    x = 0;
                    y++;
                    continue;
                }

                this.AddInstruction(new Position(x,y), symbol);
                x++;                    
            }
        }

        public void AddInstruction(Position position, char instruction)
        {
            if (FishCode.TryGetValue(position, out _))
                FishCode[position] = instruction;
            else
                FishCode.Add(position, instruction);

            // Change the max border, does not take into account negative numbers.
            this.UpdateMaxSize(position);
        }

        private void UpdateMaxSize(Position position)
        {
            if (position.XPosition > _maxWidth)
                _maxWidth = position.XPosition;

            if (position.YPosition > _maxHeight)
                _maxHeight = position.YPosition;
        }

        /// <summary>
        /// Returns a character in a certain position.
        /// </summary>
        /// <param name="position">The position to check.</param>
        /// <returns>Returns the symbol in a certain coordinate. Or an empty char if nothing is found.</returns>
        public char GetCharacterAtPosition(Position position)
        {
            if (this.FishCode.TryGetValue(position, out char character))
                return character;

            return ' ';
        }
    }
}
