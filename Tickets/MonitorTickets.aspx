<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MonitorTickets.aspx.cs" Inherits="Tickets2.Montito_Tickets" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Monitor de Tickets</title>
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
	</style>
</head>
    <body>
        <div class="container">
            <div class="row">
                <div class="col-xs-3 col-sm-3 col-md-3 col-lg-3">
                    <center><img src="MrLucky.jpeg" class="img-responsive img-circle" alt="mrlucky"/></center>
                </div>
                <div class="col-xs-6 col-sm-6 col-md-6 col-lg-6">
                    <center><h1>Sistema de Tickets de Soporte Técnico</h1></center>
                </div>
                <div class="col-xs-3 col-sm-3 col-md-3 col-lg-3">
                    <center><img src="gab.jpg" class="img-responsive" alt="mrlucky"/></center>
                </div>
            </div>
            <br/>
			<ul class="nav nav-tabs nav-justified" id="tablas">
                <li><a href="PaginaLogin.aspx" class="btn btn-default">Inicio <span class="glyphicon glyphicon-home" aria-hidden="true"></span></a></li>
				<li class="active"><a href="#solicitados" data-toggle="tab">Solicitados <span class="glyphicon glyphicon-list-alt" aria-hidden="true"></span></a></li>
				<li><a href="#asignados" data-toggle="tab">Asignados <span class="glyphicon glyphicon-list-alt" aria-hidden="true"></span></a></li>
				<li><a href="#finalizados" data-toggle="tab">Finalizados <span class="glyphicon glyphicon-list-alt" aria-hidden="true"></span></a></li>
			    <li><a href="MonitorTickets.aspx" class="btn btn-primary">Refrescar <span class="glyphicon glyphicon-refresh" aria-hidden="true"></span></a></li>
                <li><a href="PaginaLogin.aspx" class="btn btn-success">Agregar <span class="glyphicon glyphicon-plus" aria-hidden="true"></span></a></li>
            </ul>

			<!-- Creo los contenedores -->
            <form id="Form1" runat="server">
			    <div class="tab-content">
                    <div class="tab-pane fade in active" id="solicitados">
                        <div class="row">
                            <div class="col-xs-8 col-sm-8 col-md-8 col-lg-8">
						        <center><h1>Solicitudes Hechas</h1></center>
					        </div>
                            <div class="col-xs-2 col-sm-2 col-md-2 col-lg-2">
                                <br />
                                <asp:TextBox runat="server" ID="txtID_Search_Solicitados" CssClass="form-control" placeholder="ID Usuario"> </asp:TextBox>
					        </div>
                            <div class="col-xs-2 col-sm-2 col-md-2 col-lg-2">
                                <br />
                                <asp:LinkButton ID="btnBuscar_Solicitados" runat="server" CssClass="btn btn-primary" 
                                    Text="Buscar <span class='glyphicon glyphicon-search'></span>" OnClick="btnBuscar_Solicitados_Click"/>
                            </div>
                        </div>
                        <asp:DataGrid runat="server" ID="dgSolicitados" CssClass="table table-bordered table-responsive table-hover table-striped" 
                             AllowPaging="True" PageSize="15">

                            <HeaderStyle BackColor="#4682B4" Font-Bold="True" ForeColor="Black"></HeaderStyle>
                            <PagerStyle Mode="NumericPages" />
                        </asp:DataGrid>
				    </div>	
				    <div class="tab-pane fade" id="asignados">
                        <!-- <script>
                            function mensaje()
                            {
                                $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
                                    //save the latest tab; use cookies if you like 'em better:
                                    localStorage.setItem('selectedTab', $(e.target).attr('id'));
                                });
                            }
                        </script> -->
                        <div class="row">
                            <div class="col-xs-8 col-sm-8 col-md-8 col-lg-8">
						        <center><h1>Tickets Abiertos/Asignados</h1></center>
					        </div>
                            <div class="col-xs-2 col-sm-2 col-md-2 col-lg-2">
                                <br />
                                <asp:TextBox runat="server" ID="txtID_Search_Asignados" CssClass="form-control" placeholder="ID Usuario"></asp:TextBox>
					        </div>
                            <div class="col-xs-2 col-sm-2 col-md-2 col-lg-2">
                                <br />
                                <asp:LinkButton ID="btnBuscar_Asignados" runat="server" CssClass="btn btn-primary" 
                                    Text="Buscar <span class='glyphicon glyphicon-search'></span>" OnClick="btnBuscar_Asignados_Click"/>
                            </div>
                        </div>
                        <asp:DataGrid runat="server" ID="dgAbiertos" CssClass="table table-bordered table-responsive table-hover table-striped" 
                            AllowPaging="true" PageSize="15">
                            <HeaderStyle BackColor="#4682B4" Font-Bold="True" ForeColor="Black"></HeaderStyle>
                            <PagerStyle Mode="NumericPages" />
                        </asp:DataGrid>
				    </div>
				    <div class="tab-pane fade" id="finalizados">
                        <div class="row">
                            <div class="col-xs-8 col-sm-8 col-md-8 col-lg-8">
						        <center><h1>Tickets Finalizados</h1></center>
					        </div>
                            <div class="col-xs-2 col-sm-2 col-md-2 col-lg-2">
                                <br />
                                <asp:TextBox runat="server" ID="txtID_Search_Finalizados" CssClass="form-control" placeholder="ID Usuario"> </asp:TextBox>
					        </div>
                            <div class="col-xs-2 col-sm-2 col-md-2 col-lg-2">
                                <br />
                                <asp:LinkButton ID="btnBuscar_Finalizados" runat="server" CssClass="btn btn-primary" 
                                    Text="Buscar <span class='glyphicon glyphicon-search'></span>" OnClick="btnBuscar_Finalizados_Click"/>
                            </div>
                        </div>
                        <asp:DataGrid runat="server" ID="dgFinalizados" CssClass="table table-bordered table-responsive table-hover table-striped" 
                            AllowPaging="true" PageSize="15">
                            <HeaderStyle BackColor="#4682B4" Font-Bold="True" ForeColor="Black"></HeaderStyle>
                            <PagerStyle Mode="NumericPages" />
                        </asp:DataGrid>
				    </div>
			    </div>
            </form>
        </div>
    </body>
</html>
