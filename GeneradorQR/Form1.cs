using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;
using QRCoder;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

namespace GeneradorQR
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        private void b_generar_Click(object sender, EventArgs e)
        {

            byte[] Imagen = PngByteQRCodeHelper.GetQRCode(T_texto.Text.Trim(), QRCodeGenerator.ECCLevel.Q, 20); //Esto es lo que crea la imagen mediante Bytes
            using (MemoryStream ms = new MemoryStream(Imagen))//MemoryStream guarda todos los datos crudos del PngByteQRCodeHelper
            using (Bitmap temp = new Bitmap(ms))//Esto hace una imagen temporal con el uso de los bytes
            {
                P_box.BackgroundImage = new Bitmap(temp); //Aqui es una copia que se guarda, ya que el using cierra muy rapido la primera instancia del bitmap
            }
            P_box.BackgroundImageLayout = ImageLayout.Stretch; //Esto ajustara y estirara la imagen al tamaño del pictureBox 
            b_guardar.Enabled = true; //Esto activa el boton de guardar una vez generes el QR



        }

        private void b_guardar_Click_1(object sender, EventArgs e)
        {
            if(P_box.BackgroundImage == null) 
            {
                MessageBox.Show("Debes de generar un codigo QR");
                return; //Esto evita que continue con el boton, O sea, evita que clone la imagen.
            }
            Image imagen = (Image)P_box.BackgroundImage.Clone(); //Esto clona la imagen que tienes el pictureBox
            SaveFileDialog save =new SaveFileDialog();//Instanciamos el SaveFilaDialog que nos ayudara a guardar el archivo
            save.Filter = "Image PNG (*PNG) | *.png";//Esto funciona para filtrar los formatos de imagen
            save.ShowDialog(); //Esto abre el explorador de archivo
            if (!string.IsNullOrEmpty(save.FileName)) {
                imagen.Save(save.FileName, ImageFormat.Png);
                MessageBox.Show("Has guardado correctamente");
            }//Evita que guardes un archivo null(Vacio)
        }
    }
}
