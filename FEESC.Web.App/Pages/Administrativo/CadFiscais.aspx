<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CadFiscais.aspx.cs" Inherits="Visa.Pages.Administrativo.CadFiscais" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <dx:ASPxGridView ID="gridFiscais" ClientInstanceName="gridFiscais" KeyFieldName="Id" runat="server" AutoGenerateColumns="False" Width="100%" Theme="MetropolisBlue" DataSourceID="odsGridFiscais" EnableTheming="True" OnRowInserting="gridFiscais_RowInserting" OnRowUpdating="gridFiscais_RowUpdating" OnRowDeleted="gridFiscais_RowDeleted" OnRowInserted="gridFiscais_RowInserted" OnRowUpdated="gridFiscais_RowUpdated">
        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsText Title="Fiscais" />
        <Columns>
            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px">
            </dx:GridViewCommandColumn>

            <dx:GridViewDataTextColumn Caption="Código" FieldName="Id" Visible="false" VisibleIndex="1" Width="60px">
                <EditFormSettings Visible="False" />
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <PropertiesTextEdit>
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>


            <dx:GridViewDataTextColumn FieldName="Usuario.Id" Caption="UsuarioId" ReadOnly="true" Visible="false" VisibleIndex="2" Width="80px">
                 <EditFormSettings Visible="True" />
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataComboBoxColumn Caption="Nome" FieldName="Usuario.Nome" VisibleIndex="3">
                <EditFormSettings Visible="True" />
                <PropertiesComboBox DataSourceID="odsUsuarios" TextField="Nome" ValueField="Id" ClientInstanceName="cbUsuario">
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesComboBox>
                <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataComboBoxColumn>

            <dx:GridViewDataTextColumn FieldName="DataHoraInativacao" VisibleIndex="4" Visible="False">
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn FieldName="ObsInativacao" Visible="false" VisibleIndex="5">
                 <EditFormSettings Visible="True" />
                <PropertiesTextEdit ClientInstanceName="txtObs">
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataCheckColumn FieldName="Ativo" VisibleIndex="6" Width="50px">
                <PropertiesCheckEdit ClientInstanceName="chkAtivo">
                    
                </PropertiesCheckEdit>
            </dx:GridViewDataCheckColumn>


            <dx:GridViewDataComboBoxColumn FieldName="TipoFiscal.Id" Caption="Tipo Fiscal" Visible="false" VisibleIndex="7">
                <EditFormSettings Visible="true" />
                <PropertiesComboBox ValueType="System.Int32">
                    <Items>
                        <dx:ListEditItem Text="" Value="-1" />
                        <dx:ListEditItem Text="Técnico" Value="1" />
                        <dx:ListEditItem Text="Fiscal" Value="2" />
                    </Items>
                </PropertiesComboBox>
                <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataComboBoxColumn>
            


        </Columns>

    </dx:ASPxGridView>
    <%--### Outros Componentes--%>
    <asp:ObjectDataSource ID="odsUsuarios" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.UsuarioBLL"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsGridFiscais" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaTodosFiscaisVisa" TypeName="FEESC.Model.BLL.Visa.FiscalBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.FiscalCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsAplicacao" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Framework.BLL.SisAplicacaoBLL"></asp:ObjectDataSource>



</asp:Content>
