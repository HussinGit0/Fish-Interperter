namespace FishInterpreter.Lib.Execution.Instructions.MemoryInstructions;

public class ReverseStackInstruction: IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
