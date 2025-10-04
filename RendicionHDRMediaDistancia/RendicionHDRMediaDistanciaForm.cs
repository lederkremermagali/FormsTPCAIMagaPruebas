using GrupoE.RendicionHDRMediaDistancia;
using System.Reflection;

namespace GrupoE.F01_Rendicion_HDR
{
    public partial class RendicionHDRMediaDistanciaForm : Form
    {
        RendicionHDRMediaDistanciaModel modelo = new RendicionHDRMediaDistanciaModel();

        public RendicionHDRMediaDistanciaForm()
        {
            InitializeComponent();
        }

        private void RendicionHDRMediaDistanciaForm_Load(object sender, EventArgs e)
        {
            //1. Lleno la pantalla: Saco la información del modelo:


        }

        private void actualizarHDRbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IdHdrText.Text))
            {
                MessageBox.Show("Debe ingresar un ID de Hoja de Ruta.");
                return;
            }

            if (!int.TryParse(IdHdrText.Text, out int idHdr))
            {
                MessageBox.Show("El ID de Hoja de Ruta debe ser numérico.");
                return;
            }


            //Está ok validar así checked? 
            if (!CumplidaBtn.Checked && !NoCumplidaBtn.Checked)
            {
                MessageBox.Show("Debe seleccionar si la hoja de ruta fue cumplida o no.");
                return;
            }

            modelo.ActualizarHDR(new HojaDeRuta
            {
                IdHDR = idHdr,
                Estado = CumplidaBtn.Checked ? "Cumplida" : "No cumplida"
            });

            MessageBox.Show($"HDR actualizada");

            CompletoResumenHDR();
            LimpiarCampos();





        }

        void CompletoResumenHDR()
        {
            ResumenHDList.Items.Clear();


            foreach (var hoja in modelo.HojasDeRuta)
            {
                // Solo muestro las HDR cumplidas
                if (hoja.Estado == "Cumplida")
                {
                    var listItem = new ListViewItem();
                    listItem.Text = hoja.IdHDR.ToString(); // Columna 1: ID HDR
                    listItem.SubItems.Add(hoja.Estado);    // Columna 2: Estado rendición
                    ResumenHDList.Items.Add(listItem);
                }
            }
        }

        void LimpiarCampos()
        {
            IdHdrText.Clear();

            CumplidaBtn.Checked = false;
            NoCumplidaBtn.Checked = false;

            IdHdrText.Focus();
        }

        private void AceptarBtn_Click(object sender, EventArgs e)
        {
            ResumenHDList.Items.Clear();

            // Limpio los campos de arriba
            LimpiarCampos();

            // Reinicio el modelo (para simular que arranca nuevo fletero)
            foreach (var hoja in modelo.HojasDeRuta)
            {
                hoja.Estado = "";
            }

            MessageBox.Show("Rendición finalizada. Listo para el próximo fletero.");
        }

        private void CancelarBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
