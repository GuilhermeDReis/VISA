<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="SolicitacaoIsencao.aspx.cs" Inherits="Visa.Pages.Administrativo.SolicitacaoIsencao" %>

<%@ MasterType VirtualPath="~/Page.Master" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxCallbackPanel ID="cbpMenuLateral" runat="server" DefaultButton="btnPesquisar" Collapsible="True" FixedPosition="WindowLeft" FixedPositionOverlap="True" Theme="MetropolisBlue" ClientInstanceName="cbpMenuLateral">
        <ClientSideEvents Init="function(s, e) {
	    cbpMenuLateral.Toggle();  
}" />
        <SettingsCollapsing ExpandEffect="PopupToRight">
        </SettingsCollapsing>
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxNavBar ID="nvOpcoes" runat="server" EnableTheming="True" Theme="MetropolisBlue" Width="400px">
                    <ClientSideEvents ItemClick="function(s, e) { 
    if(!hfConcederIsencao.Contains('valor') || !hfConcederIsencao.Get('valor').includes('|'))
        ApresentarMensagemPopup('Selecione ao menos uma linha.', 'Aviso',500, 'aviso');
	else if(e.item.name == 'Conceder')
        popupConcederIsen.Show();
	else if(e.item.name == 'Indeferir')
	    popupIndeferirSolic.Show();
}" />
                    <Groups>
                        <dx:NavBarGroup Text="Filtros" ToolTip="Filtros">
                            <ContentTemplate>
                                <dx:ASPxFormLayout ID="flFiltro" runat="server" Theme="MetropolisBlue" UseDefaultPaddings="False" Width="100%" ClientInstanceName="flFiltro">
                                    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="250" />
                                    <Items>
                                        <dx:LayoutItem Caption="Aguardando parecer" ShowCaption="True" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxRadioButton ID="rbAguardando" Checked="true" GroupName="rblSituacao" runat="server" Theme="MetropolisBlue">
                                                    </dx:ASPxRadioButton>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings VerticalAlign="Middle"></CaptionSettings>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem Caption="Deferido" ShowCaption="True" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxRadioButton ID="rbDeferido" GroupName="rblSituacao" runat="server" Theme="MetropolisBlue">
                                                    </dx:ASPxRadioButton>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings VerticalAlign="Middle"></CaptionSettings>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem Caption="Indeferido" ShowCaption="True" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxRadioButton ID="rbIndeferido" GroupName="rblSituacao" runat="server" Theme="MetropolisBlue">
                                                    </dx:ASPxRadioButton>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings VerticalAlign="Middle"></CaptionSettings>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem ShowCaption="True" VerticalAlign="Middle" Caption="Processo">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxTextBox runat="server" Width="100%" ID="tbProcesso">
                                                    </dx:ASPxTextBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings VerticalAlign="Middle"></CaptionSettings>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem ShowCaption="False" VerticalAlign="Middle" HorizontalAlign="Center">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxButton runat="server" AutoPostBack="False" ClientInstanceName="btnPesquisar" Text="Pesquisar" Theme="MetropolisBlue" Width="30px" Height="20px" ID="btnPesquisar">
                                                        <ClientSideEvents Click="function(s, e) {
                                                                cbpMenuLateral.Toggle(); 
	                                                            gvSolicitacoes.PerformCallback();
}"></ClientSideEvents>
                                                    </dx:ASPxButton>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                    </Items>
                                </dx:ASPxFormLayout>
                            </ContentTemplate>
                        </dx:NavBarGroup>
                        <dx:NavBarGroup Text="Ações">
                            <Items>
                                <dx:NavBarItem Name="Conceder" Text="Conceder isenção aos selecionados" ToolTip="Conceder isenção">
                                    <Image IconID="support_issue_16x16office2013">
                                    </Image>
                                </dx:NavBarItem>
                                <dx:NavBarItem Name="Indeferir" Text="Indeferir pedido dos selecionados" ToolTip="Indeferir pedido">
                                    <Image IconID="actions_deletelist_16x16office2013">
                                    </Image>
                                </dx:NavBarItem>
                            </Items>
                        </dx:NavBarGroup>
                    </Groups>
                </dx:ASPxNavBar>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
    <dx:ASPxCallbackPanel ID="pnGrid" runat="server" Width="100%" ClientInstanceName="pnGrid" Theme="MetropolisBlue">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Font-Bold="True" Font-Size="X-Large" ForeColor="#0072C6" Text="Solicitações de isenção" Theme="MetropolisBlue">
                </dx:ASPxLabel>

                <dx:ASPxGridView ID="gvSolicitacoes" ClientInstanceName="gvSolicitacoes" DataSourceID="FSqlDataSource" runat="server" Theme="MetropolisBlue" Width="100%"
                     SettingsLoadingPanel-Text="Carregando análises de documentação..." Style="margin-top: 0px" OnCustomCallback="gvSolicitacoes_CustomCallback" 
                    KeyFieldName="ID" OnHtmlRowPrepared="gvSolicitacoes_HtmlRowPrepared">
                    <SettingsPager>
                        <PageSizeItemSettings Items="5, 10, 20, 30, 50" Caption="Itens por página:" Visible="True"></PageSizeItemSettings>
                    </SettingsPager>
                    <SettingsLoadingPanel Text="Carregando isenções..."></SettingsLoadingPanel>
                    <Columns>
                        <dx:GridViewDataTextColumn ShowInCustomizationForm="True" VisibleIndex="0" Width="35px">
                            <DataItemTemplate>
                                <div align="center">
                                    <dx:ASPxCheckBox ID="checkBoxSelecionar" runat="server" OnInit="checkBoxSelecionar_Init"></dx:ASPxCheckBox>
                                </div>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn Caption="Data do parecer" FieldName="DATA_PARECER" ShowInCustomizationForm="True" VisibleIndex="3" Width="85px">
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataTextColumn Caption="Observação" FieldName="OBS" ShowInCustomizationForm="True" VisibleIndex="4">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="ID" ShowInCustomizationForm="True" Visible="False" VisibleIndex="6">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Usuário" FieldName="NOME" ShowInCustomizationForm="True" VisibleIndex="7" Width="150px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn ShowInCustomizationForm="True" VisibleIndex="2" Caption="Processo" FieldName="PROCESSO" Width="60px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataComboBoxColumn Caption="Situação" FieldName="SITUACAO" ShowInCustomizationForm="True" VisibleIndex="5" Width="130px">
                            <PropertiesComboBox ValueField="Situacao">
                                <Items>
                                    <dx:ListEditItem Text="Aguardando parecer" Value="0" />
                                    <dx:ListEditItem Text="Deferido" Value="1" />
                                    <dx:ListEditItem Text="Indeferido" Value="2" />
                                </Items>
                            </PropertiesComboBox>
                        </dx:GridViewDataComboBoxColumn>
                        <dx:GridViewDataTextColumn Caption="ID_PROCESSO" FieldName="ID_PROCESSO" ShowInCustomizationForm="True" Visible="False" VisibleIndex="8">
                        </dx:GridViewDataTextColumn>
                         <dx:GridViewDataTextColumn Caption="EH_MEI" FieldName="EH_MEI" ShowInCustomizationForm="True" Visible="False" VisibleIndex="9">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Ação" VisibleIndex="1" Width="16px" Name="Ação">
                            <DataItemTemplate>
                                <dx:ASPxButton RenderMode="Link" OnInit="bntVisualizar_Init" ID="bntVisualizar" runat="server" Text="" AutoPostBack="False" ToolTip="Visualizar em nova aba" CssClass="NoStyle">
                                    <Image IconID="actions_show_16x16office2013" ToolTip="Visualizar processo">
                                    </Image>
                                </dx:ASPxButton>
                            </DataItemTemplate>
                            <CellStyle HorizontalAlign="Center">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <SettingsPager Position="Bottom">
                        <PageSizeItemSettings Items="5, 10, 20, 30, 50" />
                    </SettingsPager>
                </dx:ASPxGridView>
                <div align="right">
                    <table>
                        <tr>
                            <td>
                                <dx:ASPxPanel ID="ASPxPanel5" runat="server" Height="15px" Width="30px" BackColor="#DEFAE7">
                                    <PanelCollection>
                                        <dx:PanelContent runat="server">
                                        </dx:PanelContent>
                                    </PanelCollection>
                                    <Border BorderColor="Black" BorderWidth="1px" />
                                </dx:ASPxPanel>
                            </td>
                            <td>
                                <dx:ASPxLabel Theme="MetropolisBlue" ID="ASPxLabel24" runat="server" Text="Micro Empreendedor Individual (MEI)">
                                </dx:ASPxLabel>
                            </td>
                        </tr>
                    </table>
                </div>
                <table style="margin-top: 5px">
                    <tr>
                        <td>
                            <dx:ASPxButton ID="btnExportPdf" runat="server" Text="Exportar para PDF" Theme="MetropolisBlue" OnClick="btnExportPdf_Click">
                                <Image IconID="actions_deletelist_16x16office2013">
                                </Image>
                            </dx:ASPxButton>
                        </td>
                        <td style="margin-left: 5px">
                            <dx:ASPxButton ID="btnExportExcel" runat="server" Text="Exportar para Excel" OnClick="btnExportExcel_Click" Theme="MetropolisBlue">
                                <Image IconID="export_exporttoxls_16x16office2013">
                                </Image>
                            </dx:ASPxButton>
                        </td>
                    </tr>
                </table>
                <br />
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
    <cc1:FSqlDataSource ID="FSqlDataSource" runat="server"></cc1:FSqlDataSource>
    <dx:ASPxGridViewExporter ID="gdExporter" runat="server" GridViewID="gvSolicitacoes" PaperKind="A4" LeftMargin="0" MaxColumnWidth="250" RightMargin="0">
    </dx:ASPxGridViewExporter>
    <dx:ASPxPopupControl ID="popupIndeferirSolic" ClientInstanceName="popupIndeferirSolic" runat="server" HeaderText="Indeferir solicitação" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="450px">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxMemo ID="memoIndef" runat="server" Caption="Observação" Height="71px" Theme="MetropolisBlue" Width="100%" ClientInstanceName="memoIndef">
                    <CaptionSettings Position="Top" RequiredMark="" />
                    <ValidationSettings ValidationGroup="gpIndeferir" Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </dx:ASPxMemo>
                <div align="center" style="margin: 5px">
                    <dx:ASPxButton ID="ASPxButton2" runat="server" AutoPostBack="False" Text="Salvar" Theme="MetropolisBlue">
                        <ClientSideEvents Click="function(s, e) {
	            if(ASPxClientEdit.ValidateGroup('gpConceder'))
                {
                    cbIndeferir.PerformCallback();
                } 
}" />
                    </dx:ASPxButton>
                    <dx:ASPxCallback ID="cbIndeferir" runat="server" ClientInstanceName="cbIndeferir" OnCallback="cbIndeferir_Callback">
                        <ClientSideEvents CallbackComplete="function(s, e) {
