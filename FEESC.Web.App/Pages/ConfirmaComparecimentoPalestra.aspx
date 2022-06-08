<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ConfirmaComparecimentoPalestra.aspx.cs" Inherits="Visa.Pages.ConfirmaComparecimentoPalestra" %>
<%@ Register assembly="Coolite.Ext.Web" namespace="Coolite.Ext.Web" tagprefix="ext" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
        <br />
        <aquarium:ControllerDataSource ID="ControllerDataSourcePalestra" runat="server" 
            DataController="PALESTRA" DataView="grid">
        </aquarium:ControllerDataSource>
        <asp:Label ID="Label1" runat="server" Text="Palestra"></asp:Label><br />    
        <asp:DropDownList ID="ddlAgenda" runat="server" 
            DataSourceID="ControllerDataSourcePalestra" DataTextField="TEMA" 
            DataValueField="ID" Width="100%" AutoPostBack="True" 
            onselectedindexchanged="ddlAgenda_SelectedIndexChanged" 
            ondatabound="ddlAgenda_DataBound">
        </asp:DropDownList>
        <br />
        <br />
        <asp:Label ID="lbAgendaPalestra" runat="server" Text="Agenda da Palestra" 
            Visible="False"></asp:Label>
        <br />              
        <asp:GridView ID="GridViewAgenda" runat="server" AutoGenerateColumns="False" 
            DataKeyNames="Id" EmptyDataText="Nenhuma agenda encontrada" 
            onselectedindexchanged="GridViewAgenda_SelectedIndexChanged" 
            AllowPaging="True" PageSize="5" 
            onpageindexchanging="GridViewAgenda_PageIndexChanging">
            <Columns>
                <asp:CommandField SelectText="Selecionar" ShowSelectButton="True">
                <HeaderStyle Width="80px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>
                <asp:BoundField DataField="DataPalestra" DataFormatString="{0:dd/MM/yyyy}" 
                    HeaderText="Data da Palestra" SortExpression="DataPalestra">
                <HeaderStyle HorizontalAlign="Center" Width="150px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="HoraPalestra" DataFormatString="{0:HH:mm}" 
                    HeaderText="Hora da Palestra" SortExpression="HoraPalestra">
                <HeaderStyle HorizontalAlign="Center" Width="150px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
            </Columns>
        </asp:GridView>
        <br />
        <asp:Label ID="lbPessoasAgendadas" runat="server" 
            Text="Pessoas agendadas na Palestra" Visible="False"></asp:Label>
        <br />                      
        <aquarium:ControllerDataSource ID="ControllerDataSourcePalestraColaborador" 
            runat="server" DataController="PALESTRA_COLABORADOR">
        </aquarium:ControllerDataSource>
        <asp:GridView ID="gvPalestraColaborador" runat="server" 
            AutoGenerateColumns="False" DataKeyNames="ID" 
            onselectedindexchanged="gvPalestraColaborador_SelectedIndexChanged" 
            Font-Bold="False" onrowdatabound="gvPalestraColaborador_RowDataBound" Width="100%" >
            <Columns>
                <asp:CommandField SelectText="Confirmar" ShowSelectButton="True" >
                <HeaderStyle Width="80px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>
                <asp:BoundField DataField="RAZAO_SOCIAL" HeaderText="Nome" 
                    ReadOnly="True" SortExpression="RAZAO_SOCIAL" />
                <asp:BoundField DataField="CPF1" HeaderText="CPF" 
                    SortExpression="CPF1" >
                <HeaderStyle Width="100px" />
                </asp:BoundField>
                <asp:BoundField DataField="RG" HeaderText="RG" SortExpression="RG" 
                    ReadOnly="True" >
                <HeaderStyle Width="100px" />
                </asp:BoundField>
                <asp:BoundField DataField="TELEFONE" HeaderText="Telefone" ReadOnly="True" 
                    SortExpression="TELEFONE" >
                <HeaderStyle Width="100px" />
                </asp:BoundField>
                <asp:TemplateField HeaderText="Compareceu" SortExpression="COMPARECEU">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("COMPARECEU") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lbCompareceu" runat="server" Text='<%# Bind("COMPARECEU") %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle Width="100px" />
                </asp:TemplateField>
                <asp:TemplateField ShowHeader="False">
                    <ItemTemplate>
                        <asp:LinkButton ID="LinkButtonCertificado" runat="server" CausesValidation="false" 
                            CommandName="" onclick="LinkButtonCertificado_Click" Text="Certificado"></asp:LinkButton>
                        <asp:HiddenField ID="hfId" runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <br /> 
        <br />         
        
</asp:Content>
