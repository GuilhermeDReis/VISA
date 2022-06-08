<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CadAtividadesMedicas.aspx.cs" Inherits="Visa.Pages.Administrativo.CadAtividadesMedicas" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">    
    <dx:ASPxGridView ID="gridAtividadesMedicas" ClientInstanceName="gridAtividadesMedicas" KeyFieldName="Id" runat="server" AutoGenerateColumns="False" Width="100%" Theme="MetropolisBlue" DataSourceID="odsGridAtividadesMedicas" EnableTheming="True" OnRowDeleted="gridAtividadesMedicas_RowDeleted" OnRowInserted="gridAtividadesMedicas_RowInserted" OnRowUpdated="gridAtividadesMedicas_RowUpdated">
        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsText Title="Atividades Médicas" />
        <Columns>
            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px">
            </dx:GridViewCommandColumn>
            <dx:GridViewDataTextColumn FieldName="Id" Caption="Id" VisibleIndex="1" Width="50px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <EditFormSettings Visible="false" />
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Observacao" Caption="Observação" VisibleIndex="3">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <PropertiesTextEdit>
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="false" />
                    </ValidationSettings>
                </PropertiesTextEdit>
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
            <dx:GridViewDataCheckColumn Caption="Atv. PJ" FieldName="AtividadePj" VisibleIndex="4" Width="60px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataCheckColumn>
            <dx:GridViewDataCheckColumn Caption="Ativo" FieldName="Ativo" VisibleIndex="5" Width="50px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataCheckColumn>
        </Columns>
    </dx:ASPxGridView>
    <%--### Outros Componentes--%>
    <asp:ObjectDataSource ID="odsGridAtividadesMedicas" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.AtividadeMedicaBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.AtividadeMedicaCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>
    
</asp:Content>
