using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SistemaMovParabolico_2025_2
{
    public partial class ProcessForm : Form
    {
        private BackForm backForm;

        // Campos para mouse handling
        int startMouseX, startMouseY;
        int deltaX, deltaY;
        int initialTejoX, initialTejoY;

        // Variables físicas
        double gravity = 9.8; // m/s²
        double t = 0;
        double dt = 0.01; // paso de tiempo

        // Variables de trayectoria
        double trajectoryX0, trajectoryY0;
        double velocityX0, velocityY0; // velocidad inicial
        double velocityX, velocityY; // velocidad actual
        double positionX, positionY; // posición actual
        double pixelToMeter = 3.0; // conversión pixel/metro (más sensible)
        double velocityMultiplier = 1.5; // multiplicador de velocidad

        // Variables para rebotes
        int bounceCount = 0;
        const int maxBounces = 3;
        double coefficientRestitution = 0.8; // coeficiente de restitución

        // Variables para colisión
        Point targetPosition;
        bool targetGenerated = false;
        bool simulationActive = false;

        // Listas para almacenar datos para gráficas
        List<double> timeData = new List<double>();
        List<double> posXData = new List<double>();
        List<double> posYData = new List<double>();
        List<double> velXData = new List<double>();
        List<double> velYData = new List<double>();
        List<double> velMagData = new List<double>();
        List<double> angleData = new List<double>();

        // Controles UI
        private TextBox txtVelX, txtVelY, txtAngle, txtVelMag;
        private TextBox txtMaxHeight, txtMaxRange, txtFlightTime;
        private TextBox txtVelAtMaxHeight, txtFinalVel;
        private Button btnReset, btnGenerateTarget, btnCalculateTrajectory, btnShowGraphs;
        private Label lblTarget, lblResults;
        private PictureBox targetPictureBox;

        public ProcessForm()
        {
            InitializeComponent();
            InitializeCustomControls();
        }

        private void InitializeCustomControls()
        {
            // Panel para controles con tema basketball
            Panel controlPanel = new Panel();
            controlPanel.Size = new Size(320, this.Height - 20);
            controlPanel.Location = new Point(10, 10);
            controlPanel.BackColor = Color.FromArgb(240, 240, 240);
            controlPanel.BorderStyle = BorderStyle.FixedSingle;
            controlPanel.AutoScroll = true;
            this.Controls.Add(controlPanel);

            // Título del panel
            Label titleLabel = new Label();
            titleLabel.Text = "🏀 BASKETBALL SIMULATOR";
            titleLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(255, 140, 0); // Naranja basketball
            titleLabel.Location = new Point(10, 10);
            titleLabel.Size = new Size(280, 30);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            controlPanel.Controls.Add(titleLabel);

            int yPos = 50;

            // Velocidad inicial - Sección mejorada
            GroupBox velocityGroup = new GroupBox();
            velocityGroup.Text = "🏀 Velocidad de Lanzamiento";
            velocityGroup.Font = new Font("Arial", 10, FontStyle.Bold);
            velocityGroup.Location = new Point(10, yPos);
            velocityGroup.Size = new Size(290, 120);
            velocityGroup.ForeColor = Color.DarkBlue;
            controlPanel.Controls.Add(velocityGroup);

            // Componentes X e Y
            Label lblVx = new Label();
            lblVx.Text = "Vx:";
            lblVx.Location = new Point(10, 25);
            lblVx.Size = new Size(25, 20);
            velocityGroup.Controls.Add(lblVx);

            txtVelX = new TextBox();
            txtVelX.Location = new Point(35, 23);
            txtVelX.Size = new Size(60, 20);
            txtVelX.ReadOnly = true;
            txtVelX.BackColor = Color.LightCyan;
            velocityGroup.Controls.Add(txtVelX);

            Label lblVxUnit = new Label();
            lblVxUnit.Text = "m/s";
            lblVxUnit.Location = new Point(100, 25);
            lblVxUnit.Size = new Size(30, 20);
            velocityGroup.Controls.Add(lblVxUnit);

            Label lblVy = new Label();
            lblVy.Text = "Vy:";
            lblVy.Location = new Point(140, 25);
            lblVy.Size = new Size(25, 20);
            velocityGroup.Controls.Add(lblVy);

            txtVelY = new TextBox();
            txtVelY.Location = new Point(165, 23);
            txtVelY.Size = new Size(60, 20);
            txtVelY.ReadOnly = true;
            txtVelY.BackColor = Color.LightCyan;
            velocityGroup.Controls.Add(txtVelY);

            Label lblVyUnit = new Label();
            lblVyUnit.Text = "m/s";
            lblVyUnit.Location = new Point(230, 25);
            lblVyUnit.Size = new Size(30, 20);
            velocityGroup.Controls.Add(lblVyUnit);

            // Magnitud y ángulo
            Label lblVmag = new Label();
            lblVmag.Text = "Velocidad:";
            lblVmag.Location = new Point(10, 55);
            lblVmag.Size = new Size(60, 20);
            velocityGroup.Controls.Add(lblVmag);

            txtVelMag = new TextBox();
            txtVelMag.Location = new Point(70, 53);
            txtVelMag.Size = new Size(60, 20);
            txtVelMag.ReadOnly = true;
            txtVelMag.BackColor = Color.LightYellow;
            velocityGroup.Controls.Add(txtVelMag);

            Label lblVmagUnit = new Label();
            lblVmagUnit.Text = "m/s";
            lblVmagUnit.Location = new Point(135, 55);
            lblVmagUnit.Size = new Size(30, 20);
            velocityGroup.Controls.Add(lblVmagUnit);

            Label lblAngle = new Label();
            lblAngle.Text = "Ángulo:";
            lblAngle.Location = new Point(10, 85);
            lblAngle.Size = new Size(50, 20);
            velocityGroup.Controls.Add(lblAngle);

            txtAngle = new TextBox();
            txtAngle.Location = new Point(60, 83);
            txtAngle.Size = new Size(60, 20);
            txtAngle.ReadOnly = true;
            txtAngle.BackColor = Color.LightYellow;
            velocityGroup.Controls.Add(txtAngle);

            Label lblAngleUnit = new Label();
            lblAngleUnit.Text = "°";
            lblAngleUnit.Location = new Point(125, 85);
            lblAngleUnit.Size = new Size(15, 20);
            velocityGroup.Controls.Add(lblAngleUnit);

            yPos += 130;

            // Resultados de trayectoria - Mejorado
            GroupBox trajectoryGroup = new GroupBox();
            trajectoryGroup.Text = "📊 Estadísticas del Tiro";
            trajectoryGroup.Font = new Font("Arial", 10, FontStyle.Bold);
            trajectoryGroup.Location = new Point(10, yPos);
            trajectoryGroup.Size = new Size(290, 160);
            trajectoryGroup.ForeColor = Color.DarkGreen;
            controlPanel.Controls.Add(trajectoryGroup);

            int groupY = 25;

            // Altura máxima
            Label lblMaxHLabel = new Label();
            lblMaxHLabel.Text = "🏀 Altura Máxima:";
            lblMaxHLabel.Location = new Point(10, groupY);
            lblMaxHLabel.Size = new Size(120, 20);
            trajectoryGroup.Controls.Add(lblMaxHLabel);

            txtMaxHeight = new TextBox();
            txtMaxHeight.Location = new Point(130, groupY);
            txtMaxHeight.Size = new Size(60, 20);
            txtMaxHeight.ReadOnly = true;
            txtMaxHeight.BackColor = Color.LightGreen;
            trajectoryGroup.Controls.Add(txtMaxHeight);

            Label lblMaxHUnit = new Label();
            lblMaxHUnit.Text = "m";
            lblMaxHUnit.Location = new Point(195, groupY);
            lblMaxHUnit.Size = new Size(20, 20);
            trajectoryGroup.Controls.Add(lblMaxHUnit);
            groupY += 25;

            // Alcance
            Label lblMaxRLabel = new Label();
            lblMaxRLabel.Text = "📏 Distancia:";
            lblMaxRLabel.Location = new Point(10, groupY);
            lblMaxRLabel.Size = new Size(120, 20);
            trajectoryGroup.Controls.Add(lblMaxRLabel);

            txtMaxRange = new TextBox();
            txtMaxRange.Location = new Point(130, groupY);
            txtMaxRange.Size = new Size(60, 20);
            txtMaxRange.ReadOnly = true;
            txtMaxRange.BackColor = Color.LightGreen;
            trajectoryGroup.Controls.Add(txtMaxRange);

            Label lblMaxRUnit = new Label();
            lblMaxRUnit.Text = "m";
            lblMaxRUnit.Location = new Point(195, groupY);
            lblMaxRUnit.Size = new Size(20, 20);
            trajectoryGroup.Controls.Add(lblMaxRUnit);
            groupY += 25;

            // Tiempo de vuelo
            Label lblTimeLabel = new Label();
            lblTimeLabel.Text = "⏱️ Tiempo Vuelo:";
            lblTimeLabel.Location = new Point(10, groupY);
            lblTimeLabel.Size = new Size(120, 20);
            trajectoryGroup.Controls.Add(lblTimeLabel);

            txtFlightTime = new TextBox();
            txtFlightTime.Location = new Point(130, groupY);
            txtFlightTime.Size = new Size(60, 20);
            txtFlightTime.ReadOnly = true;
            txtFlightTime.BackColor = Color.LightGreen;
            trajectoryGroup.Controls.Add(txtFlightTime);

            Label lblTimeUnit = new Label();
            lblTimeUnit.Text = "s";
            lblTimeUnit.Location = new Point(195, groupY);
            lblTimeUnit.Size = new Size(20, 20);
            trajectoryGroup.Controls.Add(lblTimeUnit);
            groupY += 25;

            // Velocidad en altura máxima
            Label lblVelMaxLabel = new Label();
            lblVelMaxLabel.Text = "📈 V en Alt.Máx:";
            lblVelMaxLabel.Location = new Point(10, groupY);
            lblVelMaxLabel.Size = new Size(120, 20);
            trajectoryGroup.Controls.Add(lblVelMaxLabel);

            txtVelAtMaxHeight = new TextBox();
            txtVelAtMaxHeight.Location = new Point(130, groupY);
            txtVelAtMaxHeight.Size = new Size(60, 20);
            txtVelAtMaxHeight.ReadOnly = true;
            txtVelAtMaxHeight.BackColor = Color.LightBlue;
            trajectoryGroup.Controls.Add(txtVelAtMaxHeight);

            Label lblVelMaxUnit = new Label();
            lblVelMaxUnit.Text = "m/s";
            lblVelMaxUnit.Location = new Point(195, groupY);
            lblVelMaxUnit.Size = new Size(30, 20);
            trajectoryGroup.Controls.Add(lblVelMaxUnit);
            groupY += 25;

            // Velocidad final
            Label lblFinalVLabel = new Label();
            lblFinalVLabel.Text = "🎯 V Final:";
            lblFinalVLabel.Location = new Point(10, groupY);
            lblFinalVLabel.Size = new Size(120, 20);
            trajectoryGroup.Controls.Add(lblFinalVLabel);

            txtFinalVel = new TextBox();
            txtFinalVel.Location = new Point(130, groupY);
            txtFinalVel.Size = new Size(60, 20);
            txtFinalVel.ReadOnly = true;
            txtFinalVel.BackColor = Color.LightBlue;
            trajectoryGroup.Controls.Add(txtFinalVel);

            Label lblFinalVUnit = new Label();
            lblFinalVUnit.Text = "m/s";
            lblFinalVUnit.Location = new Point(195, groupY);
            lblFinalVUnit.Size = new Size(30, 20);
            trajectoryGroup.Controls.Add(lblFinalVUnit);

            yPos += 170;

            // Botones de control - Estilo basketball
            GroupBox controlGroup = new GroupBox();
            controlGroup.Text = "🎮 Controles";
            controlGroup.Font = new Font("Arial", 10, FontStyle.Bold);
            controlGroup.Location = new Point(10, yPos);
            controlGroup.Size = new Size(290, 80);
            controlGroup.ForeColor = Color.DarkRed;
            controlPanel.Controls.Add(controlGroup);

            btnReset = new Button();
            btnReset.Text = "🔄 Reset";
            btnReset.Location = new Point(10, 25);
            btnReset.Size = new Size(80, 35);
            btnReset.BackColor = Color.LightCoral;
            btnReset.Font = new Font("Arial", 9, FontStyle.Bold);
            btnReset.Click += BtnReset_Click;
            controlGroup.Controls.Add(btnReset);

            btnShowGraphs = new Button();
            btnShowGraphs.Text = "📊 Gráficas";
            btnShowGraphs.Location = new Point(100, 25);
            btnShowGraphs.Size = new Size(80, 35);
            btnShowGraphs.BackColor = Color.LightBlue;
            btnShowGraphs.Font = new Font("Arial", 9, FontStyle.Bold);
            btnShowGraphs.Click += BtnShowGraphs_Click;
            controlGroup.Controls.Add(btnShowGraphs);

            yPos += 90;

            // Sistema de colisión - Tema basketball
            GroupBox basketGroup = new GroupBox();
            basketGroup.Text = "🏀 Sistema de Tiros";
            basketGroup.Font = new Font("Arial", 10, FontStyle.Bold);
            basketGroup.Location = new Point(10, yPos);
            basketGroup.Size = new Size(290, 160);
            basketGroup.ForeColor = Color.DarkOrange;
            controlPanel.Controls.Add(basketGroup);

            btnGenerateTarget = new Button();
            btnGenerateTarget.Text = "🏀 Generar Aro";
            btnGenerateTarget.Location = new Point(10, 25);
            btnGenerateTarget.Size = new Size(120, 35);
            btnGenerateTarget.BackColor = Color.Orange;
            btnGenerateTarget.Font = new Font("Arial", 9, FontStyle.Bold);
            btnGenerateTarget.Click += BtnGenerateTarget_Click;
            basketGroup.Controls.Add(btnGenerateTarget);

            btnCalculateTrajectory = new Button();
            btnCalculateTrajectory.Text = "🎯 Tiro Perfecto";
            btnCalculateTrajectory.Location = new Point(140, 25);
            btnCalculateTrajectory.Size = new Size(120, 35);
            btnCalculateTrajectory.BackColor = Color.Gold;
            btnCalculateTrajectory.Font = new Font("Arial", 9, FontStyle.Bold);
            btnCalculateTrajectory.Click += BtnCalculateTrajectory_Click;
            basketGroup.Controls.Add(btnCalculateTrajectory);

            lblTarget = new Label();
            lblTarget.Text = "🏀 Aro: No generado";
            lblTarget.Location = new Point(10, 70);
            lblTarget.Size = new Size(270, 25);
            lblTarget.Font = new Font("Arial", 9);
            lblTarget.BackColor = Color.LightYellow;
            lblTarget.BorderStyle = BorderStyle.FixedSingle;
            lblTarget.TextAlign = ContentAlignment.MiddleLeft;
            basketGroup.Controls.Add(lblTarget);

            lblResults = new Label();
            lblResults.Text = "🏀 Rebotes: 0/3";
            lblResults.Location = new Point(10, 100);
            lblResults.Size = new Size(270, 25);
            lblResults.Font = new Font("Arial", 9, FontStyle.Bold);
            lblResults.BackColor = Color.LightCyan;
            lblResults.BorderStyle = BorderStyle.FixedSingle;
            lblResults.TextAlign = ContentAlignment.MiddleLeft;
            basketGroup.Controls.Add(lblResults);

            // Instrucciones
            Label instructionLabel = new Label();
            instructionLabel.Text = "💡 Arrastra el balón para apuntar y lanzar";
            instructionLabel.Location = new Point(10, 130);
            instructionLabel.Size = new Size(270, 20);
            instructionLabel.Font = new Font("Arial", 8, FontStyle.Italic);
            instructionLabel.ForeColor = Color.Gray;
            basketGroup.Controls.Add(instructionLabel);

            // PictureBox para el aro de basketball
            targetPictureBox = new PictureBox();
            targetPictureBox.Size = new Size(40, 30); // Más grande para el aro
            targetPictureBox.BackColor = Color.Transparent;
            targetPictureBox.Visible = false;
            targetPictureBox.Paint += DrawBasketballHoop;
            this.Controls.Add(targetPictureBox);
        }

        private void ProcessForm_Load(object sender, EventArgs e)
        {
            backForm = new BackForm()
            {
                StartPosition = FormStartPosition.Manual,
                Size = this.Size,
                Location = this.Location,
                ShowInTaskbar = false
            };
            backForm.Show();
            this.BringToFront();

            // Ubicar PictureBox - modificar el Tejo para que sea un balón de basketball
            TejoPictureBox.Location = backForm.TejoLocation;
            TejoPictureBox.Size = new Size(25, 25); // Más grande para el balón
            TejoPictureBox.BackColor = Color.Transparent;
            TejoPictureBox.Paint += DrawBasketball;

            GroundPictureBox.Location = backForm.GroundLocation;
            GroundPictureBox.Size = backForm.GroundSize;
            GroundPictureBox.BackColor = Color.FromArgb(139, 69, 19); // Color cancha

            WallPictureBox.Location = backForm.WallLocation;
            WallPictureBox.Size = backForm.WallSize;
            TowerPictureBox.Location = backForm.TowerLocation;
            TowerPictureBox.Size = backForm.TowerSize;

            initialTejoX = TejoPictureBox.Location.X;
            initialTejoY = TejoPictureBox.Location.Y;

            // Cambiar color de fondo para simular una cancha
            this.BackColor = Color.FromArgb(34, 139, 34); // Verde cancha
        }

        // Función para dibujar el balón de basketball
        private void DrawBasketball(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Dibujar el balón (círculo naranja)
            using (Brush orangeBrush = new SolidBrush(Color.Orange))
            {
                g.FillEllipse(orangeBrush, 0, 0, 24, 24);
            }

            // Dibujar las líneas del balón
            using (Pen blackPen = new Pen(Color.Black, 2))
            {
                // Línea horizontal
                g.DrawLine(blackPen, 2, 12, 22, 12);
                // Línea vertical
                g.DrawLine(blackPen, 12, 2, 12, 22);
                // Líneas curvas
                g.DrawArc(blackPen, 2, 2, 20, 20, -45, 90);
                g.DrawArc(blackPen, 2, 2, 20, 20, 45, 90);
                g.DrawArc(blackPen, 2, 2, 20, 20, 135, 90);
                g.DrawArc(blackPen, 2, 2, 20, 20, 225, 90);
            }
        }

        private void TejoPictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && !simulationActive)
            {
                startMouseX = e.X;
                startMouseY = e.Y;
            }
        }

        private void TejoPictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && !simulationActive)
            {
                int newY = TejoPictureBox.Location.Y + e.Y - startMouseY;
                int newX = TejoPictureBox.Location.X + e.X - startMouseX;
                TejoPictureBox.Location = new Point(newX, newY);
                deltaX = initialTejoX - TejoPictureBox.Location.X;
                deltaY = TejoPictureBox.Location.Y - initialTejoY;

                // Actualizar preview de velocidad
                UpdateVelocityDisplay(deltaX, deltaY * -1);
            }
        }

        private void TejoPictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && !simulationActive)
            {
                trajectoryX0 = 0;
                trajectoryY0 = 0;
                velocityX0 = deltaX * velocityMultiplier / pixelToMeter;
                velocityY0 = deltaY * -1 * velocityMultiplier / pixelToMeter;

                if (Math.Abs(velocityX0) > 0.1 || Math.Abs(velocityY0) > 0.1)
                {
                    StartSimulation();
                }
                else
                {
                    ResetTejo();
                }
            }
        }

        private void UpdateVelocityDisplay(double vx, double vy)
        {
            double vxMs = vx * velocityMultiplier / pixelToMeter;
            double vyMs = vy * velocityMultiplier / pixelToMeter;
            double magnitude = Math.Sqrt(vxMs * vxMs + vyMs * vyMs);
            double angle = Math.Atan2(vyMs, vxMs) * 180.0 / Math.PI;

            txtVelX.Text = vxMs.ToString("F2");
            txtVelY.Text = vyMs.ToString("F2");
            txtVelMag.Text = magnitude.ToString("F2");
            txtAngle.Text = angle.ToString("F1");
        }

        private void StartSimulation()
        {
            simulationActive = true;
            bounceCount = 0;
            t = 0;

            positionX = trajectoryX0;
            positionY = trajectoryY0;
            velocityX = velocityX0;
            velocityY = velocityY0;

            // Limpiar datos anteriores
            timeData.Clear();
            posXData.Clear();
            posYData.Clear();
            velXData.Clear();
            velYData.Clear();
            velMagData.Clear();
            angleData.Clear();

            // Calcular valores teóricos
            CalculateTrajectoryValues();

            timer1.Interval = (int)(dt * 1000);
            timer1.Enabled = true;

            lblResults.Text = $"🏀 Rebotes: {bounceCount}/{maxBounces}";
        }

        private void CalculateTrajectoryValues()
        {
            if (velocityY0 <= 0 && velocityX0 == 0) return;

            // Tiempo de vuelo (hasta tocar el suelo)
            double flightTime = 2 * velocityY0 / gravity;
            if (velocityY0 <= 0) flightTime = Math.Sqrt(2 * Math.Abs(positionY) / gravity);

            // Altura máxima
            double maxHeight = (velocityY0 * velocityY0) / (2 * gravity);

            // Alcance horizontal
            double maxRange = velocityX0 * flightTime;

            // Velocidad en altura máxima (solo componente X)
            double velAtMaxHeight = Math.Abs(velocityX0);

            // Velocidad final
            double finalVelX = velocityX0;
            double finalVelY = -Math.Sqrt(velocityY0 * velocityY0 + 2 * gravity * Math.Abs(positionY));
            double finalVelMag = Math.Sqrt(finalVelX * finalVelX + finalVelY * finalVelY);

            // Actualizar controles
            txtFlightTime.Text = flightTime.ToString("F2");
            txtMaxHeight.Text = maxHeight.ToString("F2");
            txtMaxRange.Text = Math.Abs(maxRange).ToString("F2");
            txtVelAtMaxHeight.Text = velAtMaxHeight.ToString("F2");
            txtFinalVel.Text = finalVelMag.ToString("F2");
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!simulationActive) return;

            // Actualizar tiempo
            t += dt;

            // Guardar datos para gráficas
            timeData.Add(t);
            posXData.Add(positionX);
            posYData.Add(positionY);
            velXData.Add(velocityX);
            velYData.Add(velocityY);

            double velMagnitude = Math.Sqrt(velocityX * velocityX + velocityY * velocityY);
            double angle = Math.Atan2(velocityY, velocityX) * 180.0 / Math.PI;
            velMagData.Add(velMagnitude);
            angleData.Add(angle);

            // Actualizar posición
            positionX += velocityX * dt;
            positionY += velocityY * dt;

            // Actualizar velocidad (solo Y afectada por gravedad)
            velocityY -= gravity * dt;

            // Convertir a coordenadas de pantalla
            int screenX = initialTejoX + (int)(positionX * pixelToMeter);
            int screenY = initialTejoY - (int)(positionY * pixelToMeter);

            TejoPictureBox.Location = new Point(screenX, screenY);

            // Verificar colisiones con el suelo
            if (screenY >= GroundPictureBox.Location.Y - TejoPictureBox.Height)
            {
                HandleGroundCollision();
            }

            // Verificar colisiones con paredes
            if (screenX <= 0 || screenX >= this.Width - TejoPictureBox.Width)
            {
                HandleWallCollision();
            }

            // Verificar colisión con objetivo
            if (targetGenerated && CheckTargetCollision())
            {
                MessageBox.Show("🏀🎉 ¡CANASTA! ¡Excelente tiro! 🎉🏀\n\n🏆 ¡Has logrado encestar el balón!",
                               "¡GOOOOL... digo CANASTA!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                StopSimulation();
            }
        }

        private void HandleGroundCollision()
        {
            if (bounceCount < maxBounces)
            {
                // Rebote
                velocityY = -velocityY * coefficientRestitution;
                velocityX = velocityX * coefficientRestitution;
                positionY = 0; // Ajustar posición al suelo
                bounceCount++;
                lblResults.Text = $"🏀 Rebotes: {bounceCount}/{maxBounces}";
            }
            else
            {
                // Detener simulación
                StopSimulation();
            }
        }

        private void HandleWallCollision()
        {
            velocityX = -velocityX * coefficientRestitution;
        }

        private bool CheckTargetCollision()
        {
            Rectangle tejoRect = new Rectangle(TejoPictureBox.Location, TejoPictureBox.Size);
            // Hacer el área de colisión del aro más grande para mayor realismo
            Rectangle targetRect = new Rectangle(
                targetPosition.X - 5,
                targetPosition.Y + 5,
                targetPictureBox.Size.Width + 10,
                targetPictureBox.Size.Height - 10
            );
            return tejoRect.IntersectsWith(targetRect);
        }

        private void StopSimulation()
        {
            timer1.Enabled = false;
            simulationActive = false;
        }

        private void ResetTejo()
        {
            TejoPictureBox.Location = new Point(initialTejoX, initialTejoY);
            StopSimulation();

            // Limpiar displays
            txtVelX.Text = "";
            txtVelY.Text = "";
            txtVelMag.Text = "";
            txtAngle.Text = "";
            txtMaxHeight.Text = "";
            txtMaxRange.Text = "";
            txtFlightTime.Text = "";
            txtVelAtMaxHeight.Text = "";
            txtFinalVel.Text = "";

            bounceCount = 0;
            lblResults.Text = "🏀 Rebotes: 0/3";
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            ResetTejo();
        }

        private void BtnGenerateTarget_Click(object sender, EventArgs e)
        {
            Random rand = new Random();
            int maxX = this.Width - 100;
            int maxY = GroundPictureBox.Location.Y - 100;

            targetPosition = new Point(
                rand.Next(500, maxX),
                rand.Next(100, maxY)
            );

            targetPictureBox.Location = targetPosition;
            targetPictureBox.Visible = true;
            targetGenerated = true;

            lblTarget.Text = $"🏀 Aro en: X={targetPosition.X}, Y={targetPosition.Y}";
        }

        // Función para dibujar el aro de basketball
        private void DrawBasketballHoop(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Dibujar el aro (círculo naranja)
            using (Pen orangePen = new Pen(Color.Orange, 4))
            {
                g.DrawEllipse(orangePen, 2, 8, 36, 20);
            }

            // Dibujar la red (líneas blancas)
            using (Pen whitePen = new Pen(Color.White, 2))
            {
                // Líneas de la red
                for (int i = 0; i < 8; i++)
                {
                    int x = 6 + i * 4;
                    g.DrawLine(whitePen, x, 18, x + 2, 28);
                }
            }

            // Dibujar soporte del aro
            using (Pen blackPen = new Pen(Color.Black, 3))
            {
                g.DrawLine(blackPen, 20, 8, 20, 0); // Poste vertical
                g.DrawLine(blackPen, 15, 2, 25, 2); // Soporte horizontal
            }
        }

        private void BtnCalculateTrajectory_Click(object sender, EventArgs e)
        {
            if (!targetGenerated)
            {
                MessageBox.Show("🏀 Primero genera un aro de basketball", "Sin Aro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Calcular trayectoria para alcanzar el aro
            double targetXm = (targetPosition.X - initialTejoX) / pixelToMeter;
            double targetYm = (initialTejoY - targetPosition.Y) / pixelToMeter;

            // Resolver ecuación cuadrática para encontrar ángulo óptimo
            double bestAngle = CalculateOptimalAngle(targetXm, targetYm);
            double launchVelocity = 20.0; // velocidad base más alta

            if (!double.IsNaN(bestAngle))
            {
                velocityX0 = launchVelocity * Math.Cos(bestAngle);
                velocityY0 = launchVelocity * Math.Sin(bestAngle);

                UpdateVelocityDisplay(velocityX0 * pixelToMeter / velocityMultiplier, velocityY0 * pixelToMeter / velocityMultiplier);

                MessageBox.Show($"🏀 ¡Tiro calculado!\n\n📐 Ángulo: {bestAngle * 180 / Math.PI:F1}°\n⚡ Velocidad: {launchVelocity:F1} m/s\n\n🎯 ¡Preparado para encestar!",
                               "Tiro Perfecto", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Iniciar simulación automáticamente
                StartSimulation();
            }
            else
            {
                MessageBox.Show("🚫 No se puede alcanzar ese aro\n\nIntenta generar un aro más cercano",
                               "Tiro Imposible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private double CalculateOptimalAngle(double targetX, double targetY)
        {
            double v = 15.0; // velocidad inicial fija
            double g = gravity;

            // Ecuación cuadrática: g*x²*tan²(θ) - v²*tan(θ) + g*x² + v²*y = 0
            double a = g * targetX * targetX;
            double b = -v * v;
            double c = a + v * v * targetY;

            double discriminant = b * b - 4 * a * c;

            if (discriminant < 0) return double.NaN;

            double tan1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
            double tan2 = (-b - Math.Sqrt(discriminant)) / (2 * a);

            // Elegir el ángulo más pequeño (trayectoria más eficiente)
            double angle1 = Math.Atan(tan1);
            double angle2 = Math.Atan(tan2);

            if (angle1 > 0 && angle1 < Math.PI / 2) return angle1;
            if (angle2 > 0 && angle2 < Math.PI / 2) return angle2;

            return double.NaN;
        }

        private void BtnShowGraphs_Click(object sender, EventArgs e)
        {
            if (timeData.Count == 0)
            {
                MessageBox.Show("No hay datos para graficar. Ejecuta una simulación primero.");
                return;
            }

            ShowGraphsWindow();
        }

        private void ShowGraphsWindow()
        {
            Form graphForm = new Form();
            graphForm.Text = "Gráficas de Movimiento Parabólico";
            graphForm.Size = new Size(1000, 800);
            graphForm.StartPosition = FormStartPosition.CenterParent;
            graphForm.WindowState = FormWindowState.Maximized;

            TabControl tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            graphForm.Controls.Add(tabControl);

            // Crear pestañas para cada gráfica
            CreateChart(tabControl, "Y vs T", "Tiempo (s)", "Posición Y (m)", timeData, posYData, Color.Blue);
            CreateChart(tabControl, "X vs T", "Tiempo (s)", "Posición X (m)", timeData, posXData, Color.Red);
            CreateChart(tabControl, "Y vs X", "Posición X (m)", "Posición Y (m)", posXData, posYData, Color.Green);
            CreateChart(tabControl, "Vx vs T", "Tiempo (s)", "Velocidad X (m/s)", timeData, velXData, Color.Orange);
            CreateChart(tabControl, "Vy vs T", "Tiempo (s)", "Velocidad Y (m/s)", timeData, velYData, Color.Purple);
            CreateChart(tabControl, "|V| vs T", "Tiempo (s)", "Magnitud Velocidad (m/s)", timeData, velMagData, Color.Brown);
            CreateChart(tabControl, "θ vs T", "Tiempo (s)", "Ángulo (°)", timeData, angleData, Color.DarkBlue);

            graphForm.ShowDialog();
        }

        private void CreateChart(TabControl parent, string title, string xTitle, string yTitle,
                               List<double> xData, List<double> yData, Color lineColor)
        {
            TabPage tab = new TabPage(title);
            Chart chart = new Chart();
            chart.Dock = DockStyle.Fill;
            chart.BackColor = Color.White;

            // Configurar área del gráfico
            ChartArea area = new ChartArea();
            area.Name = "MainArea";
            area.AxisX.Title = xTitle;
            area.AxisY.Title = yTitle;
            area.AxisX.TitleFont = new Font("Arial", 12, FontStyle.Bold);
            area.AxisY.TitleFont = new Font("Arial", 12, FontStyle.Bold);
            area.AxisX.LabelStyle.Font = new Font("Arial", 10);
            area.AxisY.LabelStyle.Font = new Font("Arial", 10);
            area.AxisX.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisX.MajorGrid.Enabled = true;
            area.AxisY.MajorGrid.Enabled = true;
            chart.ChartAreas.Add(area);

            // Configurar serie de datos
            Series series = new Series();
            series.Name = "Data";
            series.ChartType = SeriesChartType.Line;
            series.Color = lineColor;
            series.BorderWidth = 3;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 6;
            series.MarkerColor = lineColor;
            series.MarkerBorderColor = Color.Black;
            series.MarkerBorderWidth = 1;

            // Agregar puntos de datos
            for (int i = 0; i < Math.Min(xData.Count, yData.Count); i++)
            {
                if (!double.IsNaN(xData[i]) && !double.IsNaN(yData[i]) &&
                    !double.IsInfinity(xData[i]) && !double.IsInfinity(yData[i]))
                {
                    series.Points.AddXY(xData[i], yData[i]);
                }
            }

            chart.Series.Add(series);

            // Configurar título del gráfico
            Title chartTitle = new Title(title);
            chartTitle.Font = new Font("Arial", 14, FontStyle.Bold);
            chart.Titles.Add(chartTitle);

            // Configurar leyenda
            Legend legend = new Legend();
            legend.Name = "Legend1";
            legend.DockedToChartArea = "MainArea";
            legend.Docking = Docking.Top;
            chart.Legends.Add(legend);

            tab.Controls.Add(chart);
            parent.TabPages.Add(tab);
        }
    }
}