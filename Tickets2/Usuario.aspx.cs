using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.Linq;
using Datos;

namespace Tickets2
{
    public partial class Solicitudes : System.Web.UI.Page
    {
        private dcTicketsDataContext dcDatos;
        Usuario objUser = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            dcDatos = new dcTicketsDataContext();

                if (Session["objUser"] != null)
                {
                    objUser = (Usuario)Session["objUser"];
                    if (!this.IsPostBack)
                    {
                        lblUsuario.Text = objUser.Persona.per_ID.ToString();
                        lbNombre.Text = objUser.Persona.per_Nombre + " " + objUser.Persona.per_ApePat;
                        LbEmail.Text = objUser.Persona.per_Email;
                        LbTele.Text = objUser.Persona.per_ExtTelefono;

                        //////////////////////////////////
                        //--------CARGAR GRIDS---------//
                        /////////////////////////////////
                        CargarGrids();
                    }  
                }
                else
                {
                    Response.Redirect("PaginaLogin.aspx");
                }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            Usuario objUser = (Usuario)Session["objUser"];
            try
            {
                #region VALIDACIONES DE DATOS
                if (string.IsNullOrEmpty(txtIncidente.Text))
                {
                    MessageBox.Show("Capture el incidente del servicio.");
                    //Validar caja de texto del incidente
                    txtIncidente.Text = "";
                    txtIncidente.Focus();
                    return;
                }
                #endregion

                Servicio objServ = new Servicio();

                var consultaNewID = from row in dcDatos.Servicio
                                    group row by true into s
                                    select new
                                    {
                                        newID = s.Max(id => id.ser_ID)
                                    };

                if(consultaNewID.First() != null)
                    objServ.ser_ID = consultaNewID.First().newID + 1;
                else
                    objServ.ser_ID = 1;
                objServ.sere_ID = (int)enumServicioEstado.Solicitado;
                objServ.per_ID_Levanto = objUser.Persona.per_ID; //este dato lo obtienes de la variable de sesion del usuario logueado
                objServ.ser_Incidente = txtIncidente.Text;
                objServ.ser_FechaIngreso = DateTime.Now;
                objServ.ser_FechaUltimoE = objServ.ser_FechaIngreso;

                dcDatos.Servicio.InsertOnSubmit(objServ);
                dcDatos.SubmitChanges();
                CargarGrids();
                MessageBox.Show("Su servicio ha sido levantado.");
            }
            catch (ChangeConflictException)
            {
                foreach (ObjectChangeConflict occ in dcDatos.ChangeConflicts)
                {
                    // All database values overwrite current values.
                    occ.Resolve(RefreshMode.OverwriteCurrentValues);
                    MessageBox.Show("Servicio modificado por otro usuario");
                }
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                MessageBox.Show("Error de SQL: " + ex.Message
                                + "\n" + "Consulte con el administrador del sistema.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrio el siguiente error: " + ex.Message
                                 + "\n" + "Consulte con el administrador del sistema.");
            }
            //Validar caja de texto del incidente
            txtIncidente.Text = "";
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            Session["objUser"] = null;
            Response.Redirect("PaginaLogin.aspx");
        }

        protected void btnComentarioUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                #region Validar cajas
                if (string.IsNullOrEmpty(txtIdServicioUsuario.Text))
                {
                    MessageBox.Show("Ingrese id del servicio a comentar.");
                    //limpiar caja
                    txtIdServicioUsuario.Text = "";
                    txtIdServicioUsuario.Focus();
                    return;
                }

                int ID_Servicio_Comentario;
                if (!int.TryParse(txtIdServicioUsuario.Text, out ID_Servicio_Comentario))
                {
                    MessageBox.Show("Ingrese un numero entero en el Id del servicio por comentar");
                    //limpiar caja
                    txtIdServicioUsuario.Text = "";
                    txtIdServicioUsuario.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(txtComentarioUsuario.Text))
                {
                    MessageBox.Show("Ingrese el comentario.");
                    //limpiar caja
                    txtComentarioUsuario.Text = "";
                    txtComentarioUsuario.Focus();
                    return;
                }

