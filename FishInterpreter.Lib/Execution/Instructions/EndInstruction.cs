namespace FishInterpreter.Lib.Execution.Instructions;

public class EndInstruction: IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
