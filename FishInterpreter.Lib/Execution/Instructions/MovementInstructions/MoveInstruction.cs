namespace FishInterpreter.Lib.Execution.Instructions.MovementInstructions;

using FishInterpreter.Lib.Data;
using System.Buffers;

public class MoveInstruction: IFishInstruction
{
    private readonly int _type;
    private readonly Vector _moveDirection;

    public Vector MoveDirection
    {
        get { return _moveDirection; }
    }

    public MoveInstruction(Vector vector, int type)
    {
        _type = type;
        _moveDirection = vector;
    }

    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
