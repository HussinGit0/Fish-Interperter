using FishInterpreter.Lib;
using FishInterpreter.Lib.Data;
using FishInterpreter.Lib.Execution.Instructions.MovementInstructions;
using FishInterpreter.Lib.Execution.Pointer;
using FishInterpreter.Lib.Execution.Storage;
using System;
using System.Security.Cryptography.X509Certificates;

namespace FishInterpreter.Test
{
    public class InterperterTests
    {        
        [SetUp] 
        public void SetUp() 
        {
            Interperter interperter = new Interperter(
                new IndexPointer(),
                new InstructionStorage(),
                new FishMemory(),
                " ");
        }

        [Test]
        public async Task RunFishCodeAsync_TestAllSidedMirror_PointerReachesOneAndOutputsOne()
        {
            /*
             * 
             *     v ;  
                   ! n
                v  < 1
                >!v# v!<
                   >   ^
                   ! 
                  >^
             */

            string fishCode = "    v ;  \r\n" +
                              "    ! n\r\n" +
                              " v  < 1\r\n" +
                              " >!v# ^!<\r\n" +
                              "    >   ^\r\n" +
                              "    ! \r\n" +
                              "   >^\r\n";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                "");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "1";


            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public async Task RunFishCodeAsync_JumpAndConditionalJump_PointerReachesOneAndOutputsOne()
        {            
            // Jump over zero, don't jump over one, don't jump over n;
            string fishCode = "2!0?11?n;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                " ");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "1";

            Assert.That(actual, Is.EqualTo(expected));
        }
        
