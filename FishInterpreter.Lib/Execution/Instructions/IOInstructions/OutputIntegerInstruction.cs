namespace FishInterpreter.Lib.Execution.Instructions.IOInstructions;

public class OutputIntegerInstruction: IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
