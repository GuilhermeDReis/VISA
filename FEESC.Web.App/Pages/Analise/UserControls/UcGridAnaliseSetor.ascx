<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcGridAnaliseSetor.ascx.cs" Inherits="Visa.Pages.Analise.UserControls.UcGridAnaliseSetor" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>



<asp:ObjectDataSource ID="odsAnaliseSetor" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAnaliseDocSetorCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsAnaliseSetor_Selecting" SelectMethod="RetornaListaPorProcesso" TypeName="FEESC.Model.BLL.Visa.VsAnaliseDocSetorBLL" UpdateMethod="Update">
    <SelectParameters>
        <asp:Parameter Name="idProcesso" Type="Int32" />
    </SelectParameters>
</asp:ObjectDataSource>
    <dx:ASPxRoundPanel ID="rdpAnaliseDoc" runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Análise de documentação" ShowCollapseButton="true" Theme="MetropolisBlue" Width="100%">
        <PanelCollection>
<dx:PanelContent runat="server">
    <dx:ASPxGridView ID="gvAnaliseSetor" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvAnaliseSetor" DataSourceID="odsAnaliseSetor" EnableTheming="True" KeyFieldName="Id" OnCustomCallback="gvAnaliseSetor_CustomCallback" OnCustomUnboundColumnData="gvAnaliseSetor_CustomUnboundColumnData" Theme="MetropolisBlue" Width="100%">
        <Columns>
            <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="0">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Setor" FieldName="Setor.Descricao" ShowInCustomizationForm="True" VisibleIndex="6" Width="100px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Fiscais" FieldName="Fiscais" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="7">
                <CellStyle Wrap="True">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Observação" FieldName="AnaliseDocumentacao.Observacao" ShowInCustomizationForm="True" VisibleIndex="8">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Situação" FieldName="Situacao" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="9" Width="100px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataDateColumn Caption="Data de solicitação" FieldName="DataSolicitacao" ShowInCustomizationForm="True" VisibleIndex="3" Width="80px">
                <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                </PropertiesDateEdit>
            </dx:GridViewDataDateColumn>
            <dx:GridViewDataTextColumn Caption="Data de conclusão" FieldName="DataConclusaoAnalise" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="5" Width="80px">
                <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy">
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>
        </Columns>
    </dx:ASPxGridView>
            </dx:PanelContent>
</PanelCollection>
</dx:ASPxRoundPanel>


