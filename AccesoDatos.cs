using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABMMascotas
{
    public class AccesoDatos
    {  
        /* 1. creamos la cadena de conexion.
         */
        string conexion = Properties.Resources.cadenaConexion;

        //2. CreaMOS UN  Metodo para tarer las especies y asi leugo, hacer el combo. 

        public DataTable TraerEspecies()
        {
            //en este metodo, primero hago un objeto sqlconetion para conectarse a la bd.

            SqlConnection con = new SqlConnection(conexion);

            try
            {
                //abro conexion
                con.Open(); 
                //hago una consulta sql que me traiga las especies. 
                string consultaSql = @" select * from especies"; 
                //creamos una var para que podamos usar nuestra consulta y manipular los datos como queramos. 
                SqlCommand com = new SqlCommand(consultaSql, con);
                //crear un datareader que lo que hace es almacenar los datos del qyue sacamos del comand en el reader
                ////ya que el metodo execeute reader, nos devuevle los datos que nosotros sacamos de la consulta
                /////en tipo datareader, si nosotros, no hacems un objeto donde este mismo 
                /////se pueda almacenar, no vamos a poder ver los datos. 
                SqlDataReader reader = com.ExecuteReader();

                //creo un objeto para MOSTRAR lo que almacenamos en el data reader. 
                DataTable dt = new DataTable();
                dt.Load(reader);//como parametro, mi objeto tipo datatable, va a tener el reader donde nosotros
                //guardamos los datos. 
                con.Close();
                return dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro de bd: "+ ex.Message);
                throw;
            }
            /*ahora creamos un metodo cargar combo en el form mascotas!!!
             */
        }

        public DataTable TraerMascotas()
        {
            SqlConnection con = new SqlConnection( conexion);

            con.Open();

            string consultaSQL = @" select *
                                    from mascotas 
                                    where 1 = 1"; 

            SqlCommand com = new SqlCommand( consultaSQL, con);

            SqlDataReader reader = com.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            con.Close();
            return dt;
        }


        public int Editar(Mascota mascota)
        {
            SqlConnection con = new SqlConnection( conexion);
            try
            {
                int filasAfectadas = 0;
                con.Open();
                string consultaSQL = @" update mascotas 
                                         set nombre = @Nombre, especie = @Especie, sexo = @Sexo,
                                          fechanacimiento = @FechaNacimiento
                                           where codigo = @Codigo ";

                SqlCommand cmd = new SqlCommand(consultaSQL,con);
                cmd.Parameters.AddWithValue("@Nombres", mascota.Nombre);
                cmd.Parameters.AddWithValue("@Especie", mascota.Especie);
                cmd.Parameters.AddWithValue("@Sexo", mascota.Sexo);
                cmd.Parameters.AddWithValue(" @FechaNacimiento", mascota.FechaNacimiento);
                cmd.Parameters.AddWithValue("@Codigo", mascota.Codigo);

                filasAfectadas = cmd.ExecuteNonQuery();
                con.Close();
                return filasAfectadas; 

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro de bd: " + ex.Message);

                throw;
            }
        }
    }
}
