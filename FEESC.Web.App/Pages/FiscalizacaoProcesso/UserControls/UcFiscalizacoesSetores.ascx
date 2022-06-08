<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcFiscalizacoesSetores.ascx.cs" Inherits="Visa.Pages.FiscalizacaoProcesso.UserControls.UcFiscalizacoesSetores" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<style>
    table.dxrpControl_MetropolisBlue {
        border-bottom-style: none;
        border-top-style: none;
    }
</style>
<dx:ASPxRoundPanel ID="rdpFiscSetores" runat="server" HeaderText="Fiscalizações" ShowCollapseButton="true" Theme="MetropolisBlue" Width="100%" AllowCollapsingByHeaderClick="True">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxGridView ID="gvFiscSetores" runat="server" KeyFieldName="Id" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" OnCustomCallback="gvFiscSetores_CustomCallback" OnCustomUnboundColumnData="gvFiscSetores_CustomUnboundColumnData" DataSourceID="odsFiscSetores">
                <SettingsText Title="Fiscalizações por setor" />
                <Columns>
                    <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="0">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Setor" FieldName="Setor.Descricao" ShowInCustomizationForm="True" VisibleIndex="2" Width="120px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Fiscais" FieldName="Fiscais" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="3">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataDateColumn Caption="Data de encaminhamento" FieldName="DataInclusão" ShowInCustomizationForm="True" VisibleIndex="1" Width="150px">
                        <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                        </PropertiesDateEdit>
                    </dx:GridViewDataDateColumn>
                    <dx:GridViewDataCheckColumn Caption="Pronto para ir a campo" FieldName="ProntoParaCampo" ShowInCustomizationForm="True" VisibleIndex="5" Width="80px">
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataTextColumn Caption="Observação" FieldName="Observacao" ShowInCustomizationForm="True" VisibleIndex="4">
                    </dx:GridViewDataTextColumn>
                </Columns>
            </dx:ASPxGridView>
            <asp:ObjectDataSource ID="odsFiscSetores" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsFiscalizacaoSetorCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsFiscSetores_Selecting" SelectMethod="RetornaFiscSetoresAtuaisDaFiscalizacao" TypeName="FEESC.Model.BLL.Visa.VsFiscalizacaoSetorBLL" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter Name="idFisc" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>

