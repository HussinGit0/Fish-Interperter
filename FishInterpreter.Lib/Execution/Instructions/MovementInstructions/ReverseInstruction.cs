namespace FishInterpreter.Lib.Execution.Instructions.MovementInstructions;

using FishInterpreter.Lib.Data;

public class ReverseInstruction: IFishInstruction
{
    private Vector _mirrorDirection;

    public Vector MirrorDirection => _mirrorDirection;
    
    public ReverseInstruction(Vector vector)
    {
        _mirrorDirection = vector;
    }

    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
