using ProjectMyDanyGans.UserControls;
using System;
using System.Windows.Forms;

namespace ProjectMyDanyGans
{
    public partial class UCLogin : UserControl
    {
        public UCLogin()
        {
            InitializeComponent();
        }

        private void panelLoginCanvas_Paint(object sender, PaintEventArgs e)
        {

        }

        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormMain? main = this.FindForm() as FormMain;
            main?.LoadPage(new UCRegister());
        }
    }
}