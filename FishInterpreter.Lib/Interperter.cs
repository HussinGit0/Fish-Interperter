namespace FishInterpreter.Lib;

using FishInterpreter.Lib.Execution;
using FishInterpreter.Lib.Execution.Instructions;
using FishInterpreter.Lib.Execution.Instructions.MathInstructions;
using FishInterpreter.Lib.Execution.Instructions.MovementInstructions;
using FishInterpreter.Lib.Execution.Instructions.MemoryInstructions;
using FishInterpreter.Lib.Execution.Pointer;
using FishInterpreter.Lib.Execution.Storage;
using FishInterpreter.Lib.Execution.Instructions.IOInstructions;
using FishInterpreter.Lib.Data;
using FishInterpreter.Lib.Execution.Instructions.CodeBoxInstructions;
using FishInterpreter.Lib.Execution.EventArgs;

public class Interperter
{
    private IndexPointer _pointer;
    private InstructionStorage _storage;
    private readonly InstructionsDictionary _instructionsDictionary;
    private FishMemory _memory;
    private ReadMode _readMode;
    private char _readModeToggler;
    private string? _input;
    private string _output;
    private string _errorMessage;
    private bool _isExecuting;
    private bool _smellsFishy;

    public IndexPointer Pointer
    {
        get { return _pointer; }
        internal set { _pointer = value; }
    }

    public string? Input
    {
        get { return _input; }
        set { _input = value; }
    }

    public string Output
    {
        get { return _output; }
        set { _output = value; }
    }

    /// <summary>
    /// Initializes an instance of the <see cref="Interperter"/> class.
    /// </summary>
    /// <param name="pointer"></param>
    /// <param name="storage"></param>
    /// <param name="memory"></param>
    /// <param name="input"></param>
    public Interperter(IndexPointer pointer,
                       InstructionStorage storage,
                       FishMemory memory,
                       string? input)
    {
        _pointer = pointer;
        _storage = storage;
        _memory = memory;
        _input = input;

        _memory.SmellsFishy += new EventHandler<SmellsFishyEventArgs>(this.OnErrorOccured);

        _instructionsDictionary = new();
        _isExecuting = true;
        _readMode = ReadMode.Executing;
        _output = string.Empty;
        _smellsFishy = false;
    }


    /// <summary>
    /// Begins running the code written by the user.
    /// </summary>
    /// <returns>Nothing.</returns>
    public async Task<string> RunFishCodeAsync(CancellationToken token)
    {
        char symbol;
        IFishInstruction instruction;

        // Repeat the process until an ending is reached
        while (_isExecuting)
        {
            if (token.IsCancellationRequested)
            {
                break;
            }

            symbol = this.CheckSymbolOnPointerPosition(_pointer);
            if (_readMode == ReadMode.StringParsing && symbol != _readModeToggler)
            {
                this.PushCharIntoStack(symbol);
                _pointer = this.MovePointerWithinRange(_pointer, _storage.MaxWidth, _storage.MaxHeight);
                continue;
            }

            instruction = this.GetInstruction(symbol);

            this.InvokeInstruction(instruction);
            _pointer = this.MovePointerWithinRange(_pointer, _storage.MaxWidth, _storage.MaxHeight);

            await Task.Delay(1);
        }

        if (_smellsFishy)
            this.Output = _errorMessage;

        return this.Output;
    }

    /// <summary>
    /// Method responsibhle for visiting instruction classes.
    /// </summary>
    /// <param name="instruction">An instruction implementing the IFishInstruction interface.</param>
    public void InvokeInstruction(IFishInstruction instruction)
    {
        instruction.Execute(this);
    }

    /// <summary>
    /// Changes the pointer's move direction.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(MoveInstruction instruction)
    {
        _pointer.MoveDirection = instruction.MoveDirection;
    }

