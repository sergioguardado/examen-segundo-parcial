using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace project__examen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {

        }

        private void cmbtour_SelectedIndexChanged(object sender, EventArgs e)


        {
            switch (cmbtour.SelectedItem.ToString())
            {
                case "Tour guiado":
                    pctbimagen.Image = Properties.Resources.tour_guiado;
                    break;
                case "Tour extremo":
                    pctbimagen.Image = Properties.Resources.tour_extremo;
                    break;
                case "Tour educativo":
                    pctbimagen.Image = Properties.Resources.tour_educativo;
                    break;
            
            }
        
                   switch (cmbtour.SelectedItem.ToString())
                    {
                        case "Tour guiado":
                            lbltour.Text = "Tour guiado";
                            break;
                        case "Tour extremo":
                            lbltour.Text = "Tour extremo";
                            break;
                        case "Tour educativo":
                            lbltour.Text = "Tour educativo";
                            break;



                    }

            string tipo = cmbtour.SelectedItem.ToString();

            string resumen = $"{tipo}";
            lstbxVisitas.Items.Add(resumen);
        }
            
        
           





        private void btnRegistrarVisita_Click(object sender, EventArgs e)
        {
            string fecha = dtmpFechavisita.Value.ToShortDateString();
            string tipo = cmbtour.SelectedItem.ToString();
            string resumen = $"{fecha} - {tipo}";

            lstbxVisitas.Items.Add(resumen);
        }

        private void dtpFechaVisita_ValueChanged(object sender, EventArgs e)
        {

            string fecha = dtmpFechavisita.Value.ToShortDateString();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dtmpFechavisita_ValueChanged(object sender, EventArgs e)
        {
            string fecha = dtmpFechavisita.Value.ToShortDateString();
 
            string resumen = $"{fecha}";
            lstbxVisitas.Items.Add(resumen);
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

            cmbtour.Items.Add("Tour guiado");
            cmbtour.Items.Add("Tour extremo");
            cmbtour.Items.Add("Tour educativo");


            cmbtour.SelectedIndex = 0;
        }

        private void btnregistrar_Click(object sender, EventArgs e)
        {
            {
                if (cmbtour.SelectedItem != null)
                {
                    string tipo = cmbtour.SelectedItem.ToString();
                    string fecha = dtmpFechavisita.Value.ToShortDateString();
                    string resumen = $"{fecha} - {tipo}";
                    lstbxtour.Items.Add(resumen);
                }
                else
                {
                    MessageBox.Show("Por favor selecciona un tipo de tour.");
                }

                lstbxVisitas.Items.Clear();
               
            }

        }

        private void lstbxtour_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lbltour_Click(object sender, EventArgs e)
        {
        
        }

        private void lstbxVisitas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

