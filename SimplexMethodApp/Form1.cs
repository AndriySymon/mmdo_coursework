using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimplexMethodApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {

                double[,] initialTable = new double[4, 6];

                // Обмеження 1
                initialTable[0, 0] = Convert.ToDouble(txtB1.Text);
                initialTable[0, 1] = Convert.ToDouble(txtA11.Text);
                initialTable[0, 2] = Convert.ToDouble(txtA12.Text);
                initialTable[0, 3] = 1;

                // Обмеження 2
                initialTable[1, 0] = Convert.ToDouble(txtB2.Text);
                initialTable[1, 1] = Convert.ToDouble(txtA21.Text);
                initialTable[1, 2] = Convert.ToDouble(txtA22.Text);
                initialTable[1, 4] = 1;

                // Обмеження 3
                initialTable[2, 0] = Convert.ToDouble(txtB3.Text);
                initialTable[2, 1] = Convert.ToDouble(txtA31.Text);
                initialTable[2, 2] = Convert.ToDouble(txtA32.Text);
                initialTable[2, 5] = 1;

                initialTable[3, 0] = 0;
                initialTable[3, 1] = -Convert.ToDouble(txtC1.Text);
                initialTable[3, 2] = -Convert.ToDouble(txtC2.Text);

                SimplexSolver solver = new SimplexSolver(initialTable, 3, 6);
                solver.Calculate();

                panelResults.Controls.Clear();

                for (int i = 0; i < solver.IterationHistory.Count; i++)
                {
                    Label lbl = new Label();
                    lbl.Text = "Ітерація " + i;
                    lbl.AutoSize = true;
                    panelResults.Controls.Add(lbl);

                    DataGridView dgv = CreateGrid(solver.IterationHistory[i]);
                    panelResults.Controls.Add(dgv);
                }

                double[] vars = solver.GetResultVariables();
                lblResultText.Text = $"Оптимальний план: x1 = {Math.Round(vars[0], 3)}, x2 = {Math.Round(vars[1], 3)}\n" +
                                     $"F_max = {Math.Round(solver.GetMaxFunctionValue(), 3)}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Помилка! Введіть коректні числа у всі поля.", "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка обчислень", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private DataGridView CreateGrid(double[,] data)
        {
            DataGridView dgv = new DataGridView();
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.Width = 500;
            dgv.Height = 150;

            dgv.ColumnCount = 6;
            for (int j = 0; j < 6; j++)
            {
                dgv.Columns[j].Name = "A" + j;
            }

            for (int i = 0; i < data.GetLength(0); i++)
            {
                string[] row = new string[6];
                for (int j = 0; j < 6; j++)
                {
                    row[j] = Math.Round(data[i, j], 3).ToString();
                }
                dgv.Rows.Add(row);
            }
            dgv.Rows[3].HeaderCell.Value = "Δ";

            return dgv;
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
