namespace Calculator
{
    public partial class Form1 : Form
    {
        double operand1;
        string currentOperation = "";
        bool isOperationPerformed = false;

        public Form1()
        {
            InitializeComponent();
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
            if (textBox1.Text == "0" || (isOperationPerformed)) { 
                textBox1.Clear();
            }

            isOperationPerformed = false;
            Button button = (Button)sender;

            if(button.Text == ".")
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
    }
}