popupIndeferirSolic.Hide();
cbpMenuLateral.Toggle();  
gvSolicitacoes.PerformCallback();
}" />
                    </dx:ASPxCallback>
                </div>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupConcederIsen" ClientInstanceName="popupConcederIsen" runat="server" HeaderText="Conceder isenção" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="450px">
        <ClientSideEvents PopUp="function(s, e) { memoConceder.SetText(''); }" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxRadioButtonList ID="rblLancMotiv" runat="server" EnableTheming="True" RepeatDirection="Horizontal" SelectedIndex="0" Theme="MetropolisBlue" Width="100%" ClientInstanceName="rblLancMotiv">
                    <Paddings PaddingLeft="0px" />
                    <Items>
                        <dx:ListEditItem Selected="True" Text="Isenção Visa" Value="161" />
                        <dx:ListEditItem Text="Isenção LC 1.025/15" Value="481" />
                    </Items>
                    <Border BorderStyle="None" />
                </dx:ASPxRadioButtonList>
                <dx:ASPxMemo ID="memoConceder" runat="server" Height="71px" Width="100%" Caption="Observação" Theme="MetropolisBlue" ClientInstanceName="memoConceder">
                    <CaptionSettings Position="Top" RequiredMark=" " />
                    <ValidationSettings Display="Dynamic" ValidationGroup="gpConceder">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </dx:ASPxMemo>
                <div align="center" style="margin: 5px">
                    <dx:ASPxButton ID="ASPxButton1" runat="server" Text="Salvar" AutoPostBack="False" Theme="MetropolisBlue">
                        <ClientSideEvents Click="function(s, e) {
	                                                 if(ASPxClientEdit.ValidateGroup('gpConceder') && hfConcederIsencao.Contains('valor'))
                                                         cbConceder.PerformCallback(hfConcederIsencao.Get('valor'));
                                                 }" />
                    </dx:ASPxButton>
                    <dx:ASPxCallback ID="cbConceder" runat="server" ClientInstanceName="cbConceder" OnCallback="cbConceder_Callback">
                        <ClientSideEvents CallbackComplete="function(s, e) {
	popupConcederIsen.Hide();
    hfConcederIsencao.Set('valor', '');
cbpMenuLateral.Toggle();  
gvSolicitacoes.PerformCallback();
}" />
                    </dx:ASPxCallback>
                </div>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxHiddenField ID="hfConcederIsencao" ClientInstanceName="hfConcederIsencao" runat="server"></dx:ASPxHiddenField>
</asp:Content>
