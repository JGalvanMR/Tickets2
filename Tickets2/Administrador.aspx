<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Administrador.aspx.cs" Inherits="Tickets2.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Administrador de Tickets</title>
    <meta charset="UTF-8"/>
    <meta http-equiv="X-UA-Compatible" content="IE=edge"/>
    <meta name="viewport" content="width=device-width, initial-scale=1.0"/>
    <!-- jQuery (necessary for Bootstrap's JavaScript plugins) -->
    <script src="js/jquery-2.1.3.min.js"></script>
    <!-- Include all compiled plugins (below), or include individual files as needed -->
    <script src="js/bootstrap.min.js"></script>
    <link rel="stylesheet" href="css/bootstrap.min.css"/>
    <link rel="stylesheet" href="css/FormContactos.css"/>

    <style type="text/css">
	    .table-striped > tbody > tr:nth-child(odd), .table-striped > tbody > tr:nth-child(odd) {
	        background-color: #bfd8eb;
	    }
	    .table-hover > tbody > tr:hover {
	        background-color: #9fb8cb;
	    }
	</style>
</head>
    <body>
        <form runat ="server">
        <div class="container">
            <div class="row">
                <div class="col-xs-3 col-sm-3 col-md-3 col-lg-3">
                    <center><img src="MrLucky.jpeg" class="img-responsive img-circle" alt="mrlucky"/></center>
                </div>
                <div class="col-xs-6 col-sm-6 col-md-6 col-lg-6">
                    <center><h1>Administrador de Tickets</h1></center>
                </div>
                <div class="col-xs-3 col-sm-3 col-md-3 col-lg-3">
                    <center><img src="gab.jpg" class="img-responsive" alt="mrlucky"/></center>
                </div>
            </div>
            <br/>
			<ul class="nav nav-tabs">
				<li class="active"><a href="#nueva" data-toggle="tab">Servicios Solicitados <span class="glyphicon glyphicon-plus" aria-hidden="true"></span></a></li>
                <li><a href="#reg" data-toggle="tab">Registrar Usuarios <span class="glyphicon glyphicon-user" aria-hidden="true"></span></a></li>
				<li><a href="#sis" data-toggle="tab">Servicios Sistemas <span class="glyphicon glyphicon-list-alt" aria-hidden="true"></span></a></li>
                <li><a href="#man" data-toggle="tab">Servicios Mantenimiento <span class="glyphicon glyphicon-list-alt" aria-hidden="true"></span></a></li>
			    <li><a href="Administrador.aspx" class="btn btn-success">Refrescar <span class="glyphicon glyphicon-refresh" aria-hidden="true"></span></a></li>
                <li>
                    <asp:LinkButton ID="btnSalir" runat="server" CssClass="btn btn-primary" 
                        Text="Salir <span class='glyphicon glyphicon-log-out'></span>" 
                        OnClick="btnSalir_Click"/>
			    </li>
            </ul>
			<!-- Creo los contenedores -->
			<div class="tab-content">	
				    <div class="tab-pane fade in active" id="nueva">
				        <h3>Asignar Servicios Solicitados</h3>
                        <br/>
                        <div class="row">
					        <div class="col-xs-2">
						        <label>Id del Servicio: </label>
                                <asp:TextBox runat="server" ID="txtIdServicio" CssClass="form-control" placeholder="Id del servicio"></asp:TextBox> 
					        </div>
					        <div class="col-xs-2">
                                <label>Asignar a: </label> 
						        <asp:DropDownList ID="cmbAsignar" runat="server" AutoPostBack="true" CssClass="form-control">   
                                </asp:DropDownList>
					        </div>
                            <div class="col-xs-2">
                                <br/>
						       <asp:LinkButton ID="btnAsignarA" runat="server" CssClass="btn btn-primary" 
                                    Text="Guardar <span class='glyphicon glyphicon-floppy-disk'></span>" OnClick="btnAsignarA_Click" />
					        </div>
				        </div>
                        <hr/>
                        <h3>Servicios Solicitados</h3>
                        <asp:DataGrid runat="server" ID="dgSolicitados" CssClass="table table-bordered table-responsive table-hover table-striped">
                            <HeaderStyle BackColor="#4682B4" Font-Bold="True" ForeColor="Black"></HeaderStyle>
                        </asp:DataGrid>
				    </div>
				    <div class="tab-pane fade" id="reg">
                        <h2>Registrar Usuario</h2>
                        <center>
                        <div class="ibody">
			                <div class="jumbotron">
				                <h1>Registro</h1>
			                </div>
			                <div class="fcontacto">
					                <div class="row">
                                        <div class="col-md-12">
                                            <h3>Datos de la persona</h3>
                                        </div>        
						                <div class="col-md-6">
							                <label>Nombre:</label>
                                            <asp:TextBox runat="server" ID="txtNombre" CssClass="form-control" placeholder="Nombre"></asp:TextBox>
                                            <label>Apellido Paterno:</label>
                                            <asp:TextBox runat="server" ID="txtApellidoP" CssClass="form-control" placeholder="ApellidoP"></asp:TextBox>
                                            <label>Apellido Materno:</label>
                                            <asp:TextBox runat="server" ID="txtApellidoM" CssClass="form-control" placeholder="ApellidoM"></asp:TextBox>   
						                </div>
						                <div class="col-md-6">
							                <label>E-mail:</label>
                                            <asp:TextBox runat="server" ID="txtEmail" CssClass="form-control" placeholder="E-mail"></asp:TextBox>
                                            <label>Telefono Ext:</label>
                                            <asp:TextBox runat="server" ID="txtTele" CssClass="form-control" placeholder="Telefono"></asp:TextBox>
                                            <label>Departamento:</label>
                                            <asp:DropDownList ID="cmbDepto" runat="server" AutoPostBack="true" CssClass="form-control">
                                            </asp:DropDownList>
						                </div>
                                        <div class="col-md-12">
                                            <h3>Datos del usuario</h3>
                                        </div>
                                        <div class="col-md-6">
                                            <label>Nombre del Usuario:</label>
                                            <asp:TextBox runat="server" ID="txtNombreUsuario" CssClass="form-control" placeholder="Usuario"></asp:TextBox>
                                            <label>Rol:</label>
                                            <asp:DropDownList ID="cmbRol" runat="server" CssClass="form-control">
                                                <asp:ListItem Value="cmbUsuario" Text="Usuario" Selected="True"></asp:ListItem>
                                                <asp:ListItem Value="cmbAdministrador" Text="Administrador"></asp:ListItem>
                                            </asp:DropDownList>
                                            <br />
                                            <asp:LinkButton ID="BtnRegistro" runat="server" CssClass="btn btn-primary" 
                                                Text="Guardar <span class='glyphicon glyphicon-floppy-disk'></span>" OnClick="BtnRegistro_Click" />
                                        </div>
                                        <div class="col-md-6">
                                            <label>Contraseña:</label>
                                            <asp:TextBox runat="server" ID="txtPasswordUsuario" CssClass="form-control" placeholder="Contraseña"></asp:TextBox>
                                        </div>                  
					                </div>
			                </div>
		                </div>
                        <br/>
                        </center>
				    </div>
                    <div class="tab-pane fade" id="sis">
                        <h3>Asignar Responsable Del Servicio</h3>
                        <div class="row">
					        <div class="col-xs-2">
						        <label>Id del Servicio: </label>
                                <asp:TextBox runat="server" ID="txtIdServicioResponsableSis" CssClass="form-control" placeholder="Id del Servicio"></asp:TextBox> 
					        </div>
					        <div class="col-xs-6">
                                <label>Responsable del servicio: </label> 
						        <asp:DropDownList ID="cmbResponsableServicioSis" runat="server" AutoPostBack="true" CssClass="form-control">
                                </asp:DropDownList>
					        </div>
                            <div class="col-xs-2">
                                <br/>
						        <asp:LinkButton ID="btnAsignarServicioSis" runat="server" CssClass="btn btn-primary" 
                                    Text="Guardar <span class='glyphicon glyphicon-floppy-disk'></span>" OnClick="btnAsignarServicioSis_Click" />
					        </div>
				        </div>
                        <hr />
                        <h3>Agregar Comentario</h3>
                        <div class="row">
					        <div class="col-xs-2">
						        <label>Id del Servicio: </label>
                                <asp:TextBox runat="server" ID="txtIdServicioSis" CssClass="form-control" placeholder="Id del Servicio"></asp:TextBox> 
					        </div>
					        <div class="col-xs-6">
                                <label>Comentar: </label> 
						        <asp:TextBox ID="txtComentarioSis" runat="server" CssClass="form-control" rows="2" TextMode="multiline" placeholder="Comentario">
                                </asp:TextBox>
					        </div>
                            <div class="col-xs-2">
                                <br/><br />
						        <asp:LinkButton ID="btnComentarioSis" runat="server" CssClass="btn btn-primary" 
                                    Text="Guardar <span class='glyphicon glyphicon-floppy-disk'></span>" OnClick="btnComentarioSis_Click" />
					        </div>
				        </div>
                        <hr />
                        <h3>Finalizar Servicio</h3>
                        <div class="row">
					        <div class="col-xs-2">
						        <label>Id del Servicio: </label>
                                <asp:TextBox runat="server" ID="txtIdServicioFinSis" CssClass="form-control" placeholder="Id del Servicio"></asp:TextBox> 
					        </div>
                            <div class="col-xs-2">
                                <br/>
						        <asp:LinkButton ID="BtnServicioFinSis" runat="server" CssClass="btn btn-primary" 
                                    Text="Finalizar <span class='glyphicon glyphicon-ok'></span>" OnClick="BtnServicioFinSis_Click" />
					        </div>
				        </div>
                        <hr />
                        <h2>Servicios Asignados a Sistemas </h2>
                        <asp:GridView runat="server" ID="dgAbiertosSis" CssClass="table table-bordered table-responsive table-hover table-striped"
                            AllowPaging="true" PageSize="15">
                            <HeaderStyle BackColor="#4682B4" Font-Bold="True" ForeColor="Black"></HeaderStyle>
                        </asp:GridView>
                        <h2>Servicios Finalizados de Sistemas </h2>
                        <asp:DataGrid runat="server" ID="dgFinalizadosSis" CssClass="table table-bordered table-responsive table-hover table-striped"
                            AllowPaging="true" PageSize="15">
                            <HeaderStyle BackColor="#4682B4" Font-Bold="True" ForeColor="Black"></HeaderStyle>
                            <PagerStyle Mode="NumericPages" />
                        </asp:DataGrid>
				    </div>
                    <div class="tab-pane fade" id="man">
                        <h3>Asignar Responsable Del Servicio</h3>
                        <div class="row">
					        <div class="col-xs-2">
						        <label>Id del Servicio: </label>
                                <asp:TextBox runat="server" ID="txtIdServicioResponsableMan" CssClass="form-control" placeholder="Id del Servicio"></asp:TextBox> 
					        </div>
					        <div class="col-xs-6">
                                <label>Responsable del servicio: </label> 
						        <asp:DropDownList ID="cmbResponsableServicioMan" runat="server" AutoPostBack="true" CssClass="form-control">
                                </asp:DropDownList>
					        </div>
                            <div class="col-xs-2">
                                <br/>
						        <asp:LinkButton ID="btnAsignarServicioMan" runat="server" CssClass="btn btn-primary" 
                                    Text="Guardar <span class='glyphicon glyphicon-floppy-disk'></span>" OnClick="btnAsignarServicioMan_Click" />
					        </div>
				        </div>
                        <hr />
                        <h3>Agregar Comentario</h3>
                        <div class="row">
					        <div class="col-xs-2">
						        <label>Id del Servicio: </label>
                                <asp:TextBox runat="server" ID="txtIdServicioMan" CssClass="form-control" placeholder="Id del Servicio"></asp:TextBox> 
					        </div>
					        <div class="col-xs-6">
                                <label>Comentar: </label> 
						        <asp:TextBox ID="txtComentarioMan" runat="server" CssClass="form-control" rows="2" TextMode="multiline" placeholder="Comentario">
                                </asp:TextBox>
					        </div>
                            <div class="col-xs-2">
                                <br/><br />
						        <asp:LinkButton ID="btnComentarioMan" runat="server" CssClass="btn btn-primary" 
                                    Text="Guardar <span class='glyphicon glyphicon-floppy-disk'></span>" OnClick="btnComentarioMan_Click" />
					        </div>
				        </div>
                        <hr />
                        <h3>Finalizar Servicio</h3>
                        <div class="row">
					        <div class="col-xs-2">
						        <label>Id del Servicio: </label>
                                <asp:TextBox runat="server" ID="txtIdServicioFinMan" CssClass="form-control" placeholder="Id del Servicio"></asp:TextBox> 
					        </div>
                            <div class="col-xs-2">
                                <br/>
						        <asp:LinkButton ID="BtnServicioFinMan" runat="server" CssClass="btn btn-primary" 
                                    Text="Finalizar <span class='glyphicon glyphicon-ok'></span>" OnClick="BtnServicioFinMan_Click" />
					        </div>
				        </div>
                        <hr />
                        <h2>Servicios Asignados a Mantenimiento </h2>
                        <asp:DataGrid runat="server" ID="dgAbiertosMan" CssClass="table table-bordered table-responsive table-hover table-striped">
                            <HeaderStyle BackColor="#4682B4" Font-Bold="True" ForeColor="Black"></HeaderStyle>
                        </asp:DataGrid>
                        <h2>Servicios Finalizados de Mantenimiento </h2>
                        <asp:DataGrid runat="server" ID="dgFinalizadosMan" CssClass="table table-bordered table-responsive table-hover table-striped"
                            AllowPaging="true" PageSize="15">
                            <HeaderStyle BackColor="#4682B4" Font-Bold="True" ForeColor="Black"></HeaderStyle>
                            <PagerStyle Mode="NumericPages" />
                        </asp:DataGrid>
				    </div>
			</div>
        </div>
        </form>
    </body>
</html>
