<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CadClasseProdutosEmpresa.aspx.cs" Inherits="Visa.Pages.Administrativo.CadClasseProdutosEmpresa" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <dx:ASPxGridView ID="gridClasseProdutosEmpresa" ClientInstanceName="gridClasseProdutosEmpresa" KeyFieldName="Id" runat="server" AutoGenerateColumns="False" Width="100%" Theme="MetropolisBlue" DataSourceID="odsGridClasseProdutosEmpresa" EnableTheming="True" OnRowDeleted="gridClasseProdutosEmpresa_RowDeleted" OnRowInserted="gridClasseProdutosEmpresa_RowInserted" OnRowUpdated="gridClasseProdutosEmpresa_RowUpdated">
        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" ShowFilterRow="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsText Title="Classe de Produtos Empresa" />
        <Columns>

            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px" ShowClearFilterButton="True">
            </dx:GridViewCommandColumn>

            <dx:GridViewDataTextColumn FieldName="Id" Visible="false" Caption="Id" VisibleIndex="1" Width="50px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <EditFormSettings Visible="false" />
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="2">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <PropertiesTextEdit>
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>

        </Columns>
    </dx:ASPxGridView>
    <%--### Outros Componentes--%>
    <asp:ObjectDataSource ID="odsGridClasseProdutosEmpresa" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.VsClasseProdutoEmpresaBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.VsClasseProdutoEmpresaCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update">
        <DeleteParameters>
            <asp:Parameter Name="key" Type="Int32" />
        </DeleteParameters>
    </asp:ObjectDataSource>

</asp:Content>
