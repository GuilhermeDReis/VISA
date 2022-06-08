<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcLancamentos.ascx.cs" Inherits="Visa.Pages.FiscalizacaoProcesso.UserControls.UcLancamentos" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>
<%@ Register src="../../EmitirProcesso/UserControl/UcAlteraDataValidade.ascx" tagname="ucalteradatavalidade" tagprefix="uc2" %>
<%@ Register src="../../EmitirProcesso/UserControl/UcGerarLancamentos.ascx" tagname="ucgerarlancamentos" tagprefix="uc1" %>

<dx:ASPxRoundPanel ID="rpLancamentos" runat="server" ClientInstanceName="rpLancamentos" HeaderText="Lançamentos" ShowCollapseButton="true" Theme="MetropolisBlue" Width="100%">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxGridView ID="gvLancamentos" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvLancamentos" DataSourceID="odsLancamentos" EnableTheming="True" KeyFieldName="Id" Theme="MetropolisBlue" Width="100%">
                <Columns>
                    <dx:GridViewDataTextColumn Caption="Situação" FieldName="LancSituacao" ShowInCustomizationForm="True" VisibleIndex="7">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Exercicio" ShowInCustomizationForm="True" VisibleIndex="3" Width="65px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Valor do lançamento" FieldName="ValorLancamento" ShowInCustomizationForm="True" VisibleIndex="5">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Valor atualizado" FieldName="ValorAtualizado" ShowInCustomizationForm="True" VisibleIndex="6">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="16">
                    </dx:GridViewDataTextColumn>
                </Columns>
            </dx:ASPxGridView>
            <asp:ObjectDataSource ID="odsLancamentos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.LancamentoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsLancamentos_Selecting" SelectMethod="RetornaLancamentosPorProcesso" TypeName="FEESC.Model.BLL.Siatu.LancamentoBLL" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter Name="idProcesso" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>


