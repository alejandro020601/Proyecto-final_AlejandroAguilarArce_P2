<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Proyecto_final_AlejandroAguilarArce_P2.Login" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Iniciar sesion</title>
<style>
    body { background-color: #F5F0E5; }
    input[type="submit"], button { background-color: #A8B18A; color: #3B4A21; border: 1px solid #89936C; padding: 5px 12px; cursor: pointer; }
    input[type="submit"]:hover, button:hover { background-color: #BBC3A2; }
</style>
</head>
<body>
    <form id="form1" runat="server">
        <h1>Sistema de reparacion de equipos</h1>
        <h2>Iniciar sesion</h2>
        <p>
            <asp:Label ID="lblCorreo" runat="server" AssociatedControlID="txtCorreoElectronico" Text="Correo electronico:" />
            <asp:TextBox ID="txtCorreoElectronico" runat="server" TextMode="Email" MaxLength="100" />
        </p>
        <p>
            <asp:Label ID="lblClave" runat="server" AssociatedControlID="txtClave" Text="Contrasena:" />
            <asp:TextBox ID="txtClave" runat="server" TextMode="Password" MaxLength="50" />
        </p>
        <p><asp:Button ID="btnIngresar" runat="server" Text="Ingresar" OnClick="btnIngresar_Click" /></p>
        <p><asp:Label ID="lblMensaje" runat="server" /></p>
    </form>
</body>
</html>
