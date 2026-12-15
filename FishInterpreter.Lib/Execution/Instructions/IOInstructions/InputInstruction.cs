namespace FishInterpreter.Lib.Execution.Instructions.IOInstructions;

public class InputInstruction : IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
