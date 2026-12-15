namespace FishInterpreter.Lib.Execution.Instructions.MovementInstructions;

public class JumpToCoordinatesInstruction: IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
