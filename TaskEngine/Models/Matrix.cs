using System;
using System.Collections.Generic;
using System.Text;

namespace TaskEngine.Models
{
    /// <summary>
    /// Matrice à coefficients réels pour les tâches (déterminant, rang, système linéaire).
    /// </summary>
    public class Matrix
    {
        private readonly double[,] _data;

        public int Rows { get; }
        public int Cols { get; }

        public double this[int row, int col]
        {
            get => _data[row, col];
            set => _data[row, col] = value;
        }

        public Matrix(int rows, int cols)
        {
            Rows = rows;
            Cols = cols;
            _data = new double[rows, cols];
        }

        public Matrix(double[,] data)
        {
            Rows = data.GetLength(0);
            Cols = data.GetLength(1);
            _data = new double[Rows, Cols];
            Array.Copy(data, _data, data.Length);
        }

        public Matrix Clone()
        {
            var m = new Matrix(Rows, Cols);
            Array.Copy(_data, m._data, _data.Length);
            return m;
        }

        /// <summary>Crée une matrice 3×3 aléatoire à coefficients entiers dans [min, max].</summary>
        public static Matrix CreateRandom3x3(Random random, int min = -5, int max = 5)
        {
            var m = new Matrix(3, 3);
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    m[i, j] = random.Next(min, max + 1);
            return m;
        }

        /// <summary>Crée une matrice 3×4 aléatoire.</summary>
        public static Matrix CreateRandom3x4(Random random, int min = -5, int max = 5)
        {
            var m = new Matrix(3, 4);
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 4; j++)
                    m[i, j] = random.Next(min, max + 1);
            return m;
        }

