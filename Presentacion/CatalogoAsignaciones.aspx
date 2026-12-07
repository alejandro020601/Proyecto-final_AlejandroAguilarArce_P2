<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CatalogoAsignaciones.aspx.cs" Inherits="Proyecto_final_AlejandroAguilarArce_P2.Presentacion.CatalogoAsignaciones" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server"><meta charset="utf-8" /><title>Catalogo de asignaciones</title><style>
    body { background-color: #F5F0E5; }
    input[type="submit"], button { background-color: #A8B18A; color: #3B4A21; border: 1px solid #89936C; padding: 5px 12px; cursor: pointer; }
    input[type="submit"]:hover, button:hover { background-color: #BBC3A2; }
</style>
</head>
<body>
<form id="form1" runat="server">
<h1>Catalogo de asignaciones</h1>
<p><asp:HyperLink ID="lnkMenu" runat="server" NavigateUrl="Menu.aspx">Volver al menu</asp:HyperLink></p>
<hr />
<h2>Datos de la asignacion</h2>
<table>
<tr><td><asp:Label ID="lblAsignacionID" runat="server" AssociatedControlID="txtAsignacionID" Text="Asignacion ID (consultar/modificar/eliminar):" /></td><td><asp:TextBox ID="txtAsignacionID" runat="server" /></td></tr>
<tr><td><asp:Label ID="lblReparacion" runat="server" AssociatedControlID="ddlReparacionID" Text="Reparacion:" /></td><td><asp:DropDownList ID="ddlReparacionID" runat="server" /></td></tr>
<tr><td><asp:Label ID="lblTecnico" runat="server" AssociatedControlID="ddlTecnicoID" Text="Tecnico:" /></td><td><asp:DropDownList ID="ddlTecnicoID" runat="server" /></td></tr>
<tr><td><asp:Label ID="lblFechaAsignacion" runat="server" AssociatedControlID="txtFechaAsignacion" Text="Fecha de asignacion:" /></td><td><asp:TextBox ID="txtFechaAsignacion" runat="server" TextMode="Date" /></td></tr>
</table>
<p>
<asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" />
<asp:Button ID="btnActualizar" runat="server" Text="Modificar" OnClick="btnActualizar_Click" />
<asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" OnClientClick="return confirm('Desea eliminar esta asignacion?');" />
<asp:Button ID="btnConsultar" runat="server" Text="Consultar" OnClick="btnConsultar_Click" CausesValidation="false" />
</p>
<p><asp:Label ID="lblMensaje" runat="server" /></p>
<hr />
<h2>Asignaciones registradas</h2>
<asp:GridView ID="gvAsignaciones" runat="server" AutoGenerateColumns="true" EmptyDataText="No hay asignaciones registradas." />
</form>
</body>
</html>
