<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CatalogoDetallesReparacion.aspx.cs" Inherits="Proyecto_final_AlejandroAguilarArce_P2.Presentacion.CatalogoDetallesReparacion" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server"><meta charset="utf-8" /><title>Catalogo de detalles de reparacion</title><style>
    body { background-color: #F5F0E5; }
    input[type="submit"], button { background-color: #A8B18A; color: #3B4A21; border: 1px solid #89936C; padding: 5px 12px; cursor: pointer; }
    input[type="submit"]:hover, button:hover { background-color: #BBC3A2; }
</style>
</head>
<body>
<form id="form1" runat="server">
<h1>Catalogo de detalles de reparacion</h1>
<p><asp:HyperLink ID="lnkMenu" runat="server" NavigateUrl="Menu.aspx">Volver al menu</asp:HyperLink></p>
<hr />
<h2>Datos del detalle</h2>
<table>
<tr><td><asp:Label ID="lblDetalleID" runat="server" AssociatedControlID="txtDetalleID" Text="Detalle ID (consultar/modificar/eliminar):" /></td><td><asp:TextBox ID="txtDetalleID" runat="server" /></td></tr>
<tr><td><asp:Label ID="lblReparacion" runat="server" AssociatedControlID="ddlReparacionID" Text="Reparacion:" /></td><td><asp:DropDownList ID="ddlReparacionID" runat="server" /></td></tr>
<tr><td><asp:Label ID="lblDescripcion" runat="server" AssociatedControlID="txtDescripcion" Text="Descripcion:" /></td><td><asp:TextBox ID="txtDescripcion" runat="server" TextMode="MultiLine" Rows="3" Columns="40" MaxLength="250" /></td></tr>
<tr><td><asp:Label ID="lblFechaInicio" runat="server" AssociatedControlID="txtFechaInicio" Text="Fecha de inicio:" /></td><td><asp:TextBox ID="txtFechaInicio" runat="server" TextMode="Date" /></td></tr>
<tr><td><asp:Label ID="lblFechaFin" runat="server" AssociatedControlID="txtFechaFin" Text="Fecha de fin (opcional):" /></td><td><asp:TextBox ID="txtFechaFin" runat="server" TextMode="Date" /></td></tr>
</table>
<p>
<asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" />
<asp:Button ID="btnActualizar" runat="server" Text="Modificar" OnClick="btnActualizar_Click" />
<asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" OnClientClick="return confirm('Desea eliminar este detalle?');" />
<asp:Button ID="btnConsultar" runat="server" Text="Consultar" OnClick="btnConsultar_Click" CausesValidation="false" />
</p>
<p><asp:Label ID="lblMensaje" runat="server" /></p>
<hr />
<h2>Detalles registrados</h2>
<asp:GridView ID="gvDetalles" runat="server" AutoGenerateColumns="true" EmptyDataText="No hay detalles registrados." />
</form>
</body>
</html>
