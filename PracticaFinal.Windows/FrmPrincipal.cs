using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using PracticaFinal.Infraestructura;
using PracticaFinal.Servicios.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PracticaFinal.Windows
{
    public partial class FrmPrincipal : Form
    {
        
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void btnOFF_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnPais_Click(object sender, EventArgs e)
        {
            IPaisServicio servicio=DI.ServiceProvider!
                .GetRequiredService<IPaisServicio>();
            IMapper mapper=DI.ServiceProvider! 
                .GetRequiredService<IMapper>();
            FrmPaises frm = new FrmPaises(servicio, mapper) { Text = "Listado de Paises" };
            frm.ShowDialog();
        }
    }
}
