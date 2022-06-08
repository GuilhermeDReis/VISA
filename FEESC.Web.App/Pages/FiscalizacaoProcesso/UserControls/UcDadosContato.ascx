<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcDadosContato.ascx.cs" Inherits="Visa.Pages.FiscalizacaoProcesso.UserControls.UcDadosContato" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>

<style>
    table.dxrpControl_MetropolisBlue {
        border-bottom-style: none;
        border-top-style: none;
    }
</style>
<dx:ASPxRoundPanel ID="rdpDadosReq" runat="server" HeaderText="Dados para contato" ShowCollapseButton="true" Theme="MetropolisBlue" Width="100%" AllowCollapsingByHeaderClick="True">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxGridView ID="gvDadosContato" runat="server" KeyFieldName="Id" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gvDadosContato" OnCustomCallback="gvDadosContato_CustomCallback" DataSourceID="odsDadosParaContato">
                <SettingsText Title="Fiscalizações por setor" />
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Contato" FieldName="TipoContato" VisibleIndex="0"
                            Width="80px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Nome" FieldName="Nome" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Telefones" FieldName="Telefones" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="E-mail" FieldName="Email" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                    </Columns>
            </dx:ASPxGridView>
            <asp:ObjectDataSource ID="odsDadosParaContato" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.ViPessoaTodasCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsDadosParaContato_Selecting" SelectMethod="RetornaContatosProcesso" TypeName="FEESC.Model.BLL.Siatu.ViPessoaTodasBLL" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter Name="processo" Type="Object" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>



