using System.Collections.Generic;
using System.Runtime.Serialization;
using FSO.SimAntics.Engine;
using FSO.SimAntics.Engine.Primitives;
using FSO.SimAntics.Engine.Scopes;
using Xunit;

namespace FSO.SimAntics.Tests.Primitives
{
    /// <summary>
    /// Tests the VMExpression primitive handler — pure arithmetic/logic on
    /// temp registers and literals. No game content required.
    ///
    /// Uses FormatterServices.GetUninitializedObject to create a VMThread
    /// without calling its constructor (which requires VMContext/VMEntity).
    /// Only TempRegisters and TempXL are needed for Temps/Literal scopes.
    /// </summary>
    public class ExpressionTests
    {
        private readonly VMExpression _expression = new VMExpression();

        private static VMStackFrame CreateMinimalFrame()
        {
            // Create a VMThread without calling its constructor
            var thread = (VMThread)FormatterServices.GetUninitializedObject(typeof(VMThread));
            thread.TempRegisters = new short[20];
            thread.TempXL = new int[2];
            thread.Stack = new List<VMStackFrame>();

            var frame = new VMStackFrame { Thread = thread };
            return frame;
        }

        private static VMExpressionOperand TempVsLiteral(VMExpressionOperator op, short tempIdx, short literal)
        {
            return new VMExpressionOperand
            {
                Operator = op,
                LhsOwner = VMVariableScope.Temps,
                LhsData = tempIdx,
                RhsOwner = VMVariableScope.Literal,
                RhsData = literal,
                IsSigned = 1
            };
        }

        private static VMExpressionOperand TempVsTemp(VMExpressionOperator op, short lhsIdx, short rhsIdx)
        {
            return new VMExpressionOperand
            {
                Operator = op,
                LhsOwner = VMVariableScope.Temps,
                LhsData = lhsIdx,
                RhsOwner = VMVariableScope.Temps,
                RhsData = rhsIdx,
                IsSigned = 1
            };
        }

        // ── Assign ──

        [Fact]
        public void Assign_SetsLhsToRhsLiteral()
        {
            var frame = CreateMinimalFrame();
            var result = _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.Assign, 0, 42));

