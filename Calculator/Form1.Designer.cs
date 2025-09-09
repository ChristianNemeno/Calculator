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
            button21 = new Button();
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
            button7 = new Button();
            button6 = new Button();
            button5 = new Button();
            buttonBackSpace = new Button();
            buttonC = new Button();
            buttonCE = new Button();
            buttonPercent = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Dock = DockStyle.Top;
            textBox1.Location = new Point(0, 0);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(800, 50);
            textBox1.TabIndex = 0;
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
            tableLayoutPanel1.Controls.Add(button21, 0, 5);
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
            tableLayoutPanel1.Controls.Add(button7, 2, 1);
            tableLayoutPanel1.Controls.Add(button6, 1, 1);
            tableLayoutPanel1.Controls.Add(button5, 0, 1);
            tableLayoutPanel1.Controls.Add(buttonBackSpace, 3, 0);
            tableLayoutPanel1.Controls.Add(buttonC, 2, 0);
            tableLayoutPanel1.Controls.Add(buttonCE, 1, 0);
            tableLayoutPanel1.Controls.Add(buttonPercent, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 50);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.Size = new Size(800, 479);
            tableLayoutPanel1.TabIndex = 1;
            tableLayoutPanel1.Click += NumberButton_Clicked;
            // 
            // buttonEqual
            // 
            buttonEqual.Dock = DockStyle.Fill;
            buttonEqual.Location = new Point(603, 398);
            buttonEqual.Name = "buttonEqual";
            buttonEqual.Size = new Size(194, 78);
            buttonEqual.TabIndex = 23;
            buttonEqual.Text = "=";
            buttonEqual.UseVisualStyleBackColor = true;
            // 
            // buttonDecimal
            // 
            buttonDecimal.Dock = DockStyle.Fill;
            buttonDecimal.Location = new Point(403, 398);
            buttonDecimal.Name = "buttonDecimal";
            buttonDecimal.Size = new Size(194, 78);
            buttonDecimal.TabIndex = 22;
            buttonDecimal.Text = ".";
            buttonDecimal.UseVisualStyleBackColor = true;
            buttonDecimal.Click += NumberButton_Clicked;
            // 
            // buttonZero
            // 
            buttonZero.Dock = DockStyle.Fill;
            buttonZero.Location = new Point(203, 398);
            buttonZero.Name = "buttonZero";
            buttonZero.Size = new Size(194, 78);
            buttonZero.TabIndex = 21;
            buttonZero.Text = "0";
            buttonZero.UseVisualStyleBackColor = true;
            buttonZero.Click += NumberButton_Clicked;
            // 
            // button21
            // 
            button21.Dock = DockStyle.Fill;
            button21.Location = new Point(3, 398);
            button21.Name = "button21";
            button21.Size = new Size(194, 78);
            button21.TabIndex = 20;
            button21.Text = "Placeholder";
            button21.UseVisualStyleBackColor = true;
            // 
            // buttonAdd
            // 
            buttonAdd.Dock = DockStyle.Fill;
            buttonAdd.Location = new Point(603, 319);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(194, 73);
            buttonAdd.TabIndex = 19;
            buttonAdd.Text = "+";
            buttonAdd.UseVisualStyleBackColor = true;
            // 
            // buttonThree
            // 
            buttonThree.Dock = DockStyle.Fill;
            buttonThree.Location = new Point(403, 319);
            buttonThree.Name = "buttonThree";
            buttonThree.Size = new Size(194, 73);
            buttonThree.TabIndex = 18;
            buttonThree.Text = "3";
            buttonThree.UseVisualStyleBackColor = true;
            buttonThree.Click += NumberButton_Clicked;
            // 
            // buttonTwo
            // 
            buttonTwo.Dock = DockStyle.Fill;
            buttonTwo.Location = new Point(203, 319);
            buttonTwo.Name = "buttonTwo";
            buttonTwo.Size = new Size(194, 73);
            buttonTwo.TabIndex = 17;
            buttonTwo.Text = "2";
            buttonTwo.UseVisualStyleBackColor = true;
            buttonTwo.Click += NumberButton_Clicked;
            // 
            // buttonOne
            // 
            buttonOne.Dock = DockStyle.Fill;
            buttonOne.Location = new Point(3, 319);
            buttonOne.Name = "buttonOne";
            buttonOne.Size = new Size(194, 73);
            buttonOne.TabIndex = 16;
            buttonOne.Text = "1";
            buttonOne.UseVisualStyleBackColor = true;
            buttonOne.Click += NumberButton_Clicked;
            // 
            // buttonSubtract
            // 
            buttonSubtract.Dock = DockStyle.Fill;
            buttonSubtract.Location = new Point(603, 240);
            buttonSubtract.Name = "buttonSubtract";
            buttonSubtract.Size = new Size(194, 73);
            buttonSubtract.TabIndex = 15;
            buttonSubtract.Text = "-";
            buttonSubtract.UseVisualStyleBackColor = true;
            // 
            // buttonSix
            // 
            buttonSix.Dock = DockStyle.Fill;
            buttonSix.Location = new Point(403, 240);
            buttonSix.Name = "buttonSix";
            buttonSix.Size = new Size(194, 73);
            buttonSix.TabIndex = 14;
            buttonSix.Text = "6";
            buttonSix.UseVisualStyleBackColor = true;
            buttonSix.Click += NumberButton_Clicked;
            // 
            // buttonFive
            // 
            buttonFive.Dock = DockStyle.Fill;
            buttonFive.Location = new Point(203, 240);
            buttonFive.Name = "buttonFive";
            buttonFive.Size = new Size(194, 73);
            buttonFive.TabIndex = 13;
            buttonFive.Text = "5";
            buttonFive.UseVisualStyleBackColor = true;
            buttonFive.Click += NumberButton_Clicked;
            // 
            // buttonFour
            // 
            buttonFour.Dock = DockStyle.Fill;
            buttonFour.Location = new Point(3, 240);
            buttonFour.Name = "buttonFour";
            buttonFour.Size = new Size(194, 73);
            buttonFour.TabIndex = 12;
            buttonFour.Text = "4";
            buttonFour.UseVisualStyleBackColor = true;
            buttonFour.Click += NumberButton_Clicked;
            // 
            // buttonMultiply
            // 
            buttonMultiply.Dock = DockStyle.Fill;
            buttonMultiply.Location = new Point(603, 161);
            buttonMultiply.Name = "buttonMultiply";
            buttonMultiply.Size = new Size(194, 73);
            buttonMultiply.TabIndex = 11;
            buttonMultiply.Text = "*";
            buttonMultiply.UseVisualStyleBackColor = true;
            // 
            // buttonNine
            // 
            buttonNine.Dock = DockStyle.Fill;
            buttonNine.Location = new Point(403, 161);
            buttonNine.Name = "buttonNine";
            buttonNine.Size = new Size(194, 73);
            buttonNine.TabIndex = 10;
            buttonNine.Text = "9";
            buttonNine.UseVisualStyleBackColor = true;
            buttonNine.Click += NumberButton_Clicked;
            // 
            // buttonEight
            // 
            buttonEight.Dock = DockStyle.Fill;
            buttonEight.Location = new Point(203, 161);
            buttonEight.Name = "buttonEight";
            buttonEight.Size = new Size(194, 73);
            buttonEight.TabIndex = 9;
            buttonEight.Text = "8";
            buttonEight.UseVisualStyleBackColor = true;
            buttonEight.Click += NumberButton_Clicked;
            // 
            // buttonSeven
            // 
            buttonSeven.Dock = DockStyle.Fill;
            buttonSeven.Location = new Point(3, 161);
            buttonSeven.Name = "buttonSeven";
            buttonSeven.Size = new Size(194, 73);
            buttonSeven.TabIndex = 8;
            buttonSeven.Text = "7";
            buttonSeven.UseVisualStyleBackColor = true;
            buttonSeven.Click += NumberButton_Clicked;
            // 
            // buttonDivide
            // 
            buttonDivide.Dock = DockStyle.Fill;
            buttonDivide.Location = new Point(603, 82);
            buttonDivide.Name = "buttonDivide";
            buttonDivide.Size = new Size(194, 73);
            buttonDivide.TabIndex = 7;
            buttonDivide.Text = "/";
            buttonDivide.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            button7.Dock = DockStyle.Fill;
            button7.Location = new Point(403, 82);
            button7.Name = "button7";
            button7.Size = new Size(194, 73);
            button7.TabIndex = 6;
            button7.Text = "Placeholder";
            button7.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Dock = DockStyle.Fill;
            button6.Location = new Point(203, 82);
            button6.Name = "button6";
            button6.Size = new Size(194, 73);
            button6.TabIndex = 5;
            button6.Text = "Placeholder";
            button6.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Dock = DockStyle.Fill;
            button5.Location = new Point(3, 82);
            button5.Name = "button5";
            button5.Size = new Size(194, 73);
            button5.TabIndex = 4;
            button5.Text = "Placeholder";
            button5.UseVisualStyleBackColor = true;
            // 
            // buttonBackSpace
            // 
            buttonBackSpace.Dock = DockStyle.Fill;
            buttonBackSpace.Location = new Point(603, 3);
            buttonBackSpace.Name = "buttonBackSpace";
            buttonBackSpace.Size = new Size(194, 73);
            buttonBackSpace.TabIndex = 3;
            buttonBackSpace.Text = "<- backspace";
            buttonBackSpace.UseVisualStyleBackColor = true;
            // 
            // buttonC
            // 
            buttonC.Dock = DockStyle.Fill;
            buttonC.Location = new Point(403, 3);
            buttonC.Name = "buttonC";
            buttonC.Size = new Size(194, 73);
            buttonC.TabIndex = 2;
            buttonC.Text = "C";
            buttonC.UseVisualStyleBackColor = true;
            // 
            // buttonCE
            // 
            buttonCE.Dock = DockStyle.Fill;
            buttonCE.Location = new Point(203, 3);
            buttonCE.Name = "buttonCE";
            buttonCE.Size = new Size(194, 73);
            buttonCE.TabIndex = 1;
            buttonCE.Text = "CE";
            buttonCE.UseVisualStyleBackColor = true;
            // 
            // buttonPercent
            // 
            buttonPercent.Dock = DockStyle.Fill;
            buttonPercent.Location = new Point(3, 3);
            buttonPercent.Name = "buttonPercent";
            buttonPercent.Size = new Size(194, 73);
            buttonPercent.TabIndex = 0;
            buttonPercent.Text = "%";
            buttonPercent.UseVisualStyleBackColor = true;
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
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TableLayoutPanel tableLayoutPanel1;
        private Button buttonEqual;
        private Button buttonDecimal;
        private Button buttonZero;
        private Button button21;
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
        private Button button7;
        private Button button6;
        private Button button5;
        private Button buttonBackSpace;
        private Button buttonC;
        private Button buttonCE;
        private Button buttonPercent;
    }
}
