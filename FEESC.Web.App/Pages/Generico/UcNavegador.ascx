<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcNavegador.ascx.cs" Inherits="Visa.Pages.Generico.UcNavegador" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<script type="text/javascript">
    var paginaAnterior;
    var proximaPagina;
    function PreencherDadosNavegacao(pagAnt, pagProx, pagAtual,ttpPagAnt, ttpPagProx)
    {
        paginaAnterior = pagAnt;
        proximaPagina = pagProx;
        imgVolta.GetMainElement().title = ttpPagAnt;
        imgAvanca.GetMainElement().title = ttpPagProx;
        lbPagina.SetText(pagAtual);
    }
</script>
<div style="width:100%;">
    <table style="width:100%;">
        <tr>
            <td>
                <dx:ASPxImage Cursor="pointer" ID="imgVolta" ClientInstanceName="imgVolta" runat="server" ImageUrl="~/Images/Backward_16x16.png">
                    <EmptyImage IconID="navigation_backward_16x16office2013">
                    </EmptyImage>
                    <ClientSideEvents Click="function(s, e) {
	location.replace(paginaAnterior); 
}"></ClientSideEvents>
                </dx:ASPxImage>
            </td>
            <td align="center">
                <dx:ASPxLabel Style="margin-right: 5px; margin-left: 5px;" ID="lbPagina" runat="server" ClientInstanceName="lbPagina" Theme="MetropolisBlue" Font-Bold="True">
                </dx:ASPxLabel>
            </td>
            <td align="right">
                <dx:ASPxImage Cursor="pointer" ID="imgAvanca" ClientInstanceName="imgAvanca" runat="server" ImageUrl="~/Images/Forward_16x16.png">
                    <EmptyImage IconID="navigation_forward_16x16office2013">
                    </EmptyImage>
                    <ClientSideEvents Click="function(s, e) {
	location.replace(proximaPagina); 
}"></ClientSideEvents>
                </dx:ASPxImage>
            </td>
        </tr>
    </table>
</div>
