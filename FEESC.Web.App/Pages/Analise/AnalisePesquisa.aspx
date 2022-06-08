<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="AnalisePesquisa.aspx.cs" Inherits="Visa.Pages.Analise.AnalisePesquisa" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <%--tela Consulta Análise de Documentação--%>

    <style>
        body, form {
            padding: 0;
            margin: 0;
            overflow: hidden;
            min-height: 240px;
            min-width: 340px;
        }

        .title {
            float: left;
            padding: 1px 4px 2px;
            font-size: 2.2em;
        }

        .main-menu {
            float: right !important;
            margin: 8px 0 4px;
        }

        .grid,
        .grid .dxgvHSDC,
        .grid .dxgvCSD {
            border-left: 0 !important;
            border-right: 0 !important;
            border-bottom: 0 !important;
        }
    </style>
    <script type="text/javascript">
        function OnListBoxValueChanged() {
            sampleGrid.Refresh();
        }
        function UpdateGridHeight() {
            sampleGrid.SetHeight(0);
            var containerHeight = ASPxClientUtils.GetDocumentClientHeight();
            if (document.body.scrollHeight > containerHeight)
                containerHeight = document.body.scrollHeight;
            sampleGrid.SetHeight(containerHeight - topPanel.GetHeight() - employeeSelectorPanel.GetHeight());
        }
    </script>

    <dx:ASPxCallbackPanel ID="cbpMenuLateral" runat="server" DefaultButton="btnPesquisar" Collapsible="True" FixedPosition="WindowLeft" FixedPositionOverlap="True" Theme="MetropolisBlue" ClientInstanceName="cbpMenuLateral" OnCallback="cbpMenuLateral_Callback">
        <ClientSideEvents Init="function(s, e) {
	    cbpMenuLateral.Toggle();  
}" />
        <SettingsCollapsing ExpandEffect="PopupToRight">
        </SettingsCollapsing>
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxNavBar ID="nvOpcoes" runat="server" EnableTheming="True" Theme="MetropolisBlue" Width="400px">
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

                                        <dx:LayoutItem Caption="Processos não enviados" ShowCaption="True" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxRadioButton ID="rbNaoEnviados" Checked="true" GroupName="rblSituacao" runat="server" OnInit="rbNaoEnviados_Init" Theme="MetropolisBlue"></dx:ASPxRadioButton>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings VerticalAlign="Middle"></CaptionSettings>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem Caption="Processos enviados" ShowCaption="True" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxRadioButton ID="rbEnviados" GroupName="rblSituacao" runat="server" OnInit="rbEnviados_Init" Theme="MetropolisBlue"></dx:ASPxRadioButton>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings VerticalAlign="Middle"></CaptionSettings>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem Caption="Processos concluídos" ShowCaption="True" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxRadioButton ID="rbConcluidos" GroupName="rblSituacao" runat="server" Theme="MetropolisBlue">
                                                        <ClientSideEvents CheckedChanged="function(s, e) {
