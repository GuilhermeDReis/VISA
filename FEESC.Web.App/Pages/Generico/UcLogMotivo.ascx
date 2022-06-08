<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcLogMotivo.ascx.cs" Inherits="Visa.Pages.Generico.UcLogMotivo" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<script type="text/javascript">

    function AssumirAnaliseAnaliseDetalhes(idProcesso, idAnaliseSetor) {
        hfDadosMot.Set("idProcesso", idProcesso);
        hfDadosMot.Set("idAnaliseSetor", idAnaliseSetor);
        hfDadosMot.Set("evento", "AssumirAnalise");
        hfDadosMot.Set("callback", "cbConteudoPag.PerformCallback();");
        popupMotivo.Show();
    }

    function ConcederSituacaoLancamento(idProcesso, idLancamento, situacao, callback) {
        hfDadosMot.Set("idProcesso", idProcesso);
        hfDadosMot.Set("idLancamento", idLancamento);
        hfDadosMot.Set("situacao", situacao);
        hfDadosMot.Set("evento", "ConcederSituacaoLancamento");
        hfDadosMot.Set("callback", callback);
        popupMotivo.Show();
    }

    function VoltarAnaliseParaCoordenador(idProcesso, idAnaliseSetor) {
        hfDadosMot.Set("idProcesso", idProcesso);
        hfDadosMot.Set("idAnaliseSetor", idAnaliseSetor);
        hfDadosMot.Set("evento", "VoltarAnaliseParaCoordenador");
        hfDadosMot.Set("callback", "cbConteudoPag.PerformCallback();");
        popupMotivo.Show();
    }

    function EnviarParaOutroFiscalAnaliseDetalhes(idProcesso, idAnaliseSetor, idFiscalEnvio) {
        hfDadosMot.Set("idProcesso", idProcesso);
        hfDadosMot.Set("idAnaliseSetor", idAnaliseSetor);
        hfDadosMot.Set("idFiscalEnvio", idFiscalEnvio);
        hfDadosMot.Set("evento", "EnviarParaOutroFiscal");
        hfDadosMot.Set("callback", "cbConteudoPag.PerformCallback();");
        popupMotivo.Show();
    }

    function AssumirAnalise(idProcesso, idAnaliseSetor, callback) {
        hfDadosMot.Set("idProcesso", idProcesso);
        hfDadosMot.Set("idAnaliseSetor", idAnaliseSetor);
        hfDadosMot.Set("evento", "AssumirAnalise");
        hfDadosMot.Set("callback", callback);
        popupMotivo.Show();
    }

    function AlterarObsAlvaraSanitario(idProcesso, novoTextoAlvObs, callback) {
        hfDadosMot.Set("idProcesso", idProcesso);
        hfDadosMot.Set("novoTextoAlvObs", novoTextoAlvObs);
        hfDadosMot.Set("evento", "AlterarObsAlvaraSanitario");
        hfDadosMot.Set("callback", callback);
        popupMotivo.Show();
    }

    function RetomarAnaliseDocAnaliseDetalhes(idProcesso, idAnaliseSetor) {
        hfDadosMot.Set("idProcesso", idProcesso);
        hfDadosMot.Set("idAnaliseSetor", idAnaliseSetor);
        hfDadosMot.Set("evento", "RetomarAnaliseDoc");
        hfDadosMot.Set("callback", "cbConteudoPag.PerformCallback();");
        popupMotivo.Show();
    }

    function AlterarDataValidade(idProcesso, altDtValNovaData, callback) {
        hfDadosMot.Set("idProcesso", idProcesso);
        hfDadosMot.Set("altDtValNovaData", altDtValNovaData);
        hfDadosMot.Set("evento", "AlterarDataValidade");
        hfDadosMot.Set("callback", callback);
        popupMotivo.Show();
    }

    function ReabrirProcessoVisa(idProcesso, callback) {
        hfDadosMot.Set("idProcesso", idProcesso);
        hfDadosMot.Set("evento", "ReabrirProcessoVisa");
        hfDadosMot.Set("callback", callback);
        popupMotivo.Show();
    }
</script>

<dx:ASPxPopupControl ID="popupMotivo" runat="server" CloseAction="CloseButton" HeaderText="Motivo" Modal="True" Width="550px" ClientInstanceName="popupMotivo" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue">
    <ClientSideEvents PopUp="function(s, e) {
    memoMotivo.SetText('');
}" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxCallbackPanel runat="server" Width="100%" ID="cbpMotivo" ClientInstanceName="cbpMotivo" Theme="MetropolisBlue">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <table width="100%">
                            <tr>
                                <td width="100%">
                                    <dx:ASPxMemo ID="memoMotivo" runat="server" Caption="Motivo" Height="50px" Width="100%" ClientInstanceName="memoMotivo" Theme="MetropolisBlue">
                                        <ValidationSettings ValidationGroup="gpMotivo" Display="Dynamic">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>
                                    </dx:ASPxMemo>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <div align="center">
                                        <dx:ASPxButton ID="btnGravaMotivo" runat="server" Text="Gravar" AutoPostBack="False" ClientInstanceName="btnGravaMotivo" Theme="MetropolisBlue">
                                            <ClientSideEvents Click="function(s, e) {
	if(ASPxClientEdit.ValidateGroup('gpMotivo')) {
        MostrarFLoadingPanel();
        cbEvento.PerformCallback();
    }
}" />
                                        </dx:ASPxButton>
                                        <dx:ASPxCallback ID="cbEvento" runat="server" ClientInstanceName="cbEvento" OnCallback="cbEvento_Callback">
                                            <ClientSideEvents CallbackComplete="function(s, e) {
                                                                                    popupMotivo.Hide();
                                                                                    ApresentarMensagemPopup(s.cpMensagem,'Motivo',250,'info');  
                                                                                    if (hfDadosMot.Get('callback')) {
                                                                                        eval(hfDadosMot.Get('callback'));
                                                                                    }
                                                                                }"
                                                EndCallback="function(s, e) { EsconderFLoadingPanel(); }" />
                                        </dx:ASPxCallback>
                                        <dx:ASPxHiddenField ID="hfDadosMot" runat="server" ClientInstanceName="hfDadosMot">
                                        </dx:ASPxHiddenField>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxCallbackPanel>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>
