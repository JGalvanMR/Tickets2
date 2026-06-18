using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using Datos;

namespace Tickets2
{
    public partial class Montito_Tickets : System.Web.UI.Page
    {
        private dcTicketsDataContext dcDatos;

        protected void Page_Load(object sender, EventArgs e)
        {
            dcDatos = new dcTicketsDataContext();

            //----------------------------------------------------------------------------------
            //                  SOLICITADOS
            //----------------------------------------------------------------------------------
            var consulta1 = from s in dcDatos.Servicio
                           join pl in dcDatos.Persona on s.per_ID_Levanto equals pl.per_ID
                           where s.sere_ID == (int)enumServicioEstado.Solicitado
                           orderby s.ser_ID descending
                            select new { 
                               ID = s.ser_ID,
                               Fecha = s.ser_FechaIngreso,
                               Usuario = pl.per_ID,
                               Nombre = pl.per_ApePat + " " + pl.per_Nombre,
                               Email = pl.per_Email,
                               Telefono = pl.per_ExtTelefono,
                               Incidente = s.ser_Incidente,
                               Estado = "Solicitado"
                           };

            dgSolicitados.DataSource = consulta1;
            dgSolicitados.DataBind();

            //----------------------------------------------------------------------------------
            //                  ASIGNADOS
            //----------------------------------------------------------------------------------
            int ID_Search_Asignados = 0;
            int.TryParse(txtID_Search_Asignados.Text, out ID_Search_Asignados);
            var consulta2 = dcDatos.sp_Get_ServiciosAsignados(ID_Search_Asignados, 0);

            dgAbiertos.DataSource = consulta2;
            dgAbiertos.DataBind();

            //----------------------------------------------------------------------------------
            //                  FINALIZADOS
            //----------------------------------------------------------------------------------
            int ID_Search_Finalizados = 0;
            int.TryParse(txtID_Search_Finalizados.Text, out ID_Search_Finalizados);
            var consulta3 = dcDatos.sp_Get_ServiciosFinalizados(ID_Search_Finalizados, 0);

            dgFinalizados.DataSource = consulta3;
            dgFinalizados.DataBind();

            //ScriptManager.RegisterStartupScript(this, GetType(), "display", "mensaje()", true);
        }

        protected void btnBuscar_Solicitados_Click(object sender, EventArgs e)
        {
            if (txtID_Search_Solicitados.Text.Length == 0)
            {
                var consulta1 = from s in dcDatos.Servicio
                                join pl in dcDatos.Persona on s.per_ID_Levanto equals pl.per_ID
                                where s.sere_ID == (int)enumServicioEstado.Solicitado
                                select new
                                {
                                    ID = s.ser_ID,
                                    Fecha = s.ser_FechaIngreso,
                                    Usuario = pl.per_ID,
                                    Nombre = pl.per_ApePat + " " + pl.per_Nombre,
                                    Email = pl.per_Email,
                                    Telefono = pl.per_ExtTelefono,
                                    Incidente = s.ser_Incidente,
                                    Estado = "Solicitado"
                                };
                dgSolicitados.DataSource = consulta1;
                dgSolicitados.DataBind();
            }
            else
            {
                int ID_Search_Solicitados = 0;
                if (!int.TryParse(txtID_Search_Solicitados.Text, out ID_Search_Solicitados))
                {
                    MessageBox.Show("Capture un número entero en la caja de búsqueda");
                    txtID_Search_Solicitados.Focus();
                    return;
                }

                var consulta = from s in dcDatos.Servicio
                               join pl in dcDatos.Persona on s.per_ID_Levanto equals pl.per_ID
                               where pl.per_ID == ID_Search_Solicitados 
                                  && s.sere_ID == (int)enumServicioEstado.Solicitado
                               select new
                               {
                                   ID = s.ser_ID,
                                   Fecha = s.ser_FechaIngreso,
                                   Usuario = pl.per_ID,
                                   Nombre = pl.per_ApePat + " " + pl.per_Nombre,
                                   Email = pl.per_Email,
                                   Telefono = pl.per_ExtTelefono,
                                   Incidente = s.ser_Incidente,
                                   Estado = "Solicitado"
                               };

                dgSolicitados.DataSource = consulta;
                dgSolicitados.DataBind();
            }
            //limpiar caja
            txtID_Search_Solicitados.Text = "";
        }

        protected void btnBuscar_Asignados_Click(object sender, EventArgs e)
        {
            if (txtID_Search_Asignados.Text.Length == 0)
            {
                //Obtener todos los servicios
                var consulta2 = dcDatos.sp_Get_ServiciosAsignados(0, 0);

                dgAbiertos.DataSource = consulta2;
                dgAbiertos.DataBind();
            }
            else
            {
                int ID_Search_Asignados;
                if (!int.TryParse(txtID_Search_Asignados.Text, out ID_Search_Asignados))
                {
                    MessageBox.Show("Capture un número entero en la caja de búsqueda");
                    txtID_Search_Asignados.Focus();
                    return;
                }

                var consulta2 = dcDatos.sp_Get_ServiciosAsignados(ID_Search_Asignados, 0);

                dgAbiertos.DataSource = consulta2;
                dgAbiertos.DataBind();
            }
            //limpiar caja
            txtID_Search_Asignados.Text = "";
        }

        protected void btnBuscar_Finalizados_Click(object sender, EventArgs e)
        {
            if (txtID_Search_Finalizados.Text.Length == 0)
            {
                //Obtener todos los servicios
                var consulta2 = dcDatos.sp_Get_ServiciosFinalizados(0, 0);

                dgFinalizados.DataSource = consulta2;
                dgFinalizados.DataBind();
            }
            else
            {
                int ID_Search_Finalizados;
                if (!int.TryParse(txtID_Search_Finalizados.Text, out ID_Search_Finalizados))
                {
                    MessageBox.Show("Capture un número entero en la caja de búsqueda");
                    txtID_Search_Finalizados.Focus();
                    return;
                }

                var consulta2 = dcDatos.sp_Get_ServiciosFinalizados(ID_Search_Finalizados, 0);

                dgFinalizados.DataSource = consulta2;
                dgFinalizados.DataBind();
            }
            //limpiar caja
            txtID_Search_Finalizados.Text = "";
        }
    }
}