    /// <summary>
    /// Reflects the pointer's direction based on mirror \ / rules in Fish.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(MirrorReflectionInstruction instruction)
    {
        // Reflection is solved mathematically by swapping the X and Y directions
        // and multiplying by either 1 or -1 depending on the rotation of the mirror.
        // A mirror of type / has a (-1,-1) reflection, while a type \ has (1,1)    
        _pointer.MoveDirection = _pointer.MoveDirection.SwapXandYDirections();
        _pointer.MoveDirection *= instruction.ReflectionDirection;
    }

    /// <summary>
    /// Moves the pointer one step.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(JumpInstruction instruction)
    {
        _pointer = this.MovePointerWithinRange(_pointer, _storage.MaxWidth, _storage.MaxHeight);
    }

    /// <summary>
    /// Moves pointer one step if condtion applies.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(ConditionalJumpInstruction instruction)
    {
        // The next instruction will skip next instruction if the top stack value is 0.
        if (_memory.PopFromStack() == 0)
        {
            _pointer = this.MovePointerWithinRange(_pointer, _storage.MaxWidth, _storage.MaxHeight);
        }
    }

    /// <summary>
    /// Moves pointer to a specific location.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(JumpToCoordinatesInstruction instruction)
    {
        double y = _memory.PopFromStack();
        double x = _memory.PopFromStack();

        if (x % 1 != 0 || y % 1 != 0 ||
            x > _storage.MaxWidth || x < 0 ||
            y > _storage.MaxHeight || y < 0)
        {
            this.CancelOperation();
            return;
        }

        _pointer.Position = new Position((int)x, (int)y);
    }

    /// <summary>
    /// Gets a symbol from the codebox into the stack.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(GetFromCodeBoxInstruction instruction)
    {
        var y = _memory.PopFromStack();
        var x = _memory.PopFromStack();

        // This operation does not throw exceptions.
        if (x % 1 != 0 || y % 1 != 0)
            return;
        try
        {
            char symbol = _storage.GetCharacterAtPosition(new Position((int)x, (int)y));

            if (symbol == ' ')
                _memory.PushToStack(0);
            else
                _memory.PushToStack(symbol);
        }
        catch
        {
            _memory.PushToStack(0);
        }
    }

    /// <summary>
    /// Gets a symbol into the stack.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(PlaceOnCodeBoxInstruction instruction)
    {
        var y = _memory.PopFromStack();
        var x = _memory.PopFromStack();
        var v = _memory.PopFromStack();

        // This operation does not throw exceptions.
        if (x % 1 != 0 || y % 1 != 0)
            return;

        if (x > int.MaxValue || y > int.MaxValue)
            return;

        try
        {
            var toPlace = char.ConvertFromUtf32(Convert.ToInt32(v));
            _storage.AddInstruction(new Position((int)x, (int)y), toPlace[0]);
        }
        catch
        {
            // This operation does not throw exceptions.
            return;
        }
    }

    /// <summary>
    /// Changes the move direction of the pointer.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(RandomDirectionInstruction instruction)
    {
        // Select a random moving direction for the pointer.
        _pointer.MoveDirection = instruction.Directions[Random.Shared.Next(instruction.Directions.Length)];
    }

    /// <summary>
    /// Does nothing.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(NopInstruction instruction)
    {
        return;
    }

    /// <summary>
    /// Reverses deepest stack.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(ReverseInstruction instruction)
    {
        _pointer.MoveDirection *= instruction.MirrorDirection;
    }

    /// <summary>
    /// Duplicates top value of deepest stack.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(DuplicateValueInstruction instruction)
    {
        _memory.PushToStack(_memory.PeekFromStack());
    }

    /// <summary>
    /// Applies a mathematical binary operation on top two values of stack.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance, must contain a binary operation delegate.</param>
    /// <exception cref="DivideByZeroException">Attempted to divide by zero.</exception>
    public void ExecuteInstruction(BinaryOperationInstruction instruction)
    {
        double x = _memory.PopFromStack();
        double y = _memory.PopFromStack();

        try
        {
            double result = instruction.Operation(y, x);
            if (double.IsInfinity(result))
            {
                this.CancelOperation();
            }

            _memory.PushToStack(result);
        }
        catch (DivideByZeroException)
        {
            // Change to fish exception afterwards.
            this.CancelOperation();
        }
    }

