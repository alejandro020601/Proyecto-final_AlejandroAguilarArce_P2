<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Menu.aspx.cs" Inherits="Proyecto_final_AlejandroAguilarArce_P2.Presentacion.Menu" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Menu principal</title>
<style>
    body { background-color: #F5F0E5; }
    input[type="submit"], button { background-color: #A8B18A; color: #3B4A21; border: 1px solid #89936C; padding: 5px 12px; cursor: pointer; }
    input[type="submit"]:hover, button:hover { background-color: #BBC3A2; }
</style>
</head>
<body>
    <form id="form1" runat="server">
        <h1>Sistema de reparacion de equipos</h1>
        <p><asp:Label ID="lblUsuario" runat="server" /></p>
        <p><asp:Button ID="btnCerrarSesion" runat="server" Text="Cerrar sesion" OnClick="btnCerrarSesion_Click" /></p>
        <hr />
        <h2>Catalogos</h2>
        <ul>
            <li><asp:HyperLink ID="lnkUsuarios" runat="server" NavigateUrl="CatalogoUsuarios.aspx">Usuarios</asp:HyperLink></li>
            <li><asp:HyperLink ID="lnkEquipos" runat="server" NavigateUrl="CatalogoEquipos.aspx">Equipos</asp:HyperLink></li>
            <li><asp:HyperLink ID="lnkTecnicos" runat="server" NavigateUrl="CatalogoTecnicos.aspx">Tecnicos</asp:HyperLink></li>
            <li><asp:HyperLink ID="lnkReparaciones" runat="server" NavigateUrl="CatalogoReparaciones.aspx">Reparaciones</asp:HyperLink></li>
            <li><asp:HyperLink ID="lnkDetalles" runat="server" NavigateUrl="CatalogoDetallesReparacion.aspx">Detalles de reparacion</asp:HyperLink></li>
            <li><asp:HyperLink ID="lnkAsignaciones" runat="server" NavigateUrl="CatalogoAsignaciones.aspx">Asignaciones</asp:HyperLink></li>
        </ul>
    </form>
</body>
</html>
