using System.Drawing;
using System.Windows.Forms;

namespace BackupTool
{
 
    public class ZoomForm : Form
    {
        private PictureBox pictureBox;

        public ZoomForm(Image imageToZoom)
        {
            InitializeComponent();

            if (imageToZoom != null)
            {
               
                pictureBox.Image = imageToZoom;

              
                this.Text = $"Aperçu ({imageToZoom.Width}x{imageToZoom.Height})";
            }
        }

        private void InitializeComponent()
        {
            this.pictureBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.SuspendLayout();

          
            this.pictureBox.Dock = DockStyle.Fill;
            this.pictureBox.Location = new Point(0, 0);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new Size(1024, 768);
            this.pictureBox.SizeMode = PictureBoxSizeMode.Zoom; 
            this.pictureBox.TabStop = false;

            this.ClientSize = new Size(1024, 768);
            this.Controls.Add(this.pictureBox);
            this.Name = "ZoomForm";
            this.Text = "Aperçu zoomé";
            this.StartPosition = FormStartPosition.CenterParent; 
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(this.ZoomForm_KeyDown);

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.ResumeLayout(false);
        }

        private void ZoomForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
    }
}