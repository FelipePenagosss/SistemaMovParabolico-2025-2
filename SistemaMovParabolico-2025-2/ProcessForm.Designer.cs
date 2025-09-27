namespace SistemaMovParabolico_2025_2
{
    partial class ProcessForm
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.TejoPictureBox = new System.Windows.Forms.PictureBox();
            this.GroundPictureBox = new System.Windows.Forms.PictureBox();
            this.WallPictureBox = new System.Windows.Forms.PictureBox();
            this.TowerPictureBox = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.TejoPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GroundPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.WallPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TowerPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // TejoPictureBox
            // 
            this.TejoPictureBox.BackColor = System.Drawing.Color.Red;
            this.TejoPictureBox.Location = new System.Drawing.Point(100, 100);
            this.TejoPictureBox.Name = "TejoPictureBox";
            this.TejoPictureBox.Size = new System.Drawing.Size(20, 20);
            this.TejoPictureBox.TabIndex = 0;
            this.TejoPictureBox.TabStop = false;
            this.TejoPictureBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TejoPictureBox_MouseDown);
            this.TejoPictureBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TejoPictureBox_MouseMove);
            this.TejoPictureBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.TejoPictureBox_MouseUp);
            // 
            // GroundPictureBox
            // 
            this.GroundPictureBox.BackColor = System.Drawing.Color.Brown;
            this.GroundPictureBox.Location = new System.Drawing.Point(0, 500);
            this.GroundPictureBox.Name = "GroundPictureBox";
            this.GroundPictureBox.Size = new System.Drawing.Size(1200, 100);
            this.GroundPictureBox.TabIndex = 1;
            this.GroundPictureBox.TabStop = false;
            // 
            // WallPictureBox
            // 
            this.WallPictureBox.BackColor = System.Drawing.Color.Gray;
            this.WallPictureBox.Location = new System.Drawing.Point(0, 0);
            this.WallPictureBox.Name = "WallPictureBox";
            this.WallPictureBox.Size = new System.Drawing.Size(20, 600);
            this.WallPictureBox.TabIndex = 2;
            this.WallPictureBox.TabStop = false;
            // 
            // TowerPictureBox
            // 
            this.TowerPictureBox.BackColor = System.Drawing.Color.DarkGray;
            this.TowerPictureBox.Location = new System.Drawing.Point(50, 400);
            this.TowerPictureBox.Name = "TowerPictureBox";
            this.TowerPictureBox.Size = new System.Drawing.Size(100, 100);
            this.TowerPictureBox.TabIndex = 3;
            this.TowerPictureBox.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Interval = 10;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // ProcessForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1160, 600);
            this.Controls.Add(this.TowerPictureBox);
            this.Controls.Add(this.WallPictureBox);
            this.Controls.Add(this.GroundPictureBox);
            this.Controls.Add(this.TejoPictureBox);
            this.Name = "ProcessForm";
            this.Text = "Simulación Movimiento Parabólico";
            this.Load += new System.EventHandler(this.ProcessForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.TejoPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GroundPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.WallPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TowerPictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox TejoPictureBox;
        private System.Windows.Forms.PictureBox GroundPictureBox;
        private System.Windows.Forms.PictureBox WallPictureBox;
        private System.Windows.Forms.PictureBox TowerPictureBox;
        private System.Windows.Forms.Timer timer1;
    }
}