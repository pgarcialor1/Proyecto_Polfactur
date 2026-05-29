using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PolFactur.Clases
{
    public static class IconoApp
    {
        public static void AplicarIcono(Form formulario)
        {
            try
            {
                string rutaIcono = Path.Combine(Application.StartupPath, "Recursos", "icono_polfactur.ico");

                if (File.Exists(rutaIcono))
                {
                    formulario.Icon = new Icon(rutaIcono);
                }
                else
                {
                    MessageBox.Show("No se encuentra el icono en:\n" + rutaIcono);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el icono:\n" + ex.Message);
            }
        }
    }
}