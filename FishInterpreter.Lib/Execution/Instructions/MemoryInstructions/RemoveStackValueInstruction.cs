namespace FishInterpreter.Lib.Execution.Instructions.MemoryInstructions;

public class RemoveStackValueInstruction : IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}