
namespace Shape_app
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            button1 = new Button();
            numericUpDown1 = new NumericUpDown();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            toolsToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            comboBox1 = new ComboBox();
            colorDialog1 = new ColorDialog();

            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();

            // button1 - Зураг цэвэрлэх товч
            button1.Location = new Point(666, 376);
            button1.Name = "button1";
            button1.Size = new Size(100, 30);
            button1.TabIndex = 0;
            button1.Text = "Цэвэрлэх";
            button1.UseVisualStyleBackColor = true;

            // numericUpDown1 - Үзэгний өргөн
            numericUpDown1.Location = new Point(28, 30);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(120, 23);
            numericUpDown1.TabIndex = 1;
            numericUpDown1.Minimum = 1;
            numericUpDown1.Maximum = 30;
            numericUpDown1.Value = 3;

            // menuStrip1 - Үндсэн цэс
            menuStrip1.Items.AddRange(new ToolStripItem[]
            {
                fileToolStripMenuItem,
                helpToolStripMenuItem,
                toolsToolStripMenuItem,
                editToolStripMenuItem
            });

            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 2;

            // File цэс
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";

            // Help цэс
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(44, 20);
            helpToolStripMenuItem.Text = "Help";

            // Tools цэс
            toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            toolsToolStripMenuItem.Size = new Size(46, 20);
            toolsToolStripMenuItem.Text = "Tools";

            // Edit цэс
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(39, 20);
            editToolStripMenuItem.Text = "Edit";

            // comboBox1 - Өнгө сонгох
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(196, 30);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 3;

            // Өнгөний цонх
            colorDialog1.Color = Color.Black;

            // Form1 - Үндсэн цонх
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);

            Controls.Add(comboBox1);
            Controls.Add(numericUpDown1);
            Controls.Add(button1);
            Controls.Add(menuStrip1);

            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "ShapeApp - Paint програм";

            Load += Form1_Load;

            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        // Ашиглаж байгаа элементүүд
        private Button button1;
        private NumericUpDown numericUpDown1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ComboBox comboBox1;
        private ColorDialog colorDialog1;
    }
}
