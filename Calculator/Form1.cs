namespace Calculator
{
    public partial class Form1 : Form
    {
        double operand1;
        string currentOperation = "";
        bool isOperationPerformed = false;

        List<string> calculationHistory = new List<string>();
        public Form1()
        {
            InitializeComponent();

            textBox1.Text = "0";

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void NumberButton_Clicked(object sender, EventArgs e)
        {
            /* so whenever you input a number and zero or you clicked an op
                it clears it and it appends in textbox, 
                same for op clicked if you click op
                means you dont want to append another number but would want to 
                perform calculation
             */
            if (textBox1.Text == "0" || (isOperationPerformed))
            {
                textBox1.Clear();
            }

            isOperationPerformed = false;
            
            if (sender is not Button button)
                return;

            if (button.Text == ".")
            {
                if (!textBox1.Text.Contains("."))
                {
                    textBox1.Text += button.Text;
                }
            }
            else
            {
                textBox1.Text += button.Text;
            }



        }

        private void OperatorButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;


            if (operand1 != 0 && !isOperationPerformed)
            {

                buttonEqual.PerformClick();
                currentOperation = button.Text;
                //historyLabel.Text = operand1 + " " + currentOperation;
                isOperationPerformed = true;
            }
            else
            {
                currentOperation = button.Text;
                operand1 = Double.Parse(textBox1.Text);
                //historyLabel.Text = operand1 + " " + currentOperation;
                isOperationPerformed = true;
            }
        }

        private void buttonEqual_Click(object sender, EventArgs e)
        {

            if (currentOperation == "")
            {
                return;
            }

            double operand2;

            if (!Double.TryParse(textBox1.Text, out operand2))
            {

                return;
            }

            double result = 0;

            switch (currentOperation)
            {
                case "+":
                    result = operand1 + operand2;
                    break;
                case "-":
                    result = operand1 - operand2;
                    break;
                case "*":
                    result = operand1 * operand2;
                    break;
                case "/":
                    if (operand2 == 0)
                    {
                        textBox1.Text = "Cannot divide by zero";
                        isOperationPerformed = true;
                        return;
                    }
                    result = operand1 / operand2;
                    break;
            }


            string historyEntry = $"{operand1} {currentOperation} {operand2} = {result}";

            calculationHistory.Add(historyEntry);


            textBox1.Text = result.ToString();


            operand1 = result;
            currentOperation = "";
            isOperationPerformed = true;
        }

        private void buttonC_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            operand1 = 0;
            currentOperation = "";
            //historyLabel.Text = "";
            isOperationPerformed = false;
        }



        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form viewer = new Form();
            viewer.Text = "Wife Viewer";
            viewer.StartPosition = FormStartPosition.CenterScreen;
            viewer.WindowState = FormWindowState.Maximized;

            PictureBox pb = new PictureBox();
            pb.Image = pictureBox1.Image;
            pb.Dock = DockStyle.Fill;
            pb.SizeMode = PictureBoxSizeMode.Zoom;

            viewer.Controls.Add(pb);
            viewer.ShowDialog();
        }

        private void buttonCE_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
        }

        private void buttonBackSpace_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                textBox1.Text = textBox1.Text.Remove(textBox1.Text.Length - 1, 1);
            }

            if (textBox1.Text == "")
            {
                textBox1.Text = "0";
            }
        }


        private void buttonHistory_Click(object sender, EventArgs e)
        {
            Form2 historyForm = new Form2(calculationHistory);

            historyForm.Show();
        }
    }
}
