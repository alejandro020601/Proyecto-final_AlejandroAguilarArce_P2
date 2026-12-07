<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CatalogoReparaciones.aspx.cs" Inherits="Proyecto_final_AlejandroAguilarArce_P2.Presentacion.CatalogoReparaciones" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server"><meta charset="utf-8" /><title>Catalogo de reparaciones</title><style>
    body { background-color: #F5F0E5; }
    input[type="submit"], button { background-color: #A8B18A; color: #3B4A21; border: 1px solid #89936C; padding: 5px 12px; cursor: pointer; }
    input[type="submit"]:hover, button:hover { background-color: #BBC3A2; }
</style>
</head>
<body>
<form id="form1" runat="server">
<h1>Catalogo de reparaciones</h1>
<p><asp:HyperLink ID="lnkMenu" runat="server" NavigateUrl="Menu.aspx">Volver al menu</asp:HyperLink></p>
<hr />
<h2>Datos de la reparacion</h2>
<table>
<tr><td><asp:Label ID="lblReparacionID" runat="server" AssociatedControlID="txtReparacionID" Text="Reparacion ID (consultar/modificar/eliminar):" /></td><td><asp:TextBox ID="txtReparacionID" runat="server" /></td></tr>
<tr><td><asp:Label ID="lblEquipo" runat="server" AssociatedControlID="ddlEquipoID" Text="Equipo:" /></td><td><asp:DropDownList ID="ddlEquipoID" runat="server" /></td></tr>
<tr><td><asp:Label ID="lblFechaSolicitud" runat="server" AssociatedControlID="txtFechaSolicitud" Text="Fecha de solicitud:" /></td><td><asp:TextBox ID="txtFechaSolicitud" runat="server" TextMode="Date" /></td></tr>
<tr><td><asp:Label ID="lblEstado" runat="server" AssociatedControlID="txtEstado" Text="Estado:" /></td><td><asp:TextBox ID="txtEstado" runat="server" MaxLength="50" /></td></tr>
</table>
<p>
<asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" />
<asp:Button ID="btnActualizar" runat="server" Text="Modificar" OnClick="btnActualizar_Click" />
<asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" OnClientClick="return confirm('Desea eliminar esta reparacion?');" />
<asp:Button ID="btnConsultar" runat="server" Text="Consultar" OnClick="btnConsultar_Click" CausesValidation="false" />
</p>
<p><asp:Label ID="lblMensaje" runat="server" /></p>
<hr />
<h2>Reparaciones registradas</h2>
<asp:GridView ID="gvReparaciones" runat="server" AutoGenerateColumns="true" EmptyDataText="No hay reparaciones registradas." />
</form>
</body>
</html>
