<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CatalogoUsuarios.aspx.cs" Inherits="Proyecto_final_AlejandroAguilarArce_P2.Presentacion.CatalogoUsuarios" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server"><meta charset="utf-8" /><title>Catalogo de usuarios</title><style>
    body { background-color: #F5F0E5; }
    input[type="submit"], button { background-color: #A8B18A; color: #3B4A21; border: 1px solid #89936C; padding: 5px 12px; cursor: pointer; }
    input[type="submit"]:hover, button:hover { background-color: #BBC3A2; }
</style>
</head>
<body>
<form id="form1" runat="server">
<h1>Catalogo de usuarios</h1>
<p><asp:HyperLink ID="lnkMenu" runat="server" NavigateUrl="Menu.aspx">Volver al menu</asp:HyperLink></p>
<hr />
<h2>Datos del usuario</h2>
<table>
<tr><td><asp:Label ID="lblUsuarioID" runat="server" AssociatedControlID="txtUsuarioID" Text="Usuario ID (consultar/modificar/eliminar):" /></td><td><asp:TextBox ID="txtUsuarioID" runat="server" /></td></tr>
<tr><td><asp:Label ID="lblNombre" runat="server" AssociatedControlID="txtNombre" Text="Nombre:" /></td><td><asp:TextBox ID="txtNombre" runat="server" MaxLength="100" /></td></tr>
<tr><td><asp:Label ID="lblCorreoElectronico" runat="server" AssociatedControlID="txtCorreoElectronico" Text="Correo electronico:" /></td><td><asp:TextBox ID="txtCorreoElectronico" runat="server" TextMode="Email" MaxLength="100" /></td></tr>
<tr><td><asp:Label ID="lblTelefono" runat="server" AssociatedControlID="txtTelefono" Text="Telefono:" /></td><td><asp:TextBox ID="txtTelefono" runat="server" MaxLength="20" /></td></tr>
<tr><td><asp:Label ID="lblClave" runat="server" AssociatedControlID="txtClave" Text="Contrasena:" /></td><td><asp:TextBox ID="txtClave" runat="server" TextMode="Password" MaxLength="50" /></td></tr>
</table>
<p>
<asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" />
<asp:Button ID="btnActualizar" runat="server" Text="Modificar" OnClick="btnActualizar_Click" />
<asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" OnClientClick="return confirm('Desea eliminar este usuario?');" />
<asp:Button ID="btnConsultar" runat="server" Text="Consultar" OnClick="btnConsultar_Click" CausesValidation="false" />
</p>
<p><asp:Label ID="lblMensaje" runat="server" /></p>
<hr />
<h2>Usuarios registrados</h2>
<asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="true" EmptyDataText="No hay usuarios registrados." />
</form>
</body>
</html>
