<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CadReceitaTipo.aspx.cs" Inherits="Visa.Pages.Administrativo.CadReceitaTipo" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <dx:ASPxGridView ID="gridTipoReceituario" ClientInstanceName="gridTipoReceituario" KeyFieldName="Id" runat="server" AutoGenerateColumns="False" Width="100%" Theme="MetropolisBlue" DataSourceID="odsgridTipoReceituario" EnableTheming="True" OnCustomUnboundColumnData="gridTipoReceituario_CustomUnboundColumnData" OnRowInserting="gridTipoReceituario_RowInserting" OnRowUpdating="gridTipoReceituario_RowUpdating" OnRowDeleted="gridTipoReceituario_RowDeleted" OnRowInserted="gridTipoReceituario_RowInserted" OnRowUpdated="gridTipoReceituario_RowUpdated">
        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" ShowFilterRow="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsText Title="Tipo de Receituário" />
        <Columns>
            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px" ShowClearFilterButton="True">
            </dx:GridViewCommandColumn>
            <dx:GridViewDataTextColumn FieldName="Id" Caption="Id" VisibleIndex="1" Width="50px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <EditFormSettings Visible="false" />
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn FieldName="Codigo" Caption="Código" VisibleIndex="4" Width="60px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <PropertiesTextEdit>
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="3">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <PropertiesTextEdit>
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataComboBoxColumn Caption="Parâmetros" FieldName="Parametros" VisibleIndex="8" UnboundType="String">
                  <EditFormSettings Visible="true" />
                <PropertiesComboBox DataSourceID="odsParametros" TextField="CodigoMunicipio" ValueField="Id" ValueType="System.Int32">
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesComboBox>
                <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataComboBoxColumn>
          
            <dx:GridViewDataTextColumn Caption="parametroId" FieldName="ReceitaParametro.Id" Visible="false" VisibleIndex="2">
            </dx:GridViewDataTextColumn>
          
            <dx:GridViewDataSpinEditColumn Caption="Periodicidade" FieldName="Periodicidade" VisibleIndex="5" Width="100px">
                <PropertiesSpinEdit DisplayFormatString="g" EnableFocusedStyle="False">
                </PropertiesSpinEdit>
                <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataSpinEditColumn>
            <dx:GridViewDataSpinEditColumn Caption="Nº de folhas para PJ" FieldName="NumFolhasPj" VisibleIndex="6" Width="150px">
                <PropertiesSpinEdit DisplayFormatString="g" EnableFocusedStyle="False">
                </PropertiesSpinEdit>
                <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataSpinEditColumn>
            <dx:GridViewDataSpinEditColumn Caption="Nº de folhas para PJ" FieldName="NumFolhasPf" VisibleIndex="7" Width="150px">
                <PropertiesSpinEdit DisplayFormatString="g">
                </PropertiesSpinEdit>
                <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataSpinEditColumn>
          
        </Columns>
    </dx:ASPxGridView>
    <%--### Outros Componentes--%>
    <asp:ObjectDataSource ID="odsParametros" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaParametros" TypeName="FEESC.Model.BLL.Visa.ReceitaTipoBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.ReceitaTipoCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsgridTipoReceituario" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornarTodasOrdenadaPorDescricao" TypeName="FEESC.Model.BLL.Visa.ReceitaTipoBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.ReceitaTipoCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>


</asp:Content>