        [Test]
        public async Task RunFishCodeAsync_TestHorizontalAndVerticalWrapArounds_PointerReachesOneAndOutputsOne()
        {
            /*START AT TOP-LEFT:
             * 
             *v n
                1
              >   ^
                ^ >
                ;
            */
            string fishCode = "v n\r\n" +
                              "  1\r\n" +
                              ">   ^\r\n" +
                              "  ^ >\r\n  ;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                " ");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "1";

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public async Task RunFishCodeAsync_TestMovementsAndMirrors_OneOneOneOne()
        {
            /*START AT TOP-LEFT, this uses all arrow directions
             * 
             *     v;n    nn\
                 ^1<        n
                           1/
              1             \
                 >1   \  /  ^
            */
            string fishCode = "     v;n    nn\\\r\n" +
                              "   ^1<        n\r\n" +
                              "             1/\r\n" +
                              "1             \\\r\n" +
                              "   >1   \\  /  ^";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                " ");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "1111";

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public async Task RunFishCodeAsync_Comparisons_OneZeroZeroOne()
        {
            // true false false true true false.
            string fishCode = "12( 21( 12) 21) 11= 12= nnnnnn;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                " ");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "011001";

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public async Task RunFishCodeAsync_StackManipulationInstructions_SixTwoThreeFiveFourFiveOne()
        {
            // Duplicate top twice, remove top, swap two, swap three, shift left, shift right, reverse, stack length.
            string fishCode = "12345 :: ~ $@ {{} r l nnnnnnn;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                " ");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "6235451";

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public async Task RunFishCodeAsync_StackCreationAndRemoval_TwoThreeFourFive()
        {
            // Create two stacks and discard two stacks.
            string fishCode = "54321 3[ [ n ] n ] nn;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                " ");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "2345";

            Assert.That(actual, Is.EqualTo(expected));
        }        

        [Test]
        public async Task RunFishCodeAsync_ReadingModeToStringParsing_AString()
        {
            // Get "Test1ng" as string, get a normal integer from "a", then get another 'Test1ng' string.
            string fishCode = "'\"Test1ng\"' ooooooooo a \"'Test1ng'\" ooooooooo n;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                " ");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "\"gn1tseT\"'gn1tseT'10";

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public async Task RunFishCodeAsync_TestNumerals_TestNumbersFromZeroToFifteen()
        {
            string fishCode = "0123456789abcdef nnnnnnnnnnnnnnnn;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                " ");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "1514131211109876543210";

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public async Task RunFishCodeAsync_JumpToPositiveCoordinates()
        {
            string fishCode = "11.  \r\n" +
                              "   1n;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                " ");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "1";

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public async Task RunFishCodeAsync_Arithmetics_NegativeThreePointSeventyFive()
        {
            // (((1+2)* 3 / 4) % 5) - 6 = -3.75
            string fishCode = "12 + 3* 4, 5% 6- n;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                " ");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "-3.75";

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public async Task RunFishCodeAsync_UsingInputStream_ReturnsStringtest()
        {
            string fishCode = "iiii oooo;\r\n";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                "test");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "test";

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public async Task RunFishCodeAsync_PlaceOnCodeBox_ReturnsStringQ()
        {
            string fishCode = "99*70p\" \" o;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                "test");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "Q";

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public async Task RunFishCodeAsync_PlaceOutsideCodeBox_ReturnsNothing()
        {
            string fishCode = "99*19-0p\" \" o;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                "");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = " ";

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public async Task RunFishCodeAsync_PushFromCodeBox_ReturnsF()
        {
            string fishCode = "80    g o;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                "");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "o";

            Assert.That(actual, Is.EqualTo(expected));
        }


        [Test]
        public async Task RunFishCodeAsync_UsingTheRegister_ReturnsTwentyEight()
        {
            string fishCode = "1234&*+&*n;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                "test");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "28";

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void ExecuteInstruction_MovingInRandomDirection_PointerMovesInAllDirectionAtLeastOnce()
        {
            Interperter interperter = new Interperter(
                new IndexPointer(),
                new InstructionStorage(),
                new FishMemory(),
                "");

            List<Vector> vectors = new List<Vector>();
            RandomDirectionInstruction randomDirection = new RandomDirectionInstruction();

            // Keep repeating until all directions have been chosen at least once. 
            while (vectors.Count < 4)
            {
                interperter.ExecuteInstruction(randomDirection);

                if (!vectors.Contains(interperter.Pointer.MoveDirection))
                {
                    vectors.Add(interperter.Pointer.MoveDirection);
                }
            }

            Assert.Pass();
        }

        [Test]
        public async Task RunFishCodeAsync_PopAnEmptyStack_SomethingSmellsFishy()
        {
            string fishCode = "n;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                " ");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "Something smells fishy...";

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public async Task RunFishCodeAsync_NewStackSizeIsLargerThanInitialStack_SomethingSmellsFishy()
        {
            string fishCode = "12 5[;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                " ");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "Something smells fishy...";

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public async Task RunFishCodeAsync_DivideByZero_SomethingSmellsFishy()
        {
            string fishCode = "50,;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                " ");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "Something smells fishy...";

            Assert.That(actual, Is.EqualTo(expected));
        }


        [Test]
        public async Task RunFishCodeAsync_InvalidInstructionReached_SomethingSmellsFishy()
        {
            string fishCode = "       O";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                " ");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "Something smells fishy...";

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public async Task RunFishCodeAsync_GoOutOfBoundsNegatively_SomethingSmellsFishy()
        {
            string fishCode = "19- 19- .;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                " ");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);

            string expected = "Something smells fishy...";

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public async Task RunFishCodeAsync_GoOutOfBoundsPositvely_SomethingSmellsFishy()
        {
            string fishCode = "99 .;";

            InstructionStorage storage = new InstructionStorage();
            storage.ParseInput(fishCode);

            Interperter interperter = new Interperter(
                new IndexPointer(),
                storage,
                new FishMemory(),
                " ");

            string actual = await interperter.RunFishCodeAsync(new CancellationTokenSource().Token);
            string expected = "Something smells fishy...";

            Assert.That(actual, Is.EqualTo(expected));            
        }
    }
}
