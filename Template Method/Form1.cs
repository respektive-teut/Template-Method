using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Template_Method
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBoxType.Items.Add("Цегляний");
            comboBoxType.Items.Add("Дерев'яний");
            comboBoxType.SelectedIndex = 0;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonBuild_Click(object sender, EventArgs e)
        {
            listBoxLog.Items.Clear();

            HouseBuilder builder;

            if (comboBoxType.SelectedItem.ToString() == "Цегляний")
                builder = new BrickHouse();
            else
                builder = new WoodHouse();

            builder.Log = (msg) =>
            {
                listBoxLog.Items.Add(msg);
            };

            builder.BuildHouse();
        }
    }
}
