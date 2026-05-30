namespace ProjectMyDanyGans
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            UCLogin login = new UCLogin();
            login.Size = new Size(1366, 768);
            login.Location = new Point(0, 0);

            this.Controls.Clear();
            this.Controls.Add(login);
        }

        public void LoadPage(UserControl page)
        {
            this.Controls.Clear();

            page.Size = new Size(1366, 768);
            page.Location = new Point(0, 0);

            this.Controls.Add(page);
        }
    }
}