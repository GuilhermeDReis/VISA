using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model;
using DevExpress.Web;
using FEESC.Model.CDL.Siatu;
using UCrypt.vb.ClassUCrypt;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;

namespace Visa.Pages.Autos
{
    public partial class ConsultaAutos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var flFiltro = nbOpcoes.Groups[0].FindControl("flFiltros") as ASPxFormLayout;
            var cbxFiscal = flFiltro.FindControl("cbxFiscal") as ASPxComboBox;
            var tbCpfCnpj = flFiltro.FindControl("tbCpfCnpj") as ASPxTextBox;

            string sql = AtualizaGrid(tbCpfCnpj.Text);

            var callbackId = Page.Request.Params["__CALLBACKID"];
            bool isCallbackGrid = IsCallback && !string.IsNullOrEmpty(callbackId) && callbackId.Contains("$gvListaAutos");

            if (isCallbackGrid)
            {
                fsqlAutos.SelectCommand = sql;
                gvListaAutos.DataBind();
            }

            cbxFiscal.DataBind();
        }

        protected void cbxFiscal_Init(object sender, EventArgs e)
        {
            var flFiltro = nbOpcoes.Groups[0].FindControl("flFiltros") as ASPxFormLayout;
            var cbxFiscal = flFiltro.FindControl("cbxFiscal") as ASPxComboBox;
            fsqlFiscais.SelectCommand = @"select distinct fiscal.id, usuario.nome from vs_fiscal fiscal
                                            inner join siatublu.usuario usuario
                                            on usuario.id_usuario = fiscal.id_usuario
                                            where fiscal.id_aplicacao = 3
                                            order by usuario.nome";
            fsqlFiscais.DataBind();

            

            SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            if (user != null)
            {
                FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(Convert.ToInt32(user.IdUsuarioSiatu));
                cbxFiscal.Value = fiscal.Id;
            }
        }

        protected void cbpConsultaAvisos_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            var flFiltro = nbOpcoes.Groups[0].FindControl("flFiltros") as ASPxFormLayout;
            var tbCpfCnpj = flFiltro.FindControl("tbCpfCnpj") as ASPxTextBox;

            if (e.Parameter.Equals("concluir"))
            {
                List<object> listaAutosSelecionados = gvListaAutos.GetSelectedFieldValues("ID","TIPO");
                foreach (object[] item in listaAutosSelecionados) 
                {
                    int id = int.Parse(item[0].ToString());
                    string tipo = item[1].ToString();
                    if (string.Equals(tipo, "auto de infração", StringComparison.OrdinalIgnoreCase))
                    {
                        AutoInfracaoCDL autoInfracao = Singleton<AutoInfracaoBLL>.Instance.SelectByKey(id);
                        autoInfracao.Concluido = true;
                        Singleton<AutoInfracaoBLL>.Instance.Update(autoInfracao);
                    }
                    if (string.Equals(tipo, "aviso verbal", StringComparison.OrdinalIgnoreCase))
                    {
                        AvisoVerbalCDL avisoVerbal = Singleton<AvisoVerbalBLL>.Instance.SelectByKey(id);
                        avisoVerbal.Concluido = true;
                        Singleton<AvisoVerbalBLL>.Instance.Update(avisoVerbal);
                    }
                    if (string.Equals(tipo, "auto de intimação", StringComparison.OrdinalIgnoreCase))
                    {
                        AutoIntimacaoCDL autoIntimacao = Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(id);
                        autoIntimacao.Concluido = true;
                        Singleton<AutoIntimacaoBLL>.Instance.Update(autoIntimacao);
                    }
                }
                fsqlAutos.SelectCommand = AtualizaGrid(tbCpfCnpj.Text);
                //gvListaAutos.DataBind();
            }
            else if (e.Parameter.Equals("pesquisar"))
            {
                fsqlAutos.SelectCommand = AtualizaGrid(tbCpfCnpj.Text);

                //gvListaAutos.DataBind();
                return;
            }
        }

        private string AtualizaGrid(string cpfCnpj)
        {
            cpfCnpj = cpfCnpj.Replace(".", "");
            cpfCnpj = cpfCnpj.Replace("/", "");
            cpfCnpj = cpfCnpj.Replace("-", "");


            var flFiltro = nbOpcoes.Groups[0].FindControl("flFiltros") as ASPxFormLayout;
            var ckbAutoInfracao = flFiltro.FindControl("ckbAutoInfracao") as ASPxCheckBox;
            var ckbAutoIntimacao = flFiltro.FindControl("ckbAutoIntimacao") as ASPxCheckBox;
            var ckbAvisoVerbal = flFiltro.FindControl("ckbAvisoVerbal") as ASPxCheckBox;

            bool autoInfracao = ckbAutoInfracao.Checked;
            bool autoIntimacao = ckbAutoIntimacao.Checked;
            bool avisoVerbal = ckbAvisoVerbal.Checked;

            string sql = null;

            if (autoInfracao)
            {
                if (!string.IsNullOrEmpty(sql))
                {
                    sql += " union ";
                }
                sql += RetornaSqlParaAutoInfracao(cpfCnpj);
            }
            if (autoIntimacao)
            {
                if (!string.IsNullOrEmpty(sql))
                {
                    sql += " union ";
                }
                sql += RetornaSqlParaAutoIntimacao(cpfCnpj);
            }
            if (avisoVerbal)
            {
                if (!string.IsNullOrEmpty(sql))
                {
                    sql += " union ";
                }
                sql += RetornaSqlParaAviso(cpfCnpj);
            }

            //fsqlAutos.SelectCommand = sql;
            //gvListaAutos.DataBind();
            return sql;
        }

        protected void cbpConsultaAvisos_Load(object sender, EventArgs e)
        {
            var flFiltro = nbOpcoes.Groups[0].FindControl("flFiltros") as ASPxFormLayout;
            var tbCpfCnpj = flFiltro.FindControl("tbCpfCnpj") as ASPxTextBox;
            AtualizaGrid(tbCpfCnpj.Text);
        }

        private string RetornaSqlParaAviso(string cpfCnpj)
        {
            var flFiltro = nbOpcoes.Groups[0].FindControl("flFiltros") as ASPxFormLayout;
            var cbxFiscal = flFiltro.FindControl("cbxFiscal") as ASPxComboBox;
            var tbCmc = flFiltro.FindControl("tbCmc") as ASPxTextBox;
            var dtDataInicio = flFiltro.FindControl("dtDataInicio") as ASPxDateEdit;
            var dtDataFinal = flFiltro.FindControl("dtDataFinal") as ASPxDateEdit;

            string sql = @" select aviso.id ID,
                               null DATA,
                               aviso.observacao OBSERVACAO,
                               aviso.id_pessoa ID_PESSOA,
aviso.id_fiscalizacao_ocorrencia ID_OCORRENCIA,
aviso.id_fiscal ID_FISCAL,
aviso.Concluido CONCLUIDO,
                               'Aviso Verbal' TIPO,
                               sPessoa.Nome NOME_PESSOA,
                               sPessoa.Cpf_Cnpj CPF_CNPJ,
                               sPessoa.Cmc CMC,
                               usuario.nome NOME_USUARIO
                          from feesc.vs_aviso_verbal aviso
                        inner join siatublu.pessoa sPessoa
                          on sPessoa.Id_Pessoa = aviso.id_pessoa
                        inner join feesc.vs_fiscal fiscal
                          on fiscal.id = aviso.id_fiscal
                        inner join siatublu.usuario usuario
                          on usuario.id_usuario = fiscal.id_usuario 
                        where 1=1 ";
            if (!string.IsNullOrEmpty(cpfCnpj))
            {
                sql += "and sPessoa.cpf_cnpj =  '" + cpfCnpj + "' ";
            }
            if (!string.IsNullOrEmpty(tbCmc.Text))
            {
                sql += " and sPessoa.cmc = '" + tbCmc.Text + "' ";
            }
            if (cbxFiscal.SelectedIndex > -1)
            {
                sql += " and fiscal.id = '" + cbxFiscal.SelectedItem.Value + "' ";
            }
            if(!string.IsNullOrEmpty(dtDataInicio.Text) && !string.IsNullOrEmpty(dtDataFinal.Text)){
                
            }
            return sql;
        }

        private string RetornaSqlParaAutoInfracao(string cpfCnpj)
        {
            var flFiltro = nbOpcoes.Groups[0].FindControl("flFiltros") as ASPxFormLayout;
            var cbxFiscal = flFiltro.FindControl("cbxFiscal") as ASPxComboBox;
            var tbCmc = flFiltro.FindControl("tbCmc") as ASPxTextBox;
            var dtDataInicio = flFiltro.FindControl("dtDataInicio") as ASPxDateEdit;
            var dtDataFinal = flFiltro.FindControl("dtDataFinal") as ASPxDateEdit;

            string sql = @" select infracao.id ID,
                               infracao.data_infracao DATA,
                               infracao.observacao OBSERVACAO,
                               infracao.id_pessoa ID_PESSOA,
infracao.id_fiscalizacao_ocorrencia ID_OCORRENCIA,
infracao.id_fiscal ID_FISCAL,
infracao.concluido CONCLUIDO,
                               'Auto de infração' as TIPO,
                               sPessoa.Nome NOME_PESSOA,
                               sPessoa.Cpf_Cnpj CPF_CNPJ,
                               sPessoa.Cmc CMC,
                               usuario.nome NOME_USUARIO
                          from vs_auto_infracao infracao
                        inner join siatublu.pessoa sPessoa
                          on sPessoa.Id_Pessoa = infracao.id_pessoa
                        inner join feesc.vs_fiscal fiscal
                          on fiscal.id = infracao.id_fiscal
                        inner join siatublu.usuario usuario
                          on usuario.id_usuario = fiscal.id_usuario 
                        where 1=1 ";
            if (!string.IsNullOrEmpty(cpfCnpj))
            {
                sql += "and sPessoa.cpf_cnpj =  '" + cpfCnpj + "' ";
            }
            if (!string.IsNullOrEmpty(tbCmc.Text))
            {
                sql += " and sPessoa.cmc = '" + tbCmc.Text + "' ";
            }
            if (cbxFiscal.SelectedIndex > -1)
            {
                sql += " and fiscal.id = '" + cbxFiscal.SelectedItem.Value + "' ";
            }
            if (!string.IsNullOrEmpty(dtDataInicio.Text) && !string.IsNullOrEmpty(dtDataFinal.Text))
            {
                sql += " and infracao.data_infracao between '"+dtDataInicio.Text+ "' and '"+dtDataFinal.Text+"' ";
            }
            else if (!string.IsNullOrEmpty(dtDataInicio.Text))
            {
                sql += " and infracao.data_infracao = '" + dtDataInicio.Text + "' ";
            }
            return sql;
        }

        private string RetornaSqlParaAutoIntimacao(string cpfCnpj)
        {
            var flFiltro = nbOpcoes.Groups[0].FindControl("flFiltros") as ASPxFormLayout;
            var cbxFiscal = flFiltro.FindControl("cbxFiscal") as ASPxComboBox;
            var tbCmc = flFiltro.FindControl("tbCmc") as ASPxTextBox;
            var dtDataInicio = flFiltro.FindControl("dtDataInicio") as ASPxDateEdit;
            var dtDataFinal = flFiltro.FindControl("dtDataFinal") as ASPxDateEdit;

            string sql = @" select intimacao.id ID,
                               intimacao.data_intimacao DATA,
                               intimacao.observacao OBSERVACAO,
                               intimacao.id_pessoa ID_PESSOA,
intimacao.id_fiscalizacao_ocorrencia ID_OCORRENCIA,
intimacao.id_fiscal ID_FISCAL,
intimacao.concluido CONCLUIDO,
                               'Auto de intimação' as TIPO,
                               sPessoa.Nome NOME_PESSOA,
                               sPessoa.Cpf_Cnpj CPF_CNPJ,
                               sPessoa.Cmc CMC,
                               usuario.nome NOME_USUARIO
                          from vs_auto_intimacao intimacao
                        inner join siatublu.pessoa sPessoa
                          on sPessoa.Id_Pessoa = intimacao.id_pessoa
                        inner join feesc.vs_fiscal fiscal
                          on fiscal.id = intimacao.id_fiscal
                        inner join siatublu.usuario usuario
                          on usuario.id_usuario = fiscal.id_usuario 
                        where 1=1 ";
            if (!string.IsNullOrEmpty(cpfCnpj))
            {
                sql += "and sPessoa.cpf_cnpj =  '" + cpfCnpj + "' ";
            }
            if (!string.IsNullOrEmpty(tbCmc.Text))
            {
                sql += " and sPessoa.cmc = '" + tbCmc.Text + "' ";
            }
            if (cbxFiscal.SelectedIndex > -1)
            {
                sql += " and fiscal.id = '" + cbxFiscal.SelectedItem.Value + "' ";
            }
            if (!string.IsNullOrEmpty(dtDataInicio.Text) && !string.IsNullOrEmpty(dtDataFinal.Text))
            {
                sql += " and intimacao.data_intimacao between '" + dtDataInicio.Text + "' and '" + dtDataFinal.Text + "' ";
            }
            else if (!string.IsNullOrEmpty(dtDataInicio.Text))
            {
                sql += " and intimacao.data_intimacao = '" + dtDataInicio.Text + "' ";
            }
            return sql;
        }

        protected void gvListaAutos_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "CPF_CNPJ_FORMATADO")
            {
                string cpfCnpj = (string) e.GetListSourceFieldValue("CPF_CNPJ");
                e.Value = Util.FormataCpfCnpj(cpfCnpj);

            }
            if (e.Column.FieldName == "CONCLUIDO_INT")
            {
                int concluido = int.Parse(e.GetListSourceFieldValue("CONCLUIDO").ToString());
                if (concluido == 0)
                {
                    e.Value = false;
                }
                else if (concluido == 1)
                {
                    e.Value = true;
                }
            }
        }

        protected void btVisualizarAuto_Load(object sender, EventArgs e)
        {
            ASPxButton button = sender as ASPxButton;

            GridViewDataItemTemplateContainer container = button.NamingContainer as GridViewDataItemTemplateContainer;

            string idPessoa = DataBinder.Eval(container.DataItem, "ID_PESSOA").ToString();
            string idOcorrencia = DataBinder.Eval(container.DataItem, "ID_OCORRENCIA").ToString();
            string idAuto = DataBinder.Eval(container.DataItem, "ID").ToString();
            string idFiscal = DataBinder.Eval(container.DataItem, "ID_FISCAL").ToString();

            string pagina = DataBinder.Eval(container.DataItem, "TIPO").ToString();
            if (string.Equals(pagina, "Aviso Verbal", StringComparison.OrdinalIgnoreCase))
            {
                pagina = "Autos/AvisoVerbal";
            }
            else if (string.Equals(pagina, "Auto de Infração", StringComparison.OrdinalIgnoreCase))
            {
                pagina = "Fiscalizacao/AutoInfracao";
            }
            else if (string.Equals(pagina, "Auto de Intimação", StringComparison.OrdinalIgnoreCase))
            {
                pagina = "Fiscalizacao/AutoIntimacao";
            }


            string link = "../../../Pages/"+pagina+".aspx?idPessoa=" + Singleton<ClassUCrypt>.Instance.Encrypt(idPessoa)
                + "&idOcorrencia=" + Singleton<ClassUCrypt>.Instance.Encrypt(idOcorrencia) 
                + "&idFiscal=" + Singleton<ClassUCrypt>.Instance.Encrypt(idFiscal)
                + "&idAuto=" + Singleton<ClassUCrypt>.Instance.Encrypt(idAuto)
                + "&acao=" + Singleton<ClassUCrypt>.Instance.Encrypt("visualizar");

            button.ClientSideEvents.Click = @"function(s, e) { window.open('" + link + "') }";

        }
    }
}