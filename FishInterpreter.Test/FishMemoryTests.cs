using FishInterpreter.Lib.Execution.Storage;

namespace FishInterpreter.Test
{
    public class FishMemoryTests
    {
        [Test]
        public void PushToStack_OneIntegerPushed_OneIntgerInStack()
        {
            FishMemory memory = new FishMemory();

            memory.PushToStack(1);
            
            Assert.That(memory.Stack.Pop(), Is.EqualTo(1));
        }

        [Test]
        public void PopFromStack_OneIntegerPushedThenPopped_NothingInStack()
        {
            FishMemory memory = new FishMemory();

            memory.Stack.Push(1);
            memory.PopFromStack();

            Assert.That(memory.Stack.Count, Is.EqualTo(0));
        }

        [Test]
        public void PeekFromStack_OnePopped_ReturnsOne()
        {
            FishMemory memory = new FishMemory();

            memory.Stack.Push(1);
            double compareTo = memory.PeekFromStack();

            Assert.That(compareTo, Is.EqualTo(1));
        }

        [Test]
        public void PopFromStack_OnePopped_ReturnsOne()
        {
            FishMemory memory = new FishMemory();

            memory.Stack.Push(1);
            double compareTo = memory.PopFromStack();

            Assert.That(compareTo, Is.EqualTo(1));
        }

        [Test]
        public void ReverseStack_OneTwoThreeReversed_ThreeTwoOne()
        {
            FishMemory memory = new FishMemory();            
            double[] expected = { 1, 2, 3 };

            memory.Stack.Push(1);
            memory.Stack.Push(2);
            memory.Stack.Push(3);
            memory.ReverseStack();

            double[] reversedList = memory.Stack.ToArray();

            Assert.That(reversedList, Is.EqualTo(expected));
        }

        [Test]
        public void ReverseStack_StackIsEmpty_NothingHappens()
        {
            FishMemory memory = new FishMemory();
            double[] expected = { };

            memory.ReverseStack();

            double[] reversedList = memory.Stack.ToArray();

            Assert.That(reversedList, Is.EqualTo(expected));
        }

        [Test]
        public void SwapTopTwoValues_OneTwoThreePushed_TwoAndThreeSwap()
        {
            FishMemory memory = new FishMemory();
            double[] expected = { 2, 3, 1 };

            memory.Stack.Push(1);
            memory.Stack.Push(2);
            memory.Stack.Push(3);
            memory.SwapTopTwoValues();

            double[] toCompare = memory.Stack.ToArray();

            Assert.That(toCompare, Is.EqualTo(expected));
        }

        [Test]
        public void SwapTopThreeValues_OneTwoThreeFourPushed_TwoThreeFourShift()
        {
            FishMemory memory = new FishMemory();
            double[] expected = { 3, 2, 4, 1 };

            memory.Stack.Push(1);
            memory.Stack.Push(2);
            memory.Stack.Push(3);
            memory.Stack.Push(4);
            memory.SwapTopThreeValues();

            double[] toCompare = memory.Stack.ToArray();

            Assert.That(toCompare, Is.EqualTo(expected));
        }

        [Test]
        public void ShiftStackUp_StackIsEmpty_NothingHappens()
        {
            FishMemory memory = new FishMemory();
            double[] expected = { };

            memory.ShiftStackUp();

            double[] reversedList = memory.Stack.ToArray();

            Assert.That(reversedList, Is.EqualTo(expected));
        }

        [Test]
        public void ExecuteRegisterOperation_RegisterIsEmpty_RegisterGetsTopStackValue()
        {
            FishMemory memory = new FishMemory();
            double expected = 1;

            memory.Stack.Push(1);
            memory.ExecuteRegisterOperation();

            double compareTo = memory.Register;

            Assert.That(compareTo, Is.EqualTo(expected));
        }

        [Test]
        public void ShiftStackUp_StackHasOneTwoThreeFour_FourOneTwoThree()
        {
            FishMemory memory = new FishMemory();
            double[] expected = { 3, 2, 1, 4 };

            memory.Stack.Push(1);
            memory.Stack.Push(2);
            memory.Stack.Push(3);
            memory.Stack.Push(4);
            memory.ShiftStackUp();

            double[] reversedList = memory.Stack.ToArray();

            Assert.That(reversedList, Is.EqualTo(expected));
        }

        [Test]
        public void ShiftStackDown_StackHasOneTwoThreeFour_TwoThreeFourOne()
        {
            FishMemory memory = new FishMemory();
            double[] expected = { 1, 4, 3, 2 };

            memory.Stack.Push(1);
            memory.Stack.Push(2);
            memory.Stack.Push(3);
            memory.Stack.Push(4);
            memory.ShiftStackDown();

            double[] reversedList = memory.Stack.ToArray();

            Assert.That(reversedList, Is.EqualTo(expected));
        }

        [Test]
        public void ShiftStackDown_StackIsEmpty_NothingHappens()
        {
            FishMemory memory = new FishMemory();
            double[] expected = { };

            memory.ShiftStackDown();

            double[] reversedList = memory.Stack.ToArray();

            Assert.That(reversedList, Is.EqualTo(expected));
        }

        [Test]
        public void GetDeepestStorage_NoDeeperStacks_ReturnsSelf()
        {
            FishMemory memory = new FishMemory();
            var expected = memory;

            var toCompare = memory.GetDeepestStorage();

            Assert.That(toCompare, Is.EqualTo(expected));
        }

        [Test]
        public void CreateNewStack_ADeeperStackWithOneTwoThree()
        {            
            FishMemory memory = new FishMemory();
            double[] expected = { 3, 2, 1};

            memory.PushToStack(1);
            memory.PushToStack(2);
            memory.PushToStack(3);
            memory.PushToStack(3);

            memory.CreateNewStack();

            var toCompare = memory.Memory!.Stack.ToArray();

            Assert.That(toCompare, Is.EqualTo(expected));
        }

        [Test]
        public void GetDeepestStack_TwoDeepStacks_ReturnsDeepestStack()
        {

            FishMemory memory = new FishMemory();
            var expected = memory;

            var toCompare = memory.GetDeepestStorage();

            Assert.That(toCompare, Is.EqualTo(expected));
        }

        [Test]
        public void RemoveDeepestStack_OnlyOneLayerExist_StackGetsEmptied()
        {
            FishMemory memory = new FishMemory();
            double[] expected = { };

            memory.PushToStack(1);
            memory.PushToStack(2);
            memory.PushToStack(3);
            memory.PushToStack(3);

            memory.RemoveDeepestStack();

            double[] toCompare = new double[0];

            Assert.That(toCompare, Is.EqualTo(expected));
        }

        [Test]
        public void RemoveDeepestStack_TwoLayersExist_FirstStackGetsElementsOfRemovedStack()
        {
            FishMemory memory = new FishMemory();
            double[] expected = { 3, 2, 1 };

            memory.PushToStack(1);
            memory.PushToStack(2);
            memory.PushToStack(3);
            memory.PushToStack(3);

            memory.CreateNewStack();
            memory.RemoveDeepestStack();

            var toCompare = memory.Stack.ToArray();

            Assert.That(toCompare, Is.EqualTo(expected));
        }

    }
}