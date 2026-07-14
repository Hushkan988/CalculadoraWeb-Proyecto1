<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="calculadoraWeb.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Calculadora Web</title>
    <link href="https://fonts.googleapis.com/css2?family=Orbitron:wght@500;700&family=Roboto:wght@400;500;700&display=swap" rel="stylesheet">
    <style>
    * {
        box-sizing: border-box;
    }

    body {
        font-family: 'Roboto', Arial, Helvetica, sans-serif;
        background: #3a3d42;
        display: flex;
        justify-content: center;
        align-items: center;
        height: 100vh;
        margin: 0;
    }

    form {
        background: #55585e;
        padding: 28px;
        border-radius: 20px;
        box-shadow: 0 10px 30px rgba(0,0,0,0.4);
        width: 450px;
    }

    h1 {
        text-align: center;
        color: #f0f0f0;
        font-family: 'Orbitron', 'Roboto', sans-serif;
        font-size: 22px;
        letter-spacing: 1px;
        margin: 0 0 20px 0;
    }

    #lresultado {
        display: block;
        background: #1e2023;
        color: #9D4EDD;
        font-family: 'Orbitron', 'Consolas', monospace;
        font-size: 28px;
        font-weight: 700;
        text-align: right;
        padding: 18px 14px;
        border-radius: 10px;
        min-height: 34px;
        margin-bottom: 18px;
        box-shadow: inset 0 2px 6px rgba(0,0,0,0.5);
        letter-spacing: 1px;
        word-break: break-all;
    }

    label.numlabel {
        display: block;
        color: #cfd2d6;
        font-size: 13px;
        margin-bottom: 4px;
        margin-top: 12px;
    }

    input[type="text"] {
        width: 100%;
        padding: 12px 10px;
        border: none;
        border-radius: 8px;
        background: #d9dbdd;
        font-family: 'Orbitron', 'Consolas', monospace;
        font-size: 18px;
        color: #1e2023;
        box-sizing: border-box;
    }

    input[type="text"]:focus {
        outline: 2px solid #7CFC98;
    }

    .operaciones {
        display: grid;
        grid-template-columns: 1fr 1fr;
        gap: 8px;
        margin-top: 18px;
        margin-bottom: 6px;
    }

    .op-check {
        background: #45484d;
        border-radius: 8px;
        padding: 8px 6px;
        text-align: center;
    }

    .op-check input[type="checkbox"] {
        accent-color: #9D4EDD;
        width: 16px;
        height: 16px;
        vertical-align: middle;
        margin-right: 6px;
    }

    .op-check label {
        color: #f0f0f0;
        font-size: 13px;
        vertical-align: middle;
    }

    .nota {
        color: #9a9da2;
        font-size: 11px;
        margin-top: 8px;
        line-height: 1.4;
    }

    .botones {
        display: grid;
        grid-template-columns: 1fr 1fr;
        gap: 8px;
        margin-top: 18px;
    }

    input[type="submit"],
    input[type="button"] {
        width: 100%;
        border: none;
        padding: 13px;
        border-radius: 10px;
        cursor: pointer;
        font-size: 15px;
        font-weight: 700;
        font-family: 'Orbitron', 'Roboto', sans-serif;
        letter-spacing: 0.5px;
    }

    input[type="submit"] {
        background: #9D4EDD;
        color: #1e2023;
    }

    input[type="submit"]:hover {
        background: #9D4EDD;
    }

    input[type="button"] {
        background: #6e7178;
        color: #f0f0f0;
    }

    input[type="button"]:hover {
        background: #808388;
    }
</style>
</head>
<body>
    
    <form id="form1" runat="server">
        <h1>Calculadora Web</h1>

        <asp:Label ID="lresultado" runat="server" Text="0"></asp:Label>

        <label class="numlabel" for="tnumero1">Número 1</label>
        <asp:TextBox ID="tnumero1" runat="server"></asp:TextBox>

        <label class="numlabel" for="tnumero2">Número 2</label>
        <asp:TextBox ID="tnumero2" runat="server"></asp:TextBox>

        <div class="operaciones">
            <div class="op-check">
                <asp:CheckBox ID="csuma" Text="Suma" runat="server" />
            </div>
            <div class="op-check">
                <asp:CheckBox ID="cresta" Text="Resta" runat="server" />
            </div>
            <div class="op-check">
                <asp:CheckBox ID="cmultiplicacion" Text="Multiplicación" runat="server" />
            </div>
            <div class="op-check">
                <asp:CheckBox ID="cdivision" Text="División" runat="server" />
            </div>
            <div class="op-check">
                <asp:CheckBox ID="cpotencia2" Text="Potencia²" runat="server" />
            </div>
            <div class="op-check">
                <asp:CheckBox ID="cpotencia3" Text="Potencia³" runat="server" />
            </div>
            <div class="op-check">
                <asp:CheckBox ID="craiz" Text="Raíz cuadrada" runat="server" />
            </div>
            <div class="op-check">
                <asp:CheckBox ID="cfactorial" Text="Factorial" runat="server" />
            </div>
            <div class="op-check">
                <asp:CheckBox ID="cfibonacci" Text="Fibonacci" runat="server" />
            </div>
        </div>

        <p class="nota">Potencia², Potencia³, Raíz, Factorial y Fibonacci solo usan <strong>Número 1</strong>.</p>

        <div class="botones">
            <asp:Button ID="boton" runat="server" Text="Calcular" OnClick="boton_Click" />
            <asp:Button ID="botonLimpiar" runat="server" Text="Limpiar" OnClick="botonLimpiar_Click" CausesValidation="False" />
        </div>
    </form>
</body>
</html>
