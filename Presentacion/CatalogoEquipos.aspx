<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CatalogoEquipos.aspx.cs" Inherits="Proyecto_final_AlejandroAguilarArce_P2.Presentacion.CatalogoEquipos" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server"><meta charset="utf-8" /><title>Catalogo de equipos</title><style>
    body { background-color: #F5F0E5; }
    input[type="submit"], button { background-color: #A8B18A; color: #3B4A21; border: 1px solid #89936C; padding: 5px 12px; cursor: pointer; }
    input[type="submit"]:hover, button:hover { background-color: #BBC3A2; }
</style>
</head>
<body>
<form id="form1" runat="server">
<h1>Catalogo de equipos</h1>
<p><asp:HyperLink ID="lnkMenu" runat="server" NavigateUrl="Menu.aspx">Volver al menu</asp:HyperLink></p>
<hr />
<h2>Datos del equipo</h2>
<table>
<tr><td><asp:Label ID="lblEquipoID" runat="server" AssociatedControlID="txtEquipoID" Text="Equipo ID (consultar/modificar/eliminar):" /></td><td><asp:TextBox ID="txtEquipoID" runat="server" /></td></tr>
<tr><td><asp:Label ID="lblTipoEquipo" runat="server" AssociatedControlID="txtTipoEquipo" Text="Tipo de equipo:" /></td><td><asp:TextBox ID="txtTipoEquipo" runat="server" MaxLength="100" /></td></tr>
<tr><td><asp:Label ID="lblModelo" runat="server" AssociatedControlID="txtModelo" Text="Modelo:" /></td><td><asp:TextBox ID="txtModelo" runat="server" MaxLength="100" /></td></tr>
<tr><td><asp:Label ID="lblUsuarioID" runat="server" AssociatedControlID="txtUsuarioID" Text="Usuario ID:" /></td><td><asp:TextBox ID="txtUsuarioID" runat="server" /></td></tr>
</table>
<p>
<asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" />
<asp:Button ID="btnActualizar" runat="server" Text="Modificar" OnClick="btnActualizar_Click" />
<asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" OnClientClick="return confirm('Desea eliminar este equipo?');" />
<asp:Button ID="btnConsultar" runat="server" Text="Consultar" OnClick="btnConsultar_Click" CausesValidation="false" />
</p>
<p><asp:Label ID="lblMensaje" runat="server" /></p>
<hr />
<h2>Equipos registrados</h2>
<asp:GridView ID="gvEquipos" runat="server" AutoGenerateColumns="true" EmptyDataText="No hay equipos registrados." />
</form>
</body>
</html>
