namespace FishInterpreter.Lib.Execution.Instructions.CodeBoxInstructions;

public class GetFromCodeBoxInstruction: IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
