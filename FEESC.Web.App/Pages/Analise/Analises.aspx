<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="Analises.aspx.cs" Inherits="Visa.Pages.Analise.Analises" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <script type="text/javascript">
        function AbreAnalise(value) {
            var parametro = value[0] + ";" + value[1];
            cbEncaminha.PerformCallback(parametro);
        }
    </script>
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" DefaultButton="btnPesquisa" runat="server" HeaderText="Filtros" Theme="Office2010Blue" Width="100%">
        <PanelCollection>
            <dx:PanelContent runat="server">

                <dx:ASPxCallbackPanel ID="cbpFiltro" runat="server" Width="100%" ClientInstanceName="cbpFiltro" OnCallback="cbpFiltro_Callback">
                    <ClientSideEvents EndCallback="function(s, e) {
		gvAnalises.PerformCallback();
}"
                        Init="function(s, e) {
	cbpFiltro.PerformCallback();
}" />
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <table>
                                <tr>
                                    <td colspan="4">
                                        <dx:ASPxRadioButtonList ID="rblAnalisesFisc" runat="server" RepeatDirection="Horizontal" Theme="Office2010Blue" ValueType="System.Int32" Width="650px" ClientInstanceName="rblAnalisesFisc">
                                            <Items>
                                                <dx:ListEditItem Text="Análises não enviada para fiscais" Value="1" />
                                                <dx:ListEditItem Text="Análises já enviada para fiscais" Value="2" />
                                            </Items>
                                        </dx:ASPxRadioButtonList>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 100px;">
                                        <dx:ASPxLabel ID="FLabel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Text="Bairro:">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxComboBox ID="cbxBairros" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            DataSourceID="odsBairros" ClientInstanceName="cbxBairros" TextField="Descricao"
                                            ValueField="Id" ValueType="System.Int32" Width="200px">
                                            <ClearButton DisplayMode="Always">
                                            </ClearButton>
                                            <ButtonStyle Width="13px">
                                            </ButtonStyle>
                                            <LoadingPanelStyle ImageSpacing="5px">
                                            </LoadingPanelStyle>
                                            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                            </LoadingPanelImage>
                                        </dx:ASPxComboBox>

                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 100px;">
                                        <dx:ASPxLabel ID="FLabel2" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Text="Filtrar por setor:">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxComboBox ClientInstanceName="cbxSetores" ID="cbxSetores" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            DataSourceID="odsSetoresUsuario" TextField="Descricao" ValueField="Id" ValueType="System.Int32"
                                            SelectedIndex="0" Width="200px">
                                            <ClientSideEvents SelectedIndexChanged="function(s, e) {
	cbpFiltro.PerformCallback();
}"
                                                BeginCallback="function(s, e) {

}" />
                                            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                            </LoadingPanelImage>
                                            <LoadingPanelStyle ImageSpacing="5px">
                                            </LoadingPanelStyle>
                                            <ButtonStyle Width="13px">
                                            </ButtonStyle>
                                        </dx:ASPxComboBox>
                                    </td>
                                    <td>
                                        <dx:ASPxLabel ID="lbFiscal" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Text="Fiscal:" ClientInstanceName="lbFiscal" OnInit="lbFiscal_Init">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxComboBox ID="cbxFiscal" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            DataSourceID="odsFiscal" TextField="Fiscal" ValueField="Fiscal.Id" ClientInstanceName="cbxFiscal" ValueType="System.Int32" Width="200px">
                                            <ClientSideEvents EndCallback="function(s, e) {
	cbxFiscal.SetSelectedIndex(-1);
}" />
                                            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                            </LoadingPanelImage>
                                            <LoadingPanelStyle ImageSpacing="5px">
                                            </LoadingPanelStyle>
                                            <ClearButton DisplayMode="Always">
                                            </ClearButton>
                                            <ButtonStyle Width="13px">
                                            </ButtonStyle>
                                        </dx:ASPxComboBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 100px;">

                                        <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="Atos:"></dx:ASPxLabel>
                                    </td>
                                    <td colspan="3">
                                        <dx:ASPxTokenBox ID="tkAtos" runat="server" ItemValueType="System.String" Width="100%" AllowCustomTokens="False" ClientInstanceName="tkAtos" DataSourceID="odsAtos" IncrementalFilteringMode="Contains" TextField="CodigoDesc" ValueField="Id" ValueSeparator=";"></dx:ASPxTokenBox>
                                    </td>
                                </tr>
                            </table>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>


                <asp:ObjectDataSource ID="odsBairros" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.BairroBLL">
                    <SelectParameters>
                        <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <asp:ObjectDataSource ID="odsSetoresUsuario" runat="server" OnSelecting="odsSetoresUsuario_Selecting"
                    SelectMethod="RetornaSetoresUsuarioVisa" TypeName="FEESC.Model.BLL.Fluxo.SwFiscSetorBLL">
                    <SelectParameters>
                        <asp:Parameter Name="idUsuario" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <asp:ObjectDataSource ID="odsFiscal" runat="server" SelectMethod="RetornaFiscalSetor"
                    TypeName="FEESC.Model.BLL.Fluxo.SwFiscFiscalSetorBLL" OnSelecting="odsFiscal_Selecting">
                    <SelectParameters>
                        <asp:Parameter Name="idSetor" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <asp:ObjectDataSource ID="odsAtos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.AtoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsAtos_Selecting" SelectMethod="SelectAtosPorSetorVisaAlvara" TypeName="FEESC.Model.BLL.Visa.AtoBLL" UpdateMethod="Update">
                    <SelectParameters>
                        <asp:Parameter Name="idSetor" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <table>
                    <tr>
                        <td>
                            <dx:ASPxButton ID="btnPesquisa" runat="server" AutoPostBack="False" Theme="Office2010Blue" ClientInstanceName="btnPesquisa" Text="Pesquisar">
                                <ClientSideEvents Click="function(s, e) {
	gvAnalises.PerformCallback();
}" />
                                <Image IconID="zoom_zoom_16x16">
                                </Image>
                                <Paddings Padding="0px" />
                            </dx:ASPxButton>
                        </td>
                    </tr>
                </table>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <dx:ASPxLabel runat="server" Text="Análises de documentação" ClientInstanceName="lbAtosPrincipal" Theme="Office2010Blue" Font-Bold="True" Font-Size="Large" ForeColor="#0099FF" ID="lbAtosPrincipal"></dx:ASPxLabel>
    <br />
    <dx:ASPxGridView ID="gvAnalises" runat="server" Theme="Office2010Blue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gvAnalises" DataSourceID="FsqlAnalises" KeyFieldName="ID" OnCustomCallback="gvAnalises_CustomCallback" OnCustomUnboundColumnData="gvAnalises_CustomUnboundColumnData" OnHtmlRowPrepared="gvAnalises_HtmlRowPrepared">
        <ClientSideEvents CustomButtonClick="function(s, e) {
}" />
        <Columns>
            <dx:GridViewDataTextColumn Caption="Processo" FieldName="ProcNum" UnboundType="String" VisibleIndex="0">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Razão social" FieldName="RazaoSoc" UnboundType="String" VisibleIndex="3">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="CpfCnpj" UnboundType="String" VisibleIndex="4">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Cmc" FieldName="Cmc" UnboundType="String" VisibleIndex="5">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataDateColumn Caption="Data de petição" FieldName="DATA_SOLICITACAO" VisibleIndex="7">
                <PropertiesDateEdit DisplayFormatString="dd/mm/yyyy">
                </PropertiesDateEdit>
            </dx:GridViewDataDateColumn>
            <dx:GridViewDataTextColumn Caption="Ação" FieldName="Ação" VisibleIndex="10" Width="35px" Name="Ação">
                <DataItemTemplate>
                    <dx:ASPxButton RenderMode="Link" ID="bntVisualizar" runat="server" Text="" AutoPostBack="False" ToolTip="Visualizar em nova aba" CssClass="NoStyle">
                        <Image IconID="actions_show_16x16" ToolTip="Visualizar processo">
                        </Image>
                    </dx:ASPxButton>
                </DataItemTemplate>
                <CellStyle HorizontalAlign="Center">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataCheckColumn Caption="Concluído" FieldName="Concluido" UnboundType="Boolean" VisibleIndex="9">
            </dx:GridViewDataCheckColumn>
            <dx:GridViewDataTextColumn Caption="ID" FieldName="ID" Visible="False" VisibleIndex="11">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="ID_PROCESSO" FieldName="ID_PROCESSO" Visible="False" VisibleIndex="12">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="ID_ANALISE_DOCUMENTACAO" FieldName="ID_ANALISE_DOCUMENTACAO" Visible="False" VisibleIndex="13">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="ID_SETOR" FieldName="ID_SETOR" Visible="False" VisibleIndex="14">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="DATA_SOLICITACAO" FieldName="DATA_SOLICITACAO" Visible="False" VisibleIndex="15">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="DATA_CONCLUSAO" FieldName="DATA_CONCLUSAO" Visible="False" VisibleIndex="16">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataComboBoxColumn Caption="Tipo do processo" FieldName="TipoProc" UnboundType="String" VisibleIndex="2">
            </dx:GridViewDataComboBoxColumn>
        </Columns>
    </dx:ASPxGridView>
    <cc1:FSqlDataSource ID="FsqlAnalises" runat="server">
    </cc1:FSqlDataSource>
    <dx:ASPxCallback ID="cbEncaminha" runat="server" ClientInstanceName="cbEncaminha" OnCallback="cbEncaminha_Callback">
        <ClientSideEvents CallbackComplete="function(s, e) {

}" />
    </dx:ASPxCallback>
</asp:Content>
