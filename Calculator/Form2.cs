using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form2 : Form
    {
        public Form2(List<string> history)
        {
            InitializeComponent();

            foreach (string entry in history)
            {
                listBox1.Items.Insert(0, entry);
            }
        }
    }
}
