<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcAnaliseParecer.ascx.cs" Inherits="Visa.Pages.EmitirProcesso.UserControl.UcAnaliseParecer" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<style>
    table.dxrpControl_MetropolisBlue {
        border-bottom-style: none;
        border-top-style: none;
    }
</style>
<dx:ASPxCallbackPanel ID="cbpAnaliseParecer" ClientInstanceName="cbpAnaliseParecer" OnCallback="cbpAnaliseParecer_Callback" runat="server" Width="100%">
    <PanelCollection>
        <dx:PanelContent>
            <dx:ASPxRoundPanel ID="rbAnaliseParecer" runat="server" OnInit="rbAnaliseParecer_Init" ClientInstanceName="rbAnaliseParecer" HeaderText="Análise de parecer" ShowCollapseButton="true" Theme="MetropolisBlue" Width="100%">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxGridView ID="gvAnaliseParecer" runat="server" AutoGenerateColumns="False" DataSourceID="odsFiscSetores" EnableTheming="True" Theme="MetropolisBlue" Width="100%" ClientInstanceName="gvAnaliseParecer" KeyFieldName="Id">
                            <ClientSideEvents CustomButtonClick="function(s, e) {
    cbpAnaliseParecer.PerformCallback();

	if(e.buttonID == &quot;btnAprova&quot;)
		cbAcaoAnaliseParecer.PerformCallback('aprovar;' + s.GetRowKey(e.visibleIndex));
	else if(e.buttonID == &quot;btnReprovar&quot;)
{
		popupObsIndeferimento.Show();
		hfIdAnalise.Set(&quot;idFiscSetor&quot;, s.GetRowKey(e.visibleIndex));
}
else if(e.buttonID == &quot;btnComent&quot;)
{
cbpComent.PerformCallback(s.GetRowKey(e.visibleIndex));
popupComent.Show();
}
}" />
                            <Columns>
                                <dx:GridViewDataDateColumn Caption="Data inclusão" FieldName="DataInclusão" ShowInCustomizationForm="True" VisibleIndex="0" Width="80px">
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataDateColumn Caption="Data conclusão" FieldName="DataConclusao" ShowInCustomizationForm="True" VisibleIndex="1" Width="80px">
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataTextColumn FieldName="Parecer" ShowInCustomizationForm="True" VisibleIndex="4">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataDateColumn FieldName="DataParecer" ShowInCustomizationForm="True" VisibleIndex="3" Width="80px">
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataDateColumn FieldName="DataDeferimento" ShowInCustomizationForm="True" VisibleIndex="2" Width="80px">
                                </dx:GridViewDataDateColumn>
                                <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="7">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Setor" FieldName="Setor.Descricao" ShowInCustomizationForm="True" VisibleIndex="5" Width="125px">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewCommandColumn ButtonType="Image" Caption="Ações" ShowInCustomizationForm="True" VisibleIndex="8" Width="50px">
                                    <CustomButtons>
                                        <dx:GridViewCommandColumnCustomButton ID="btnAprova">
                                            <Image IconID="actions_apply_16x16office2013" ToolTip="Aprovar">
                                            </Image>
                                        </dx:GridViewCommandColumnCustomButton>
                                        <dx:GridViewCommandColumnCustomButton ID="btnReprovar">
                                            <Image IconID="actions_cancel_16x16office2013" ToolTip="Reprovar">
                                            </Image>
                                        </dx:GridViewCommandColumnCustomButton>
                                        <dx:GridViewCommandColumnCustomButton ID="btnComent">
                                            <Image IconID="edit_edit_16x16office2013" ToolTip="Alterar comentário">
                                            </Image>
                                        </dx:GridViewCommandColumnCustomButton>
                                    </CustomButtons>
                                </dx:GridViewCommandColumn>
                                <dx:GridViewDataComboBoxColumn Caption="Status" FieldName="Status" ShowInCustomizationForm="True" VisibleIndex="6" Width="120px">
                                    <PropertiesComboBox Spacing="0" ValueType="System.Int32">
                                        <Items>
                                            <dx:ListEditItem Text="Aguardando envio para fiscal" Value="0" />
                                            <dx:ListEditItem Text="Enviado para o fiscal" Value="1" />
                                            <dx:ListEditItem Text="Aguardando aprovação do coordenador" Value="2" />
                                            <dx:ListEditItem Text="Deferido pelo coordenador" Value="3" />
                                            <dx:ListEditItem Text="Indeferido pelo coordenador" Value="4" />
                                            <dx:ListEditItem Text="Deferido pelo setor administrativo" Value="5" />
                                            <dx:ListEditItem Text="Indeferido pelo setor administrativo" Value="6" />
                                        </Items>
                                    </PropertiesComboBox>
                                </dx:GridViewDataComboBoxColumn>
                            </Columns>
                        </dx:ASPxGridView>
                        <asp:ObjectDataSource ID="odsFiscSetores" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsFiscalizacaoSetorCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaFiscSetoresAtuaisDaFiscalizacao" TypeName="FEESC.Model.BLL.Visa.VsFiscalizacaoSetorBLL" UpdateMethod="Update" OnSelecting="odsFiscSetores_Selecting">
                            <SelectParameters>
                                <asp:Parameter Name="idFisc" Type="Int32" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                        <dx:ASPxCallback ID="cbAcaoAnaliseParecer" runat="server" ClientInstanceName="cbAcaoAnaliseParecer" OnCallback="cbAcaoAnaliseParecer_Callback">
                            <ClientSideEvents CallbackComplete="function(s,e) {
                        cbConteudoPag.PerformCallback();
                    }" />
                        </dx:ASPxCallback>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxRoundPanel>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxCallbackPanel>


