namespace FishInterpreter.Lib.Execution.Instructions.MemoryInstructions;

public class RegisterInstruction: IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