    /// <summary>
    /// Compares top two values of the stack.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance, must contain a comparison function delegate.</param>
    public void ExecuteInstruction(ComparisonInstructions instruction)
    {
        double x = _memory.PopFromStack();
        double y = _memory.PopFromStack();

        _memory.PushToStack(Convert.ToDouble(instruction.Operation(y, x)));
    }

    ////////Stack operations
    /// <summary>
    /// Removes top value from the deepest stack.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(RemoveStackValueInstruction instruction)
    {
        _memory.PopFromStack();
    }

    /// <summary>
    /// Swaps the top two values in the deepest stack.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(SwapTopTwoInstruction instruction)
    {
        _memory.SwapTopTwoValues();
    }

    /// <summary>
    /// Shifts top three values of the deepest stack.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(SwapTopThreeInstruction instruction)
    {
        _memory.SwapTopThreeValues();
    }

    /// <summary>
    /// Reverses the deepest stack.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(ReverseStackInstruction instruction)
    {
        _memory.ReverseStack();
    }

    /// <summary>
    /// Pushes stack's length into stack.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(PushStackLengthInstruction instruction)
    {
        _memory.PushToStack(_memory.GetDeepestStorage().Stack.Count);
    }

    /// <summary>
    /// Calls the register operation in the fish memory.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(RegisterInstruction instruction)
    {
        _memory.ExecuteRegisterOperation();
    }

    /// <summary>
    /// Creates a new memory fish level.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(NewStackInstruction instruction)
    {
        _memory.CreateNewStack();
    }

    /// <summary>
    /// Closes and removes the deepest memory fish level.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(CloseStackInstruction instruction)
    {
        _memory.RemoveDeepestStack();
    }

    /// <summary>
    /// Outputs top value of the deepest stack as integer.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(OutputIntegerInstruction instruction)
    {
        this.Output += _memory.PopFromStack();
    }

    /// <summary>
    /// Outputs top value of the deepest stack as text.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(OutputTextInstruction instruction)
    {
        var output = _memory.PopFromStack();
        try
        {   // If conversion fails that's alright.
            this.Output += char.ConvertFromUtf32(Convert.ToInt32(output));
        }
        catch
        {
            // Output a blank in the case of an error.
            this.Output += ' ';
        }
    }

    /// <summary>
    /// Gets and removes the next character in the std input stream and pushes it to the stack.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(InputInstruction instruction)
    {
        if (this.Input == string.Empty || this.Input == null)
        {
            _memory.PushToStack(-1);
            return;
        }

        // Send the Utf32 encoded character into the stack.
        _memory.PushToStack(char.ConvertToUtf32(this.Input, this.Input.Length - 1));
        this.Input = this.Input.Remove(this.Input.Length - 1);
    }

    /// <summary>
    /// Toggles the reading mode.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(ReadStringInstruction instruction)
    {
        // Switch the reading mode if this symbol appears while executing.
        if (_readMode == ReadMode.Executing)
        {
            _readMode = ReadMode.StringParsing;
            // Save the string symbol used for the toggle.
            _readModeToggler = instruction.ReadModeToggler;
            return;
        }

        // Exit only if the initial symbol used to enter the string mode appears again.
        // This mean if it's toggle by ', it must end with '. Same with the " symbol.
        if (_readModeToggler == instruction.ReadModeToggler)
        {
            _readMode = ReadMode.Executing;
        }
    }

    /// <summary>
    /// Calls the shift stack up method inside the Fish Memory class.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(ShiftStackUpInstruction instruction)
    {
        _memory.ShiftStackUp();
    }

    /// <summary>
    /// Calls the shift stack down method inside the Fish Memory class.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(ShiftStackDownInstruction instruction)
    {
        _memory.ShiftStackDown();
    }

