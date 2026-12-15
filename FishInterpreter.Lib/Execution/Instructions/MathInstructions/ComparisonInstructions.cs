namespace FishInterpreter.Lib.Execution.Instructions.MathInstructions;

public class ComparisonInstructions : IFishInstruction
{
    public Func<double, double, bool> Operation { get; private set; }

    public ComparisonInstructions(Func<double, double, bool> comparison) 
    {
        this.Operation = comparison;
    }
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
