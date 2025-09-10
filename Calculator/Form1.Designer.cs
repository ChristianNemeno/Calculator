namespace Calculator
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            buttonEqual = new Button();
            buttonDecimal = new Button();
            buttonZero = new Button();
            buttonAdd = new Button();
            buttonThree = new Button();
            buttonTwo = new Button();
            buttonOne = new Button();
            buttonSubtract = new Button();
            buttonSix = new Button();
            buttonFive = new Button();
            buttonFour = new Button();
            buttonMultiply = new Button();
            buttonNine = new Button();
            buttonEight = new Button();
            buttonSeven = new Button();
            buttonDivide = new Button();
            buttonBackSpace = new Button();
            buttonC = new Button();
            buttonCE = new Button();
            buttonPercent = new Button();
            pictureBox1 = new PictureBox();
            buttonHistory = new Button();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Dock = DockStyle.Top;
            textBox1.Font = new Font("Segoe UI", 30F);
            textBox1.Location = new Point(0, 0);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(800, 88);
            textBox1.TabIndex = 0;
            textBox1.TextAlign = HorizontalAlignment.Right;
            textBox1.WordWrap = false;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(buttonEqual, 3, 5);
            tableLayoutPanel1.Controls.Add(buttonDecimal, 2, 5);
            tableLayoutPanel1.Controls.Add(buttonZero, 1, 5);
            tableLayoutPanel1.Controls.Add(buttonAdd, 3, 4);
            tableLayoutPanel1.Controls.Add(buttonThree, 2, 4);
            tableLayoutPanel1.Controls.Add(buttonTwo, 1, 4);
            tableLayoutPanel1.Controls.Add(buttonOne, 0, 4);
            tableLayoutPanel1.Controls.Add(buttonSubtract, 3, 3);
            tableLayoutPanel1.Controls.Add(buttonSix, 2, 3);
            tableLayoutPanel1.Controls.Add(buttonFive, 1, 3);
            tableLayoutPanel1.Controls.Add(buttonFour, 0, 3);
            tableLayoutPanel1.Controls.Add(buttonMultiply, 3, 2);
            tableLayoutPanel1.Controls.Add(buttonNine, 2, 2);
            tableLayoutPanel1.Controls.Add(buttonEight, 1, 2);
            tableLayoutPanel1.Controls.Add(buttonSeven, 0, 2);
            tableLayoutPanel1.Controls.Add(buttonDivide, 3, 1);
            tableLayoutPanel1.Controls.Add(buttonBackSpace, 3, 0);
            tableLayoutPanel1.Controls.Add(buttonC, 2, 0);
            tableLayoutPanel1.Controls.Add(buttonCE, 1, 0);
            tableLayoutPanel1.Controls.Add(buttonPercent, 0, 0);
            tableLayoutPanel1.Controls.Add(pictureBox1, 0, 5);
            tableLayoutPanel1.Controls.Add(buttonHistory, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 88);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(800, 441);
            tableLayoutPanel1.TabIndex = 1;
            tableLayoutPanel1.Click += NumberButton_Clicked;
            // 
            // buttonEqual
            // 
            buttonEqual.Dock = DockStyle.Fill;
            buttonEqual.Font = new Font("Segoe UI", 15F);
            buttonEqual.Location = new Point(603, 368);
            buttonEqual.Name = "buttonEqual";
            buttonEqual.Size = new Size(194, 70);
            buttonEqual.TabIndex = 23;
            buttonEqual.Text = "=";
            buttonEqual.UseVisualStyleBackColor = true;
            buttonEqual.Click += buttonEqual_Click;
            // 
            // buttonDecimal
            // 
            buttonDecimal.Dock = DockStyle.Fill;
            buttonDecimal.Font = new Font("Segoe UI", 15F);
            buttonDecimal.Location = new Point(403, 368);
            buttonDecimal.Name = "buttonDecimal";
            buttonDecimal.Size = new Size(194, 70);
            buttonDecimal.TabIndex = 22;
            buttonDecimal.Text = ".";
            buttonDecimal.UseVisualStyleBackColor = true;
            buttonDecimal.Click += NumberButton_Clicked;
            // 
            // buttonZero
            // 
            buttonZero.Dock = DockStyle.Fill;
            buttonZero.Font = new Font("Segoe UI", 15F);
            buttonZero.Location = new Point(203, 368);
            buttonZero.Name = "buttonZero";
            buttonZero.Size = new Size(194, 70);
            buttonZero.TabIndex = 21;
            buttonZero.Text = "0";
            buttonZero.UseVisualStyleBackColor = true;
            buttonZero.Click += NumberButton_Clicked;
            // 
            // buttonAdd
            // 
            buttonAdd.Dock = DockStyle.Fill;
            buttonAdd.Font = new Font("Segoe UI", 15F);
            buttonAdd.Location = new Point(603, 295);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(194, 67);
            buttonAdd.TabIndex = 19;
            buttonAdd.Text = "+";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += OperatorButton_Click;
            // 
            // buttonThree
            // 
            buttonThree.Dock = DockStyle.Fill;
            buttonThree.Font = new Font("Segoe UI", 15F);
            buttonThree.Location = new Point(403, 295);
            buttonThree.Name = "buttonThree";
            buttonThree.Size = new Size(194, 67);
            buttonThree.TabIndex = 18;
            buttonThree.Text = "3";
            buttonThree.UseVisualStyleBackColor = true;
            buttonThree.Click += NumberButton_Clicked;
            // 
            // buttonTwo
            // 
            buttonTwo.Dock = DockStyle.Fill;
            buttonTwo.Font = new Font("Segoe UI", 15F);
            buttonTwo.Location = new Point(203, 295);
            buttonTwo.Name = "buttonTwo";
            buttonTwo.Size = new Size(194, 67);
            buttonTwo.TabIndex = 17;
            buttonTwo.Text = "2";
            buttonTwo.UseVisualStyleBackColor = true;
            buttonTwo.Click += NumberButton_Clicked;
            // 
            // buttonOne
            // 
            buttonOne.Dock = DockStyle.Fill;
            buttonOne.Font = new Font("Segoe UI", 15F);
            buttonOne.Location = new Point(3, 295);
            buttonOne.Name = "buttonOne";
            buttonOne.Size = new Size(194, 67);
            buttonOne.TabIndex = 16;
            buttonOne.Text = "1";
            buttonOne.UseVisualStyleBackColor = true;
            buttonOne.Click += NumberButton_Clicked;
            // 
            // buttonSubtract
            // 
            buttonSubtract.Dock = DockStyle.Fill;
            buttonSubtract.Font = new Font("Segoe UI", 15F);
            buttonSubtract.Location = new Point(603, 222);
            buttonSubtract.Name = "buttonSubtract";
            buttonSubtract.Size = new Size(194, 67);
            buttonSubtract.TabIndex = 15;
            buttonSubtract.Text = "-";
            buttonSubtract.UseVisualStyleBackColor = true;
            buttonSubtract.Click += OperatorButton_Click;
            // 
            // buttonSix
            // 
            buttonSix.Dock = DockStyle.Fill;
            buttonSix.Font = new Font("Segoe UI", 15F);
            buttonSix.Location = new Point(403, 222);
            buttonSix.Name = "buttonSix";
            buttonSix.Size = new Size(194, 67);
            buttonSix.TabIndex = 14;
            buttonSix.Text = "6";
            buttonSix.UseVisualStyleBackColor = true;
            buttonSix.Click += NumberButton_Clicked;
            // 
            // buttonFive
            // 
            buttonFive.Dock = DockStyle.Fill;
            buttonFive.Font = new Font("Segoe UI", 15F);
            buttonFive.Location = new Point(203, 222);
            buttonFive.Name = "buttonFive";
            buttonFive.Size = new Size(194, 67);
            buttonFive.TabIndex = 13;
            buttonFive.Text = "5";
            buttonFive.UseVisualStyleBackColor = true;
            buttonFive.Click += NumberButton_Clicked;
            // 
            // buttonFour
            // 
            buttonFour.Dock = DockStyle.Fill;
            buttonFour.Font = new Font("Segoe UI", 15F);
            buttonFour.Location = new Point(3, 222);
            buttonFour.Name = "buttonFour";
            buttonFour.Size = new Size(194, 67);
            buttonFour.TabIndex = 12;
            buttonFour.Text = "4";
            buttonFour.UseVisualStyleBackColor = true;
            buttonFour.Click += NumberButton_Clicked;
            // 
            // buttonMultiply
            // 
            buttonMultiply.Dock = DockStyle.Fill;
            buttonMultiply.Font = new Font("Segoe UI", 15F);
            buttonMultiply.Location = new Point(603, 149);
            buttonMultiply.Name = "buttonMultiply";
            buttonMultiply.Size = new Size(194, 67);
            buttonMultiply.TabIndex = 11;
            buttonMultiply.Text = "*";
            buttonMultiply.UseVisualStyleBackColor = true;
            buttonMultiply.Click += OperatorButton_Click;
            // 
            // buttonNine
            // 
            buttonNine.Dock = DockStyle.Fill;
            buttonNine.Font = new Font("Segoe UI", 15F);
            buttonNine.Location = new Point(403, 149);
            buttonNine.Name = "buttonNine";
            buttonNine.Size = new Size(194, 67);
            buttonNine.TabIndex = 10;
            buttonNine.Text = "9";
            buttonNine.UseVisualStyleBackColor = true;
            buttonNine.Click += NumberButton_Clicked;
            // 
            // buttonEight
            // 
            buttonEight.Dock = DockStyle.Fill;
            buttonEight.Font = new Font("Segoe UI", 15F);
            buttonEight.Location = new Point(203, 149);
            buttonEight.Name = "buttonEight";
            buttonEight.Size = new Size(194, 67);
            buttonEight.TabIndex = 9;
            buttonEight.Text = "8";
            buttonEight.UseVisualStyleBackColor = true;
            buttonEight.Click += NumberButton_Clicked;
            // 
            // buttonSeven
            // 
            buttonSeven.Dock = DockStyle.Fill;
            buttonSeven.Font = new Font("Segoe UI", 15F);
            buttonSeven.Location = new Point(3, 149);
            buttonSeven.Name = "buttonSeven";
            buttonSeven.Size = new Size(194, 67);
            buttonSeven.TabIndex = 8;
            buttonSeven.Text = "7";
            buttonSeven.UseVisualStyleBackColor = true;
            buttonSeven.Click += NumberButton_Clicked;
            // 
            // buttonDivide
            // 
            buttonDivide.Dock = DockStyle.Fill;
            buttonDivide.Font = new Font("Segoe UI", 15F);
            buttonDivide.Location = new Point(603, 76);
            buttonDivide.Name = "buttonDivide";
            buttonDivide.Size = new Size(194, 67);
            buttonDivide.TabIndex = 7;
            buttonDivide.Text = "/";
            buttonDivide.UseVisualStyleBackColor = true;
            buttonDivide.Click += OperatorButton_Click;
            // 
            // buttonBackSpace
            // 
            buttonBackSpace.Dock = DockStyle.Fill;
            buttonBackSpace.Font = new Font("Segoe UI", 15F);
            buttonBackSpace.Location = new Point(603, 3);
            buttonBackSpace.Name = "buttonBackSpace";
            buttonBackSpace.Size = new Size(194, 67);
            buttonBackSpace.TabIndex = 3;
            buttonBackSpace.Text = "<- backspace";
            buttonBackSpace.UseVisualStyleBackColor = true;
            buttonBackSpace.Click += buttonBackSpace_Click;
            // 
            // buttonC
            // 
            buttonC.Dock = DockStyle.Fill;
            buttonC.Font = new Font("Segoe UI", 15F);
            buttonC.Location = new Point(403, 3);
            buttonC.Name = "buttonC";
            buttonC.Size = new Size(194, 67);
            buttonC.TabIndex = 2;
            buttonC.Text = "C";
            buttonC.UseVisualStyleBackColor = true;
            buttonC.Click += buttonC_Click;
            // 
            // buttonCE
            // 
            buttonCE.Dock = DockStyle.Fill;
            buttonCE.Font = new Font("Segoe UI", 15F);
            buttonCE.Location = new Point(203, 3);
            buttonCE.Name = "buttonCE";
            buttonCE.Size = new Size(194, 67);
            buttonCE.TabIndex = 1;
            buttonCE.Text = "CE";
            buttonCE.UseVisualStyleBackColor = true;
            buttonCE.Click += buttonCE_Click;
            // 
            // buttonPercent
            // 
            buttonPercent.Dock = DockStyle.Fill;
            buttonPercent.Font = new Font("Segoe UI", 15F);
            buttonPercent.Location = new Point(3, 3);
            buttonPercent.Name = "buttonPercent";
            buttonPercent.Size = new Size(194, 67);
            buttonPercent.TabIndex = 0;
            buttonPercent.Text = "%";
            buttonPercent.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = Properties.Resources.park_dayoung;
            pictureBox1.Location = new Point(3, 368);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(194, 70);
            pictureBox1.TabIndex = 24;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // buttonHistory
            // 
            tableLayoutPanel1.SetColumnSpan(buttonHistory, 3);
            buttonHistory.Dock = DockStyle.Fill;
            buttonHistory.Font = new Font("Segoe UI", 15F);
            buttonHistory.Location = new Point(3, 76);
            buttonHistory.Name = "buttonHistory";
            buttonHistory.Size = new Size(594, 67);
            buttonHistory.TabIndex = 25;
            buttonHistory.Text = "History";
            buttonHistory.UseVisualStyleBackColor = true;
            buttonHistory.Click += buttonHistory_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 529);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TableLayoutPanel tableLayoutPanel1;
        private Button buttonEqual;
        private Button buttonDecimal;
        private Button buttonZero;
        private Button buttonAdd;
        private Button buttonThree;
        private Button buttonTwo;
        private Button buttonOne;
        private Button buttonSubtract;
        private Button buttonSix;
        private Button buttonFive;
        private Button buttonFour;
        private Button buttonMultiply;
        private Button buttonNine;
        private Button buttonEight;
        private Button buttonSeven;
        private Button buttonDivide;
        private Button buttonBackSpace;
        private Button buttonC;
        private Button buttonCE;
        private Button buttonPercent;
        private PictureBox pictureBox1;
        private Button buttonHistory;
    }
}