    /// <summary>
    /// Sets the execution boolean to false.
    /// </summary>
    /// <param name="instruction">The visitor instruction instance.</param>
    public void ExecuteInstruction(EndInstruction instruction)
    {
        _isExecuting = false;
    }

    /// <summary>
    /// Changes a pointer's position based on its movement direction within an area.
    /// </summary>
    /// <param name="pointer">The pointer to move.</param>
    /// <param name="width">The width of the area.</param>
    /// <param name="height">The height of the area.</param>
    /// <returns>A pointer with the new position.</returns>
    private IndexPointer MovePointerWithinRange(IndexPointer pointer, int width, int height)
    {
        if (width == -1 || height == -1)
        {
            // do nothing if there's nowhere to move.
            return pointer;
        }

        Position borderCorner = new(width + 1, height + 1);
        Position newPostion = (pointer.Position + pointer.MoveDirection) % borderCorner;

        // If either x or Y positions are negative, add their negative value to the maximum range.
        // This could be simplified with Xposition = width and YPosition = height, however, the
        // Current approach should also account for bigger jumps if ever necessary.

        if (newPostion.XPosition < 0)
            newPostion.XPosition = width + newPostion.XPosition + 1;
        if (newPostion.YPosition < 0)
            newPostion.YPosition = height + newPostion.YPosition + 1;

        pointer.Position = newPostion;
        return pointer;
    }

    /// <summary>
    /// This method is called instead of the invoke method when the ReadMode is string parsing.
    /// </summary>
    /// <param name="character">The character to push to stack.</param>
    private void PushCharIntoStack(char character)
    {
        _memory.PushToStack(char.ConvertToUtf32(character.ToString(), 0));
    }

    /// <summary>
    /// This method is called instead of the invoke method when the ReadMode is string parsing.
    /// </summary>
    /// <param name="character">The character to push to stack.</param>
    private void PushHexIntoStack(char character)
    {
        string toPush = "" + character;
        _memory.PushToStack(int.Parse(toPush, System.Globalization.NumberStyles.HexNumber));
    }

    /// <summary>
    /// Gets the character which an index pointer is pointing at.
    /// </summary>
    /// <param name="pointer">The pointer</param>
    /// <returns>Instruction character of fish.</returns>
    private char CheckSymbolOnPointerPosition(IndexPointer pointer)
    {
        char val;

        if (_storage.FishCode.TryGetValue(pointer.Position, out val))
            return val;

        return ' ';
    }

    /// <summary>
    /// Gets a fish instruction depending on the character's symbol.
    /// </summary>
    /// <param name="symbol">A symbol representing a <>< instruction.</param>
    /// <returns>A class implenting the IFishInstruction interface from the instructions dictionary.</returns>
    /// <exception cref="Exception">Non-existing instruction given.</exception>
    private IFishInstruction GetInstruction(char symbol)
    {
        // If it's a hexadecimal number, push it onto the stack and return NOP.
        if (_instructionsDictionary.ConstantValues.Contains(symbol))
        {
            this.PushHexIntoStack(symbol);
            return new NopInstruction();
        }

        // Throw exception if symbol is wrong.
        IFishInstruction? instruction;
        if (!_instructionsDictionary.Instructions.TryGetValue(symbol, out instruction))
        {
            this.CancelOperation();
            return new NopInstruction();
        }

        return instruction;
    }


    /// <summary>
    /// Cancels the current operation.
    /// </summary>
    /// <param name="sender">The object invoking the event.</param>
    /// <param name="e">Event arguments.</param>
    private void OnErrorOccured(object sender, SmellsFishyEventArgs e)
    {
        _errorMessage = e.Message;
        _isExecuting = false;        
        _smellsFishy = true;
    }

    /// <summary>
    /// Cancels the current operation.
    /// </summary>
    public void CancelOperation()
    {
        _isExecuting = false;
        _smellsFishy = true;
    }
}