cbDataConcAte.SetEnabled(s.GetChecked());
cbDataConcDe.SetEnabled(s.GetChecked()); 
}"></ClientSideEvents>
                                                    </dx:ASPxRadioButton>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings VerticalAlign="Middle"></CaptionSettings>
                                        </dx:LayoutItem>

                                        <dx:LayoutItem Caption="Todos Processos" ShowCaption="True" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxRadioButton ID="rbTodos" Checked="true" GroupName="rblSituacao" runat="server" OnInit="rbTodos_Init" Theme="MetropolisBlue"></dx:ASPxRadioButton>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings VerticalAlign="Middle"></CaptionSettings>
                                        </dx:LayoutItem>
                                        
                                        <dx:LayoutItem ShowCaption="True" VerticalAlign="Top" Caption="Processos reenviados">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxCheckBox ID="cbNovosProc" runat="server" CheckState="Unchecked" Theme="MetropolisBlue">
                                                    </dx:ASPxCheckBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem ShowCaption="True" VerticalAlign="Middle" Caption="Bairros">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxComboBox ID="cbBairros" runat="server" Theme="MetropolisBlue" Width="200px" DataSourceID="odsBairros" ValueType="System.Int32" ValueField="Id" TextField="Descricao">
                                                        <ClearButton DisplayMode="OnHover">
                                                        </ClearButton>
                                                        <CaptionSettings VerticalAlign="Middle" />
                                                    </dx:ASPxComboBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem ShowCaption="True" Caption="Setor">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxComboBox runat="server" Width="200px" Theme="MetropolisBlue" ID="cbSetor" DataSourceID="odsSetoresUsuario" ValueType="System.Int32" ValueField="Id" TextField="Descricao" CaptionSettings-RequiredMark=" " SelectedIndex="0">
                                                        <ClientSideEvents SelectedIndexChanged="function(s, e) {
    cbpMenuLateral.SetLoadingPanelText('Carregando fiscais e atos');
    cbFiscais.Clear();
    tkAtos.Clear();
	cbpMenuLateral.PerformCallback();
}"></ClientSideEvents>

                                                        <ClearButton DisplayMode="OnHover"></ClearButton>
                                                        <CaptionSettings VerticalAlign="Middle"></CaptionSettings>
                                                        <ValidationSettings Display="Dynamic" ValidationGroup="ValidationFilter">
                                                            <RequiredField IsRequired="True" />
                                                        </ValidationSettings>
                                                    </dx:ASPxComboBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem ShowCaption="True" VerticalAlign="Middle" Caption="Fiscais">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxComboBox ID="cbFiscais" runat="server" Theme="MetropolisBlue" Width="200px" ValueField="Fiscal.Id" TextField="Fiscal" ClientInstanceName="cbFiscais" DataSourceID="odsFiscal" ClientEnabled="False" OnCallback="cbFiscais_Callback" OnDataBound="cbFiscais_DataBound">
                                                        <ClearButton DisplayMode="OnHover">
                                                        </ClearButton>
                                                        <CaptionSettings VerticalAlign="Middle" />
                                                    </dx:ASPxComboBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem ShowCaption="True" Caption="Atos" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxTokenBox ID="tkAtos" runat="server" Width="200px" AllowCustomTokens="False" ClientInstanceName="tkAtos" DataSourceID="odsAtos" IncrementalFilteringMode="Contains" TextField="CodigoDesc" ValueField="Id" Theme="MetropolisBlue" ItemValueType="System.Int32" ValueSeparator=";"></dx:ASPxTokenBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                        <dx:LayoutGroup Caption="Data de conclus&#227;o" Name="ApenasTeste" ColCount="2" VerticalAlign="NotSet" GroupBoxDecoration="Box">
                                            <Items>
                                                <dx:LayoutItem ShowCaption="True" Caption="De">
                                                    <LayoutItemNestedControlCollection>
                                                        <dx:LayoutItemNestedControlContainer runat="server">
                                                            <dx:ASPxDateEdit ID="cbDataConcDe" OnLoad="cbDataConcDe_Init" ClientInstanceName="cbDataConcDe" runat="server" Width="120px" Theme="MetropolisBlue">
                                                                <CaptionSettings VerticalAlign="Middle" />
                                                            </dx:ASPxDateEdit>
                                                        </dx:LayoutItemNestedControlContainer>
                                                    </LayoutItemNestedControlCollection>
                                                </dx:LayoutItem>
                                                <dx:LayoutItem ShowCaption="True" Caption="At&#233;">
                                                    <LayoutItemNestedControlCollection>
                                                        <dx:LayoutItemNestedControlContainer runat="server">
                                                            <dx:ASPxDateEdit ID="cbDataConcAte" OnLoad="cbDataConcAte_Init" ClientInstanceName="cbDataConcAte" runat="server" Width="120px" Theme="MetropolisBlue">
                                                                <CaptionSettings VerticalAlign="Middle" />
                                                            </dx:ASPxDateEdit>
                                                        </dx:LayoutItemNestedControlContainer>
                                                    </LayoutItemNestedControlCollection>
                                                </dx:LayoutItem>
                                            </Items>
                                            <SettingsItems ShowCaption="False" />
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

                                      <%--  <dx:LayoutItem Caption="Processo" ShowCaption="True" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxTextBox ID="txtProcessoString" ClientInstanceName="txtProcessoString" Border-BorderStyle="None" Width="60%" runat="server" Theme="MetropolisBlue" ValueType="System.Int32" SelectedIndex="0">
                                                        <Border BorderStyle="Solid" />
                                                    </dx:ASPxTextBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings Location="Top"></CaptionSettings>
                                        </dx:LayoutItem>--%>

                                        <dx:LayoutItem HorizontalAlign="Center" ShowCaption="False" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxButton ID="btnPesquisar" ClientInstanceName="btnPesquisar" runat="server" AutoPostBack="False" Text="Pesquisar" Theme="MetropolisBlue" Height="20px" Width="30px">
                                                        <ClientSideEvents Click="function(s, e) {
                                                            if(ASPxClientEdit.ValidateGroup('ValidationFilter'))
                                                            {
                                                                cbpMenuLateral.Toggle(); 
	                                                            gvAnalises.PerformCallback();
                                                            }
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
                        </dx:NavBarGroup>
                    </Groups>
                </dx:ASPxNavBar>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>


    <dx:ASPxCallbackPanel ID="pnGrid" runat="server" Width="100%" Height="450px" ScrollBars="Auto" OnCallback="pnGrid_Callback" ClientInstanceName="pnGrid" Theme="MetropolisBlue">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Font-Bold="True" Font-Size="X-Large" ForeColor="#0072C6" Text="Análises de documentação" Theme="MetropolisBlue">
                </dx:ASPxLabel>

                <dx:ASPxGridView ID="gvAnalises" SettingsText-GroupPanel="Arraste a coluna que deseja agrupar"
                    Settings-ShowGroupPanel="true" Settings-ShowFilterRow="true" ClientInstanceName="gvAnalises"
                    DataSourceID="FsqlAnalises" runat="server" Theme="MetropolisBlue" Width="100%" KeyFieldName="ID"
                    OnCustomUnboundColumnData="gvAnalises_CustomUnboundColumnData" OnHtmlRowPrepared="gvAnalises_HtmlRowPrepared"
                    SettingsLoadingPanel-Text="Carregando análises de documentação..." SettingsPager-PageSize="10">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Processo" Width="80px" Settings-AutoFilterCondition="Contains" FieldName="PROCESSO" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Razão social" Settings-AutoFilterCondition="Contains" FieldName="PESSOA_NOME" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="CPF/CNPJ" Width="100px" Settings-AutoFilterCondition="Contains" FieldName="CPF_CNPJ" VisibleIndex="4">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Cmc" Width="60px" Settings-AutoFilterCondition="Contains" FieldName="CMC" VisibleIndex="5">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn Caption="Data de petição" Width="120px" Settings-AutoFilterCondition="Contains" FieldName="DATA_SOLICITACAO" VisibleIndex="7">
                            <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataTextColumn Caption="Ação" FieldName="Ação" VisibleIndex="0" Width="45px" Name="Ação">
                            <DataItemTemplate>
                                <dx:ASPxButton RenderMode="Link" OnInit="bntVisualizar_Init" ID="bntVisualizar" runat="server" Text="" AutoPostBack="False" ToolTip="Visualizar em nova aba" CssClass="NoStyle">
                                    <Image IconID="actions_show_16x16office2013" ToolTip="Visualizar processo">
                                    </Image>
                                </dx:ASPxButton>
                            </DataItemTemplate>
                            <CellStyle HorizontalAlign="Center">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataCheckColumn Caption="Concluído" Settings-AutoFilterCondition="Contains" Width="65px" FieldName="Concluido" UnboundType="Boolean" VisibleIndex="9">
                        </dx:GridViewDataCheckColumn>
                        <dx:GridViewDataTextColumn Caption="ID" FieldName="ID" Visible="False" VisibleIndex="11">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="ID_PROCESSO" FieldName="ID_PROCESSO" Visible="False" VisibleIndex="12">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="ID_ANALISE_DOCUMENTACAO" FieldName="ID_ANALISE_DOCUMENTACAO" Visible="False" VisibleIndex="13">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="ID_SETOR" FieldName="ID_SETOR" Visible="False" VisibleIndex="14">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="DATA_SOLICITACAO" Settings-AutoFilterCondition="Contains" FieldName="DATA_SOLICITACAO" Visible="False" VisibleIndex="15">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="DATA_CONCLUSAO" FieldName="DATA_CONCLUSAO" Settings-AutoFilterCondition="Contains" Visible="False" VisibleIndex="16">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataComboBoxColumn Caption="Tipo do processo" Width="250px" Settings-AutoFilterCondition="Contains" FieldName="TIPO_PROCESSO" VisibleIndex="2">
                        </dx:GridViewDataComboBoxColumn>
                    </Columns>
                    <SettingsPager>
                        <PageSizeItemSettings Items="5, 10, 20, 30, 50" Caption="Itens por página:" Visible="True"></PageSizeItemSettings>
                    </SettingsPager>
                    <GroupSummary>
                        <dx:ASPxSummaryItem FieldName="ID" SummaryType="Count" DisplayFormat="Total: {0}" />
                    </GroupSummary>
                </dx:ASPxGridView>

                <table style="margin-top: 5px">
                    <tr>
                        <td>
                            <dx:ASPxButton ID="btnExportPdf" runat="server" Text="Exportar para PDF" Theme="MetropolisBlue" OnClick="btnExportPdf_Click">
                                <Image IconID="export_exporttopdf_16x16office2013">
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
                <cc1:FSqlDataSource ID="FsqlAnalises" runat="server"></cc1:FSqlDataSource>
                <dx:ASPxGridViewExporter ID="gdExporter" runat="server" GridViewID="gvAnalises" PaperKind="A4" LeftMargin="0" MaxColumnWidth="250" RightMargin="0">
                </dx:ASPxGridViewExporter>
                <br />
                <dx:ASPxPanel ID="ASPxPanel1" runat="server" Height="25px" Width="200px">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <table style="margin: 1px;">
                                <tr>
                                    <td>
                                        <div style="margin-left: 5px; width: 15px; height: 15px; background-color: indianred; border: 1px solid black">
                                        </div>
                                    </td>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Processos que voltaram"></dx:ASPxLabel>
                                    </td>
                                </tr>
                            </table>
                        </dx:PanelContent>
                    </PanelCollection>
                    <Border BorderColor="Black" BorderWidth="1px" />
                </dx:ASPxPanel>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
</asp:Content>
