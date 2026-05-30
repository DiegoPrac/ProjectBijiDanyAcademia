namespace ProjectMyDanyGans.UserControls
{
    partial class UCDashboardCustomer
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelDashboardCanvas = new Panel();
            SuspendLayout();
            // 
            // panelDashboardCanvas
            // 
            panelDashboardCanvas.BackgroundImageLayout = ImageLayout.Stretch;
            panelDashboardCanvas.Location = new Point(0, 0);
            panelDashboardCanvas.Name = "panelDashboardCanvas";
            panelDashboardCanvas.Size = new Size(1366, 768);
            panelDashboardCanvas.TabIndex = 0;
            // 
            // UCDashboardCustomer
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            Controls.Add(panelDashboardCanvas);
            Name = "UCDashboardCustomer";
            Size = new Size(1366, 768);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelDashboardCanvas;
    }
}
