<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ImposicaoDePenalidade.aspx.cs" Inherits="Visa.Pages.Administrativo.ImposicaoDePenalidade" %>
<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>







<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" DefaultButton="btnPesquisa" runat="server" HeaderText="Filtros" Theme="Office2010Blue" Width="100%">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <table>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Processo: " Theme="Office2010Blue" Font-Bold="False">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxTextBox ID="tbProcesso" runat="server" Theme="Office2010Blue" Width="170px">
                            </dx:ASPxTextBox>
                        </td>
                        <td>
                            <dx:ASPxButton ID="btnPesquisa" runat="server" AutoPostBack="False" Theme="Office2010Blue" ClientInstanceName="btnPesquisa">
                                <ClientSideEvents Click="function(s, e) {
	cbpImposicao.PerformCallback();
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
        <dx:ASPxCallbackPanel ID="cbpImposicao" ClientInstanceName="cbpImposicao" runat="server" DefaultButton="btnGravarImp" Width="100%" OnCallback="cbpImposicao_Callback">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <table width="100%">
                    <tr>
                        <td style="height: 15px">
                            <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Nome:" Theme="Office2010Blue" Font-Bold="False">
                            </dx:ASPxLabel>
                        </td>
                        <td style="height: 15px">
                            <dx:ASPxLabel ID="lbNome" runat="server" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                        </td>
                        <td style="height: 15px">
                            <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="CPF/CNPJ:" Theme="Office2010Blue" Font-Bold="False">
                            </dx:ASPxLabel>
                        </td>
                        <td style="height: 15px">
                            <dx:ASPxLabel ID="lbCpfCnpj" runat="server" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 14px">
                            <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="CMC:" Theme="Office2010Blue" Font-Bold="False">
                            </dx:ASPxLabel>
                        </td>
                        <td style="height: 14px">
                            <dx:ASPxLabel ID="lbCmc" runat="server" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                        </td>
                        <td style="height: 14px" width="60">
                            <dx:ASPxLabel ID="ASPxLabel12" runat="server" Text="Endereço:" Theme="Office2010Blue" Font-Bold="False">
                            </dx:ASPxLabel>
                        </td>
                        <td style="height: 14px">
                            <dx:ASPxLabel ID="lbEndereco" runat="server" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td width="175px">
                            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Número auto de infração:" Theme="Office2010Blue" Font-Bold="False">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxTextBox ID="tbNumAuto" runat="server" Theme="Office2010Blue" Width="250px" ClientInstanceName="tbNumAuto">
                                <ValidationSettings Display="Dynamic" ValidationGroup="GrupoAuto">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxTextBox>
                        </td>
                        </tr>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Tipo da penalidade:" Theme="Office2010Blue" Font-Bold="False" Width="100%">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxGridLookup ID="glTipoPenalidade" runat="server" Theme="Office2010Blue" Width="250px" AutoGenerateColumns="False" DataSourceID="odsTipoPenalidade" ClientInstanceName="glTipoPenalidade" KeyFieldName="Id" MultiTextSeparator="" TextFormatString="{0} - {1}" IncrementalFilteringMode="Contains" OnLoad="glTipoPenalidade_Load">
                                <GridViewProperties>
                                    <SettingsBehavior AllowFocusedRow="True" AllowSelectSingleRowOnly="True" />
                                </GridViewProperties>
                                <Columns>
                                    <dx:GridViewDataTextColumn FieldName="Codigo" ShowInCustomizationForm="True" VisibleIndex="1">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="0">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" VisibleIndex="2" Visible="False">
                                    </dx:GridViewDataTextColumn>
                                </Columns>
                                <ValidationSettings Display="Dynamic" ValidationGroup="GrupoAuto">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxGridLookup>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="Dispositivo legal:" Theme="Office2010Blue" Font-Bold="False">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxGridLookup ID="glDispLegal" runat="server" Theme="Office2010Blue" Width="250px" AutoGenerateColumns="False" DataSourceID="odsDispositivoLegal" ClientInstanceName="glDispLegal" MultiTextSeparator="" TextFormatString="{0} - {1}" IncrementalFilteringMode="Contains" KeyFieldName="Id" OnLoad="glDispLegal_Load">
                                <GridViewProperties>
                                    <SettingsBehavior AllowFocusedRow="True" AllowSelectSingleRowOnly="True" />
                                </GridViewProperties>
                                <Columns>
                                    <dx:GridViewDataTextColumn FieldName="Codigo" ShowInCustomizationForm="True" VisibleIndex="0">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="1">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" VisibleIndex="2" Visible="False">
                                    </dx:GridViewDataTextColumn>
                                </Columns>
                                <ValidationSettings Display="Dynamic" ValidationGroup="GrupoAuto">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxGridLookup>
                        </td>
                                                </tr>
                    <tr>
                        <td>

                            <dx:ASPxLabel ID="ASPxLabel13" runat="server" Text="Data:" Theme="Office2010Blue" Font-Bold="False">
                            </dx:ASPxLabel>

                        </td>
                        <td>

                            <dx:ASPxDateEdit ID="dtData" runat="server" ClientInstanceName="dtData" Theme="Office2010Blue" Width="250px">
                                <ValidationSettings Display="Dynamic" ValidationGroup="GrupoAuto">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxDateEdit>

                        </td>
                    </tr>
                    <tr>
                        <td style="height: 23px">

                            <dx:ASPxLabel ID="ASPxLabel14" runat="server" Text="Fiscal ciente:" Theme="Office2010Blue" Font-Bold="False">
                            </dx:ASPxLabel>

                        </td>
                        <td style="height: 23px" width="250">

                            <dx:ASPxComboBox ID="cbFiscal" runat="server" ClientInstanceName="cbFiscal" DataSourceID="odsFiscais" EnableTheming="True" TextField="Usuario.Nome" Theme="Office2010Blue" ValueField="Id" ValueType="System.Int32" Width="250px">
                                <ValidationSettings Display="Dynamic" ValidationGroup="GrupoAuto">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxComboBox>

                        </td>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                    <tr>
                        <td colspan="4" style="height: 15px">
                            <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Descrição" Theme="Office2010Blue" Font-Bold="False">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <dx:ASPxMemo ID="memoDesc" runat="server" Height="250px" Theme="Office2010Blue" Width="100%" ClientInstanceName="memoDesc">
                                <ValidationSettings Display="Dynamic" ValidationGroup="GrupoAuto">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxMemo>
                        </td>
                    </tr>
                </table>
                <div align="center">
                    <dx:ASPxButton ID="btnGravarImp" runat="server" Text="Gravar" Theme="Office2010Blue" AutoPostBack="False" ClientInstanceName="btnGravarImp">
                        <ClientSideEvents Click="function(s, e) {
		if(ASPxClientEdit.ValidateGroup('GrupoAuto'))
		{
			cbGravaImp.PerformCallback();
		}
}" />
                        <Image IconID="save_save_16x16">
                        </Image>
                    </dx:ASPxButton>
                    <dx:ASPxCallback ID="cbGravaImp" runat="server" ClientInstanceName="cbGravaImp" OnCallback="cbGravaImp_Callback">
                        <ClientSideEvents CallbackComplete="function(s, e) {
	if (s.cpNewWindowUrl != null) javascript:window.parent.CreateWindow('win_detalhes','Detalhes da Fiscalização','Pages/Administrativo/GerarMultaAutoImp.aspx?idProcesso='+s.cpNewWindowUrl);
}" EndCallback="function(s, e) {
}" />
                    </dx:ASPxCallback>
                </div>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
    <asp:ObjectDataSource ID="odsDispositivoLegal" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.FiscalizDispositivoLegalCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="GetDispositivosLegaisVisa" TypeName="FEESC.Model.BLL.Siatu.FiscalizDispositivoLegalBLL" UpdateMethod="Update"></asp:ObjectDataSource>
    <asp:ObjectDataSource ID="odsProcessos" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.ProcessoBLL"></asp:ObjectDataSource>
<asp:ObjectDataSource ID="odsTipoPenalidade" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.PenalidadeTipoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.PenalidadeTipoBLL" UpdateMethod="Update"></asp:ObjectDataSource>
    <asp:ObjectDataSource ID="odsFiscais" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.FiscalCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaFiscaisAtivosVisa" TypeName="FEESC.Model.BLL.Visa.FiscalBLL" UpdateMethod="Update"></asp:ObjectDataSource>
</asp:Content>
