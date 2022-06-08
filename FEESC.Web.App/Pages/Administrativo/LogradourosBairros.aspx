<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="LogradourosBairros.aspx.cs" Inherits="Visa.Pages.Administrativo.LogradourosBairros" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <dx:ASPxGridView ID="gridLogradourosBairros" ClientInstanceName="gridLogradourosBairros" runat="server" AutoGenerateColumns="False"
        Width="100%" Theme="MetropolisBlue" EnableTheming="True" DataSourceID="odsGridLogradourosBairros"
        OnRowDeleted="gridLogradourosBairros_RowDeleted" OnRowInserted="gridLogradourosBairros_RowInserted" OnRowUpdated="gridLogradourosBairros_RowUpdated" OnCustomUnboundColumnData="gridLogradourosBairros_CustomUnboundColumnData">
        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" ShowFilterRow="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsText Title="Logradouros e Bairros" />
        <Columns>
            <dx:GridViewCommandColumn ShowClearFilterButton="True" VisibleIndex="0">
            </dx:GridViewCommandColumn>
            <dx:GridViewDataTextColumn FieldName="DescricaoBairro" VisibleIndex="1">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Tipo" FieldName="TipoLogradouro" VisibleIndex="2" UnboundType="String">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="DescricaoLogradouro" VisibleIndex="3">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Cep" VisibleIndex="4">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="CodigoLogradouro" VisibleIndex="5">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>          
        </Columns>
    </dx:ASPxGridView>
    <asp:ObjectDataSource ID="odsGridLogradourosBairros" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.ViLogradouroBairroBLL" DataObjectTypeName="FEESC.Model.CDL.Siatu.ViLogradouroBairroCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update">
        <DeleteParameters>
            <asp:Parameter Name="key" Type="Int32" />
        </DeleteParameters>
    </asp:ObjectDataSource>

</asp:Content>