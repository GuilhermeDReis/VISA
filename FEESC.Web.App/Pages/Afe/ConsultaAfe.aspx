<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="ConsultaAfe.aspx.cs" Inherits="Visa.Pages.Afe.ConsultaAfe" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div>
        <dx:ASPxGridView ID="ASPxGridView1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False" 
            DataSourceID="ObjectDataSource1" 
            oncustombuttoncallback="ASPxGridView1_CustomButtonCallback">
            <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                <Header ImageSpacing="5px" SortingImageSpacing="5px">
                </Header>
                <LoadingPanel ImageSpacing="5px">
                </LoadingPanel>
            </Styles>
            <SettingsPager PageSize="20">
            </SettingsPager>
            <ImagesFilterControl>
                <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                </LoadingPanel>
            </ImagesFilterControl>
            <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                </LoadingPanelOnStatusBar>
                <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                </LoadingPanel>
            </Images>
            <SettingsText Title="Taxas Emitidas" />
            <Columns>
                <dx:GridViewDataDateColumn Caption="Data de Emissão" FieldName="DataEmissao" 
                    VisibleIndex="19" Width="130px">
                    <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy HH:mm:ss" Spacing="0">
                    </PropertiesDateEdit>
                </dx:GridViewDataDateColumn>
                <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="21">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Requerente" FieldName="Pessoa.Nome" 
                    VisibleIndex="15">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Processo ERP" FieldName="Processo" 
                    VisibleIndex="17">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Usuário" FieldName="Usuario.Nome" 
                    VisibleIndex="22">
                </dx:GridViewDataTextColumn>
                <dx:GridViewCommandColumn ShowClearFilterButton="true" VisibleIndex="0" Width="100px">
                    <CustomButtons>
                        <dx:GridViewCommandColumnCustomButton ID="emitir" Text="Emitir relatório">
                        </dx:GridViewCommandColumnCustomButton>
                    </CustomButtons>
                </dx:GridViewCommandColumn>
            </Columns>
            <StylesPager>
                <PageNumber ForeColor="#3E4846">
                </PageNumber>
                <Summary ForeColor="#1E395B">
                </Summary>
            </StylesPager>
            <Settings ShowFilterRow="True" ShowTitlePanel="True" />
            <StylesEditors ButtonEditCellSpacing="0">
                <ProgressBar Height="21px">
                </ProgressBar>
            </StylesEditors>
        </dx:ASPxGridView>
        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" 
            SelectMethod="RetornaAutorizacoesFuncionamento" 
            TypeName="FEESC.Model.BLL.Visa.VsAutorizacaoFuncionamentoBLL">
        </asp:ObjectDataSource>
        <%--<asp:ObjectDataSource ID="odsAutorizacoes" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.VsAutorizacaoFuncionamentoBLL">
            <SelectParameters>
                <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String" />
            </SelectParameters>
        </asp:ObjectDataSource>--%>
    </div>
</asp:Content>
