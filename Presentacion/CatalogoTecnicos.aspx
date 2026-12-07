<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CatalogoTecnicos.aspx.cs" Inherits="Proyecto_final_AlejandroAguilarArce_P2.Presentacion.CatalogoTecnicos" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server"><meta charset="utf-8" /><title>Catalogo de tecnicos</title><style>
    body { background-color: #F5F0E5; }
    input[type="submit"], button { background-color: #A8B18A; color: #3B4A21; border: 1px solid #89936C; padding: 5px 12px; cursor: pointer; }
    input[type="submit"]:hover, button:hover { background-color: #BBC3A2; }
</style>
</head>
<body>
<form id="form1" runat="server">
<h1>Catalogo de tecnicos</h1>
<p><asp:HyperLink ID="lnkMenu" runat="server" NavigateUrl="Menu.aspx">Volver al menu</asp:HyperLink></p>
<hr />
<h2>Datos del tecnico</h2>
<table>
<tr><td><asp:Label ID="lblTecnicoID" runat="server" AssociatedControlID="txtTecnicoID" Text="Tecnico ID (consultar/modificar/eliminar):" /></td><td><asp:TextBox ID="txtTecnicoID" runat="server" /></td></tr>
<tr><td><asp:Label ID="lblNombre" runat="server" AssociatedControlID="txtNombre" Text="Nombre:" /></td><td><asp:TextBox ID="txtNombre" runat="server" MaxLength="100" /></td></tr>
<tr><td><asp:Label ID="lblEspecialidad" runat="server" AssociatedControlID="txtEspecialidad" Text="Especialidad:" /></td><td><asp:TextBox ID="txtEspecialidad" runat="server" MaxLength="100" /></td></tr>
</table>
<p>
<asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" />
<asp:Button ID="btnActualizar" runat="server" Text="Modificar" OnClick="btnActualizar_Click" />
<asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" OnClientClick="return confirm('Desea eliminar este tecnico?');" />
<asp:Button ID="btnConsultar" runat="server" Text="Consultar" OnClick="btnConsultar_Click" CausesValidation="false" />
</p>
<p><asp:Label ID="lblMensaje" runat="server" /></p>
<hr />
<h2>Tecnicos registrados</h2>
<asp:GridView ID="gvTecnicos" runat="server" AutoGenerateColumns="true" EmptyDataText="No hay tecnicos registrados." />
</form>
</body>
</html>
