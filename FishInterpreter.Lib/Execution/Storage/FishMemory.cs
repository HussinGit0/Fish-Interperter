using FishInterpreter.Lib.Execution.EventArgs;

namespace FishInterpreter.Lib.Execution.Storage;

/// <summary>
/// A class to store the stacks and registries for the fish interperter. All opperation happen on the deepest memory level.
/// </summary>
public class FishMemory
{
    private Stack<double> _stack;
    private FishMemory? _memory;
    private double _register;
    private bool _isRegisterEmpty;

    public Stack<double> Stack
    {
        get { return _stack; }
        private set { _stack = value; }
    }

    public FishMemory? Memory
    {
        get { return _memory; }
        private set { _memory = value; }
    }

    public double Register
    {
        get { return _register; }
        private set { _register = value; }
    }

    public bool IsRegisterEmpty
    {
        get { return _isRegisterEmpty; }
        private set { _isRegisterEmpty = value; }
    }

    public event EventHandler<SmellsFishyEventArgs>? SmellsFishy;

    /// <summary>
    /// Initializes a new instance of the <see cref="FishMemory"/> class.
    /// </summary>
    public FishMemory()
    {
        _stack = new Stack<double>();

        // A register starts out empty.
        _isRegisterEmpty = true;
    }

    /// <summary>
    /// Recursively returns the deepest FishMemory level.
    /// </summary>
    /// <returns>Fish memory instance of the deepest level.</returns>
    public FishMemory GetDeepestStorage()
    {
        if (this.Memory == null)
        {
            return this;
        }

        return this.Memory.GetDeepestStorage();
    }

    /// <summary>
    /// Pops a value from the deepest stack and removes it.
    /// </summary>
    /// <returns>Value at the top of the deepest stack.</returns>
    /// <exception cref="InvalidOperationException"></exception>
    public double PopFromStack()
    {
        var memory = this.GetDeepestStorage();

        try
        {
            return memory.Stack.Pop();
        }
        catch (InvalidOperationException)
        {
            
            this.SmellsFishy?.Invoke(this, new SmellsFishyEventArgs("Failed to pop from stack."));
            return 0;
        }
    }

    /// <summary>
    /// Peeks at the deepest stack.
    /// </summary>
    /// <returns>Value at the top of the deepest stack.</returns>
    /// <exception cref="InvalidOperationException"></exception>
    public double PeekFromStack()
    {
        var memory = this.GetDeepestStorage();

        try
        {
            return memory.Stack.Peek();
        }
        catch (InvalidOperationException)
        {
            this.SmellsFishy?.Invoke(this, new SmellsFishyEventArgs("Failed to peek from stack."));
            return 0;
        }
    }

    /// <summary>
    /// Pushes a value into the deepest stack.
    /// </summary>
    /// <param name="num">Value to push into the stack.</param>
    public void PushToStack(double num)
    {
        var memory = this.GetDeepestStorage();
        memory.Stack.Push(num);
    }

    /// <summary>
    /// Shifts the top three values of the deepest stack.
    /// </summary>
    public void SwapTopThreeValues()
    {
        var memory = this.GetDeepestStorage();

        var (x, y, z) = (memory.PopFromStack(),
                         memory.PopFromStack(),
                         memory.PopFromStack());

        memory.PushToStack(x);
        memory.PushToStack(z);
        memory.PushToStack(y);

    }

    /// <summary>
    /// Swaps the top two values of the deepest stack.
    /// </summary>
    public void SwapTopTwoValues()
    {
        var memory = this.GetDeepestStorage();

        var (x, y) = (this.PopFromStack(), this.PopFromStack());

        this.PushToStack(x);
        this.PushToStack(y);
    }

    /// <summary>
    /// Reverse the deepest stack.
    /// </summary>
    public void ReverseStack()
    {
        var memory = this.GetDeepestStorage();

        // Reverse the stack only if it's not empty to avoid exceptions.
        if (memory.Stack.Count != 0)
            memory.Stack = new Stack<double>(memory.Stack);
    }

