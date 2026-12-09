
using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Shape_app
{
    public partial class Form1 : Form
    {
        // ????? ????? ????? ??????????
        private bool isDrawing = false;
        private Point currentPoint;
        private Pen drawingPen;
        private Bitmap drawingBitmap;
        private Graphics bmpGraphics;

        public Form1()
        {
            InitializeComponent();

            // ??????? ????? ????????
            drawingPen = new Pen(Color.Black, 3);
            drawingPen.StartCap =
                System.Drawing.Drawing2D.LineCap.Round;
            drawingPen.EndCap =
                System.Drawing.Drawing2D.LineCap.Round;

            this.DoubleBuffered = true;

            // ??????? ??????????? ??????
            this.MouseDown += Form1_MouseDown;
            this.MouseMove += Form1_MouseMove;
            this.MouseUp += Form1_MouseUp;
            this.Paint += Form1_Paint;

            // ??????? ???????? ??????????
            numericUpDown1.Minimum = 1;
            numericUpDown1.Maximum = 30;
            numericUpDown1.Value = 3;
            numericUpDown1.ValueChanged +=
                numericUpDown1_ValueChanged;

            // ???????? ?????? ????????
            button1.Text = "????????";
            button1.Click += button1_Click;

            // ???? ?????? ???
            colorDialog1.Color = Color.Black;

            // ComboBox ??????????
            comboBox1.Items.Add("???");
            comboBox1.Items.Add("?????");
            comboBox1.Items.Add("??????");
            comboBox1.Items.Add("??????");
            comboBox1.SelectedIndex = 0;

            comboBox1.SelectedIndexChanged +=
                comboBox1_SelectedIndexChanged;
        }

        // ??????? ?????????? ???
        private void Form1_Load(object sender, EventArgs e)
        {
            drawingBitmap = new Bitmap(
                Math.Max(ClientSize.Width, 800),
                Math.Max(ClientSize.Height, 600));

            bmpGraphics = Graphics.FromImage(drawingBitmap);
            bmpGraphics.Clear(Color.White);
        }

        // ?????? ??????? ????????? ????????
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            if (drawingBitmap != null)
            {
                e.Graphics.DrawImage(drawingBitmap, 0, 0);
            }
        }

        // ??????? ???? ???? ???????
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDrawing = true;
                currentPoint = e.Location;
            }
        }

        // ??????? ?????????? ?????
        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing && bmpGraphics != null)
            {
                bmpGraphics.DrawLine(
                    drawingPen, currentPoint, e.Location);

                currentPoint = e.Location;
                Invalidate();
            }
        }

        // ??????? ??????? ???????
        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDrawing = false;
            }
        }

        // ??????? ???????? ???????
        private void numericUpDown1_ValueChanged(
            object sender, EventArgs e)
        {
            drawingPen.Width = (float)numericUpDown1.Value;
        }

        // ???? ??????
        private void comboBox1_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    drawingPen.Color = Color.Black;
                    break;

                case 1:
                    drawingPen.Color = Color.Red;
                    break;

                case 2:
                    drawingPen.Color = Color.Blue;
                    break;

                case 3:
                    drawingPen.Color = Color.Green;
                    break;
            }
        }

        // ??????? ????????
        private void button1_Click(object sender, EventArgs e)
        {
            if (bmpGraphics != null)
            {
                bmpGraphics.Clear(Color.White);
                Invalidate();
            }
        }

        // ?????????? ????????
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            bmpGraphics?.Dispose();
            drawingBitmap?.Dispose();
            drawingPen?.Dispose();

            base.OnFormClosed(e);
        }
    }
}