        /// <summary>Crée une matrice 4×3 aléatoire.</summary>
        public static Matrix CreateRandom4x3(Random random, int min = -5, int max = 5)
        {
            var m = new Matrix(4, 3);
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 3; j++)
                    m[i, j] = random.Next(min, max + 1);
            return m;
        }

        /// <summary>Crée une matrice 4×4 aléatoire.</summary>
        public static Matrix CreateRandom4x4(Random random, int min = -5, int max = 5)
        {
            var m = new Matrix(4, 4);
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                    m[i, j] = random.Next(min, max + 1);
            return m;
        }

        /// <summary>Sous-matrice sans la ligne row et la colonne col.</summary>
        public Matrix GetMinor(int row, int col)
        {
            var minor = new Matrix(Rows - 1, Cols - 1);
            int mi = 0;
            for (int i = 0; i < Rows; i++)
            {
                if (i == row) continue;
                int mj = 0;
                for (int j = 0; j < Cols; j++)
                {
                    if (j == col) continue;
                    minor[mi, mj] = _data[i, j];
                    mj++;
                }
                mi++;
            }
            return minor;
        }

        /// <summary>Déterminant pour matrice carrée 2×2, 3×3 ou 4×4.</summary>
        public double Determinant()
        {
            if (Rows != Cols)
                throw new InvalidOperationException("Le déterminant n'est défini que pour les matrices carrées.");
            if (Rows == 2) return Determinant2x2();
            if (Rows == 3) return Determinant3x3();
            if (Rows == 4) return Determinant4x4();
            throw new InvalidOperationException("Déterminant supporté pour 2×2, 3×3, 4×4 uniquement.");
        }

        private double Determinant2x2()
        {
            return _data[0, 0] * _data[1, 1] - _data[0, 1] * _data[1, 0];
        }

        /// <summary>Cofacteur (row, col) = (-1)^(row+col) * det(Minor(row,col)).</summary>
        public double Cofactor(int row, int col)
        {
            double sign = (row + col) % 2 == 0 ? 1 : -1;
            return sign * GetMinor(row, col).Determinant();
        }
        public double Determinant3x3()
        {
            if (Rows != 3 || Cols != 3)
                throw new InvalidOperationException("Determinant3x3 exige une matrice 3x3.");
            double a = _data[0, 0], b = _data[0, 1], c = _data[0, 2];
            double d = _data[1, 0], e = _data[1, 1], f = _data[1, 2];
            double g = _data[2, 0], h = _data[2, 1], i = _data[2, 2];
            return a * e * i + b * f * g + c * d * h - c * e * g - b * d * i - a * f * h;
        }

        /// <summary>Déterminant 4×4 (développement de Laplace).</summary>
        private double Determinant4x4()
        {
            if (Rows != 4 || Cols != 4)
                throw new InvalidOperationException("Determinant4x4 exige une matrice 4x4.");
            double det = 0;
            for (int j = 0; j < 4; j++)
                det += _data[0, j] * Cofactor(0, j);
            return det;
        }

        /// <summary>Rang de la matrice (élimination de Gauss, compte des pivots non nuls).</summary>
        public int Rank()
        {
            var a = Clone();
            int rank = 0;
            int pivotCol = 0;
            for (int r = 0; r < Rows && pivotCol < Cols; r++)
            {
                int maxRow = r;
                for (int i = r + 1; i < Rows; i++)
                    if (Math.Abs(a[i, pivotCol]) > Math.Abs(a[maxRow, pivotCol]))
                        maxRow = i;
                if (Math.Abs(a[maxRow, pivotCol]) < 1e-10)
                {
                    pivotCol++;
                    r--;
                    continue;
                }
                for (int j = 0; j < Cols; j++)
                {
                    var t = a[r, j];
                    a[r, j] = a[maxRow, j];
                    a[maxRow, j] = t;
                }
                double pivot = a[r, pivotCol];
                for (int j = pivotCol; j < Cols; j++)
                    a[r, j] /= pivot;
                for (int i = 0; i < Rows; i++)
                {
                    if (i == r) continue;
                    double coef = a[i, pivotCol];
                    for (int j = pivotCol; j < Cols; j++)
                        a[i, j] -= coef * a[r, j];
                }
                rank++;
                pivotCol++;
            }
            return rank;
        }

        /// <summary>Résout le système 3×3 Ax = b par Cramer. Retourne null si det = 0.</summary>
        public double[] Solve3x3(double[] b)
        {
            if (Rows != 3 || Cols != 3 || b == null || b.Length != 3)
                throw new InvalidOperationException("Solve3x3 exige une matrice 3x3 et un vecteur b de longueur 3.");
            double det = Determinant3x3();
            if (Math.Abs(det) < 1e-10)
                return null;
            var x = new double[3];
            for (int j = 0; j < 3; j++)
            {
                var m = Clone();
                for (int i = 0; i < 3; i++)
                    m[i, j] = b[i];
                x[j] = m.Determinant3x3() / det;
            }
            return x;
        }

        /// <summary>Résout le système 4×4 Ax = b par Cramer. Retourne null si det = 0.</summary>
        public double[] Solve4x4(double[] b)
        {
            if (Rows != 4 || Cols != 4 || b == null || b.Length != 4)
                throw new InvalidOperationException("Solve4x4 exige une matrice 4x4 et un vecteur b de longueur 4.");
            double det = Determinant();
            if (Math.Abs(det) < 1e-10)
                return null;
            var x = new double[4];
            for (int j = 0; j < 4; j++)
            {
                var m = Clone();
                for (int i = 0; i < 4; i++)
                    m[i, j] = b[i];
                x[j] = m.Determinant() / det;
            }
            return x;
        }

        /// <summary>Résout Ax = b (3×3 ou 4×4). Retourne null si singulier.</summary>
        public double[] Solve(double[] b)
        {
            if (Rows != Cols || b == null || b.Length != Rows)
                return null;
            if (Rows == 3) return Solve3x3(b);
            if (Rows == 4) return Solve4x4(b);
            return null;
        }

        /// <summary>Inverse d'une matrice 3×3 (null si det = 0).</summary>
        public Matrix Inverse3x3()
        {
            if (Rows != 3 || Cols != 3)
                throw new InvalidOperationException("Inverse3x3 exige une matrice 3x3.");
            double det = Determinant3x3();
            if (Math.Abs(det) < 1e-10)
                return null;
            var inv = new Matrix(3, 3);
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    inv[i, j] = Cofactor(j, i) / det;
            return inv;
        }

        /// <summary>Inverse d'une matrice carrée 3×3 ou 4×4 (null si det = 0).</summary>
        public Matrix Inverse()
        {
            if (Rows != Cols)
                return null;
            if (Rows == 3) return Inverse3x3();
            if (Rows == 4)
            {
                double det = Determinant();
                if (Math.Abs(det) < 1e-10)
                    return null;
                var inv = new Matrix(4, 4);
                for (int i = 0; i < 4; i++)
                    for (int j = 0; j < 4; j++)
                        inv[i, j] = Cofactor(j, i) / det;
                return inv;
            }
            return null;
        }

        /// <summary>Produit matriciel (this * other).</summary>
        public Matrix Multiply(Matrix other)
        {
            if (Cols != other.Rows)
                throw new InvalidOperationException("Dimensions incompatibles pour la multiplication.");
            var result = new Matrix(Rows, other.Cols);
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < other.Cols; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < Cols; k++)
                        sum += _data[i, k] * other[k, j];
                    result[i, j] = sum;
                }
            return result;
        }

        /// <summary>Pour une matrice carrée avec paramètre à (paramRow, paramCol) : det = coef * a + constant.</summary>
        public static void DeterminantParameterForm(Matrix m, int paramRow, int paramCol, out double coef, out double constant)
        {
            if (m.Rows != m.Cols || (m.Rows != 3 && m.Rows != 4))
                throw new InvalidOperationException("DeterminantParameterForm supporte 3×3 et 4×4.");
            coef = m.Cofactor(paramRow, paramCol);
            var copy = m.Clone();
            copy[paramRow, paramCol] = 0;
            constant = copy.Determinant();
        }

        /// <summary>Formatte la matrice pour l'énoncé : crochets mathématiques (Unicode) et colonnes alignées.</summary>
        public string FormatMatrix(string name = "A")
        {
            var cells = new string[Rows, Cols];
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    cells[i, j] = FormatCell(_data[i, j]);
            return FormatMatrixFromCells(name, cells);
        }

        /// <summary>Construit une matrice colonne n×1 à partir d'un vecteur.</summary>
        public static Matrix FromColumnVector(double[] values)
        {
            var m = new Matrix(values.Length, 1);
            for (int i = 0; i < values.Length; i++)
                m[i, 0] = values[i];
            return m;
        }

        /// <summary>Formatte un vecteur colonne comme « Матрица name: » + bloc Unicode n×1.</summary>
        public static string FormatColumnVectorMatrix(string name, double[] values)
        {
            return FromColumnVector(values).FormatMatrix(name);
        }

        /// <summary>Construit une matrice ligne 1×n à partir d'un vecteur.</summary>
        public static Matrix FromRowVector(double[] values)
        {
            var m = new Matrix(1, values.Length);
            for (int i = 0; i < values.Length; i++)
                m[0, i] = values[i];
            return m;
        }

        /// <summary>Formatte un vecteur ligne comme « Матрица name: » + bloc Unicode 1×n.</summary>
        public static string FormatRowVectorMatrix(string name, double[] values)
        {
            return FromRowVector(values).FormatMatrix(name);
        }

        /// <summary>Instruction puis « Матрица name: » sur la même ligne, bloc Unicode en dessous.</summary>
        public string FormatMatrixWithInstruction(string instruction, string name = "A")
        {
            var cells = new string[Rows, Cols];
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    cells[i, j] = FormatCell(_data[i, j]);

            var sb = new StringBuilder();
            sb.AppendLine($"{instruction.TrimEnd()} Матрица {name}:");
            foreach (var line in BuildUnicodeMatrixLines(cells))
                sb.AppendLine(line);
            return sb.ToString().TrimEnd();
        }

        /// <summary>Formatte le système Ax = b pour l'énoncé.</summary>
        public static string FormatSystem(Matrix A, double[] b, string[] unknowns = null)
        {
            if (unknowns == null)
                unknowns = A.Rows == 4 ? new[] { "x", "y", "z", "w" } : new[] { "x", "y", "z" };
            var sb = new StringBuilder();
            sb.AppendLine("Решить систему линейных уравнений:");
            for (int i = 0; i < A.Rows; i++)
            {
                var line = new StringBuilder();
                bool hasTerm = false;
                for (int j = 0; j < A.Cols && j < unknowns.Length; j++)
                {
                    double c = A[i, j];
                    if (Math.Abs(c) < 1e-10)
                        continue;

                    bool isNegative = c < 0;
                    double abs = Math.Abs(c);
                    bool isOne = Math.Abs(abs - 1.0) < 1e-10;
                    string coefPart = isOne ? string.Empty : FormatCell(abs);

                    if (!hasTerm)
                    {
                        if (isNegative)
                            line.Append("-");
                        line.Append(coefPart).Append(unknowns[j]);
                        hasTerm = true;
                    }
                    else
                    {
                        line.Append(isNegative ? " - " : " + ");
                        line.Append(coefPart).Append(unknowns[j]);
                    }
                }

                if (!hasTerm)
                    line.Append("0");

                sb.AppendLine(line + " = " + FormatCell(b[i]));
            }
            return sb.ToString();
        }

        private static string FormatCell(double value)
        {
            if (Math.Abs(value - (int)value) < 1e-9)
                return ((int)value).ToString();
            return value.ToString("F2").TrimEnd('0').TrimEnd('.');
        }

        /// <summary>Formatte la matrice avec une cellule affichée comme « a », mêmes crochets que <see cref="FormatMatrix"/>.</summary>
        public string FormatMatrixWithParameter(string name, int paramRow, int paramCol)
        {
            var cells = new string[Rows, Cols];
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    cells[i, j] = (i == paramRow && j == paramCol) ? "a" : FormatCell(_data[i, j]);
            return FormatMatrixFromCells(name, cells);
        }

        /// <summary>Instruction puis « Матрица name: » ; une cellule affichée comme « a ».</summary>
        public string FormatMatrixWithParameterAndInstruction(string instruction, string name, int paramRow, int paramCol)
        {
            var cells = new string[Rows, Cols];
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    cells[i, j] = (i == paramRow && j == paramCol) ? "a" : FormatCell(_data[i, j]);

            var sb = new StringBuilder();
            sb.AppendLine($"{instruction.TrimEnd()} Матрица {name}:");
            foreach (var line in BuildUnicodeMatrixLines(cells))
                sb.AppendLine(line);
            return sb.ToString().TrimEnd();
        }

        /// <summary>Indique si la ligne est une rangée de matrice (crochets ⎡⎢⎣).</summary>
        public static bool IsUnicodeMatrixLine(string line)
        {
            if (string.IsNullOrEmpty(line))
                return false;
            char c = line[0];
            return c == '\u23A1' || c == '\u23A2' || c == '\u23A3';
        }

        /// <summary>Assemble le bloc matrice avec ⎡⎢⎣ … ⎤⎥⎦ et colonnes à largeur fixe (alignement à droite).</summary>
        private string FormatMatrixFromCells(string name, string[,] cells)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Матрица {name}:");
            foreach (var line in BuildUnicodeMatrixLines(cells))
                sb.AppendLine(line);
            return sb.ToString();
        }

        /// <summary>Réponse inverse : A^{-1} = matrice (valeurs), puis = n/m · matrice entière (det × entrée).</summary>
        public static string FormatInverseAnswer(Matrix inverse, double determinantOfA)
        {
            if (inverse == null)
                return string.Empty;
            long detRounded = (long)Math.Round(determinantOfA);
            var dec = new string[inverse.Rows, inverse.Cols];
            var whole = new string[inverse.Rows, inverse.Cols];
            for (int i = 0; i < inverse.Rows; i++)
            {
                for (int j = 0; j < inverse.Cols; j++)
                {
                    double v = inverse[i, j];
                    dec[i, j] = FormatCell(v);
                    whole[i, j] = detRounded == 0 ? "?" : ((long)Math.Round(v * determinantOfA)).ToString();
                }
            }

            var sb = new StringBuilder();
            sb.AppendLine("A^{-1} =");
            sb.Append(FormatMatrixUnicodeRowsOnly(dec));
            sb.AppendLine();
            sb.AppendLine($"= {FormatScalarOneOverDet(determinantOfA)} ·");
            sb.Append(FormatMatrixUnicodeRowsOnly(whole));
            return sb.ToString().TrimEnd();
        }

        private static string FormatScalarOneOverDet(double det)
        {
            if (Math.Abs(det) < 1e-12)
                return "?";
            long d = (long)Math.Round(det);
            long n = 1;
            long g = GcdLong(Math.Abs(n), Math.Abs(d));
            n /= g;
            d /= g;
            if (d < 0)
            {
                n = -n;
                d = -d;
            }
            if (d == 1)
                return n.ToString();
            return $"{n}/{d}";
        }

        private static long GcdLong(long a, long b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                long t = a % b;
                a = b;
                b = t;
            }
            return a == 0 ? 1 : a;
        }

        /// <summary>Bloc matrice Unicode (⎡…⎦) sans titre « Матрица ».</summary>
        private static string FormatMatrixUnicodeRowsOnly(string[,] cells)
        {
            var sb = new StringBuilder();
            var lines = BuildUnicodeMatrixLines(cells);
            for (int i = 0; i < lines.Count; i++)
            {
                sb.Append(lines[i]);
                if (i < lines.Count - 1)
                    sb.AppendLine();
            }
            return sb.ToString();
        }

        /// <summary>Construit les lignes ⎡⎢⎣ … ⎤⎥⎦ : colonnes alignées à droite, crochets droits alignés.</summary>
        private static System.Collections.Generic.List<string> BuildUnicodeMatrixLines(string[,] cells)
        {
            int rows = cells.GetLength(0);
            int cols = cells.GetLength(1);
            var colWidths = new int[cols];
            for (int j = 0; j < cols; j++)
            {
                int w = 0;
                for (int i = 0; i < rows; i++)
                    if (cells[i, j].Length > w)
                        w = cells[i, j].Length;
                colWidths[j] = w;
            }

            var innerRows = new string[rows];
            int innerWidth = 0;
            for (int i = 0; i < rows; i++)
            {
                var row = new StringBuilder();
                for (int j = 0; j < cols; j++)
                {
                    if (j > 0)
                        row.Append(' ');
                    row.Append(cells[i, j].PadLeft(colWidths[j]));
                }
                innerRows[i] = row.ToString();
                if (innerRows[i].Length > innerWidth)
                    innerWidth = innerRows[i].Length;
            }

            var lines = new List<string>(rows);
            for (int i = 0; i < rows; i++)
            {
                GetMatrixBracketChars(rows, i, out char left, out char right);
                var padded = innerRows[i].PadLeft(innerWidth);
                lines.Add(left + " " + padded + " " + right);
            }
            return lines;
        }

        /// <summary>Crochets gauche/droit : U+23A1–U+23A6 (notation matricielle).</summary>
        private static void GetMatrixBracketChars(int rowCount, int rowIndex, out char left, out char right)
        {
            if (rowCount <= 0)
            {
                left = '[';
                right = ']';
                return;
            }
            if (rowCount == 1)
            {
                left = '\u23A1';
                right = '\u23A4';
                return;
            }
            if (rowIndex == 0)
            {
                left = '\u23A1';
                right = '\u23A4';
            }
            else if (rowIndex == rowCount - 1)
            {
                left = '\u23A3';
                right = '\u23A6';
            }
            else
            {
                left = '\u23A2';
                right = '\u23A5';
            }
        }

        /// <summary>Formate la solution (x, y, z[, w]) en une chaîne pour la réponse.</summary>
        public static string FormatSolution(double[] x, string[] unknowns = null)
        {
            if (unknowns == null)
                unknowns = x.Length == 4 ? new[] { "x", "y", "z", "w" } : new[] { "x", "y", "z" };
            var parts = new string[x.Length];
            for (int i = 0; i < x.Length; i++)
                parts[i] = $"{unknowns[i]} = {FormatCell(x[i])}";
            return string.Join(", ", parts);
        }

        /// <summary>
        /// Formate une solution paramétrique (ex. x = -1 + t, y = 2 - t, …) pour un système à infinité de solutions.
        /// </summary>
        public static string FormatParametricSolution(Matrix A, double[] b, string[] unknowns = null)
        {
            if (A.Rows != A.Cols || b == null || b.Length != A.Rows)
                throw new InvalidOperationException("FormatParametricSolution exige une matrice carrée et un vecteur b de même taille.");

            if (unknowns == null)
                unknowns = A.Rows == 4 ? new[] { "x", "y", "z", "w" } : new[] { "x", "y", "z" };

            int n = A.Rows;
            var augmented = new double[n, n + 1];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    augmented[i, j] = RoundNearInt(A[i, j]);
                augmented[i, n] = RoundNearInt(b[i]);
            }

            int pivotRow = 0;
            var pivotColByRow = new int[n];
            for (int i = 0; i < n; i++)
                pivotColByRow[i] = -1;
            var isPivotCol = new bool[n];

            for (int col = 0; col < n && pivotRow < n; col++)
            {
                int sel = pivotRow;
                for (int i = pivotRow + 1; i < n; i++)
                    if (Math.Abs(augmented[i, col]) > Math.Abs(augmented[sel, col]))
                        sel = i;

                if (Math.Abs(augmented[sel, col]) < 1e-10)
                    continue;

                SwapAugmentedRows(augmented, pivotRow, sel);

                double pivot = augmented[pivotRow, col];
                for (int j = col; j <= n; j++)
                    augmented[pivotRow, j] /= pivot;

                for (int i = 0; i < n; i++)
                {
                    if (i == pivotRow)
                        continue;
                    double factor = augmented[i, col];
                    if (Math.Abs(factor) < 1e-10)
                        continue;
                    for (int j = col; j <= n; j++)
                        augmented[i, j] -= factor * augmented[pivotRow, j];
                }

                pivotColByRow[pivotRow] = col;
                isPivotCol[col] = true;
                pivotRow++;
            }

            for (int i = pivotRow; i < n; i++)
            {
                bool rowZero = true;
                for (int j = 0; j < n; j++)
                {
                    if (Math.Abs(augmented[i, j]) > 1e-10)
                        rowZero = false;
                }
                if (rowZero && Math.Abs(augmented[i, n]) > 1e-10)
                    return "Нет решений";
            }

            var freeCols = new List<int>();
            for (int j = 0; j < n; j++)
            {
                if (!isPivotCol[j])
                    freeCols.Add(j);
            }

            if (freeCols.Count == 0)
            {
                var unique = A.Solve(b);
                return unique == null ? "Бесконечно много решений" : FormatSolution(unique, unknowns);
            }

            string[] paramNames = GetParametricNames(freeCols.Count);
            var pivotRowByCol = new int[n];
            for (int j = 0; j < n; j++)
                pivotRowByCol[j] = -1;
            for (int r = 0; r < pivotRow; r++)
            {
                int col = pivotColByRow[r];
                if (col >= 0)
                    pivotRowByCol[col] = r;
            }

            var lines = new List<string>();
            for (int j = 0; j < n; j++)
            {
                if (!isPivotCol[j])
                {
                    var coefs = new double[freeCols.Count];
                    coefs[freeCols.IndexOf(j)] = 1;
                    lines.Add($"{unknowns[j]} = {FormatAffineExpression(0, coefs, paramNames)}");
                }
                else
                {
                    int row = pivotRowByCol[j];
                    double constant = augmented[row, n];
                    var coefs = new double[freeCols.Count];
                    for (int k = 0; k < freeCols.Count; k++)
                        coefs[k] = -augmented[row, freeCols[k]];
                    lines.Add($"{unknowns[j]} = {FormatAffineExpression(constant, coefs, paramNames)}");
                }
            }

            return string.Join(Environment.NewLine, lines);
        }

        private static string[] GetParametricNames(int count)
        {
            if (count == 1)
                return new[] { "t" };
            if (count == 2)
                return new[] { "t", "s" };
            var names = new string[count];
            names[0] = "t";
            names[1] = "s";
            for (int i = 2; i < count; i++)
                names[i] = "t" + (i - 1);
            return names;
        }

        private static string FormatAffineExpression(double constant, double[] paramCoefs, string[] paramNames)
        {
            var sb = new StringBuilder();
            bool hasPart = false;

            if (Math.Abs(constant) > 1e-9)
            {
                sb.Append(FormatCell(constant));
                hasPart = true;
            }

            for (int k = 0; k < paramCoefs.Length; k++)
            {
                double c = paramCoefs[k];
                if (Math.Abs(c) < 1e-9)
                    continue;

                string param = paramNames[k];
                if (!hasPart)
                {
                    AppendParamTerm(sb, c, param, leading: true);
                    hasPart = true;
                }
                else
                {
                    AppendParamTerm(sb, c, param, leading: false);
                }
            }

            if (!hasPart)
                sb.Append("0");
            return sb.ToString();
        }

        private static void AppendParamTerm(StringBuilder sb, double coef, string param, bool leading)
        {
            bool isOne = Math.Abs(coef - 1) < 1e-9;
            bool isMinusOne = Math.Abs(coef + 1) < 1e-9;

            if (leading)
            {
                if (isMinusOne)
                    sb.Append('-').Append(param);
                else if (isOne)
                    sb.Append(param);
                else if (coef < 0)
                    sb.Append(FormatCell(coef)).Append(param);
                else
                    sb.Append(FormatCell(coef)).Append(param);
                return;
            }

            if (isOne)
                sb.Append(" + ").Append(param);
            else if (isMinusOne)
                sb.Append(" - ").Append(param);
            else if (coef > 0)
                sb.Append(" + ").Append(FormatCell(coef)).Append(param);
            else
                sb.Append(" - ").Append(FormatCell(-coef)).Append(param);
        }

        private static void SwapAugmentedRows(double[,] m, int a, int b)
        {
            int cols = m.GetLength(1);
            for (int j = 0; j < cols; j++)
            {
                double t = m[a, j];
                m[a, j] = m[b, j];
                m[b, j] = t;
            }
        }

        private static double RoundNearInt(double value)
        {
            if (Math.Abs(value - Math.Round(value)) < 1e-9)
                return Math.Round(value);
            return value;
        }
    }
}