            Assert.Equal(VMPrimitiveExitCode.GOTO_TRUE, result);
            Assert.Equal(42, frame.Thread.TempRegisters[0]);
        }

        // ── Arithmetic ──

        [Fact]
        public void PlusEquals_AddsCorrectly()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 10;

            var result = _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.PlusEquals, 0, 5));

            Assert.Equal(VMPrimitiveExitCode.GOTO_TRUE, result);
            Assert.Equal(15, frame.Thread.TempRegisters[0]);
        }

        [Fact]
        public void PlusEquals_NegativeLiteral()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 10;

            _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.PlusEquals, 0, -3));

            Assert.Equal(7, frame.Thread.TempRegisters[0]);
        }

        [Fact]
        public void MinusEquals_SubtractsCorrectly()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 20;

            _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.MinusEquals, 0, 7));

            Assert.Equal(13, frame.Thread.TempRegisters[0]);
        }

        [Fact]
        public void MulEquals_MultipliesCorrectly()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 6;

            _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.MulEquals, 0, 7));

            Assert.Equal(42, frame.Thread.TempRegisters[0]);
        }

        [Fact]
        public void DivEquals_DividesCorrectly()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 42;

            _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.DivEquals, 0, 7));

            Assert.Equal(6, frame.Thread.TempRegisters[0]);
        }

        [Fact]
        public void DivEquals_ByZero_ReturnsNegativeOne()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 42;

            _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.DivEquals, 0, 0));

            Assert.Equal(-1, frame.Thread.TempRegisters[0]);
        }

        [Fact]
        public void ModEquals_PositiveModulus()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 17;

            _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.ModEquals, 0, 5));

            Assert.Equal(2, frame.Thread.TempRegisters[0]);
        }

        [Fact]
        public void ModEquals_ByZero_LeavesUnchanged()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 10;

            _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.ModEquals, 0, 0));

            Assert.Equal(10, frame.Thread.TempRegisters[0]);
        }

        [Fact]
        public void AndEquals_BitwiseAnd()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 0xFF;

            _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.AndEquals, 0, 0x0F));

            Assert.Equal(0x0F, frame.Thread.TempRegisters[0]);
        }

        // ── Comparisons ──

        [Fact]
        public void Equals_ReturnsTrue_WhenEqual()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 42;

            Assert.Equal(VMPrimitiveExitCode.GOTO_TRUE,
                _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.Equals, 0, 42)));
        }

        [Fact]
        public void Equals_ReturnsFalse_WhenNotEqual()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 42;

            Assert.Equal(VMPrimitiveExitCode.GOTO_FALSE,
                _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.Equals, 0, 99)));
        }

        [Fact]
        public void LessThan_ReturnsCorrectly()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 3;

            Assert.Equal(VMPrimitiveExitCode.GOTO_TRUE,
                _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.LessThan, 0, 5)));
            Assert.Equal(VMPrimitiveExitCode.GOTO_FALSE,
                _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.LessThan, 0, 3)));
        }

        [Fact]
        public void GreaterThan_ReturnsCorrectly()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 10;

            Assert.Equal(VMPrimitiveExitCode.GOTO_TRUE,
                _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.GreaterThan, 0, 5)));
            Assert.Equal(VMPrimitiveExitCode.GOTO_FALSE,
                _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.GreaterThan, 0, 10)));
        }

        [Fact]
        public void GreaterThanOrEqualTo_ReturnsCorrectly()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 10;

            Assert.Equal(VMPrimitiveExitCode.GOTO_TRUE,
                _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.GreaterThanOrEqualTo, 0, 10)));
            Assert.Equal(VMPrimitiveExitCode.GOTO_TRUE,
                _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.GreaterThanOrEqualTo, 0, 5)));
            Assert.Equal(VMPrimitiveExitCode.GOTO_FALSE,
                _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.GreaterThanOrEqualTo, 0, 15)));
        }

        [Fact]
        public void LessThanOrEqualTo_ReturnsCorrectly()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 10;

            Assert.Equal(VMPrimitiveExitCode.GOTO_TRUE,
                _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.LessThanOrEqualTo, 0, 10)));
            Assert.Equal(VMPrimitiveExitCode.GOTO_TRUE,
                _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.LessThanOrEqualTo, 0, 15)));
            Assert.Equal(VMPrimitiveExitCode.GOTO_FALSE,
                _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.LessThanOrEqualTo, 0, 5)));
        }

        [Fact]
        public void NotEqualTo_ReturnsCorrectly()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 10;

            Assert.Equal(VMPrimitiveExitCode.GOTO_TRUE,
                _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.NotEqualTo, 0, 5)));
            Assert.Equal(VMPrimitiveExitCode.GOTO_FALSE,
                _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.NotEqualTo, 0, 10)));
        }

        // ── IncAndLessThan / DecAndGreaterThan ──

        [Fact]
        public void IncAndLessThan_IncrementsAndCompares()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 4;

            var result = _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.IncAndLessThan, 0, 6));

            Assert.Equal(5, frame.Thread.TempRegisters[0]);
            Assert.Equal(VMPrimitiveExitCode.GOTO_TRUE, result);
        }

        [Fact]
        public void IncAndLessThan_ReturnsFalse_WhenReachesLimit()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 5;

            var result = _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.IncAndLessThan, 0, 6));

            Assert.Equal(6, frame.Thread.TempRegisters[0]);
            Assert.Equal(VMPrimitiveExitCode.GOTO_FALSE, result);
        }

        [Fact]
        public void DecAndGreaterThan_DecrementsAndCompares()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 5;

            var result = _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.DecAndGreaterThan, 0, 3));

            Assert.Equal(4, frame.Thread.TempRegisters[0]);
            Assert.Equal(VMPrimitiveExitCode.GOTO_TRUE, result);
        }

        [Fact]
        public void DecAndGreaterThan_ReturnsFalse_AtBoundary()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 4;

            var result = _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.DecAndGreaterThan, 0, 3));

            Assert.Equal(3, frame.Thread.TempRegisters[0]);
            Assert.Equal(VMPrimitiveExitCode.GOTO_FALSE, result);
        }

        // ── Flag operations ──

        [Fact]
        public void SetFlag_SetsCorrectBit()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 0;
            // SetFlag uses 1-based bit index: bit 3 → (1 << 2) = 4
            _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.SetFlag, 0, 3));

            Assert.Equal(4, frame.Thread.TempRegisters[0]);
        }

        [Fact]
        public void ClearFlag_ClearsCorrectBit()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 0x0F; // bits 1-4 set
            // ClearFlag bit 2 → clear (1 << 1) = 0x02
            _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.ClearFlag, 0, 2));

            Assert.Equal(0x0D, frame.Thread.TempRegisters[0]);
        }

        [Fact]
        public void IsFlagSet_ReturnsCorrectly()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 0x04; // bit 3 (1-based) is set

            Assert.Equal(VMPrimitiveExitCode.GOTO_TRUE,
                _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.IsFlagSet, 0, 3)));
            Assert.Equal(VMPrimitiveExitCode.GOTO_FALSE,
                _expression.Execute(frame, TempVsLiteral(VMExpressionOperator.IsFlagSet, 0, 2)));
        }

        // ── Cross-register operations ──

        [Fact]
        public void PlusEquals_TempVsTemp_PreservesRhs()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 100;
            frame.Thread.TempRegisters[1] = 23;

            _expression.Execute(frame, TempVsTemp(VMExpressionOperator.PlusEquals, 0, 1));

            Assert.Equal(123, frame.Thread.TempRegisters[0]);
            Assert.Equal(23, frame.Thread.TempRegisters[1]);
        }

        [Fact]
        public void Assign_CopiesBetweenTemps()
        {
            var frame = CreateMinimalFrame();
            frame.Thread.TempRegisters[0] = 0;
            frame.Thread.TempRegisters[1] = 77;

            _expression.Execute(frame, TempVsTemp(VMExpressionOperator.Assign, 0, 1));

            Assert.Equal(77, frame.Thread.TempRegisters[0]);
        }
    }
}
