<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ConferenciaAvisoVerbal.aspx.cs" Inherits="Visa.Pages.Fiscalizacao.ConferenciaAvisoVerbal" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
        <style type="text/css">
        a
        {
            cursor: pointer;
        }
    </style>
    <dx:ASPxGridView ID="gridAvisoVerbal" runat="server" 
        AutoGenerateColumns="False" 
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
        CssPostfix="Office2010Blue" DataSourceID="odsAvisoVerbal" KeyFieldName="Id" 
        ondetailrowexpandedchanged="gridAvisoVerbal_DetailRowExpandedChanged" 
        Width="100%" oncustombuttoncallback="gridAvisoVerbal_CustomButtonCallback">
        <Templates>
            <DetailRow>
                <dx:ASPxLabel ID="ASPxLabel1" runat="server" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue" Text="Observação">
                </dx:ASPxLabel>
                <br />
                <dx:ASPxMemo ID="memoObs" runat="server" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue" Height="140px" ReadOnly="True" 
                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="100%">
                </dx:ASPxMemo>
                <br />
                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Autuado: " 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue">
                </dx:ASPxLabel>
                <dx:ASPxLabel ID="lbNomePessoa" runat="server" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue">
                </dx:ASPxLabel>
                <br />
                <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="CPF/CNPJ: " 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue">
                </dx:ASPxLabel>
                <dx:ASPxLabel ID="lbCpfPessoa" runat="server" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue">
                </dx:ASPxLabel>
            </DetailRow>
        </Templates>
        <SettingsBehavior ColumnResizeMode="NextColumn" />
        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
            CssPostfix="Office2010Blue">
            <Header ImageSpacing="5px" SortingImageSpacing="5px">
            </Header>
            <LoadingPanel ImageSpacing="5px">
            </LoadingPanel>
        </Styles>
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
        <SettingsText Title="Conferência de Avisos Verbais" />
        <Columns>
            <dx:GridViewCommandColumn Visible="False" VisibleIndex="0" Width="120px">
            </dx:GridViewCommandColumn>
            <dx:GridViewDataDateColumn Caption="Data de retorno" FieldName="DataRetorno" 
                VisibleIndex="2" Width="180px">
                <PropertiesDateEdit Spacing="0">
                </PropertiesDateEdit>
            </dx:GridViewDataDateColumn>
            <dx:GridViewDataTextColumn Caption="Observação" FieldName="Observacao" 
                VisibleIndex="5">
                <CellStyle Wrap="False">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="3">
            </dx:GridViewDataTextColumn>
            <dx:GridViewCommandColumn ShowClearFilterButton="true" Caption="Ações" VisibleIndex="1" Width="90px">
                <CustomButtons>
                    <dx:GridViewCommandColumnCustomButton ID="concluir" Text="Concluir">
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
        <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
    </dx:ASPxGridView>
    <asp:ObjectDataSource ID="odsAvisoVerbal" runat="server"
        SelectMethod="RetornaAvisosPorIdFiscal" 
        TypeName="FEESC.Model.BLL.Visa.AvisoVerbalBLL" 
        onselecting="odsAvisoVerbal_Selecting">
        <SelectParameters>
            <asp:Parameter Name="idFiscal" Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>
</asp:Content>
