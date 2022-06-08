/*
 * Ext JS Library 2.2
 * Copyright(c) 2006-2008, Ext JS, LLC.
 * licensing@extjs.com
 * 
 * http://extjs.com/license
 */


// Sample desktop configuration
VistaApp = new Ext.app.App({
	init :function(){
		Ext.QuickTips.init();
	}
});

function CreateWindow(id, title, url)
{
	var win = VistaApp.getDesktop().getWindow(id);  
	if(!win){
		win = VistaApp.getDesktop().createWindow({
			id: id,
			title:title,
			width:700,
			height:540,
			shim:false,
			animCollapse:false,
			constrainHeader:true,
			html: '<iframe src='+ url +' width="100%" height="100%" align="center" frameborder="0" marginheight="0" marginwidth="0" scrolling="yes"></iframe>',
			layout: 'fit'
		})        
	}
	win.show();
} 

function CreateSizedWindow(id, title, url, pWidth, pHeight)
{
	var win = VistaApp.getDesktop().getWindow(id);  
	if(!win){
		win = VistaApp.getDesktop().createWindow({
			id: id,
			title:title,
			width:pWidth,
			height:pHeight,
			shim:false,
			animCollapse:false,
			constrainHeader:true,
			html: '<iframe src='+ url +' width="100%" height="100%" align="center" frameborder="0" marginheight="0" marginwidth="0" scrolling="yes"></iframe>',
			layout: 'fit'
		})        
	}
	win.show();
} 

function CreateWindowModal(id, title, url)
{
	var win = VistaApp.getDesktop().getWindow(id);  
	if(!win){
		win = VistaApp.getDesktop().createWindow({
			id: id,
			title:title,
			modal:true,
			width:700,
			height:540,
			shim:false,
			animCollapse:false,
			constrainHeader:true,
			html: '<iframe src='+ url +' width="100%" height="100%" align="center" frameborder="0" marginheight="0" marginwidth="0" scrolling="yes"></iframe>',
			layout: 'fit'
		})        
	}
	win.show();
} 

function CreateFloatingPanel(id, text, contentEl){
	var win = new Ext.Panel({
		id:id,
		renderTo: 'x-desktop',
		closable: false,
		title:text,
		width:400,
		height:550,
		autoScroll:true, 
		border:true,
		collapsible:true,
		contentEl: contentEl
	});
}