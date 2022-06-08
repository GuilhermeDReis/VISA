<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="LicencaTransporte.aspx.cs" Inherits="Visa.Pages.LicencaTransporte.LicencaTransporte" %>
<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>











<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableDefaultAppearance="False"
        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="100%"
        HeaderText="Filtros">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent ID="PanelContent1" runat="server">
                <table>
                    <tr>
                        <td>
                            <dx:ASPxRadioButtonList ID="rblFiltro" runat="server" RepeatDirection="Horizontal" Theme="Office2010Blue" ValueType="System.Int32" ClientInstanceName="rblFiltro" SelectedIndex="0">
                                <ClientSideEvents SelectedIndexChanged="function(s, e) {
	tbxCpfCnpj.SetText('');
	tbxProcesso.SetText('');
	tbPlaca.SetText('');
	tbRenavam.SetText('');

	if(rblFiltro.GetValue() == 0)
	{
		pProcesso.SetVisible(true);
		pCpf.SetVisible(false);
		pPlaca.SetVisible(false);
		pRenavam.SetVisible(false);
	}
	else if(rblFiltro.GetValue() == 1)
	{
		pProcesso.SetVisible(false);
		pCpf.SetVisible(true);
		pPlaca.SetVisible(false);
		pRenavam.SetVisible(false);
	}
	else if(rblFiltro.GetValue() == 2)
	{
		pProcesso.SetVisible(false);
		pCpf.SetVisible(false);
		pPlaca.SetVisible(true);
		pRenavam.SetVisible(false);
	}
	else if(rblFiltro.GetValue() == 3)
	{
		pProcesso.SetVisible(false);
		pCpf.SetVisible(false);
		pPlaca.SetVisible(false);
		pRenavam.SetVisible(true);
	}
}" />
                                <Items>
                                    <dx:ListEditItem Text="Processo" Value="0" Selected="True" />
                                    <dx:ListEditItem Text="CPF/CNPJ" Value="1" />
                                    <dx:ListEditItem Text="Placa" Value="2" />
                                    <dx:ListEditItem Text="Renavam" Value="3" />
                                </Items>
                            </dx:ASPxRadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 15px">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxPanel ID="pCpf" runat="server" Width="100%" ClientVisible="False" ClientInstanceName="pCpf">
                                <PanelCollection>
                                    <dx:PanelContent runat="server">
                                        <table>
                                            <tr>
                                                <td style="width: 173px">
                                                    <dx:ASPxLabel ID="lblCpfCnpj" runat="server" Text="CPF/CNPJ"
                                                        ClientInstanceName="lblCpfCnpj">
                                                    </dx:ASPxLabel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 173px; height: 24px">
                                                    <dx:ASPxTextBox ID="tbxCpfCnpj" runat="server" Height="22px" Width="175px"
                                                        ClientInstanceName="tbxCpfCnpj" onkeypress="return apenasNumeros(event);"
                                                        MaxLength="14">
                                                        <%--<ClientSideEvents KeyPress="function(s, e) {
	                                if (event.keyCode &lt; 48 || event.keyCode &gt; 57) 
	                                {
	                                    event.keyCode = 0;
	                                }
                                }"/>--%>
                                                    </dx:ASPxTextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxPanel>
                            <dx:ASPxPanel ID="pProcesso" runat="server" Width="100%" ClientInstanceName="pProcesso">
                                <PanelCollection>
                                    <dx:PanelContent runat="server">
                                        <table>
                                            <tr>
                                                <td style="width: 168px">
                                                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Processo"
                                                        ClientInstanceName="lblCpfCnpj">
                                                    </dx:ASPxLabel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 168px">
                                                    <dx:ASPxTextBox ID="tbxProcesso" runat="server" ClientInstanceName="tbxProcesso" Width="175px" Height="22px">
                                                    </dx:ASPxTextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxPanel>
                            <dx:ASPxPanel ID="pPlaca" runat="server" Width="100%" ClientVisible="False" ClientInstanceName="pPlaca">
                                <PanelCollection>
                                    <dx:PanelContent runat="server">
                                        <table>
                                            <tr>
                                                <td>
                                                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Placa"
                                                        ClientInstanceName="lblCpfCnpj">
                                                    </dx:ASPxLabel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <dx:ASPxTextBox ID="tbPlaca" runat="server" Height="22px" Width="175px"
                                                        ClientInstanceName="tbPlaca" onkeypress="return apenasNumeros(event);"
                                                        MaxLength="14">
                                                        <%--<ClientSideEvents KeyPress="function(s, e) {
	                                if (event.keyCode &lt; 48 || event.keyCode &gt; 57) 
	                                {
	                                    event.keyCode = 0;
	                                }
                                }"/>--%>
                                                    </dx:ASPxTextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxPanel>
                            <dx:ASPxPanel ID="pRenavam" runat="server" Width="100%" ClientVisible="False" ClientInstanceName="pRenavam">
                                <PanelCollection>
                                    <dx:PanelContent runat="server">
                                        <table>
                                            <tr>
                                                <td style="width: 173px">
                                                    <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Renavam"
                                                        ClientInstanceName="lblCpfCnpj">
                                                    </dx:ASPxLabel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 173px">
                                                    <dx:ASPxTextBox ID="tbRenavam" runat="server" Height="22px" Width="175px"
                                                        ClientInstanceName="tbRenavam" onkeypress="return apenasNumeros(event);"
                                                        MaxLength="14">
                                                        <%--<ClientSideEvents KeyPress="function(s, e) {
	                                if (event.keyCode &lt; 48 || event.keyCode &gt; 57) 
	                                {
	                                    event.keyCode = 0;
	                                }
                                }"/>--%>
                                                    </dx:ASPxTextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxPanel>
                        </td>
                    </tr>
                    <tr>
                        <td class="style2">
                            <dx:ASPxCheckBox ID="cbLicVigentes" runat="server" CheckState="Unchecked" ClientInstanceName="cbLicVigentes" Text="Somente licenças vigentes">
                            </dx:ASPxCheckBox>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="botaoPesquisar">
                                <cc1:FButton ID="btPesquisar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Pesquisar" AutoPostBack="False">
                                    <ClientSideEvents Click="function(s, e) {
	gvLicencas.PerformCallback();
}" />
                                </cc1:FButton>
                            </div>
                        </td>
                    </tr>
                </table>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    
    <br />
    <dx:ASPxGridView ID="gvLicencas" runat="server" Theme="Office2010Blue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gvLicencas" DataSourceID=" " OnCustomCallback="gvLicencas_CustomCallback" OnCustomUnboundColumnData="gvLicencas_CustomUnboundColumnData" KeyFieldName="Id">
        <ClientSideEvents DetailRowExpanding="function(s, e) {
	hfId.Set('visibleIndex', e.visibleIndex);
}" />
        <Columns>
            <dx:GridViewDataTextColumn FieldName="Pessoa.Nome" VisibleIndex="4" Caption="Nome">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="NroLicencaExercicio" VisibleIndex="0" Caption="Número da Licença" UnboundType="String" Width="118px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataDateColumn FieldName="DataValidade" VisibleIndex="9" Caption="Validade" Width="75px">
            </dx:GridViewDataDateColumn>
            <dx:GridViewDataDateColumn FieldName="DataPeticao" VisibleIndex="7" Caption="Petição" Width="75px">
            </dx:GridViewDataDateColumn>
            <dx:GridViewDataTextColumn FieldName="Placa" VisibleIndex="12" Width="65px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Modelo" VisibleIndex="15">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataDateColumn FieldName="DataEmissao" VisibleIndex="8" Caption="Emissão" Width="75px">
            </dx:GridViewDataDateColumn>
            <dx:GridViewDataTextColumn FieldName="EhCovs" VisibleIndex="20" Visible="False">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="21" Visible="False">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Tipo" FieldName="TipoProcesso.Nome" VisibleIndex="1">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="Pessoa.CpfCnpjFormatado" VisibleIndex="2" Width="132px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="CMC" FieldName="Pessoa.Cmc" VisibleIndex="3" Width="45px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Situação da Pessoa" FieldName="Pessoa.Situacao" VisibleIndex="5" Width="125px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Processo" FieldName="ProcessoExe" UnboundType="String" VisibleIndex="6" Width="73px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataComboBoxColumn FieldName="Status" VisibleIndex="11"  Width="99px">
                <PropertiesComboBox>
                        <Items>
                            <dx:ListEditItem Text="Não informado" Value="0" />
                            <dx:ListEditItem Text="Pendente" Value="1" />
                            <dx:ListEditItem Text="Deferido" Value="2" />
                            <dx:ListEditItem Text="Indeferido" Value="3" />
                        </Items>
                </PropertiesComboBox>
            </dx:GridViewDataComboBoxColumn>
        </Columns>
        <SettingsBehavior ColumnResizeMode="NextColumn" />
        <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
        <Templates>
            <DetailRow>
                  <dx:ASPxLabel ID="lbNomeProp" runat="server" Text="" OnInit="lbNomeProp_Init" Theme="Office2010Blue">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxLabel ID="lbMarca" runat="server" Text="" OnInit="lbMarca_Init" Theme="Office2010Blue">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxLabel ID="lbRenavam" runat="server" Text="" OnInit="lbRenavam_Init" Theme="Office2010Blue">
                    </dx:ASPxLabel>
                    <br />
                <br />
                <dx:ASPxGridView ID="ASPxGridView1" runat="server" AutoGenerateColumns="False" DataSourceID="odsAtos" EnableTheming="True" Theme="Office2010Blue" Width="100%">
                    <Columns>
                            <dx:GridViewDataComboBoxColumn FieldName="Status" VisibleIndex="2" Width="200px">
                                <PropertiesComboBox Spacing="0">
                                    <Items>
                                        <dx:ListEditItem Text="Ativo" Value="1" />
                                        <dx:ListEditItem Text="Ativo - Adicionado pelo Fiscal" Value="2" />
                                        <dx:ListEditItem Text="Inativo - Removido pelo Fiscal" Value="3" />
                                    </Items>
                                </PropertiesComboBox>
                            </dx:GridViewDataComboBoxColumn>
                            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="3">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Ato" FieldName="Ato.Descricao" 
                                VisibleIndex="1">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Código" FieldName="Ato.Codigo" 
                                VisibleIndex="0" Width="140px">
                            </dx:GridViewDataTextColumn>
                        </Columns>
                </dx:ASPxGridView>
                <asp:ObjectDataSource ID="odsAtos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.LicencaTransporteAtoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="SelectLicencaTransporteAtos" TypeName="FEESC.Model.BLL.Visa.LicencaTransporteAtoBLL" UpdateMethod="Update" OnSelecting="odsAtos_Selecting">
                    <SelectParameters>
                        <asp:Parameter Name="idLicencaTransporte" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <br />
                <dx:ASPxLabel ID="ASPxLabel4" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Font-Bold="True" Text="Ações disponíveis para esta licença:">
                </dx:ASPxLabel>
                <br />
                <cc1:FHyperLink ID="FHyperLink2" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Visualizar lançamento de taxas">
                    <ClientSideEvents Click="function(s, e) {
	popcLancamTaxas.Show();
	gridLancamentoTaxas.PerformCallback();
}" />
                </cc1:FHyperLink>
                <br />
                <cc1:FHyperLink ID="hlImprimeLicenca" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Imprimir licença" ClientInstanceName="hlImprimeLicenca" OnInit="hlImprimeLicenca_Init">
                    <ClientSideEvents Click="function(s, e) {
	callbackImprimir.PerformCallback();
}" />
                </cc1:FHyperLink>
                  <br />
                  <cc1:FHyperLink ID="FHyperLink7" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Cancelar processo">
                      <ClientSideEvents Click="function(s, e) {
	popcIncBaixaRespTecnicos.SetVisible(true);
	gridIncBaixaRespTecnico.PerformCallback();
}" />
                  </cc1:FHyperLink>
                <dx:ASPxCallback ID="callbackImprimir" runat="server" ClientInstanceName="callbackImprimir" oncallback="callbackImprimir_Callback">
                </dx:ASPxCallback>
            </DetailRow>
        </Templates>
    </dx:ASPxGridView>
    <div>
        <asp:ObjectDataSource ID="odsLicenca" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.LicencaTransporteCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsLicenca_Selecting" SelectMethod="ConsultaLicenca" TypeName="FEESC.Model.BLL.Visa.LicencaTransporteBLL" UpdateMethod="Update">
            <SelectParameters>
                <asp:Parameter Name="tpConsulta" Type="Int32" />
                <asp:Parameter Name="paramConsulta" Type="String" />
                <asp:Parameter Name="vigente" Type="Boolean" />
            </SelectParameters>
        </asp:ObjectDataSource>
        <dx:ASPxHiddenField ID="hfId" runat="server" ClientInstanceName="hfId">
        </dx:ASPxHiddenField>
        <dx:ASPxPopupControl ID="popupCancProc" DefaultButton="btnSim" runat="server" Theme="Office2010Blue" Width="400px" HeaderText="Deseja cancelar o processo?" ClientInstanceName="popupCancProc" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
            <ContentCollection>
                <dx:PopupControlContentControl runat="server" Font-Strikeout="False">
                    <div align="center">
                        <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Você tem certeza que deseja cancelar este processo?" Theme="Office2010Blue">
                        </dx:ASPxLabel>
                        <br />
                        <br />
                        <dx:ASPxButton Style="margin: 5px" ID="btnSim" runat="server" AutoPostBack="False" Text="Sim" Theme="Office2010Blue" Width="70px">
                            <ClientSideEvents Click="function(s, e) {
	cbCancelarProc.PerformCallback();
}" />
                        </dx:ASPxButton>
                        <dx:ASPxButton ID="btnNao" runat="server" AutoPostBack="False" Text="Não" Theme="Office2010Blue" Width="70px">
                        </dx:ASPxButton>
                        <dx:ASPxCallback ID="cbCancelarProc" runat="server" ClientInstanceName="cbCancelarProc" OnCallback="cbCancelarProc_Callback">
                        </dx:ASPxCallback>
                    </div>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
    </div>
    <dx:ASPxPopupControl ID="popcLancamTaxas" runat="server" 
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                        CssPostfix="Office2010Blue" EnableHotTrack="False" 
                        HeaderText="Lançamento de taxas" 
                        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" 
                        ClientInstanceName="popcLancamTaxas" Modal="True" 
                        PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" 
                        Width="750px">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxGridView ID="gridLancamentoTaxas" runat="server" 
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                                    CssPostfix="Office2010Blue" AutoGenerateColumns="False" 
                                    DataSourceID="odsLicencaLancam" KeyFieldName="Id" Width="100%" ClientInstanceName="gridLancamentoTaxas" OnCustomCallback="gridLancamentoTaxas_CustomCallback">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Valor lançado (R$)" 
                                            FieldName="Lancamento.ValorLancamento" VisibleIndex="3" Width="180px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="0">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Exercicio" FieldName="Lancamento.Exercicio" 
                                            VisibleIndex="2" Width="90px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Lancamento" FieldName="Lancamento.Id" 
                                            VisibleIndex="1" Width="90px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Valor atualizado (R$)" 
                                            FieldName="Lancamento.ValorAtualizado" VisibleIndex="4" Width="180px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Situação" 
                                            FieldName="Lancamento.LancSituacao" VisibleIndex="5">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                        <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanelOnStatusBar>
                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanel>
                    </Images>
                    <ImagesFilterControl>
                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanel>
                    </ImagesFilterControl>
                    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                                        CssPostfix="Office2010Blue">
                        <Header ImageSpacing="5px" SortingImageSpacing="5px">
                        </Header>
                        <LoadingPanel ImageSpacing="5px">
                        </LoadingPanel>
                    </Styles>
                    <StylesPager>
                        <PageNumber ForeColor="#3E4846">
                        </PageNumber>
                        <Summary ForeColor="#1E395B">
                        </Summary>
                    </StylesPager>
                    <StylesEditors ButtonEditCellSpacing="0">
                        <ProgressBar Height="21px">
                        </ProgressBar>
                    </StylesEditors>
                </dx:ASPxGridView>
                <asp:ObjectDataSource ID="odsLicencaLancam" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.AlvaraSanitarioLancamentoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsLicencaLancam_Selecting" SelectMethod="RetornaLancamentosPorLicenca" TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioLancamentoBLL" UpdateMethod="Update">
                    <SelectParameters>
                        <asp:Parameter Name="idLicenca" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
</asp:Content>
