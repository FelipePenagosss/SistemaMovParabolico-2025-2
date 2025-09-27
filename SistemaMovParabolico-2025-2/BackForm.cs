using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaMovParabolico_2025_2
{
	public partial class BackForm : Form
	{

		public Point TejoLocation
		{
			get { return TejoPictureBox.Location; }
			set { TejoPictureBox.Location = value; }
		}
		public Size TejoSize
		{
			get { return TejoPictureBox.Size; }
			set { TejoPictureBox.Size = value; }
		}

		public Point TowerLocation
		{
			get { return TowerPictureBox.Location; }
			set { TowerPictureBox.Location = value; }
		}
		public Size TowerSize
		{
			get { return TowerPictureBox.Size; }
			set { TowerPictureBox.Size = value; }
		}
		public Point GroundLocation
		{
			get { return GroundPictureBox.Location; }
			set { GroundPictureBox.Location = value; }
		}
		public Size GroundSize
		{
			get { return GroundPictureBox.Size; }
			set { GroundPictureBox.Size = value; }
		}
		public Point WallLocation
		{
			get { return WallPictureBox.Location; }
			set { WallPictureBox.Location = value; }
		}
		public Size WallSize
		{
			get { return WallPictureBox.Size; }
			set { WallPictureBox.Size = value; }
		}
		public BackForm()
		{
			InitializeComponent();
			this.ShowInTaskbar = false;
		}

		private void BackForm_Load(object sender, EventArgs e)
		{

		}

		private void BackForm_MouseDown(object sender, MouseEventArgs e)
		{
			var processForm = Application.OpenForms["ProcessForm"];
			processForm?.BringToFront();

		}
	}
}
