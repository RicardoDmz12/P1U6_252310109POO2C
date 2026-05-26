namespace P1U6_252310109POO2C
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            aRCHIVOToolStripMenuItem = new ToolStripMenuItem();
            nUEVOToolStripMenuItem = new ToolStripMenuItem();
            gUARDARToolStripMenuItem = new ToolStripMenuItem();
            sALIRToolStripMenuItem = new ToolStripMenuItem();
            aYUDAToolStripMenuItem = new ToolStripMenuItem();
            fUENTESToolStripMenuItem = new ToolStripMenuItem();
            mODOHACKERToolStripMenuItem = new ToolStripMenuItem();
            hACKERToolStripMenuItem = new ToolStripMenuItem();
            pREDETERMINADOToolStripMenuItem = new ToolStripMenuItem();
            txtArchivo = new TextBox();
            saveFileDialog1 = new SaveFileDialog();
            openFileDialog1 = new OpenFileDialog();
            fontDialog1 = new FontDialog();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { aRCHIVOToolStripMenuItem, aYUDAToolStripMenuItem, fUENTESToolStripMenuItem, mODOHACKERToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(847, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // aRCHIVOToolStripMenuItem
            // 
            aRCHIVOToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nUEVOToolStripMenuItem, gUARDARToolStripMenuItem, sALIRToolStripMenuItem });
            aRCHIVOToolStripMenuItem.Name = "aRCHIVOToolStripMenuItem";
            aRCHIVOToolStripMenuItem.Size = new Size(86, 24);
            aRCHIVOToolStripMenuItem.Text = "ARCHIVO";
            // 
            // nUEVOToolStripMenuItem
            // 
            nUEVOToolStripMenuItem.Name = "nUEVOToolStripMenuItem";
            nUEVOToolStripMenuItem.Size = new Size(161, 26);
            nUEVOToolStripMenuItem.Text = "NUEVO";
            nUEVOToolStripMenuItem.Click += nUEVOToolStripMenuItem_Click;
            // 
            // gUARDARToolStripMenuItem
            // 
            gUARDARToolStripMenuItem.Name = "gUARDARToolStripMenuItem";
            gUARDARToolStripMenuItem.Size = new Size(161, 26);
            gUARDARToolStripMenuItem.Text = "GUARDAR";
            gUARDARToolStripMenuItem.Click += gUARDARToolStripMenuItem_Click;
            // 
            // sALIRToolStripMenuItem
            // 
            sALIRToolStripMenuItem.Name = "sALIRToolStripMenuItem";
            sALIRToolStripMenuItem.Size = new Size(161, 26);
            sALIRToolStripMenuItem.Text = "SALIR";
            sALIRToolStripMenuItem.Click += sALIRToolStripMenuItem_Click;
            // 
            // aYUDAToolStripMenuItem
            // 
            aYUDAToolStripMenuItem.Name = "aYUDAToolStripMenuItem";
            aYUDAToolStripMenuItem.Size = new Size(71, 24);
            aYUDAToolStripMenuItem.Text = "AYUDA";
            aYUDAToolStripMenuItem.Click += aYUDAToolStripMenuItem_Click;
            // 
            // fUENTESToolStripMenuItem
            // 
            fUENTESToolStripMenuItem.Name = "fUENTESToolStripMenuItem";
            fUENTESToolStripMenuItem.Size = new Size(75, 24);
            fUENTESToolStripMenuItem.Text = "FUENTE";
            fUENTESToolStripMenuItem.Click += fUENTESToolStripMenuItem_Click;
            // 
            // mODOHACKERToolStripMenuItem
            // 
            mODOHACKERToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { hACKERToolStripMenuItem, pREDETERMINADOToolStripMenuItem });
            mODOHACKERToolStripMenuItem.Name = "mODOHACKERToolStripMenuItem";
            mODOHACKERToolStripMenuItem.Size = new Size(77, 24);
            mODOHACKERToolStripMenuItem.Text = "MODOS";
            mODOHACKERToolStripMenuItem.Click += mODOHACKERToolStripMenuItem_Click;
            // 
            // hACKERToolStripMenuItem
            // 
            hACKERToolStripMenuItem.Name = "hACKERToolStripMenuItem";
            hACKERToolStripMenuItem.Size = new Size(224, 26);
            hACKERToolStripMenuItem.Text = "HACKER";
            hACKERToolStripMenuItem.Click += hACKERToolStripMenuItem_Click;
            // 
            // pREDETERMINADOToolStripMenuItem
            // 
            pREDETERMINADOToolStripMenuItem.Name = "pREDETERMINADOToolStripMenuItem";
            pREDETERMINADOToolStripMenuItem.Size = new Size(224, 26);
            pREDETERMINADOToolStripMenuItem.Text = "PREDETERMINADO";
            pREDETERMINADOToolStripMenuItem.Click += pREDETERMINADOToolStripMenuItem_Click;
            // 
            // txtArchivo
            // 
            txtArchivo.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtArchivo.Location = new Point(12, 31);
            txtArchivo.Multiline = true;
            txtArchivo.Name = "txtArchivo";
            txtArchivo.Size = new Size(812, 420);
            txtArchivo.TabIndex = 1;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(847, 552);
            Controls.Add(txtArchivo);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem aRCHIVOToolStripMenuItem;
        private ToolStripMenuItem nUEVOToolStripMenuItem;
        private ToolStripMenuItem gUARDARToolStripMenuItem;
        private ToolStripMenuItem sALIRToolStripMenuItem;
        private ToolStripMenuItem aYUDAToolStripMenuItem;
        private TextBox txtArchivo;
        private SaveFileDialog saveFileDialog1;
        private OpenFileDialog openFileDialog1;
        private ToolStripMenuItem fUENTESToolStripMenuItem;
        private ToolStripMenuItem mODOHACKERToolStripMenuItem;
        private ToolStripMenuItem hACKERToolStripMenuItem;
        private ToolStripMenuItem pREDETERMINADOToolStripMenuItem;
        private FontDialog fontDialog1;
    }
}
