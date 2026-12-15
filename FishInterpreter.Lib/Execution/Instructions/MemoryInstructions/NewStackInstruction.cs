namespace FishInterpreter.Lib.Execution.Instructions.MemoryInstructions;

public class NewStackInstruction: IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
