using System;
using System.Drawing;
using System.Windows.Forms;

namespace Task_5
{
    public partial class Form1 : Form
    {
        public delegate void ActionDelegate();
        ActionDelegate actions;

        public Form1()
        {
            InitializeComponent();

            actions += TransparencyAction;
            actions += BackColorAction;
            actions += HelloAction;

            btnSetOfActions.Click += RunActions;
        }

        private void RunActions(object sender, EventArgs e)
        {
            actions?.Invoke();
        }

        void ToggleOpacity()
        {
            if (this.Opacity == 1)
                this.Opacity = 0.5;
            else
                this.Opacity = 1;
        }

        void ToggleBackColor()
        {
            if (this.BackColor == Color.Gray)
                this.BackColor = Color.Yellow;
            else
                this.BackColor = Color.Gray;
        }

        void ShowHello()
        {
            MessageBox.Show("Hello World!");
        }

        void TransparencyAction()
        {
            if (chkTransparency.Checked)
                ToggleOpacity();
        }

        void BackColorAction()
        {
            if (chkBackColor.Checked)
                ToggleBackColor();
        }

        void HelloAction()
        {
            if (chkHello.Checked)
                ShowHello();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ToggleOpacity();
        }

        private void btnBackColor_Click(object sender, EventArgs e)
        {
            ToggleBackColor();
        }

        private void btnHello_Click(object sender, EventArgs e)
        {
            ShowHello();
        }

        private void btnSetOfActions_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Я супермегакнопка,\nі цього мене не позбавиш!");
        }

        private void chkTransparency_CheckedChanged(object sender, EventArgs e) { }
        private void chkBackColor_CheckedChanged(object sender, EventArgs e) { }
        private void chkHello_CheckedChanged(object sender, EventArgs e) { }
    }
}