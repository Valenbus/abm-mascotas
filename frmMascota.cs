using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

//CURSO – LEGAJO – APELLIDO – NOMBRE

namespace ABMMascotas
{
    public partial class frmMascota : Form
    {
        //PRIMERO SIEMPR ECDEBO CREAR UNA INSTANCIA DE LA CLASE ACCESODATOS QUE HICE

        AccesoDatos oDB;

        //vamos a crear una lista del tipo mascotas para que podas tener todos los datos. 
        List<Mascota> listMascota;
        public frmMascota()
        {
            oDB = new AccesoDatos();
            InitializeComponent();
            CargarCombo();
            listMascota = new List<Mascota>();
        }

        private void frmMascota_Load(object sender, EventArgs e)
        {
           btnConsulta.Enabled = true;
            txtCodigo.Enabled = false;
            txtNombre.Enabled = false;
            cboEspecie.Enabled = false;
            rbtHembra.Enabled = false;
            rbtMacho.Enabled = false;
            dtpFechaNacimiento.Enabled = false;
            CargarGrilla();
        }
      
        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Salir", "quiere cerrar la aplicacion?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes){
            this.Close();
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
          txtCodigo.Enabled = true;
            txtNombre.Enabled = true;
            cboEspecie.Enabled = true;
            rbtHembra.Enabled = true;
            rbtMacho.Enabled=true;
            dtpFechaNacimiento.Enabled = true; 
            btnGrabar.Enabled = true;



        }

        public bool Validar()
        {
            if (string.IsNullOrEmpty(txtCodigo.Text))
            {
                MessageBox.Show("Debe ingresar un codigo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;   
            }
            if (string.IsNullOrEmpty(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar un Nombre.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if(rbtHembra.Checked == false && rbtMacho.Checked == false)
            {
                MessageBox.Show("Debe seleccionar un sexo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false; 
            }

            //para hacer que una fecha no sea mayor o menor a tal otra, primerp creo una var tipo datetime donde
            //pongo la fecha actual y desppues hago otra conla fecha limite, qeu sea igual a fecha actual.addyears(-10)
            DateTime fechaActual = DateTime.Now;
            DateTime fechaLimite = fechaActual.AddYears(10);//suma o resta en años el numero del parametro.
            if(dtpFechaNacimiento.Value > fechaLimite)//comparo.
            {
                MessageBox.Show("La fecha no debe ser menor a 10 años.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;

            }
            return true; 
        }
        private void btnGrabar_Click(object sender, EventArgs e)
        {
            Mascota masc = new Mascota();
            if (Validar() == true)
            {
                masc.Codigo =  Convert.ToInt32(txtCodigo.Text); 
                masc.Nombre = txtNombre.Text;
                if (rbtHembra.Checked) { masc.Sexo = 'M'; }; 
                if (rbtMacho.Checked) { masc.Sexo = 'H'; };
                masc.FechaNacimiento = dtpFechaNacimiento.Value;

                ((frmMascota)this.Owner).CargarGrilla();
                  this.Close();

            }
        }

        private void lstMascotas_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        //metodo para cargar el combo 

        public void CargarCombo()
        {
            //llamar al meotdo traer especies para que este en el combo. 
            //va a contener datasource y va a ser igual al metodo que hicimos para que se acrge 
            cboEspecie.DataSource = oDB.TraerEspecies();
            cboEspecie.ValueMember = "idEspecie";
            cboEspecie.DisplayMember = "nombreEspecie";
        }
        private void cboEspecie_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public void CargarGrilla()
        {
            DataTable tabla = oDB.TraerMascotas();
            dataGridView1.Rows.Clear(); //para que se limpoei cada vexz que sonulte. 
            foreach (DataRow fila in tabla.Rows)
            {
                dataGridView1.Rows.Add(fila[0], fila[1], fila[2], fila[3], fila[4]);
            }

            tabla = oDB.TraerMascotas();
            foreach (DataRow fila in tabla.Rows)
            {
                listMascota.Add(new Mascota
                {
                    Codigo = (int)(fila[0]),
                    Nombre = (fila[1]).ToString(),
                    Especie = Convert.ToInt32(fila[2]),
                    Sexo = Convert.ToInt32(fila[3]),
                    FechaNacimiento= Convert.ToDateTime(fila[4]),
                });
            }

        }
        private void btnConsulta_Click(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