<dx:ASPxPopupControl ID="popupObsIndeferimento" runat="server" CloseAction="CloseButton" HeaderText="Observação do indeferimento" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="611px" ClientInstanceName="popupObsIndeferimento" Height="172px">
    <ClientSideEvents PopUp="function(s, e) {
	btnSalvarObsIndef.SetVisible(false);	
	memoObsIndef.SetValue(&quot;&quot;);
}" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxMemo ID="memoObsIndef" runat="server" Height="71px" Theme="MetropolisBlue" Width="100%" ClientInstanceName="memoObsIndef">
                <ClientSideEvents KeyUp="function(s, e) {
btnSalvarObsIndef.SetVisible(true);	
}" />
            </dx:ASPxMemo>
            <div align="center">
                <dx:ASPxButton ID="btnSalvarObsIndef" Style="margin-top: 5px; margin-left: auto; margin-right: auto" runat="server" Text="Salvar" AutoPostBack="False" HorizontalAlign="Center" Theme="MetropolisBlue" ClientInstanceName="btnSalvarObsIndef" ClientVisible="True" >
                    <ClientSideEvents Click="function(s, e) {
	cbAcaoAnaliseParecer.PerformCallback('reprovar;' + hfIdAnalise.Get(&quot;idFiscSetor&quot;));
	popupObsIndeferimento.Hide();
}" />
                </dx:ASPxButton>
            </div>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>
<dx:ASPxHiddenField ID="hfIdAnalise" runat="server" ClientInstanceName="hfIdAnalise">
</dx:ASPxHiddenField>

<dx:ASPxPopupControl ID="popupComent" runat="server" HeaderText="Comentário da fiscalização" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="450px" ClientInstanceName="popupComent">
        <ClientSideEvents PopUp="function(s, e) {
	btnSalvarComent.SetVisible(false);	
	memoComent.SetValue(&quot;&quot;);
}" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxCallbackPanel ID="cbpComent" runat="server" Width="100%" ClientInstanceName="cbpComent" OnCallback="cbpComent_Callback">
                <ClientSideEvents EndCallback="function(s, e) {
	popupComent.Hide();
    gvAnaliseParecer.PerformCallback();
    }" />
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxMemo ID="memoComent" ClientInstanceName="memoComent" runat="server" Height="71px" Width="100%">
                            <ClientSideEvents KeyUp="function(s, e) {
                                btnSalvarObsIndef.SetVisible(true);	
                            }" />
                        </dx:ASPxMemo>
                        <div align="center">
                            <dx:ASPxButton ID="btnSalvarComent" runat="server" AutoPostBack="False" ClientInstanceName="btnSalvarObsIndef" ClientVisible="False" HorizontalAlign="Center" Style="margin-top: 5px; margin-left: auto; margin-right: auto" Text="Salvar" Theme="MetropolisBlue">
                                <ClientSideEvents Click="function(s, e) {
	cbMudaComent.PerformCallback();
}" />
                            </dx:ASPxButton>
                            <dx:ASPxCallback ID="cbMudaComent" runat="server" ClientInstanceName="cbMudaComent" OnCallback="cbMudaComent_Callback">
                            </dx:ASPxCallback>
                            <dx:ASPxHiddenField ID="hfComent" runat="server" ClientInstanceName="hfComent">
                            </dx:ASPxHiddenField>
                        </div>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxCallbackPanel>

        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>


