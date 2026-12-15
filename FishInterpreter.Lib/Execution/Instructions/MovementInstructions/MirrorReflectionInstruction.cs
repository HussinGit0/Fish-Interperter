namespace FishInterpreter.Lib.Execution.Instructions.MovementInstructions;

using FishInterpreter.Lib.Data;

public class MirrorReflectionInstruction: IFishInstruction
{
    private Vector _reflectionDirection;
    public Vector ReflectionDirection => _reflectionDirection;

    public MirrorReflectionInstruction(Vector vector)
    {
        _reflectionDirection = vector;
    }

    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
