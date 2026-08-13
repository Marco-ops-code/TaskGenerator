using System;
using NUnit.Framework;
using TaskEngine;
using TaskEngine.Contexts;
using TaskEngine.Models;
using TaskEngine.Writers;

namespace Tests
{
    [TestFixture]
    public class MatrixTests
    {
        [Test]
        public void Determinant3x3_Diagonal_IsProduct()
        {
            var m = new Matrix(new double[,] { { 2, 0, 0 }, { 0, 3, 0 }, { 0, 0, 5 } });
            Assert.AreEqual(30.0, m.Determinant(), 1e-9);
        }

        [Test]
        public void Rank_Identity3x3_Is3()
        {
            var m = new Matrix(new double[,] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } });
            Assert.AreEqual(3, m.Rank());
        }

        [Test]
        public void FormatMatrixWithInstruction_PutsInstructionOnFirstLine()
        {
            var m = new Matrix(new double[,]
            {
                { 4, -1, 3 },
                { -3, -4, -1 },
                { 3, -2, 2 }
            });
            var text = m.FormatMatrixWithInstruction("Вычислить определитель матрицы A.");
            var lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            Assert.AreEqual("Вычислить определитель матрицы A. Матрица A:", lines[0]);
            Assert.IsTrue(Matrix.IsUnicodeMatrixLine(lines[1]));
        }

        [Test]
        public void MatrixDeterminantTaskGenerator_InstructionBeforeMatrix()
        {
            var random = new Random();
            var context = new TaskGeneratorContext(random, new SetWriter(new ExpressionWriter(), 10));
            var task = context.Get(TaskIds.MatrixDeterminantTask).Generate();
            var lines = task.Condition.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            StringAssert.StartsWith("Вычислить определитель матрицы A. Матрица A:", lines[0]);
            StringAssert.DoesNotContain("Вычислить определитель", lines[lines.Length - 1]);
        }

        [Test]
        public void FormatMatrixWithParameterAndInstruction_PutsInstructionOnFirstLine()
        {
            var m = new Matrix(new double[,]
            {
                { 0, -3, -1 },
                { 2, 2, 1 },
                { 3, -2, -2 }
            });
            var text = m.FormatMatrixWithParameterAndInstruction(
                "Найдите значение a, если определитель матрицы A равен -3.",
                "A",
                0,
                0);
            var lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            Assert.AreEqual("Найдите значение a, если определитель матрицы A равен -3. Матрица A:", lines[0]);
            StringAssert.Contains("a", lines[1]);
            Assert.IsTrue(Matrix.IsUnicodeMatrixLine(lines[1]));
        }

        [Test]
        public void FormatColumnVectorMatrix_UsesUnicodeMatrixBlock()
        {
            var text = Matrix.FormatColumnVectorMatrix("B", new[] { 5.0, -3.0, 2.0 });
            StringAssert.Contains("Матрица B:", text);
            StringAssert.Contains("⎡", text);
            StringAssert.Contains("⎣", text);
            StringAssert.DoesNotContain("b1 =", text);

            var lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            int matrixLineCount = 0;
            foreach (var line in lines)
            {
                if (Matrix.IsUnicodeMatrixLine(line))
                    matrixLineCount++;
            }
            Assert.AreEqual(3, matrixLineCount);
        }

        [Test]
        public void FormatRowVectorMatrix_UsesSingleRowUnicodeBlock()
        {
            var text = Matrix.FormatRowVectorMatrix("B", new[] { 5.0, -3.0, 2.0 });
            StringAssert.Contains("Матрица B:", text);

            var lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            int matrixLineCount = 0;
            foreach (var line in lines)
            {
                if (Matrix.IsUnicodeMatrixLine(line))
                    matrixLineCount++;
            }
            Assert.AreEqual(1, matrixLineCount);
        }

        [Test]
        public void MatrixEquationXAB_GeneratesConsistentSystem()
        {
            var random = new Random(7);
            var context = new TaskGeneratorContext(random, new SetWriter(new ExpressionWriter(), 10));
            var task = context.Get(TaskIds.MatrixEquationXABTask).Generate();

            StringAssert.Contains("XA = B", task.Condition);
            StringAssert.Contains("Матрица A:", task.Condition);
            StringAssert.Contains("Матрица B:", task.Condition);
        }

        [Test]
        public void FormatMatrix_UsesUnicodeBrackets_AndAlignsColumns()
        {
            var m = new Matrix(new double[,]
            {
                { -3, 2, 12 },
                { 4, -3, 4 },
                { 0, -4, -3 }
            });
            var text = m.FormatMatrix("A");
            StringAssert.Contains("⎡", text);
            StringAssert.Contains("⎢", text);
            StringAssert.Contains("⎣", text);
            StringAssert.Contains("⎤", text);
            StringAssert.Contains("⎥", text);
            StringAssert.Contains("⎦", text);

            var lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            var matrixLines = new System.Collections.Generic.List<string>();
            foreach (var line in lines)
            {
                if (Matrix.IsUnicodeMatrixLine(line))
                    matrixLines.Add(line);
            }
            Assert.AreEqual(3, matrixLines.Count);
            int width = matrixLines[0].Length;
            foreach (var line in matrixLines)
                Assert.AreEqual(width, line.Length, "Les crochets droits doivent être alignés");
        }

        [Test]
        public void FormatParametricSolution_4x4_ProducesIntegerAffineFormWithT()
        {
            var a = new Matrix(new double[,]
            {
                { 1, 0, 0, -1 },
                { 0, 1, 0, 1 },
                { 0, 0, 1, -2 },
                { 1, 1, 0, 0 }
            });
            var b = new[] { -1.0, 2.0, 3.0, 1.0 };

            var answer = Matrix.FormatParametricSolution(a, b);
            var lines = answer.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            Assert.AreEqual(4, lines.Length);
            StringAssert.Contains("x = -1 + t", answer);
            StringAssert.Contains("y = 2 - t", answer);
            StringAssert.Contains("z = 3 + 2t", answer);
            StringAssert.Contains("w = t", answer);
            StringAssert.DoesNotContain(".", answer);
        }

        [Test]
        public void InverseTimesA_IsIdentity_3x3()
        {
            var a = new Matrix(new double[,]
            {
                { 2, 0, 0 },
                { 0, 3, 0 },
                { 0, 0, 5 }
            });
            var inv = a.Inverse();
            Assert.NotNull(inv);
            var prod = a.Multiply(inv);
            for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
            {
                double expected = i == j ? 1.0 : 0.0;
                Assert.AreEqual(expected, prod[i, j], 1e-9, $"[{i},{j}]");
            }
        }
    }
}
