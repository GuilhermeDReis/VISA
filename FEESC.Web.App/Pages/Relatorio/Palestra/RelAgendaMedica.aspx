<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="RelAgendaMedica.aspx.cs" Inherits="Visa.Pages.Relatorio.Palestra.RelAgendaMedica" Title="Untitled Page" %>

<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetAgendaMedicaSemana"
             TypeName="FEESC.Model.BLL.Visa.AgendaMedicoCartSaudeNomeMedicoBLL" />
             
        <ext:Store ID="StoreProcessos" runat="server" DataSourceID="ObjectDataSource1">
            <Reader>
                <ext:JsonReader ReaderID="Id">
                    <Fields>
                        <ext:RecordField Name="Id" />
                        <ext:RecordField Name="DataAgenda" />
                        <ext:RecordField Name="HoraInicio" />                        
                        <ext:RecordField Name="NomeMedico" />
                        <ext:RecordField Name="NumAtendimentos" />
                    </Fields>
                </ext:JsonReader>
            </Reader>
        </ext:Store>
        
        <ext:GridPanel runat="server" ID="GridPanelProcessos" Title="Agenda Médica" 
                       StoreID="StoreProcessos" Height="456" AutoExpandColumn="NomeMedico" >
            <ColumnModel ID="ColumnModel1" runat="server">
                <Columns>
                    <ext:Column DataIndex="Id" Header="Id" Hidden="true"/>
   	                <ext:Column DataIndex="DataAgenda" Header="Data" Fixed="true" Width="80" />
                    <ext:Column DataIndex="HoraInicio" Header="Hora Início" Fixed="true" Width="80" />
                    <ext:Column ColumnID="NomeMedico" DataIndex="NomeMedico" Header="Nome do Médico" />
                    <ext:Column DataIndex="NumAtendimentos" Header="Máx. Atendim." Width="80" />  
                </Columns>
            </ColumnModel>            

            <SelectionModel>            
                <ext:RowSelectionModel ID="RowSelectionModelProcessos" runat="server" SingleSelect="true" />        
            </SelectionModel>

            <BottomBar>
                <ext:PagingToolBar ID="PagingToolBar1" 
                    runat="server" 
                    PageSize="18" 
                    StoreID="StoreProcessos"
                    DisplayInfo="true" 
                    DisplayMsg="Exibindo {0} - {1} de {2} itens" 
                    EmptyMsg="Nenhuma agenda" 
                    />
            </BottomBar>                                          
        </ext:GridPanel>

        <br />
        
        <asp:Button ID="btConfirmar" runat="server" OnClick="btConfirmar_Click" Text="Gerar relatório" Width="150"/><br />
        
        <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" 
            Font-Size="8pt" Height="422px" Width="627px" Visible="false">
            <LocalReport ReportPath="Reports\Palestra\RelAgendaMedica.rdlc">
            </LocalReport>
        </rsweb:ReportViewer>
                
</asp:Content>
