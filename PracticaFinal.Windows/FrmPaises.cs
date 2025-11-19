using AutoMapper;
using PracticaFinal.Entidades;
using PracticaFinal.Entidades.DTOs.Pais;
using PracticaFinal.Servicios.Interfaces;
using PracticaFinal.Windows.Helpers;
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
    public partial class FrmPaises : Form
    {
        private readonly IPaisServicio _paisServicio = null!;
        private readonly IMapper _mapper;
        private List<PaisListDto> _paises = new();
        public FrmPaises(IPaisServicio paisServicio, IMapper mapper)
        {
            InitializeComponent();
            _paisServicio = paisServicio;
            _mapper = mapper;
        }

        private void FrmPaises_Load(object sender, EventArgs e)
        {
            try
            {
                _paises = _paisServicio.GetPais();
                MostrarDatosEnGrilla();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void MostrarDatosEnGrilla()
        {
            GridHelper.LimpiarGrilla(dgvDatos);
            foreach (PaisListDto pais in _paises)
            {
                var r = GridHelper.ConstruirFila(dgvDatos);

                GridHelper.SetearFila(r, pais);
                GridHelper.AgregarFila(r, dgvDatos);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FrmPaisesAE frm = new FrmPaisesAE() { Text = "NUEVO PAIS" };
            DialogResult dr = frm.ShowDialog(this);
            if (dr == DialogResult.Cancel) return;
            PaisEditDto? paisEditDto = frm.GetPais();
            if (paisEditDto == null) return;
            try
            {
                if (_paisServicio.Agregar(paisEditDto, out var errores))
                {
                    PaisListDto paisListDto = _mapper.Map<PaisListDto>(paisEditDto);
                    DataGridViewRow r = GridHelper.ConstruirFila(dgvDatos);
                    GridHelper.SetearFila(r, paisListDto);
                    GridHelper.AgregarFila(r, dgvDatos);
                    MessageBox.Show("Pais Agregado", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(errores.First(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message, ex);
            }

        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.SelectedRows.Count == 0)
            {
                return;
            }
            var r = dgvDatos.SelectedRows[0];
            PaisListDto paisBorrar = (PaisListDto)r.Tag!;
            DialogResult dr = MessageBox.Show($"¿Desea Borrar el pais {paisBorrar.NombrePais}",
                "Confirmar Eliminacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (dr == DialogResult.No) return;
            try
            {
                if (_paisServicio.Borrar(paisBorrar.PaisId, out var errores))
                {
                    GridHelper.QuitarFila(r, dgvDatos);
                    MessageBox.Show("Pais Eliminado");
                }
                else
                {
                    MessageBox.Show(errores.First(), "Error"
                        , MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message, ex);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.SelectedRows.Count == 0)
            {
                return;
            }
            var r = dgvDatos.SelectedRows[0];
            PaisListDto? paisListDto = (PaisListDto)r.Tag!;
            if (paisListDto == null) return;
            PaisEditDto? paisEditDto = _paisServicio.GetPorId(paisListDto.PaisId);
            if (paisEditDto is null) return;
            FrmPaisesAE frm = new FrmPaisesAE() { Text = "Editar Pais" };
            frm.SetPais(paisEditDto);
            DialogResult dr = frm.ShowDialog(this);
            if (dr == DialogResult.Cancel) return;
            paisEditDto = frm.GetPais();
            if (paisEditDto == null) return;

            try
            {
                if (_paisServicio.Editar(paisEditDto, out var errores))
                {
                    paisListDto = _mapper.Map<PaisListDto>(paisEditDto);
                    GridHelper.SetearFila(r, paisListDto);

                    MessageBox.Show("Pais Modificado", "Mensaje",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(errores.First(), "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }
    }
}