    /// <summary>
    /// Executes a register operation in <><.
    /// </summary>
    public void ExecuteRegisterOperation()
    {
        var memory = this.GetDeepestStorage();

        // Fill the register if it's empty,
        // otherwise, push it to stack.
        if (memory.IsRegisterEmpty)
        {
            memory.Register = this.PopFromStack();
        }
        else
        {
            memory.PushToStack(memory.Register);
        }

        // Toggle variable state for next time the method is called.
        memory.IsRegisterEmpty = !(memory.IsRegisterEmpty);
    }

    /// <summary>
    /// Creates a new stack and pushes an amount of values into it according to <>< rules.
    /// </summary>
    public void CreateNewStack()
    {
        // Pop a number to get amount of doubles to transfer to new stack.
        double size = this.PopFromStack();

        // Prepare a new memory level.
        FishMemory newMemory = new FishMemory();

        // REVERSE the numbers returned by PopTop so they remain in their original orientation.
        newMemory.Stack = new Stack<double>(MultiPop(size).Reverse<double>());

        // Add the new created memory level/stack to the deepest level.
        this.GetDeepestStorage().Memory = newMemory;
    }

    /// <summary>
    /// Removes the lowest level stack and makes it null.
    /// </summary>
    public void RemoveDeepestStack()
    {
        // If you attempt to remove/close the highest level memory,
        // it is reset instead of throwing an exception.
        if (_memory == null)
        {
            this.Stack = new Stack<double>();
            this.IsRegisterEmpty = true;
            return;
        }

        // Begin removal process
        var memory = this.GetDeepestStorage();

        // Reverse stack so that the insertion to the upper layer isn't backwards.
        memory.ReverseStack();
        var deepestStorageStack = memory.MultiPop(memory.Stack.Count);

        // Make the deepest stack null, then get the new deepest memory level.
        this.MakeDeepestStackNull();
        memory = this.GetDeepestStorage();

        // Move all items to the new class.
        foreach (double num in deepestStorageStack)
        {
            memory.PushToStack((double)num);
        }
    }

    /// <summary>
    /// Shifts stack down, making the last element the first.
    /// </summary>
    public void ShiftStackDown()
    {
        var deepestStorage = this.GetDeepestStorage();

        if (deepestStorage.Stack.Count == 0)
        {
            return;
        }
        // Push all but the last element onto a temporary stack.
        Stack<double> tempStack = new();
        while (deepestStorage.Stack.Count > 1)
        {
            tempStack.Push(deepestStorage.PopFromStack());
        }

        // Pop the last digit.
        var last = deepestStorage.PopFromStack();

        // Push all other elements back into the stack.
        while (tempStack.Count > 0)
        {
            deepestStorage.PushToStack(tempStack.Pop());
        }

        // Push the last digit once again.
        deepestStorage.PushToStack(last);
    }

    /// <summary>
    /// Shifts a stack up, making the first element the last.
    /// </summary>
    public void ShiftStackUp()
    {
        var deepestStorage = this.GetDeepestStorage();

        if (deepestStorage.Stack.Count == 0)
        {
            return;
        }

        // Pop the first elements.
        var first = deepestStorage.PopFromStack();

        // Create a temporary stack, empty the main stack there.
        Stack<double> tempStack = new(deepestStorage.MultiPop(deepestStorage.Stack.Count));

        // Push the first element in the empty stack so it becomes last.
        deepestStorage.PushToStack(first);

        // Push in the rest.
        while (tempStack.Count > 0)
        {
            deepestStorage.PushToStack(tempStack.Pop());
        }
    }

    /// <summary>
    /// Makes the deepest level of memory a null.
    /// </summary>
    /// <returns>Boolean indicating whether the current level is the lowest one. Needed for recursion.</returns>
    private bool MakeDeepestStackNull()
    {
        // If the deepest layer is found, return true.
        if (this.Memory == null)
        {
            return true;
        }

        // This should only return true for the final layer,
        // meaning the second to last layer gets to execute it.
        if (this.Memory.MakeDeepestStackNull())
        {
            // The memory of the second to last layer becomes null.
            this.Memory = null;
        }

        // Return false if this is not the last layer.
        return false;
    }

    private IEnumerable<double> MultiPop(double amountToPop)
    {
        var memory = this.GetDeepestStorage();

        while (amountToPop > 0)
        {
            yield return memory.PopFromStack();
            amountToPop--;
        }
    }
}
