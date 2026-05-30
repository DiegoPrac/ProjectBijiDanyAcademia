using System;
using System.Windows.Forms;

namespace ProjectMyDanyGans.UserControls
{
    public partial class UCRegister : UserControl
    {
        public UCRegister()
        {
            InitializeComponent();
        }

        private void linkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormMain? main = this.FindForm() as FormMain;
            main?.LoadPage(new UCLogin());
        }
    }
}