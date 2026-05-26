namespace P1U6_252310109POO2C
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {




        }

        private void gUARDARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1 == null)
            {
                saveFileDialog1 = new SaveFileDialog();
            }
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialog1.FileName;

                //Aqui le mandamos como parametro la ruta(path),despues se crea un archivo(FileMode.create)
                //y luego se da acceso de escritura(FileAccess.Write).
                FileStream archivo = new FileStream(path, FileMode.Create, FileAccess.Write);

                //Esto nos permite guardar el texto escrito en el TextBox
                StreamWriter escribir = new StreamWriter(archivo);
                escribir.WriteLine(txtArchivo.Text);
                escribir.Close();
            }
            else
            {
                MessageBox.Show("Tas loko papi");
            }


        }

        private void nUEVOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == null)
            {
                StreamReader leer = new StreamReader(openFileDialog1.FileName);
                txtArchivo.Text = leer.ReadToEnd();
                leer.Close();
            }
        }

        private void sALIRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            //Agregar un menu para que se pueda cambiar el tamaño , y otra para cambiar el tipo de  fuente;



        }

        private void aYUDAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Llama a sistemas");
        }

        private void sEGOEUIToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void fUENTESToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                txtArchivo.Font = fontDialog1.Font;
            }
        }

        //private void segoeUIToolStripMenuItem_Click_1(object sender, EventArgs e)
        //{
        //    txtArchivo.Font = new Font("Segoe UI", txtArchivo.Font.Size
        // );
        //}

        //private void timesNewRomanToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    txtArchivo.Font = new Font("Times New Roman", txtArchivo.Font.Size);
        //}

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            txtArchivo.Font = new Font(txtArchivo.Font.FontFamily, 12);
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            txtArchivo.Font = new Font(txtArchivo.Font.FontFamily, 14);
        }

        private void mODOHACKERToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
        }

        private void pREDETERMINADOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtArchivo.BackColor = Color.White; 
            txtArchivo.ForeColor = Color.Black; 
        }

        private void hACKERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtArchivo.BackColor = Color.Black;
            txtArchivo.ForeColor = Color.Lime;
        }
    }
}
