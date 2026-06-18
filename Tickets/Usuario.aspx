<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Usuario.aspx.cs" Inherits="Tickets2.Solicitudes" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Usuarios de Tickets</title>
    <meta charset="UTF-8"/>
    <meta http-equiv="X-UA-Compatible" content="IE=edge"/>
    <meta name="viewport" content="width=device-width, initial-scale=1.0"/>

    <!-- jQuery (necessary for Bootstrap's JavaScript plugins) -->
    <script src="js/jquery-2.1.3.min.js"></script>
    <!-- Include all compiled plugins (below), or include individual files as needed -->
    <script src="js/bootstrap.min.js"></script>
    <link rel="stylesheet" href="css/bootstrap.min.css"/>

    <style type="text/css">
	    .table-striped > tbody > tr:nth-child(odd), .table-striped > tbody > tr:nth-child(odd) {
	        background-color: #bfd8eb;
	    }
	    .table-hover > tbody > tr:hover {
	        background-color: #9fb8cb;
	    }
        thead{
            background-color: #4682B4;
        }
	</style>
</head>
<body>
    <form id="Form1" runat="server">
        <div class="container">
            <div class="row">
                <div class="col-xs-3 col-sm-3 col-md-3 col-lg-3">
                    <center><img src="MrLucky.jpeg" class="img-responsive img-circle" alt="mrlucky"/></center>
                </div>
                <div class="col-xs-6 col-sm-6 col-md-6 col-lg-6">
                    <center><h1>Solicitud de Soporte</h1></center>
                </div>
                <div class="col-xs-3 col-sm-3 col-md-3 col-lg-3">
                    <center><img src="gab.jpg" class="img-responsive" alt="mrlucky"/></center>
                </div>
            </div>
            <br/>
			<ul class="nav nav-tabs">
				<li class="active"><a href="#nueva" data-toggle="tab">Nueva Solicitud <span class="glyphicon glyphicon-plus" aria-hidden="true"></span></a></li>
				<li><a href="#ver" data-toggle="tab">Ver Mis Servicios <span class="glyphicon glyphicon-list-alt" aria-hidden="true"></span></a></li>
			    <li><a href="Usuario.aspx" class="btn btn-success">Refrescar <span class="glyphicon glyphicon-refresh" aria-hidden="true"></span></a></li>
                <li>
                    <asp:LinkButton ID="btnSalir" runat="server" CssClass="btn btn-primary" 
                        Text="Salir <span class='glyphicon glyphicon-log-out'></span>" 
                        OnClick="btnSalir_Click"/>
			    </li>
            </ul>
			<!-- Creo los contenedores -->
			<div class="tab-content">		
				<div class="tab-pane fade in active" id="nueva">
					    <h2>Datos del Usuario</h2>
                        <table class="table table-bordered table-responsive">
                            <thead>
                                <tr>
					                <th>Usuario </th>
					                <th>Nombre y Apellido </th>
					                <th>E-mail </th>
					                <th>Teléfono </th>
                                </tr>
                            </thead>
					            <tr>
						            <td><asp:Label runat="server" ID="lblUsuario"></asp:Label></td>
						            <td><asp:Label runat="server" ID="lbNombre"></asp:Label></td>
						            <td><asp:Label runat="server" ID="LbEmail"></asp:Label></td>
						            <td><asp:Label runat="server" ID="LbTele"></asp:Label></td>
					            </tr>
			            </table>
                        <hr/>
                        <h2>Levantar Servicio</h2>
                        <p>Motivo de la solicitud:</p>
                        <asp:TextBox ID="txtIncidente" runat="server" CssClass="form-control" rows="3" TextMode="multiline" placeholder="Servicio">
                        </asp:TextBox>
                        <br/>
                        <asp:LinkButton ID="btnGuardar" runat="server" CssClass="btn btn-primary" Text="Guardar <span class='glyphicon glyphicon-floppy-disk'></span>"
                             OnClick="btnGuardar_Click"/>  
				</div>
				<div class="tab-pane fade" id="ver">
                    <h3>Servicios Solicitados</h3>
                    <asp:DataGrid runat="server" ID="dgSolicitados" CssClass="table table-bordered table-responsive table-hover table-striped">
                        <HeaderStyle BackColor="#4682B4" Font-Bold="True" ForeColor="Black"></HeaderStyle>
                    </asp:DataGrid>
                    <h3>Servicios Asignados</h3>
                    <div class="row">
					    <div class="col-xs-2">
						    <label>Id del Servicio: </label>
                            <asp:TextBox runat="server" ID="txtIdServicioUsuario" CssClass="form-control" placeholder="Id del Servicio"></asp:TextBox> 
					    </div>
					    <div class="col-xs-6">
                            <label>Comentar: </label> 
						    <asp:TextBox ID="txtComentarioUsuario" runat="server" CssClass="form-control" rows="2" TextMode="multiline" placeholder="Comentario">
                            </asp:TextBox>
                            <br />
					    </div>
                        <div class="col-xs-2">
                        <br/>
						    <asp:LinkButton ID="btnComentarioUsuario" runat="server" CssClass="btn btn-primary" 
                                Text="Guardar <span class='glyphicon glyphicon-floppy-disk'></span>" OnClick="btnComentarioUsuario_Click" />
					    </div>
				    </div>
                    <asp:DataGrid runat="server" ID="dgAbiertos" CssClass="table table-bordered table-responsive table-hover table-striped">
                        <HeaderStyle BackColor="#4682B4" Font-Bold="True" ForeColor="Black"></HeaderStyle>
                    </asp:DataGrid>
                    <h3>Servicios Finalizados</h3>
                    <asp:DataGrid runat="server" ID="dgFinalizados" CssClass="table table-bordered table-responsive table-hover table-striped"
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
