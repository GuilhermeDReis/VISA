<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="AutoImposicaoConsulta.aspx.cs" Inherits="Visa.Pages.Administrativo.AutoImposicaoConsulta" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>




<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">
        function CriaMulta(value) {
            if (value != null)
                cbEmitirMulta.PerformCallback(value);
        }

        function ImpAutoPenalidade(value) {
            if (value != null)
                cbImpAuto.PerformCallback(value);
        }

    </script>

    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" DefaultButton="btnPesquisa" Theme="Office2010Blue" Width="100%" HeaderText="Filtro">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <table>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Processo:" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxTextBox ID="tbProcesso" runat="server" Theme="Office2010Blue" Width="170px" ClientInstanceName="tbProcesso">
                            </dx:ASPxTextBox>
                        </td>
                        <td>
                            <dx:ASPxButton ID="btnPesquisa" runat="server" AutoPostBack="False" Theme="Office2010Blue" ClientInstanceName="btnPesquisa">
                                <ClientSideEvents Click="function(s, e) {
	gvAutos.PerformCallback();
}" />
                                <Image IconID="zoom_zoom_16x16">
                                </Image>
                            </dx:ASPxButton>
                        </td>
                    </tr>
                </table>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <dx:ASPxGridView ID="gvAutos" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvAutos" EnableTheming="True" OnCustomCallback="gvAutos_CustomCallback" Theme="Office2010Blue" Width="100%" OnCustomUnboundColumnData="gvAutos_CustomUnboundColumnData">
        <ClientSideEvents CustomButtonClick="function(s, e) {
	if(e.buttonID == 'btnMulta')
		gvAutos.GetRowValues(e.visibleIndex,'ProcessoAdministrativo.Id', CriaMulta);
	else if(e.buttonID  == 'btnAutoPenalidade')
		gvAutos.GetRowValues(e.visibleIndex,'Id', ImpAutoPenalidade);
	else if(e.buttonID  == 'btnImp')
		cbImprimir.PerformCallback(e.visibleIndex);
    else if(e.buttonID  == 'btnImpDesconto')
		cbImprimirDesconto.PerformCallback(e.visibleIndex);
}" />
        <Columns>
            <dx:GridViewDataDateColumn FieldName="Data" VisibleIndex="5" Width="80px">
            </dx:GridViewDataDateColumn>
            <dx:GridViewDataTextColumn Caption="Número" FieldName="NumeroAutoInfracao" VisibleIndex="1">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataCheckColumn FieldName="Ativo" VisibleIndex="6" Width="50px">
            </dx:GridViewDataCheckColumn>
            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="11">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataCheckColumn Caption="Multa" FieldName="TemMulta" UnboundType="Boolean" VisibleIndex="7" Width="50px">
            </dx:GridViewDataCheckColumn>
            <dx:GridViewDataTextColumn Caption="Pessoa" FieldName="PessoaNome" UnboundType="String" VisibleIndex="3">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="CpfCnpj" UnboundType="String" VisibleIndex="2">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Cmc" FieldName="Cmc" VisibleIndex="4" Width="65px" UnboundType="String">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Processo" FieldName="ProcessoNum" UnboundType="String" VisibleIndex="0" Width="95px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewCommandColumn ButtonType="Image" Caption="Ações" VisibleIndex="10" Width="80px">
                <CustomButtons>
                    <dx:GridViewCommandColumnCustomButton ID="btnMulta">
                        <Image IconID="actions_additem_16x16" ToolTip="Adicionar multa ao auto de imposição">
                        </Image>
                    </dx:GridViewCommandColumnCustomButton>
                    <dx:GridViewCommandColumnCustomButton ID="btnImp">
                        <Image IconID="print_print_16x16" ToolTip="Imprimir multa">
                        </Image>
                    </dx:GridViewCommandColumnCustomButton>
                    <dx:GridViewCommandColumnCustomButton ID="btnImpDesconto">
                        <Image IconID="numberformats_percentage_16x16" ToolTip="Imprimir multa com desconto">
                        </Image>
                    </dx:GridViewCommandColumnCustomButton>
                    <dx:GridViewCommandColumnCustomButton ID="btnAutoPenalidade" Visibility="Invisible">
                        <Image IconID="reports_report_16x16" ToolTip="Imprimir auto de penalidade">
                        </Image>
                    </dx:GridViewCommandColumnCustomButton>
                </CustomButtons>
            </dx:GridViewCommandColumn>
            <dx:GridViewDataTextColumn FieldName="ProcessoAdministrativo.Id" Visible="False" VisibleIndex="12">
            </dx:GridViewDataTextColumn>
        </Columns>
        <Settings ShowTitlePanel="True" />
        <SettingsText Title="Autos de imposições" />
    </dx:ASPxGridView>
    <asp:ObjectDataSource ID="odsAuto" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAutoImposicaoPenalidadeCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsAuto_Selecting" SelectMethod="RetornaAutoPorIdProcessoAdm" TypeName="FEESC.Model.BLL.Visa.VsAutoImposicaoPenalidadeBLL" UpdateMethod="Update">
        <SelectParameters>
            <asp:Parameter Name="idProcesso" Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="odsAutosPadrao" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAutoImposicaoPenalidadeCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaListaDeAutosSemMulta" TypeName="FEESC.Model.BLL.Visa.VsAutoImposicaoPenalidadeBLL" UpdateMethod="Update"></asp:ObjectDataSource>
    <dx:ASPxCallback ID="cbEmitirMulta" runat="server" ClientInstanceName="cbEmitirMulta" OnCallback="cbEmitirMulta_Callback">
        <ClientSideEvents CallbackComplete="function(s, e) {
	if (s.cpNewWindowUrl != null) javascript:window.parent.CreateWindow('win_detalhes','Detalhes da Fiscalização','Pages/Administrativo/GerarMultaAutoImp.aspx?idProcesso='+s.cpNewWindowUrl);
}" />
    </dx:ASPxCallback>
    <dx:ASPxCallback ID="cbImprimir" runat="server" ClientInstanceName="cbImprimir" OnCallback="cbImprimir_Callback">
    </dx:ASPxCallback>
        <dx:ASPxCallback ID="cbImprimirDesconto" runat="server" ClientInstanceName="cbImprimirDesconto" OnCallback="cbImprimirDesconto_Callback">
    </dx:ASPxCallback>
    <dx:ASPxCallback ID="cbImpAuto" runat="server" ClientInstanceName="cbImpAuto" OnCallback="cbImpAuto_Callback">
    </dx:ASPxCallback>
</asp:Content>
