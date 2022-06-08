<%@ Control Language="C#" AutoEventWireup="true" Codebehind="Console.ascx.cs" Inherits="Visa.WebUserControls.Console" %>
<style type="text/css">
    #dhtmlgoodies_leftPanel
{
	/* Styling the help panel */
	background-color: #E2EBED; /* Blue background color */
	color: #FFF; /* White text color */
	font-family: Trebuchet MS, Lucida Sans Unicode, Arial, sans-serif; /* Which font to use */ /* You shouldn't change these 5 options unless you need to */	
	height: 100%;
	left: 0px;
	z-index: 10;
	position: absolute;
	display: none;
}

#dhtmlgoodies_leftPanel #leftPanelContent
{
	padding: 0px;
}
#dhtmlgoodies_leftPanel .closeLink
{
	/* Layout of close link */
	padding-left: 2px;
	padding-right: 2px;
	background-color: #FFF;	
	position: absolute;
	top: 2px;
	right: 2px;
	border: 1px solid #000;
	color: #000;
	font-size: 0.8em;
	
}

</style>
<div id="dhtmlgoodies_leftPanel">
    &nbsp;<a class="closeLink" href="#" onclick="initSlideLeftPanel();return false"><font
        color="black">Fechar</font></a>
    <br />
    <div id="leftPanelContent" style="padding-top: 10px">
        <!-- This is the content -->
        <center>
            <p>
                <font size="3" style="font-family: Times New Roman" color="black"><i><b>Console</b></i></font></p>
        </center>
        <div style="padding-top: 5px; margin: 10px">
            <asp:LinkButton ID="lkBtHelp" runat="server" OnClick="lkBtHelp_Click" ForeColor="Black"
                CausesValidation="False">Ajuda</asp:LinkButton>
        </div>
    </div>
</div>
