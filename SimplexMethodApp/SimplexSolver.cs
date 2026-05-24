using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimplexMethodApp
{
    public class SimplexSolver
    {
        double[,] table;
        int m, n;
        List<int> basis;

        public List<double[,]> IterationHistory { get; private set; }

        public SimplexSolver(double[,] initialTable, int numConstraints, int numVariables)
        {
            m = numConstraints;
            n = numVariables;
            table = initialTable;
            basis = new List<int>();
            IterationHistory = new List<double[,]>();

            for (int i = 0; i < m; i++)
                basis.Add(n - m + i);
        }

        public void Calculate()
        {
            IterationHistory.Add((double[,])table.Clone());

            while (!IsOptimal())
            {
                int pivotCol = FindPivotColumn();
                int pivotRow = FindPivotRow(pivotCol);

                if (pivotRow == -1)
                {
                    throw new Exception("Функція не обмежена. Оптимального розв'язку не існує.");
                }

                RecalculateTable(pivotRow, pivotCol);
                basis[pivotRow] = pivotCol;

                IterationHistory.Add((double[,])table.Clone());
            }
        }

        private bool IsOptimal()
        {
            for (int j = 1; j < n; j++)
            {
                if (table[m, j] < -1e-6)
                    return false;
            }
            return true;
        }

        private int FindPivotColumn()
        {
            int minCol = 1;
            double minValue = table[m, 1];
            for (int j = 2; j < n; j++)
            {
                if (table[m, j] < minValue)
                {
                    minValue = table[m, j];
                    minCol = j;
                }
            }
            return minCol;
        }

        private int FindPivotRow(int pivotCol)
        {
            int minRow = -1;
            double minRatio = double.MaxValue;
            for (int i = 0; i < m; i++)
            {
                if (table[i, pivotCol] > 1e-6)
                {
                    double ratio = table[i, 0] / table[i, pivotCol];
                    if (ratio < minRatio)
                    {
                        minRatio = ratio;
                        minRow = i;
                    }
                }
            }
            return minRow;
        }

        private void RecalculateTable(int pivotRow, int pivotCol)
        {
            double pivotElement = table[pivotRow, pivotCol];
            double[,] newTable = new double[m + 1, n];

            for (int j = 0; j < n; j++)
                newTable[pivotRow, j] = table[pivotRow, j] / pivotElement;

            for (int i = 0; i <= m; i++)
            {
                if (i == pivotRow) continue;
                for (int j = 0; j < n; j++)
                {
                    newTable[i, j] = table[i, j] - table[i, pivotCol] * newTable[pivotRow, j];
                }
            }
            table = newTable;
        }

        public double[] GetResultVariables()
        {
            double[] res = new double[n - m];
            for (int i = 0; i < basis.Count; i++)
            {
                if (basis[i] > 0 && basis[i] < n - m + 1)
                    res[basis[i] - 1] = table[i, 0];
            }
            return res;
        }

        public double GetMaxFunctionValue()
        {
            return table[m, 0];
        }
    }
}
