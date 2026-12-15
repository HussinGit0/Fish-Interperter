namespace FishInterpreter.Lib.Execution.Instructions;

using FishInterpreter.Lib.Data;
using FishInterpreter.Lib.Execution.Instructions.CodeBoxInstructions;
using FishInterpreter.Lib.Execution.Instructions.IOInstructions;
using FishInterpreter.Lib.Execution.Instructions.MathInstructions;
using FishInterpreter.Lib.Execution.Instructions.MemoryInstructions;
using FishInterpreter.Lib.Execution.Instructions.MovementInstructions;

/// <summary>
/// A class containing all instructions and their corresponding classes.
/// </summary>
public class InstructionsDictionary
{
    /// <summary>
    /// These values represent hexadecimal numbers.
    /// </summary>
    public readonly string ConstantValues = "0123456789abcdef";

    /// <summary>
    /// Defines all available instructions in the fish language.
    /// </summary>
    private readonly Dictionary<char, IFishInstruction> _instructions =
        new Dictionary<char, IFishInstruction>()
        {
            { ' ', new NopInstruction() },

            // Movement Instructions
            { '^',  new MoveInstruction(new Vector(0, -1), 1) },
            { 'v',  new MoveInstruction(new Vector(0, 1), 2) },
            { '>',  new MoveInstruction(new Vector(1, 0), 3) },
            { '<',  new MoveInstruction(new Vector(-1, 0), 4) },
            { '/',  new MirrorReflectionInstruction(new Vector(-1, -1)) },
            { '\\', new MirrorReflectionInstruction(new Vector(1, 1)) }, 

            { '_',  new ReverseInstruction(new Vector(1, -1)) }, // Reverse only Y direction
            { '|',  new ReverseInstruction(new Vector(-1, 1)) }, // Reverse only X direction
            { '#',  new ReverseInstruction(new Vector(-1, -1)) }, // Reverse all directions

            { 'x',  new RandomDirectionInstruction() }, // Random direction

            // Jumps
            { '!',  new JumpInstruction() }, // Jump over next instruction. 
            { '.',  new JumpToCoordinatesInstruction() }, // Jump to new coordinates.
            { '?',  new ConditionalJumpInstruction() }, // Conditional Skip.

            // Boolean instructions.
            { '=',  new ComparisonInstructions((a, b) => a == b) }, 
            { ')',  new ComparisonInstructions((a, b) => a > b) },
            { '(',  new ComparisonInstructions((a, b) => a < b) },

            // Binary mathematical operations.
            { '+',  new BinaryOperationInstruction((a, b) => a + b) },
            { '-',  new BinaryOperationInstruction((a, b) => a - b) },
            { '*',  new BinaryOperationInstruction((a, b) => a * b) },
            { ',',  new BinaryOperationInstruction((a, b) => a / b) },
            { '%',  new BinaryOperationInstruction((a, b) => a % b) },
                          
            // Stack operations.
            { ':',  new DuplicateValueInstruction() },
            { '~',  new RemoveStackValueInstruction() },
            { '$',  new SwapTopTwoInstruction() },
            { '@',  new SwapTopThreeInstruction() },
            { 'r',  new ReverseStackInstruction() },
            { 'l',  new PushStackLengthInstruction() },
            { '[',  new NewStackInstruction() },
            { ']',  new CloseStackInstruction() },

            { '{',  new ShiftStackDownInstruction() },
            { '}',  new ShiftStackUpInstruction() },

            // IO operations and literals.
            { 'i',  new InputInstruction() },
            { 'o',  new OutputTextInstruction() },
            { 'n',  new OutputIntegerInstruction() },
            
            // Read as string.
            { '\'',  new ReadStringInstruction('\'') },
            { '\"',  new ReadStringInstruction('\"') },

            // Miscellaneous
            { '&',  new RegisterInstruction() },
            { 'g',  new GetFromCodeBoxInstruction() },
            { 'p',  new PlaceOnCodeBoxInstruction() },
            { ';',  new EndInstruction() }
        };

    public Dictionary<char, IFishInstruction> Instructions
    {
        get { return _instructions; }
    }
}
