<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CadParametros.aspx.cs" Inherits="Visa.Pages.Administrativo.CadParametros" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
     <script type="text/javascript">

        //função para determinar valor do objeto de validação dos campos
        function OnValidadeFields(s, e) {
            switch (s.globalName) {
                case "txtCodRegiao":
                    e.isValid = VefificaQuantidadeCaracteres(e.value.length, 5) ? true : false;
                    break;
                case "txtCodMunicipio":
                    e.isValid = VefificaQuantidadeCaracteres(e.value.length, 10) ? true : false;
                    break;
                case "txtUf":
                    e.isValid = VefificaQuantidadeCaracteres(e.value.length, 2) && !isNumber(e.value) ? true : false;
                    break;
            }
        }

        function VefificaQuantidadeCaracteres(length, lengthValidacao) {
            if (length <= lengthValidacao) {
                return true;
            }            
            return false;
        }

        function isNumber(n) {
            return !isNaN(parseFloat(n)) && isFinite(n);
        }

    </script>
    
    <dx:ASPxGridView ID="gridParametros" ClientInstanceName="gridParametros" KeyFieldName="Id" runat="server" AutoGenerateColumns="False" Width="100%" Theme="MetropolisBlue" DataSourceID="odsGridParametros" EnableTheming="True">
        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsText Title="Parâmetros" />
        <Columns>
            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px">
            </dx:GridViewCommandColumn>

            <dx:GridViewDataTextColumn FieldName="Id" Caption="Id" VisibleIndex="1" Width="50px" Visible="False">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />                
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <EditFormSettings Visible="false" />
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn Caption="Cod Região" FieldName="CodigoRegiao" VisibleIndex="2">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <PropertiesTextEdit ClientInstanceName="txtCodRegiao">
                    <ClientSideEvents Validation="OnValidadeFields" />
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn Caption="Cod Município" FieldName="CodigoMunicipio" VisibleIndex="3">
                 <PropertiesTextEdit ClientInstanceName="txtCodMunicipio">
                    <ClientSideEvents Validation="OnValidadeFields" />
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesTextEdit>
                <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn Caption="UF" FieldName="UF" VisibleIndex="4" Width="80px">
                 <PropertiesTextEdit ClientInstanceName="txtUf">
                    <ClientSideEvents Validation="OnValidadeFields"/>
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="false" />
                    </ValidationSettings>
                </PropertiesTextEdit>
                <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

        </Columns>
    </dx:ASPxGridView>
    <%--### Outros Componentes--%>
    <asp:ObjectDataSource ID="odsGridParametros" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.VsReceitaParametroBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.ReceitaParametroCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>
    
</asp:Content>
