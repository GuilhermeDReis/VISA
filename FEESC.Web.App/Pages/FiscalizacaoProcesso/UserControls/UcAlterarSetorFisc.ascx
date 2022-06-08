<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcAlterarSetorFisc.ascx.cs" Inherits="Visa.Pages.FiscalizacaoProcesso.UserControls.UcAlterarSetorFisc" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<div>
    <dx:ASPxHyperLink ID="hlAlterarSetor" runat="server" Cursor="pointer" Text="Alterar setor" Theme="MetropolisBlue">
        <ClientSideEvents Click="function(s, e) {
				cbxSetoresAnalise.PerformCallback();
			popupAlteraSetor.Show();
}" />
    </dx:ASPxHyperLink>
</div>

<dx:ASPxPopupControl ID="popupAlteraSetor" runat="server" Theme="MetropolisBlue" Width="400px" ClientInstanceName="popupAlteraSetor" HeaderText="Alterar setor" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <table>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel13" runat="server" Text="Setor: " Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="cbxSetoresAnalise" runat="server" Theme="MetropolisBlue" Width="300px" ClientInstanceName="cbxSetoresAnalise" DataSourceID="odsSetores" OnCallback="cbxSetoresAnalise_Callback" SelectedIndex="0" TextField="Descricao" ValueField="Id">
                        </dx:ASPxComboBox>
                        <asp:ObjectDataSource ID="odsSetores" runat="server" DataObjectTypeName="FEESC.Model.CDL.Fluxo.SwFiscSetorCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaSetoresVisa" TypeName="FEESC.Model.BLL.Fluxo.SwFiscSetorBLL" UpdateMethod="Update"></asp:ObjectDataSource>
                    </td>
                </tr>
            </table>
            <div align="center">
                <dx:ASPxButton ID="ASPxButton3" runat="server" AutoPostBack="False" Text="Alterar" Theme="MetropolisBlue">
                    <ClientSideEvents Click="function(s, e) {
	cbAlteraSetor.PerformCallback();
}" />
                </dx:ASPxButton>
                <dx:ASPxCallback ID="cbAlteraSetor" runat="server" ClientInstanceName="cbAlteraSetor" OnCallback="cbAlteraSetor_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
	popupAlteraSetor.Hide();
    cbConteudoPag.PerformCallback();

	if(s.cpMensagemErro != null)
        ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',250,'erro');
	else if(s.cpMensagem != null)
        ApresentarMensagemPopup(s.cpMensagem,'Mensagem',250,'ok');

	s.cpMensagem = null;
	s.cpMensagemErro = null;
}" />
                </dx:ASPxCallback>
            </div>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>