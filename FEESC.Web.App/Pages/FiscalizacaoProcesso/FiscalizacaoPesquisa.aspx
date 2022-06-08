<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="FiscalizacaoPesquisa.aspx.cs" Inherits="Visa.Pages.FiscalizacaoProcesso.FiscalizacaoPesquisa" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <%--Tela consulta de Fiscalizações--%>

    <dx:ASPxCallbackPanel ID="cbpMenuLateral" DefaultButton="btnPesquisar" runat="server" Collapsible="True" FixedPosition="WindowLeft" FixedPositionOverlap="True" Theme="MetropolisBlue" ClientInstanceName="cbpMenuLateral" OnCallback="cbpMenuLateral_Callback">
        <ClientSideEvents Init="function(s, e) {
	    cbpMenuLateral.Toggle(); 
}" />
        <SettingsCollapsing ExpandEffect="PopupToRight">
        </SettingsCollapsing>
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxNavBar ID="nvOpcoes" runat="server" EnableTheming="True" Theme="MetropolisBlue" Width="350px">
                    <Groups>
                        <dx:NavBarGroup Text="Filtros" ToolTip="Filtros">
                            <ContentTemplate>
                                <asp:ObjectDataSource ID="odsBairros" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.BairroBLL">
                                    <SelectParameters>
                                        <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String" />
                                    </SelectParameters>
                                </asp:ObjectDataSource>
                                <asp:ObjectDataSource ID="odsSetoresUsuario" runat="server" OnSelecting="odsSetoresUsuario_Selecting" SelectMethod="RetornaTodosSetoresPorUsuario" TypeName="FEESC.Model.BLL.Fluxo.SwFiscSetorBLL">
                                    <SelectParameters>
                                        <asp:Parameter Name="idUsuario" Type="Int32" />
                                        <asp:Parameter Name="idFiscal" Type="Int32" />
                                    </SelectParameters>
                                </asp:ObjectDataSource>
                                <asp:ObjectDataSource ID="odsFiscal" runat="server" OnSelecting="odsFiscal_Selecting" SelectMethod="RetornaFiscalSetor" TypeName="FEESC.Model.BLL.Fluxo.SwFiscFiscalSetorBLL">
                                    <SelectParameters>
                                        <asp:Parameter Name="idSetor" Type="Int32" />
                                    </SelectParameters>
                                </asp:ObjectDataSource>
                                <asp:ObjectDataSource ID="odsAtos" runat="server" OnSelecting="odsAtos_Selecting" SelectMethod="SelectAtosPorSetorVisaAlvara" TypeName="FEESC.Model.BLL.Visa.AtoBLL">
                                    <SelectParameters>
                                        <asp:Parameter Name="idSetor" Type="Int32" />
                                    </SelectParameters>
                                </asp:ObjectDataSource>
                                <dx:ASPxFormLayout ID="flFiltro" runat="server" Theme="MetropolisBlue" UseDefaultPaddings="False" Width="100%" ClientInstanceName="flFiltro">
                                    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="250" />
                                    <Items>
                                        <dx:LayoutItem Caption="Situação" ShowCaption="True" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxRadioButtonList ID="rblSituacao" ClientInstanceName="rblSituacao" Border-BorderStyle="None" OnInit="rblSituacao_Init" Width="100%" runat="server" Theme="MetropolisBlue" ValueType="System.Int32" SelectedIndex="0">
                                                        <ClientSideEvents SelectedIndexChanged="function(s, e) {
    cbpMenuLateral.SetLoadingPanelText('Carregando fiscais e atos');
    cbpMenuLateral.PerformCallback();
    if(rblSituacao.GetValue() == 0) cbFiscais.SetSelectedIndex(-1);
}"></ClientSideEvents>
                                                        <Items>
                                                            <dx:ListEditItem Text="Aguardando envio para fiscais" Value="0" Selected="true"></dx:ListEditItem>
                                                            <dx:ListEditItem Text="Enviadas para fiscais" Value="1"></dx:ListEditItem>
                                                            <dx:ListEditItem Text="Aguardando an&#225;lise do coordenador" Value="2"></dx:ListEditItem>
                                                            <dx:ListEditItem Text="Indeferidos pelo setor administrativo" Value="6"></dx:ListEditItem>
                                                            <dx:ListEditItem Text="Todos Processos" Value="99"></dx:ListEditItem>
                                                        </Items>
                                                        <Border BorderStyle="None" />
                                                    </dx:ASPxRadioButtonList>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings Location="Top"></CaptionSettings>
                                        </dx:LayoutItem>


                                        <dx:LayoutItem Caption="Somente processos reenviados para o fiscal" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxCheckBox ID="cbSomenteProcReenviados" Theme="MetropolisBlue" runat="server"></dx:ASPxCheckBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem Caption="Setor" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxComboBox ID="cbSetor" DataSourceID="odsSetoresUsuario" ValueType="System.Int32" ValueField="Id" TextField="Descricao" Theme="MetropolisBlue" Width="200px" runat="server" SelectedIndex="0">
                                                        <ClientSideEvents SelectedIndexChanged="function(s, e) {
    cbpMenuLateral.SetLoadingPanelText('Carregando fiscais e atos');
    cbFiscais.Clear();
    tkAtos.Clear();
	cbpMenuLateral.PerformCallback();
}"></ClientSideEvents>
                                                        <ClearButton DisplayMode="Never"></ClearButton>
                                                    </dx:ASPxComboBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem Caption="Atos:" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxTokenBox ID="tkAtos" runat="server" Width="200px" AllowCustomTokens="False" ClientInstanceName="tkAtos" DataSourceID="odsAtos" IncrementalFilteringMode="Contains" TextField="CodigoDesc" ValueField="Id" Theme="MetropolisBlue" ItemValueType="System.Int32" ValueSeparator=";"></dx:ASPxTokenBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem Caption="Fiscal" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxComboBox ID="cbFiscais" ClientEnabled="false" ValueField="Fiscal.Id" TextField="Fiscal" ClientInstanceName="cbFiscais" DataSourceID="odsFiscal" Theme="MetropolisBlue" Width="200px" runat="server" OnCallback="cbFiscais_Callback" OnDataBound="cbFiscais_DataBound">
                                                        <ClearButton DisplayMode="OnHover"></ClearButton>
                                                    </dx:ASPxComboBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem Caption="Bairro" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxComboBox ID="cbBairros" DataSourceID="odsBairros" ValueType="System.Int32" ValueField="Id" TextField="Descricao" Theme="MetropolisBlue" Width="200px" runat="server">
                                                        <ClearButton DisplayMode="OnHover"></ClearButton>
                                                    </dx:ASPxComboBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                        <dx:LayoutGroup Caption="Data de encaminhamento" ColCount="2">
                                            <Items>
                                                <dx:LayoutItem Caption="De" VerticalAlign="Middle">
                                                    <LayoutItemNestedControlCollection>
                                                        <dx:LayoutItemNestedControlContainer runat="server">
                                                            <dx:ASPxDateEdit ID="dtDe" Theme="MetropolisBlue" Width="100px" runat="server">
                                                                <ClearButton DisplayMode="OnHover"></ClearButton>
                                                            </dx:ASPxDateEdit>
                                                        </dx:LayoutItemNestedControlContainer>
                                                    </LayoutItemNestedControlCollection>
                                                </dx:LayoutItem>
                                                <dx:LayoutItem Caption="Até" VerticalAlign="Middle">
                                                    <LayoutItemNestedControlCollection>
                                                        <dx:LayoutItemNestedControlContainer runat="server">
                                                            <dx:ASPxDateEdit ID="dtAte" Theme="MetropolisBlue" Width="100px" runat="server">
                                                                <ClearButton DisplayMode="OnHover"></ClearButton>
                                                            </dx:ASPxDateEdit>
                                                        </dx:LayoutItemNestedControlContainer>
                                                    </LayoutItemNestedControlCollection>
                                                </dx:LayoutItem>
                                            </Items>
                                        </dx:LayoutGroup>

                                        <dx:LayoutItem Caption="CMC" ShowCaption="True" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxTextBox ID="txtCmc" ClientInstanceName="txtCmc" Border-BorderStyle="None" Width="60%" runat="server" Theme="MetropolisBlue" ValueType="System.Int32" SelectedIndex="0">
                                                        <Border BorderStyle="Solid" />
                                                    </dx:ASPxTextBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings Location="Top"></CaptionSettings>
                                        </dx:LayoutItem>


                                        <dx:LayoutItem Caption="Processo" ShowCaption="True" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxTextBox ID="txtProcessoString" ClientInstanceName="txtProcessoString" Border-BorderStyle="None" Width="60%" runat="server" Theme="MetropolisBlue" ValueType="System.Int32" SelectedIndex="0">
                                                        <Border BorderStyle="Solid" />
                                                    </dx:ASPxTextBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings Location="Top"></CaptionSettings>
                                        </dx:LayoutItem>

                                        <dx:LayoutItem HorizontalAlign="Center" ShowCaption="False" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxButton ID="btnPesquisar" ClientInstanceName="btnPesquisar" Theme="MetropolisBlue" runat="server" Text="Pesquisar" AutoPostBack="False">
                                                        <ClientSideEvents Click="function(s, e) {
    cbpMenuLateral.Toggle(); 
	gvFiscalizacao.PerformCallback();                                                     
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
                            <ContentTemplate>
                                <dx:ASPxFormLayout ID="flFiltro" runat="server" Theme="MetropolisBlue" UseDefaultPaddings="False" Width="100%" ClientInstanceName="flFiltro">
                                    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="250" />
                                    <Items>
                                        <dx:LayoutItem HorizontalAlign="Left" ShowCaption="False" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxButton ID="btnImprimirCapa" ClientInstanceName="btnImprimirCapa" Theme="MetropolisBlue" runat="server"
                                                        Text="Imprimir capa do processo" AutoPostBack="False" OnClick="btnImprimirCapa_Click" RenderMode="Link">
                                                        <Image IconID="print_print_16x16office2013">
                                                        </Image>
                                                    </dx:ASPxButton>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                    </Items>
                                </dx:ASPxFormLayout>
                            </ContentTemplate>
                        </dx:NavBarGroup>
                    </Groups>
                </dx:ASPxNavBar>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
    <dx:ASPxCallbackPanel ID="pnGrid" runat="server" Width="100%" ClientInstanceName="pnGrid" Theme="MetropolisBlue">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Font-Bold="True" Font-Size="X-Large" ForeColor="#0072C6" Text="Fiscalização" Theme="MetropolisBlue">
                </dx:ASPxLabel>
                <dx:ASPxGridView ID="gvFiscalizacao" OnCustomUnboundColumnData="gvFiscalizacao_CustomUnboundColumnData"
                    SettingsText-GroupPanel="Arraste a coluna que deseja agrupar" Settings-ShowGroupPanel="true" Settings-ShowFilterRow="true"
                    ClientInstanceName="gvFiscalizacao" DataSourceID="FsqlAnalises" runat="server" Theme="MetropolisBlue" Width="100%" KeyFieldName="ID"
                    OnHtmlRowPrepared="gvFiscalizacao_HtmlRowPrepared" SettingsLoadingPanel-Text="Carregando fiscalizações..." SettingsPager-PageSize="10">
                    <Columns>
                        <dx:GridViewCommandColumn Caption=" " Width="16px" VisibleIndex="0" ShowSelectCheckbox="true">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn Caption="Processo" Width="80px" Settings-AutoFilterCondition="Contains" FieldName="PROCESSO" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Razão social" Settings-AutoFilterCondition="Contains" FieldName="PESSOA_NOME" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="CPF/CNPJ" Width="100px" FieldName="CPF_CNPJ" Settings-AutoFilterCondition="Contains" VisibleIndex="4">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Cmc" Width="60px" FieldName="CMC" Settings-AutoFilterCondition="Contains" VisibleIndex="5">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn Caption="Data de petição" Width="120px" FieldName="DATA_INCLUSAO" Settings-AutoFilterCondition="Contains" VisibleIndex="7">
                            <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataTextColumn Caption="Ação" FieldName="Ação" Width="45px" VisibleIndex="0" Name="Ação">
                            <DataItemTemplate>
                                <dx:ASPxButton RenderMode="Link" ID="bntVisualizar" OnInit="bntVisualizar_Init" runat="server" Text="" AutoPostBack="False" ToolTip="Visualizar em nova aba" CssClass="NoStyle">
                                    <Image IconID="actions_show_16x16office2013" ToolTip="Visualizar processo">
                                    </Image>
                                </dx:ASPxButton>
                            </DataItemTemplate>
                            <CellStyle HorizontalAlign="Center">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="ID" FieldName="ID" Visible="False" VisibleIndex="11">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="ID_PROCESSO" FieldName="ID_PROCESSO" Visible="False" VisibleIndex="12">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="ID_ANALISE_DOCUMENTACAO" FieldName="ID_ANALISE_DOCUMENTACAO" Visible="False" VisibleIndex="13">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="ID_SETOR" FieldName="ID_SETOR" Visible="False" VisibleIndex="14">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="DATA_INCLUSAO" FieldName="DATA_INCLUSAO" Visible="False" VisibleIndex="15">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="ORIGEM" FieldName="ORIGEM" Visible="False" VisibleIndex="17">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Bairro" FieldName="BAIRRO" VisibleIndex="18" UnboundType="String">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Logradouro" FieldName="ENDERECO" Visible="False" UnboundType="String" VisibleIndex="19">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Número" FieldName="NUMERO" Visible="False" UnboundType="String" VisibleIndex="20">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataCheckColumn Caption="Pronto para ir a campo" Width="80px" UnboundType="Boolean" FieldName="ProntoParaCampo" Visible="true" VisibleIndex="21">
                            <PropertiesCheckEdit DisplayTextUnchecked="Não" DisplayTextChecked="Sim" DisplayTextUndefined="Não informado">
                            </PropertiesCheckEdit>
                        </dx:GridViewDataCheckColumn>
                        <dx:GridViewDataTextColumn Caption="PRONTO_PARA_CAMPO" FieldName="PRONTO_PARA_CAMPO" Visible="False" VisibleIndex="22">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="DATA_CONCLUSAO" FieldName="DATA_CONCLUSAO" Visible="False" VisibleIndex="23">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataComboBoxColumn Caption="Tipo do processo" Width="250px" FieldName="TIPO_PROCESSO" Settings-AutoFilterCondition="Contains" VisibleIndex="24">
                        </dx:GridViewDataComboBoxColumn>
                        <dx:GridViewDataTextColumn FieldName="FISCAL_INATIVADO_DO_SETOR" Visible="False" VisibleIndex="22">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <SettingsPager>
                        <PageSizeItemSettings Items="5, 10, 20, 30, 50" Caption="Itens por página:" Visible="True"></PageSizeItemSettings>
                    </SettingsPager>
                    <GroupSummary>
                        <dx:ASPxSummaryItem FieldName="ID" SummaryType="Count" DisplayFormat="Total: {0}" />
                    </GroupSummary>
                </dx:ASPxGridView>
                <table style="margin-top: 5px; width: 100%">
                    <tr>
                        <td style="width: 140px">
                            <dx:ASPxButton ID="btnExportPdf" runat="server" Text="Exportar para PDF" Theme="MetropolisBlue" OnClick="btnExportPdf_Click">
                                <Image IconID="export_exporttopdf_16x16office2013">
                                </Image>
                            </dx:ASPxButton>
                        </td>
                        <td style="margin-left: 5px; width: 140px">
                            <dx:ASPxButton ID="btnExportExcel" runat="server" Text="Exportar para Excel" OnClick="btnExportExcel_Click" Theme="MetropolisBlue">
                                <Image IconID="export_exporttoxls_16x16office2013">
                                </Image>
                            </dx:ASPxButton>
                        </td>
                        <td>
                            <div align="right">
                                <table>
                                    <tr>
                                        <td>
                                            <div style="width: 25px; height: 15px; background-color: lightblue; border: 2px solid black">
                                            </div>
                                        </td>
                                        <td>
                                            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Processo retornou pois o fiscal foi trocado de setor"></dx:ASPxLabel>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </td>
                    </tr>
                </table>
                <br />
                <cc1:FSqlDataSource ID="FsqlAnalises" runat="server"></cc1:FSqlDataSource>
                <dx:ASPxGridViewExporter ID="gdExporter" runat="server" GridViewID="gvFiscalizacao" PaperKind="A4" LeftMargin="0" MaxColumnWidth="250" RightMargin="0">
                </dx:ASPxGridViewExporter>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
</asp:Content>
