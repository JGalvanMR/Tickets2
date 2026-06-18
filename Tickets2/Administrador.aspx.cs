using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.Linq;
using Datos;
using System.Transactions;

namespace Tickets2
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        private dcTicketsDataContext dcDatos;
        Usuario objAdmin = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            dcDatos = new dcTicketsDataContext();

                if (Session["objAdmin"] != null)
                {
                    objAdmin = (Usuario)Session["objAdmin"];

                    if (!IsPostBack)
                    {
                        //----------------------------------------------------------------------------------
                        //                  CARGAR COMBO DE ASIGNAR A
                        //----------------------------------------------------------------------------------
                        var consultaAsignarA = from d in dcDatos.Departamento
                                               where d.dep_AtiendeServicios == true
                                               select new
                                               {
                                                   ID = d.dep_ID,
                                                   Departamento = d.dep_Departamento
                                               };
                        cmbAsignar.DataSource = consultaAsignarA.ToList();
                        cmbAsignar.DataValueField = "ID";
                        cmbAsignar.DataTextField = "Departamento";
                        cmbAsignar.DataBind();

                        if (cmbAsignar.Items.Count > 0)
                            cmbAsignar.SelectedIndex = -1;

                        //----------------------------------------------------------------------------------
                        //                  CARGAR COMBO DEL ID DEL DEPARTAMENTO 
                        //----------------------------------------------------------------------------------
                        var consultaDeptoID = from d in dcDatos.Departamento
                                              select new
                                              {
                                                  Id = d.dep_ID,
                                                  Departamentos = d.dep_Departamento
                                              };
                        cmbDepto.DataSource = consultaDeptoID.ToList();
                        cmbDepto.DataValueField = "Id";
                        cmbDepto.DataTextField = "Departamentos";
                        cmbDepto.DataBind();

                        if (cmbDepto.Items.Count > 0)
                            cmbDepto.SelectedIndex = -1;

                        //--------------------------------------------------------------------------------
                        //                  CARGAR COMBO DEL ID DEL ENCARGADO DE ATENDER EL  SERVICIO
                        //---------------------------------------------------------------------------------

                        var consultaAsignarRespon = from d in dcDatos.Persona
                                                    where d.dep_ID == 1
                                                    select new
                                                    {
                                                        IdP = d.per_ID,
                                                        Nombre = d.per_Nombre + " " + d.per_ApePat
                                                    };
                        cmbResponsableServicioSis.DataSource = consultaAsignarRespon.ToList();
                        cmbResponsableServicioSis.DataValueField = "IdP";
                        cmbResponsableServicioSis.DataTextField = "Nombre";
                        cmbResponsableServicioSis.DataBind();

                        if (cmbResponsableServicioSis.Items.Count > 0)
                            cmbResponsableServicioSis.SelectedIndex = -1;

                        //--------------------------------------------------------------------------------
                        //                  CARGAR COMBO DEL ID DEL ENCARGADO DE ATENDER EL  SERVICIO MANTO
                        //-------------------------------------------------------------------------------

                        var consultaAsignarResponManto = from d in dcDatos.Persona
                                                         where d.dep_ID == 2
                                                         select new
                                                         {
                                                             IdP = d.per_ID,
                                                             Nombre = d.per_Nombre + " " + d.per_ApePat
                                                         };
                        cmbResponsableServicioMan.DataSource = consultaAsignarResponManto.ToList();
                        cmbResponsableServicioMan.DataValueField = "IdP";
                        cmbResponsableServicioMan.DataTextField = "Nombre";
                        cmbResponsableServicioMan.DataBind();

                        if (cmbResponsableServicioSis.Items.Count > 0)
                            cmbResponsableServicioSis.SelectedIndex = -1;

                        //-------------------------------------------------------------------
                        //-----------CARGAR GRIDS--------------------------------------
                        CargaGridSolicitados();
                        CargarGridSistemas();
                        CargarGridManto();
                    }
                }
                else
                {
                    Response.Redirect("PaginaLogin.aspx");
                }
            
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            Session["objAdmin"] = null;
            Response.Redirect("PaginaLogin.aspx");
        }

        protected void BtnRegistro_Click(object sender, EventArgs e)
        {
            objAdmin = (Usuario)Session["objAdmin"];
            try
            {
                #region VALIDACIONES DE DATOS
                if (string.IsNullOrEmpty(txtNombre.Text))
                {
                    MessageBox.Show("Capture el nombre de la persona.");
                    txtNombre.Focus();
                    return;
                }
                else if(string.IsNullOrEmpty(txtApellidoP.Text))
                {
                    MessageBox.Show("Capture el apellido paterno de la persona.");
                    txtApellidoP.Focus();
                    return;
                }
                else if (string.IsNullOrEmpty(txtApellidoM.Text))
                {
                    MessageBox.Show("Capture el apellido materno de la persona.");
                    txtApellidoM.Focus();
                    return;
                }
                else if (string.IsNullOrEmpty(txtEmail.Text))
                {
                    MessageBox.Show("Capture Email de la persona.");
                    txtEmail.Focus();
                    return;
                }
                else if (string.IsNullOrEmpty(txtTele.Text))
                {
                    MessageBox.Show("Capture el telefono de la persona.");
                    txtTele.Focus();
                    return;
                }
                else if (string.IsNullOrEmpty(txtNombreUsuario.Text))
                {
                    MessageBox.Show("Capture el nombre del usuario.");
                    txtNombreUsuario.Focus();
                    return;
                }
                else if (string.IsNullOrEmpty(txtPasswordUsuario.Text))
                {
                    MessageBox.Show("Capture la contraseña del usuario.");
                    txtPasswordUsuario.Focus();
                    return;
                }

                if (cmbDepto.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione un Departamento.");
                    cmbDepto.Focus();
                    return;
                }
                #endregion

                Persona objPer = new Persona();
                var consultaNewPersona = from row in dcDatos.Persona
                                         group row by true into s
                                         select new
                                         {
                                             newID = s.Max(id => id.per_ID)
                                         };
                if (consultaNewPersona.First() != null)
                    objPer.per_ID = consultaNewPersona.First().newID + 1;
                else
                    objPer.per_ID = 1;
                objPer.per_Nombre = txtNombre.Text;
                objPer.per_ApePat = txtApellidoP.Text;
                objPer.per_ApeMat = txtApellidoM.Text;
                objPer.per_Email = txtEmail.Text;
                objPer.per_ExtTelefono = txtTele.Text;
                objPer.per_IsActivo = true;
                objPer.dep_ID = int.Parse(cmbDepto.SelectedValue);

                dcDatos.Persona.InsertOnSubmit(objPer);
                dcDatos.SubmitChanges();

                Usuario objUsu = new Usuario();
                var consultaNewUsuario = from row in dcDatos.Usuario
                                         group row by true into s
                                         select new
                                         {
                                             newID = s.Max(id => id.usu_ID)
                                         };
                if (consultaNewUsuario.First() != null)
                    objUsu.usu_ID = consultaNewUsuario.First().newID + 1;
                else
                    objUsu.usu_ID = 1;
                objUsu.usu_Usuario = txtNombreUsuario.Text;
                objUsu.usu_Password = txtPasswordUsuario.Text;
                objUsu.per_ID = objPer.per_ID;

                dcDatos.Usuario.InsertOnSubmit(objUsu);
                dcDatos.SubmitChanges();

                if (cmbRol.SelectedValue == "cmbUsuario")
                {
                    Trabajador objTrab = new Trabajador();
                    var consultaNewTrabajador = from row in dcDatos.Trabajador
                                             group row by true into s
                                             select new
                                             {
                                                 newID = s.Max(id => id.tra_ID)
                                             };
                    if (consultaNewTrabajador.First() != null)
                        objTrab.tra_ID = consultaNewTrabajador.First().newID + 1;
                    else
                        objTrab.tra_ID = 1;
                    objTrab.per_ID = objPer.per_ID;

                    dcDatos.Trabajador.InsertOnSubmit(objTrab);
                    dcDatos.SubmitChanges();
                }
                else
                {
                    Administrador objAdministrador = new Administrador();
                    var consultaNewAdministrador = from row in dcDatos.Administrador
                                                group row by true into s
                                                select new
                                                {
                                                    newID = s.Max(id => id.adm_ID)
                                                };
                    if (consultaNewAdministrador.First() != null)
                        objAdministrador.adm_ID = consultaNewAdministrador.First().newID + 1;
                    else
                        objAdministrador.adm_ID = 1;
                    objAdministrador.per_ID = objPer.per_ID;

                    dcDatos.Administrador.InsertOnSubmit(objAdministrador);
                    dcDatos.SubmitChanges();
                }

                MessageBox.Show("Persona Registrada correctamente.");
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
            //LImPIAR CAJAS
            txtNombre.Text = "";
            txtApellidoP.Text = "";
            txtApellidoM.Text = "";
            txtEmail.Text = "";
            txtTele.Text = "";
            txtNombreUsuario.Text = "";
            txtPasswordUsuario.Text = "";
            cmbDepto.SelectedIndex = -1;
        }

        protected void btnAsignarA_Click(object sender, EventArgs e)
        {
            #region Validar cajas
            if (string.IsNullOrEmpty(txtIdServicio.Text))
            {
                MessageBox.Show("Ingrese el Id del servicio a asignar.");
                //limpiar caja
                txtIdServicio.Text = "";
                txtIdServicio.Focus();
                return;
            }

            int ID_Servicio_Asignar;
            if (!int.TryParse(txtIdServicio.Text, out ID_Servicio_Asignar))
            {
                MessageBox.Show("Ingrese un numero entero en el Id del servicio");
                //limpiar caja
                txtIdServicio.Text = "";
                txtIdServicio.Focus();
                return;
            }

            if (cmbAsignar.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un Departamento.");
                cmbAsignar.Focus();
                return;
            }

            //VALIDAR QUE EL EL SERVICIO PROPORCIONADO
            //TENGA ESTATUS 1 (SOLICITADO)
            Servicio objSerValida = (from s in dcDatos.Servicio
                                     where s.ser_ID == ID_Servicio_Asignar
                                     select s).SingleOrDefault();
            if (objSerValida != null)
            {
                if (objSerValida.sere_ID != (int)enumServicioEstado.Solicitado)
                {
                    MessageBox.Show("El servicio " + ID_Servicio_Asignar.ToString()
                        + " no tiene el estatus: Solicitado. Por lo que no se puede asignar a un departamento.");
                    //limpiar caja
                    txtIdServicio.Text = "";
                    txtIdServicio.Focus();
                    return;
                }
            }
            else
            {
                MessageBox.Show("No existe el servicio.");
                return;
            }
            #endregion

            try 
	        {	        
		        //OBTENEMOS EL SERVICIO A ACTUALIZAR
                Servicio objSer = (from s in dcDatos.Servicio
                                         where s.ser_ID == ID_Servicio_Asignar
                                         select s).SingleOrDefault();

                if (objSer != null)
                {
                    objSer.ser_DeptoQueAtiende = int.Parse(cmbAsignar.SelectedValue);
                    objSer.sere_ID = (int)enumServicioEstado.Abierto;
                    objSer.ser_FechaUltimoE = DateTime.Now;
                    dcDatos.SubmitChanges();
                    //Actualizar grid
                    CargaGridSolicitados();
                    CargarGridSistemas();
                    CargarGridManto();
                    MessageBox.Show("Servicio asignado correctamente a un departamento");
                }
                else
                    MessageBox.Show("No se pudo obtener el servicio con ID " + ID_Servicio_Asignar.ToString());
                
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
            //limpiar caja
            txtIdServicio.Text = "";
            cmbAsignar.SelectedIndex = -1;
        }

        protected void BtnServicioFinSis_Click(object sender, EventArgs e)
        {
            #region Validar cajas
            if (string.IsNullOrEmpty(txtIdServicioFinSis.Text))
            {
                MessageBox.Show("Ingrese el Id del servicio a finalizar.");
                //llimpiar caja
                txtIdServicioFinSis.Text = "";
                txtIdServicioFinSis.Focus();
                return;
            }

            int ID_Servicio_Fin;
            if (!int.TryParse(txtIdServicioFinSis.Text, out ID_Servicio_Fin))
            {
                MessageBox.Show("Ingrese un numero entero en el Id del servicio a finalizar");
                //llimpiar caja
                txtIdServicioFinSis.Text = "";
                txtIdServicioFinSis.Focus();
                return;
            }

            //VALIDAR QUE EL EL SERVICIO PROPORCIONADO
            //TENGA ESTATUS 2 (ASIGNADO)
            Servicio objSerValida = (from s in dcDatos.Servicio
                                     where s.ser_ID == ID_Servicio_Fin
                                     select s).SingleOrDefault();
            if (objSerValida != null)
            {
                if (objSerValida.sere_ID != (int)enumServicioEstado.Abierto)
                {
                    MessageBox.Show("El servicio " + ID_Servicio_Fin.ToString()
                        + " no tiene el estatus: Asignado. Por lo que no se puede finalizar el servicio.");
                    //llimpiar caja
                    txtIdServicioFinSis.Text = "";
                    txtIdServicioFinSis.Focus();
                    return;
                }
            }
            else
            {
                MessageBox.Show("No existe el servicio.");
                return;
            }

            #endregion

            var queryFinalizarSerSis =
                    from ord in dcDatos.Servicio
                    where ord.ser_ID == Convert.ToInt32(txtIdServicioFinSis.Text)
                    select ord;
            foreach (Servicio ord in queryFinalizarSerSis)
            {
                ord.sere_ID = 3;
                ord.ser_FechaUltimoE = DateTime.Now;
            }
            try
            {
                dcDatos.SubmitChanges();
                CargarGridSistemas();
                CargarGridManto();
                MessageBox.Show("Servicio finalizado correctamente.");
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
            //llimpiar caja
            txtIdServicioFinSis.Text = "";
        }

        protected void BtnServicioFinMan_Click(object sender, EventArgs e)
        {
            #region Validar cajas
            if (string.IsNullOrEmpty(txtIdServicioFinMan.Text))
            {
                MessageBox.Show("Ingrese el Id del servicio a finalizar.");
                //limpiar caja
                txtIdServicioFinMan.Text = "";
                txtIdServicioFinMan.Focus();
                return;
            }

            int ID_Servicio_Fin;
            if (!int.TryParse(txtIdServicioFinMan.Text, out ID_Servicio_Fin))
            {
                MessageBox.Show("Ingrese un numero entero en el Id del servicio a finalizar");
                //limpiar caja
                txtIdServicioFinMan.Text = "";
                txtIdServicioFinMan.Focus();
                return;
            }

            //VALIDAR QUE EL EL SERVICIO PROPORCIONADO
            //TENGA ESTATUS 2 (ASIGNADO)
            Servicio objSerValida = (from s in dcDatos.Servicio
                                     where s.ser_ID == ID_Servicio_Fin
                                     select s).SingleOrDefault();
            if (objSerValida != null)
            {
                if (objSerValida.sere_ID != (int)enumServicioEstado.Abierto)
                {
                    MessageBox.Show("El servicio " + ID_Servicio_Fin.ToString()
                        + " no tiene el estatus: Asignado. Por lo que no se puede finalizar el servicio.");
                    //llimpiar caja
                    txtIdServicioFinMan.Text = "";
                    txtIdServicioFinMan.Focus();
                    return;
                }
            }
            else
            {
                MessageBox.Show("No existe el servicio.");
                return;
            }

            #endregion

            var queryFinalizarSerMan =
                    from ord in dcDatos.Servicio
                    where ord.ser_ID == Convert.ToInt32(txtIdServicioFinMan.Text)
                    select ord;
            foreach (Servicio ord in queryFinalizarSerMan)
            {
                ord.sere_ID = 3;
                ord.ser_FechaUltimoE = DateTime.Now;
            }
            try
            {
                dcDatos.SubmitChanges();
                CargarGridSistemas();
                CargarGridManto();
                MessageBox.Show("Servicio finalizado correctamente.");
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
            //limpiar caja
            txtIdServicioFinMan.Text = "";
        }

        protected void btnAsignarServicioSis_Click(object sender, EventArgs e)
        {
            #region Validar cajas
            if (string.IsNullOrEmpty(txtIdServicioResponsableSis.Text))
            {
                MessageBox.Show("Ingrese el Id del servicio a por asignar.");
                //limpiar caja
                txtIdServicioResponsableSis.Text = "";
                txtIdServicioResponsableSis.Focus();
                return;
            }

            int ID_Servicio_Responsable;
            if (!int.TryParse(txtIdServicioResponsableSis.Text, out ID_Servicio_Responsable))
            {
                MessageBox.Show("Ingrese un numero entero en el Id del servicio por asignar");
                //limpiar caja
                txtIdServicioResponsableSis.Text = "";
                txtIdServicioResponsableSis.Focus();
                return;
            }
            if (cmbResponsableServicioSis.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un responsable del servicio.");
                cmbResponsableServicioSis.Focus();
                return;
            }
            //VALIDAR QUE EL EL SERVICIO PROPORCIONADO
            //TENGA ESTATUS 2 (ASIGNADO)
            Servicio objSerValida = (from s in dcDatos.Servicio
                                     where s.ser_ID == ID_Servicio_Responsable
                                     select s).SingleOrDefault();
            if (objSerValida != null)
            {
                if (objSerValida.sere_ID != (int)enumServicioEstado.Abierto)
                {
                    MessageBox.Show("El servicio " + ID_Servicio_Responsable.ToString()
                        + " no tiene el estatus: Asignado. Por lo que no se puede asignar un responsable al servicio.");
                    //llimpiar caja
                    txtIdServicioResponsableSis.Text = "";
                    txtIdServicioResponsableSis.Focus();
                    return;
                }
            }
            else
            {
                MessageBox.Show("No existe el servicio.");
                return;
            }
            #endregion

            var queryAsignarSerSis =
                    from ord in dcDatos.Servicio
                    where ord.ser_ID == Convert.ToInt32(txtIdServicioResponsableSis.Text)
                    select ord;

            foreach (Servicio ord in queryAsignarSerSis)
            {
                ord.per_ID_Atiende = int.Parse(cmbResponsableServicioSis.SelectedValue);
                ord.ser_FechaUltimoE = DateTime.Now;
            }
            try
            {
                CargarGridSistemas();
                MessageBox.Show("Servicio asignado correctamente.");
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
            //limpiar caja
            txtIdServicioResponsableSis.Text = "";
            cmbResponsableServicioSis.SelectedIndex = -1;
        }

        protected void btnComentarioSis_Click(object sender, EventArgs e)
        {
            try
            {
                #region Validar cajas
                if (string.IsNullOrEmpty(txtIdServicioSis.Text))
                {
                    MessageBox.Show("Ingrese id del servicio a comentar.");
                    //limpiar caja
                    txtIdServicioSis.Text = "";
                    txtIdServicioSis.Focus();
                    return;
                }

                int ID_Servicio_Comentario;
                if (!int.TryParse(txtIdServicioSis.Text, out ID_Servicio_Comentario))
                {
                    MessageBox.Show("Ingrese un numero entero en el Id del servicio por comentar");
                    //limpiar caja
                    txtIdServicioSis.Text = "";
                    txtIdServicioSis.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(txtComentarioSis.Text))
                {
                    MessageBox.Show("Ingrese el comentario.");
                    //limpiar caja
                    txtComentarioSis.Text = "";
                    txtComentarioSis.Focus();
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
                        txtComentarioSis.Text = "";
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("No existe el servicio.");
                    return;
                }
                if (objSerValida.ser_DeptoQueAtiende != objAdmin.Persona.dep_ID)
                {
                    MessageBox.Show("El servicio " + ID_Servicio_Comentario.ToString()
                        + " no es uno de tus servicios solicitados.");
                    txtComentarioSis.Text = "";
                    return;
                }
                #endregion

                Comentario objComen = new Comentario();

                //CALCULAR EL SIG. ID
                var queryComentarSis =
                        from row in dcDatos.Comentario
                        group row by true into s
                        select new
                        {
                            newID = s.Max(id => id.com_ID)
                        };
                if (queryComentarSis.First() != null)
                    objComen.com_ID = queryComentarSis.First().newID + 1;
                else
                    objComen.com_ID = 1;

                objComen.ser_ID = ID_Servicio_Comentario;
                objComen.com_Comentario = txtComentarioSis.Text;
                objComen.com_FechaCom = DateTime.Now;
                objComen.per_ID = objAdmin.per_ID;

                dcDatos.Comentario.InsertOnSubmit(objComen);
                dcDatos.SubmitChanges();
                CargarGridSistemas();
                CargarGridManto();
                MessageBox.Show("Comentario ingresado correctamente.");

                //limpiar caja
                txtIdServicioSis.Text = "";
                txtComentarioSis.Text = "";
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
            txtComentarioSis.Text = "";
            txtIdServicioSis.Text = "";
        }

        private void CargaGridSolicitados()
        {
            //----------------------------------------------------------------------------------
            //                  SOLICITADOS
            //----------------------------------------------------------------------------------
            var consulta1 = from s in dcDatos.Servicio
                            join pl in dcDatos.Persona on s.per_ID_Levanto equals pl.per_ID
                            where s.sere_ID == (int)enumServicioEstado.Solicitado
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
        }

        private void CargarGridSistemas()
        {
            var consulta2 = dcDatos.sp_Get_ServiciosAsignados(0, 1);
            dgAbiertosSis.DataSource = consulta2;
            dgAbiertosSis.DataBind();

            var consulta3 = dcDatos.sp_Get_ServiciosFinalizados(0, 1);
            dgFinalizadosSis.DataSource = consulta3;
            dgFinalizadosSis.DataBind();
        }

        private void CargarGridManto()
        {
            var consulta4 = dcDatos.sp_Get_ServiciosAsignados(0, 2);
            dgAbiertosMan.DataSource = consulta4;
            dgAbiertosMan.DataBind();

            var consulta5 = dcDatos.sp_Get_ServiciosFinalizados(0, 2);
            dgFinalizadosMan.DataSource = consulta5;
            dgFinalizadosMan.DataBind();
        }

        protected void btnComentarioMan_Click(object sender, EventArgs e)
        {
            try
            {
                #region Validar cajas
                if (string.IsNullOrEmpty(txtIdServicioMan.Text))
                {
                    MessageBox.Show("Ingrese id del servicio a comentar.");
                    //limpiar caja
                    txtIdServicioMan.Text = "";
                    txtIdServicioMan.Focus();
                    return;
                }

                int ID_Servicio_Comentario;
                if (!int.TryParse(txtIdServicioMan.Text, out ID_Servicio_Comentario))
                {
                    MessageBox.Show("Ingrese un numero entero en el Id del servicio por comentar");
                    //limpiar caja
                    txtIdServicioMan.Text = "";
                    txtIdServicioMan.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(txtComentarioMan.Text))
                {
                    MessageBox.Show("Ingrese el comentario.");
                    //limpiar caja
                    txtComentarioMan.Text = "";
                    txtComentarioMan.Focus();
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
                        txtComentarioMan.Text = "";
                        return;
                    }
                }

                #endregion

                Comentario objComen = new Comentario();

                //CALCULAR EL SIG. ID
                var queryComentarMan =
                        from row in dcDatos.Comentario
                        group row by true into s
                        select new
                        {
                            newID = s.Max(id => id.com_ID)
                        };
                if (queryComentarMan.First() != null)
                    objComen.com_ID = queryComentarMan.First().newID + 1;
                else
                    objComen.com_ID = 1;

                objComen.ser_ID = ID_Servicio_Comentario;
                objComen.com_Comentario = txtComentarioMan.Text;
                objComen.com_FechaCom = DateTime.Now;
                objComen.per_ID = objAdmin.per_ID;

                dcDatos.Comentario.InsertOnSubmit(objComen);
                dcDatos.SubmitChanges();
                CargarGridSistemas();
                CargarGridManto();
                MessageBox.Show("Comentario ingresado correctamente.");

                //limpiar caja
                txtIdServicioSis.Text = "";
                txtComentarioSis.Text = "";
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
            txtComentarioMan.Text = "";
            txtIdServicioMan.Text = "";
        }

        protected void btnAsignarServicioMan_Click(object sender, EventArgs e)
        {
            #region Validar cajas
            if (string.IsNullOrEmpty(txtIdServicioResponsableMan.Text))
            {
                MessageBox.Show("Ingrese el Id del servicio a por asignar.");
                //limpiar caja
                txtIdServicioResponsableMan.Text = "";
                txtIdServicioResponsableMan.Focus();
                return;
            }

            int ID_Servicio_Responsable;
            if (!int.TryParse(txtIdServicioResponsableMan.Text, out ID_Servicio_Responsable))
            {
                MessageBox.Show("Ingrese un numero entero en el Id del servicio por asignar");
                //limpiar caja
                txtIdServicioResponsableMan.Text = "";
                txtIdServicioResponsableMan.Focus();
                return;
            }
            if (cmbResponsableServicioMan.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione un responsable del servicio.");
                    cmbResponsableServicioMan.Focus();
                    return;
                }
            //VALIDAR QUE EL EL SERVICIO PROPORCIONADO
            //TENGA ESTATUS 2 (ASIGNADO)
            Servicio objSerValida = (from s in dcDatos.Servicio
                                     where s.ser_ID == ID_Servicio_Responsable
                                     select s).SingleOrDefault();
            if (objSerValida != null)
            {
                if (objSerValida.sere_ID != (int)enumServicioEstado.Abierto)
                {
                    MessageBox.Show("El servicio " + ID_Servicio_Responsable.ToString()
                        + " no tiene el estatus: Asignado. Por lo que no se puede asignar un responsable al servicio.");
                    //llimpiar caja
                    txtIdServicioResponsableMan.Text = "";
                    txtIdServicioResponsableMan.Focus();
                    return;
                }
            }
            else
            {
                MessageBox.Show("No existe el servicio.");
                return;
            }
            #endregion

            var queryAsignarSerMan =
                    from ord in dcDatos.Servicio
                    where ord.ser_ID == Convert.ToInt32(txtIdServicioResponsableSis.Text)
                    select ord;

            foreach (Servicio ord in queryAsignarSerMan)
            {
                ord.per_ID_Atiende = int.Parse(cmbResponsableServicioMan.SelectedValue);
                ord.ser_FechaUltimoE = DateTime.Now;
            }
            try
            {
                CargarGridManto();
                MessageBox.Show("Servicio asignado correctamente.");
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
            //limpiar caja
            txtIdServicioResponsableMan.Text = "";
            cmbResponsableServicioMan.SelectedIndex = -1;
        }

    }
}