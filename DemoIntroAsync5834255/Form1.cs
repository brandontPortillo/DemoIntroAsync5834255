using System.Diagnostics;
using System.Runtime.ConstrainedExecution;
using System.Threading.Tasks;

namespace DemoIntroAsync5834255
{
    public partial class Form1 : Form
    {
        HttpClient httpClient = new HttpClient();

        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = true;

            var sw = new Stopwatch();

            var destinoActual = AppDomain.CurrentDomain.BaseDirectory;
            var destinoBaseSecuencial = Path.Combine(destinoActual, "Fotos");
            var destinoBaseParalelo = Path.Combine(destinoActual, "Fotos2");

            PrepararEjecucion(destinoBaseParalelo, destinoBaseSecuencial);

            Console.WriteLine("Inicio del procesamiento");
            List<Imagen> imagenes = ObtenerImagenes();

            sw.Start();

            foreach (var imagen in imagenes)
            {
                await ProcesarImagen(destinoBaseSecuencial, imagen);
            }

            Console.WriteLine("Secuencial - duración en segundos: {0}",
                sw.ElapsedMilliseconds / 1000.0);

            sw.Reset();

            sw.Start();

            var tareasEnumerable = imagenes.Select(async imagen =>
            {
                await ProcesarImagen(destinoBaseParalelo, imagen);
            });

            await Task.WhenAll(tareasEnumerable);

            Console.WriteLine("Paralelo - duración en segundos: {0}",
                sw.ElapsedMilliseconds / 1000.0);

            sw.Stop();

            pictureBox1.Visible = false;

            Console.WriteLine("Procesamiento completado");
        }

        private async Task ProcesarImagen(string directorio, Imagen imagen)
        {
            try
            {
                var respuesta = await httpClient.GetAsync(imagen.URL);
                respuesta.EnsureSuccessStatusCode();

                var contenido = await respuesta.Content.ReadAsByteArrayAsync();

                using (var ms = new MemoryStream(contenido))
                using (var bitmap = new Bitmap(ms))
                {
                    bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    var destino = Path.Combine(directorio, imagen.Nombre);
                    bitmap.Save(destino);
                }

                Console.WriteLine($" Imagen guardada: {imagen.Nombre}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error procesando {imagen.Nombre}: {ex.Message}");
            }
        }

        private static List<Imagen> ObtenerImagenes()
        {
            var imagenes = new List<Imagen>();

            for (int i = 0; i < 7; i++)
            {
                imagenes.Add(new Imagen()
                {
                    Nombre = $"JoyaCeren_{i}.jpg",
                    URL = "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7a/ES_JoyadeCeren_06_2011_Estructura_9_Area_2_Tamazcal_2106_zoom_out.jpg/960px-ES_JoyadeCeren_06_2011_Estructura_9_Area_2_Tamazcal_2106_zoom_out.jpg?20110703162521"
                });

                imagenes.Add(new Imagen()
                {
                    Nombre = $"Tazumal_{i}.jpg",
                    URL = "https://upload.wikimedia.org/wikipedia/commons/thumb/d/df/Templo_tazumal.jpg/960px-Templo_tazumal.jpg?20090228192923"
                });

                imagenes.Add(new Imagen()
                {
                    Nombre = $"Indigofera_{i}.jpg",
                    URL = "https://upload.wikimedia.org/wikipedia/commons/8/83/Indigofera_tinctoria0.jpg?20041028025225"
                });
            }

            return imagenes;
        }

        private void BorrarArchivos(string directorio)
        {
            var archivos = Directory.EnumerateFiles(directorio);
            foreach (var archivo in archivos)
            {
                File.Delete(archivo);
            }
        }

        private void PrepararEjecucion(string destinoBaseParalelo, string destinoBaseSecuencial)
        {
            if (!Directory.Exists(destinoBaseParalelo))
            {
                Directory.CreateDirectory(destinoBaseParalelo);
            }

            if (!Directory.Exists(destinoBaseSecuencial))
            {
                Directory.CreateDirectory(destinoBaseSecuencial);
            }

            BorrarArchivos(destinoBaseSecuencial);
            BorrarArchivos(destinoBaseParalelo);
        }
    }
}