                //VALIDAR QUE EL EL SERVICIO PROPORCIONADO
                //ESTE CON ESTATUS 2 (ASIGNADO) y 3(FINALIZADO)
                Servicio objSerValida = (from s in dcDatos.Servicio
                                         where s.ser_ID == ID_Servicio_Comentario
                                         select s).SingleOrDefault();
                if (objSerValida != null)
                {
                    if (objSerValida.sere_ID == (int)enumServicioEstado.Solicitado)
                    {
                        MessageBox.Show("El servicio " + ID_Servicio_Comentario.ToString()
                            + " tiene el estatus: Solicitado. Por lo que no se puede comentar.");
                        txtIdServicioUsuario.Text = "";
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("No existe el servicio.");
                    return;
                }

                if (objSerValida.per_ID_Levanto != objUser.Persona.per_ID)
                {
                    MessageBox.Show("El servicio " + ID_Servicio_Comentario.ToString()
                        + " no es uno de tus servicios solicitados.");
                    txtIdServicioUsuario.Text = "";
                    return;
                }
                #endregion

                Comentario objComen = new Comentario();

                //CALCULAR EL SIG. ID
                var queryComentarUsu =
                        from row in dcDatos.Comentario
                        group row by true into s
                        select new
                        {
                            newID = s.Max(id => id.com_ID)
                        };
                if (queryComentarUsu.First() != null)
                    objComen.com_ID = queryComentarUsu.First().newID + 1;
                else
                    objComen.com_ID = 1;

                objComen.ser_ID = ID_Servicio_Comentario;
                objComen.com_Comentario = txtComentarioUsuario.Text;
                objComen.com_FechaCom = DateTime.Now;
                objComen.per_ID = objUser.per_ID;

                dcDatos.Comentario.InsertOnSubmit(objComen);
                dcDatos.SubmitChanges();
                CargarGrids();
                MessageBox.Show("Comentario ingresado correctamente.");

                //limpiar caja
                txtIdServicioUsuario.Text = "";
                txtComentarioUsuario.Text = "";
            }
            catch (ChangeConflictException)
            {
                foreach (ObjectChangeConflict occ in dcDatos.ChangeConflicts)
                {
                    // All database values overwrite current values.
                    occ.Resolve(RefreshMode.OverwriteCurrentValues);
                    MessageBox.Show("Servicio modificado por otro usuario");
                }
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                MessageBox.Show("Error de SQL: " + ex.Message
                                + "\n" + "Consulte con el administrador del sistema.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrio el siguiente error: " + ex.Message
                                 + "\n" + "Consulte con el administrador del sistema.");
            }
        }

        private void CargarGrids()
        {
            ///////////////////////////////////////////////////////////////////////
            //                  SOLICITADOS
            //////////////////////////////////////////////////////////////////////
            var consulta1 = from s in dcDatos.Servicio
                            join pl in dcDatos.Persona on s.per_ID_Levanto equals pl.per_ID
                            where s.sere_ID == (int)enumServicioEstado.Solicitado && pl.per_ID == objUser.Persona.per_ID
                            orderby s.ser_ID descending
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

            //----------------------------------------------------------------------------------
            //                  ASIGNADOS
            //----------------------------------------------------------------------------------
            var consulta2 = dcDatos.sp_Get_ServiciosAsignados(objUser.per_ID, 0);

            dgAbiertos.DataSource = consulta2;
            dgAbiertos.DataBind();

            //----------------------------------------------------------------------------------
            //                  FINALIZADOS
            //----------------------------------------------------------------------------------

            var consulta3 = dcDatos.sp_Get_ServiciosFinalizados(objUser.per_ID, 0);
            dgFinalizados.DataSource = consulta3;
            dgFinalizados.DataBind();
        
        }
    }
}