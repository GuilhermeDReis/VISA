<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcFiscaisFiscalizacao.ascx.cs" Inherits="Visa.Pages.FiscalizacaoProcesso.UserControls.UcFiscaisFiscalizacao" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<style>
    table.dxrpControl_MetropolisBlue {
        border-bottom-style: none;
        border-top-style: none;
    }
</style>
<dx:ASPxHyperLink runat="server" Text="Visualizar fiscais" Cursor="pointer" Theme="MetropolisBlue" Font-Bold="True" ID="hlEnvioParaFiscais" OnLoad="hlEnvioParaFiscais_Load">
    <ClientSideEvents Click="function(s, e) {
	popupFiscFiscais.Show();
}"></ClientSideEvents>
</dx:ASPxHyperLink>

<dx:ASPxPopupControl ID="popupFiscFiscais" runat="server" HeaderText="Fiscais" Theme="MetropolisBlue" Width="650px" AllowCollapsingByHeaderClick="True" ClientInstanceName="popupFiscFiscais" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
    <ClientSideEvents PopUp="function(s, e) {
	cbpFiscaisFiscalizacao.PerformCallback();
}"></ClientSideEvents>
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxCallbackPanel ID="cbpFiscaisFiscalizacao" runat="server" Width="100%" ClientInstanceName="cbpFiscaisFiscalizacao" OnCallback="cbpFiscaisFiscalizacao_Callback" Theme="MetropolisBlue">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxCheckBoxList ID="cblListaFiscais" runat="server" ClientInstanceName="cblListaFiscais" DataSourceID="odsFiscaisPorSetor" EnableTheming="True" RepeatColumns="3" Theme="MetropolisBlue" Width="100%" TextField="Fiscal.Usuario.Nome" ValueField="Fiscal.Id" ValueType="System.Int32" OnDataBound="cblListaFiscais_DataBound">
                            <ClientSideEvents SelectedIndexChanged="function(s, e) {
	btnSalvarFiscais.SetVisible(true);
btnCancelarFiscais.SetVisible(true);
}" />
                        </dx:ASPxCheckBoxList>
                        <div align="center">
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxButton ID="btnSalvarFiscais" runat="server" AutoPostBack="False" Text="Salvar" Theme="MetropolisBlue" ClientInstanceName="btnSalvarFiscais" ClientVisible="False" Width="65px">
                                            <ClientSideEvents Click="function(s, e) {
cbSalvarFiscais.PerformCallback();	
}" />
                                        </dx:ASPxButton>
                                    </td>
                                    <td>

                                        <dx:ASPxButton ID="btnCancelarFiscais" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" ClientInstanceName="btnCancelarFiscais" ClientVisible="False" Width="65px">
                                            <ClientSideEvents Click="function(s, e) {
	popupFiscFiscais.Hide();	
}" />
                                        </dx:ASPxButton>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <asp:ObjectDataSource ID="odsFiscaisPorSetor" runat="server" OnSelecting="odsFiscaisPorSetor_Selecting" SelectMethod="RetornaFiscalSetor" TypeName="FEESC.Model.BLL.Fluxo.SwFiscFiscalSetorBLL">
                            <SelectParameters>
                                <asp:Parameter Name="idSetor" Type="Int32" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                        <dx:ASPxCallback ID="cbSalvarFiscais" runat="server" OnCallback="cbSalvarFiscais_Callback" ClientInstanceName="cbSalvarFiscais">
                            <ClientSideEvents CallbackComplete="function(s, e) {
	popupFiscFiscais.Hide();
    cbConteudoPag.PerformCallback();

    if(s.cpMensagemErro != null)
        ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',300,'erro');
	else if(s.cpMensagem != null)
        ApresentarMensagemPopup(s.cpMensagem,'Mensagem',300,'ok');

	s.cpMensagem = null;
	s.cpMensagemErro = null;
}" />
                        </dx:ASPxCallback>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxCallbackPanel>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>



