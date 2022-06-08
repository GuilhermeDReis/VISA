<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CadLotes.aspx.cs" Inherits="Visa.Pages.Administrativo.CadLotes" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

<dx:ASPxGridView ID="gridLotes" ClientInstanceName="gridLotes" KeyFieldName="Id" runat="server" AutoGenerateColumns="False" Width="100%" Theme="MetropolisBlue" DataSourceID="odsGridLotes" EnableTheming="True">
        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsText Title="Lotes" />
        <Columns>
            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px">
            </dx:GridViewCommandColumn>
            <dx:GridViewDataTextColumn FieldName="Id" Caption="Id" VisibleIndex="1" Width="50px">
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
            <dx:GridViewDataCheckColumn Caption="Ativo" FieldName="Ativo" VisibleIndex="5" Width="50px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataCheckColumn>
            <dx:GridViewDataDateColumn Caption="Fim" FieldName="DataFim" VisibleIndex="4" Width="80px">
                <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy" EnableFocusedStyle="False">
                </PropertiesDateEdit>
                <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataDateColumn>
            <dx:GridViewDataDateColumn Caption="Início" FieldName="DataInicio" VisibleIndex="3" Width="80px">
                <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                    <ValidationSettings Display="Dynamic">
                    </ValidationSettings>
                </PropertiesDateEdit>
                <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataDateColumn>
        </Columns>
    </dx:ASPxGridView>
    <%--### Outros Componentes--%>
    <asp:ObjectDataSource ID="odsGridLotes" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.LoteReceituarioBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.LoteReceituarioCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>
    

</asp:Content>
