namespace FishInterpreter.Lib.Execution.Instructions.MathInstructions;

/// <summary>
/// Class for binary mathematical operators.
/// </summary>
public class BinaryOperationInstruction: IFishInstruction
{
    public Func<double, double, double> Operation { get; private set; }

    public BinaryOperationInstruction(Func<double, double, double> operation) 
    { 
        this.Operation = operation;
    }

    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
