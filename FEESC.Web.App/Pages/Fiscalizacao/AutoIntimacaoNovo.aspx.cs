using DevExpress.Web;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.Fiscalizacao
{
    public partial class AutoIntimacaoNovo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //listaExigencias - datasource na session para não fazer sempre viajem ao banco
            //listaIrregularidades - datasource na session para não fazer sempre viajem ao banco
            var callbackId = Page.Request.Params["__CALLBACKID"];
            var eventTarget = Page.Request.Params["__EVENTTARGET"];

            string idPessoa = "";
            string idOcorrencia = "";
            string idAuto = "";

            if (!String.IsNullOrEmpty(Request.Params["idPessoa"]) &&
            !String.IsNullOrEmpty(Request.Params["idFiscOcorrencia"]) &&
            !String.IsNullOrEmpty(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idPessoa"])) &&
            !String.IsNullOrEmpty(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idFiscOcorrencia"])))
            {
                idPessoa = Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idPessoa"]);
                idOcorrencia = Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idFiscOcorrencia"]);
                if (!String.IsNullOrEmpty(Request.Params["idAutoIntimacao"]) && !String.IsNullOrEmpty(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idAutoIntimacao"])))
                    idAuto = Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idAutoIntimacao"]);
                cbpMenuLateral.ClientVisible = false;
            }

            if(!hfExig.Contains("carregado") && !hfIrreg.Contains("carregado"))
            {
                Session["listaIrregularidades"] = null;
                Session["listaExigencias"] = null;
            }

            var EhCallbackNosDataSource = !string.IsNullOrEmpty(callbackId) && (callbackId.Contains("$cbDeletarExig")
            || callbackId.Contains("$cbDeletarIrreg") || callbackId.Contains("$cbGravarAuto") || callbackId.Contains("$fPopupMensagem"));
            if (!EhCallbackNosDataSource)
            {
                if (!String.IsNullOrEmpty(idOcorrencia))
                {
                    var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
                    var tbCpfCnpj = flFiltro.FindControl("tbCpfCnpj") as ASPxTextBox;
                    var pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(Convert.ToInt32(idPessoa));
                    var tbNomeFiscal = formDadosIntima.FindControl("tbNomeFiscal") as ASPxTextBox;
                    var tbNumIntima = formDadosIntima.FindControl("tbNumIntima") as ASPxTextBox;
                    var dtDataIntima = formDadosIntima.FindControl("dtDataIntima") as ASPxDateEdit;
                    var dtDataRetorno = formDadosIntima.FindControl("dtDataRetorno") as ASPxDateEdit;
                    var memoEnquadra = formDadosIntima.FindControl("memoEnquadra") as ASPxMemo;


                    if (String.IsNullOrEmpty(idAuto))
                    {
                        SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                        FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
                        lbPessoa.Text = pessoa.Nome;
                        tbNomeFiscal.Text = fiscal.Usuario.Nome;
                        pDados.ClientVisible = true;
                        idPessoa = pessoa.Id.ToString();
                    }
                    else
                    {
                        var auto = Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(Convert.ToInt32(idAuto));
                        lbPessoa.Text = auto.Pessoa.Nome;
                        tbNomeFiscal.Text = auto.Fiscal.Usuario.Nome;
                        pDados.ClientVisible = true;
                        idPessoa = auto.Pessoa.Id.ToString();
                        tbNumIntima.Text = auto.NumeroIntimacao.ToString();
                        dtDataIntima.Value = auto.DataIntimacao;
                        dtDataRetorno.Value = auto.DataRetorno;
                        memoEnquadra.Text = auto.Observacao;
                    }
                }

                if (String.IsNullOrEmpty(idAuto) && Session["listaIrregularidades"] == null && Session["listaExigencias"] == null)
                {
                    Session["listaIrregularidades"] = new List<AutoIntimacaoIrregularidadeCDL>();
                    Session["listaExigencias"] = new List<AutoIntimacaoExigenciaCDL>();
                    hfExig.Set("carregado", true);
                    hfIrreg.Set("carregado", true);
                }
                else if (!String.IsNullOrEmpty(idAuto))
                {
                    Session["listaIrregularidades"] = Singleton<AutoIntimacaoIrregularidadeBLL>.Instance.SelectIrregularidadeByIdIntimacao(Convert.ToInt32(idAuto));
                    Session["listaExigencias"] = Singleton<AutoIntimacaoExigenciaBLL>.Instance.SelectByIdIntimacao(Convert.ToInt32(idAuto));
                    hfExig.Set("carregado", true);
                    hfIrreg.Set("carregado", true);
                }

                if ((!hfDadosPag.Contains("idPessoa") && !hfDadosPag.Contains("idOcorrencia") && !hfDadosPag.Contains("idAuto")) ||
                    (hfDadosPag.Get("idPessoa") == null && hfDadosPag.Get("idOcorrencia") == null && hfDadosPag.Get("idAuto") == null))
                {
                    hfDadosPag.Set("idPessoa", idPessoa);
                    hfDadosPag.Set("idOcorrencia", idOcorrencia);
                    hfDadosPag.Set("idAuto", idAuto);
                }

                gvExigencias.DataSource = Session["listaExigencias"];
                gvIrregularidades.DataSource = Session["listaIrregularidades"];
                gvExigencias.DataBind();
                gvIrregularidades.DataBind();
            }
        }

        protected void cbpMenuLateral_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {

        }

        protected void pnGrid_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            try
            {
                var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
                var tbCpfCnpj = flFiltro.FindControl("tbCpfCnpj") as ASPxTextBox;

                var pessoa = Singleton<PessoaBLL>.Instance.RetornaPessoaCpf_Cnpj(tbCpfCnpj.Text);
                if (pessoa == null)
                {
                    lbPessoa.Text = "Nenhuma pessoa encontrada com o CPF/CNPJ " + tbCpfCnpj.Text;
                    pDados.ClientVisible = false;
                    return;
                }
                var tbNomeFiscal = formDadosIntima.FindControl("tbNomeFiscal") as ASPxTextBox;
                var tbNumIntima = formDadosIntima.FindControl("tbNumIntima") as ASPxTextBox;
                var dtDataIntima = formDadosIntima.FindControl("dtDataIntima") as ASPxDateEdit;
                var dtDataRetorno = formDadosIntima.FindControl("dtDataRetorno") as ASPxDateEdit;
                var memoEnquadra = formDadosIntima.FindControl("memoEnquadra") as ASPxMemo;


                if (String.IsNullOrEmpty(Convert.ToString(Session["idAutoIntima"])))
                {
                    SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                    FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
                    lbPessoa.Text = pessoa.Nome;
                    tbNomeFiscal.Text = fiscal.Usuario.Nome;
                    pDados.ClientVisible = true;
                    hfDadosPag.Set("idPessoa", pessoa.Id);
                }
            }
            catch (Exception ex)
            {

            }
        }

        protected void cbpIrregularidade_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (e.Parameter.Equals("salvar"))
            {
                if (!hfIrreg.Contains("cpIndex") || hfIrreg.Get("cpIndex") == null)
                {
                    List<AutoIntimacaoIrregularidadeCDL> list = (List<AutoIntimacaoIrregularidadeCDL>)Session["listaIrregularidades"];
                    AutoIntimacaoIrregularidadeCDL novo = new AutoIntimacaoIrregularidadeCDL();
                    novo.Descricao = memoDescIrregularidade.Text;
                    list.Add(novo);
                    Session["listaIrregularidades"] = list;
                    cbpIrregularidade.JSProperties["cpFechar"] = true;
                }
                else
                {
                    List<AutoIntimacaoIrregularidadeCDL> list = (List<AutoIntimacaoIrregularidadeCDL>)Session["listaIrregularidades"];
                    var item = list[Convert.ToInt32(hfIrreg.Get("cpIndex"))];
                    item.Descricao = memoDescIrregularidade.Text;
                    list[Convert.ToInt32(hfIrreg.Get("cpIndex"))] = item;
                    Session["listaIrregularidades"] = list;
                    cbpIrregularidade.JSProperties["cpFechar"] = true;
                }
            }
            else if (hfIrreg.Contains("cpIndex") && hfIrreg.Get("cpIndex") != null)
            {
                List<AutoIntimacaoIrregularidadeCDL> list = (List<AutoIntimacaoIrregularidadeCDL>)Session["listaIrregularidades"];
                var item = list[Convert.ToInt32(hfIrreg.Get("cpIndex"))];
                memoDescIrregularidade.Text = item.Descricao;
            }
        }

        protected void cbpExigencia_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (e.Parameter.Equals("salvar"))
            {
                if (!hfExig.Contains("cpIndex") || hfExig.Get("cpIndex") == null)
                {
                    List<AutoIntimacaoExigenciaCDL> list = (List<AutoIntimacaoExigenciaCDL>)Session["listaExigencias"];
                    AutoIntimacaoExigenciaCDL novo = new AutoIntimacaoExigenciaCDL();
                    novo.Descricao = memoExigencia.Text;
                    novo.Ordem = 0;
                    novo.PrazoDias = Convert.ToInt32(sePrazoVolta.Value);
                    novo.PrazoImediato = cbPrazoImediato.Checked;
                    list.Add(novo);
                    Session["listaExigencias"] = list;
                    cbpExigencia.JSProperties["cpFechar"] = true;
                }
                else
                {
                    List<AutoIntimacaoExigenciaCDL> list = (List<AutoIntimacaoExigenciaCDL>)Session["listaExigencias"];
                    var item = list[Convert.ToInt32(hfExig.Get("cpIndex"))];
                    item.Descricao = memoExigencia.Text;
                    item.Ordem = 0;
                    item.PrazoDias = Convert.ToInt32(sePrazoVolta.Value);
                    item.PrazoImediato = cbPrazoImediato.Checked;
                    list[Convert.ToInt32(hfExig.Get("cpIndex"))] = item;
                    Session["listaExigencias"] = list;
                    cbpExigencia.JSProperties["cpFechar"] = true;
                }
            }
            else if (hfExig.Contains("cpIndex") && hfExig.Get("cpIndex") != null)
            {
                List<AutoIntimacaoExigenciaCDL> list = (List<AutoIntimacaoExigenciaCDL>)Session["listaExigencias"];
                var item = list[Convert.ToInt32(hfExig.Get("cpIndex"))];
                memoExigencia.Text = item.Descricao;
                sePrazoVolta.Value = item.PrazoDias;
                cbPrazoImediato.Checked = item.PrazoImediato;
            }
        }

        protected void gvExigencias_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvExigencias.DataBind();
        }

        protected void gvIrregularidades_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvIrregularidades.DataBind();
        }

        protected void cbDeletarIrreg_Callback(object source, CallbackEventArgs e)
        {
            if (!String.IsNullOrEmpty(e.Parameter))
            {
                List<AutoIntimacaoIrregularidadeCDL> list = (List<AutoIntimacaoIrregularidadeCDL>)Session["listaIrregularidades"];
                list.Remove(list[Convert.ToInt32(e.Parameter)]);
                Session["listaIrregularidades"] = list;
                Master.ApresentarAvisoCallback("Deletado da lista com sucesso.", cbDeletarIrreg);
            }
        }

        protected void cbDeletarExig_Callback(object source, CallbackEventArgs e)
        {
            if (!String.IsNullOrEmpty(e.Parameter))
            {
                List<AutoIntimacaoExigenciaCDL> list = (List<AutoIntimacaoExigenciaCDL>)Session["listaExigencias"];
                list.Remove(list[Convert.ToInt32(e.Parameter)]);
                Session["listaExigencias"] = list;
                Master.ApresentarAvisoCallback("Deletado da lista com sucesso.", cbDeletarExig);
            }
        }

        protected void cbGravarAuto_Callback(object source, CallbackEventArgs e)
        {
            var transc = Singleton<AutoIntimacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                if (String.IsNullOrEmpty(Convert.ToString(hfDadosPag.Get("idAuto"))))
                {
                    var novoAuto = new AutoIntimacaoCDL();
                    novoAuto.Pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(Convert.ToInt32(hfDadosPag.Get("idPessoa")));
                    novoAuto.DataIntimacao = dtDataIntima.Date;
                    novoAuto.DataRetorno = dtDataRetorno.Date;
                    novoAuto.Exercicio = DateTime.Now.Year;
                    SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                    FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
                    novoAuto.Fiscal = fiscal;
                    novoAuto.FiscalizacaoOcorrencia = String.IsNullOrEmpty(Convert.ToString(hfDadosPag.Get("idOcorrencia"))) ? null : Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectByKey(Convert.ToInt32(hfDadosPag.Get("idOcorrencia")));
                    novoAuto.Observacao = memoEnquadra.Text;
                    novoAuto.Origem = 0;
                    novoAuto.NumeroIntimacao = String.IsNullOrEmpty(tbNumIntima.Text) ? Singleton<AutoIntimacaoBLL>.Instance.RetornaProximoNumero() : Convert.ToInt32(tbNumIntima.Text);
                    novoAuto.Numero = novoAuto.NumeroIntimacao;
                    novoAuto.Concluido = false;
                    if (!String.IsNullOrEmpty(Convert.ToString(hfDadosPag.Get("idOcorrencia"))))
                    {
                        var fiscaisFisc = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscalizacao(novoAuto.FiscalizacaoOcorrencia.Fiscalizacao.Id);
                        var fiscais = new List<FiscalCDL>();
                        foreach(var item in fiscaisFisc)
                            fiscais.Add(item.Fiscal);

                        if (!fiscais.Contains(fiscal))
                        {
                            var fiscOc = new FiscalizacaoFiscalCDL();
                            fiscOc.DataEnvioFiscal = DateTime.Now;
                            fiscOc.Fiscal = fiscal;
                            fiscOc.Fiscalizacao = novoAuto.FiscalizacaoOcorrencia.Fiscalizacao;
                            fiscOc.FiscalizacaoOcorrencia = novoAuto.FiscalizacaoOcorrencia;
                            fiscOc.FiscalizacaoSetor = null;
                            fiscOc.Usuario = null;
                            Singleton<FiscalizacaoFiscalBLL>.Instance.Insert(fiscOc);
                        }
                    }
                    Singleton<AutoIntimacaoBLL>.Instance.Insert(novoAuto);

                    var listaExig = (List<AutoIntimacaoExigenciaCDL>)Session["listaExigencias"];
                    var listaIrreg = (List<AutoIntimacaoIrregularidadeCDL>)Session["listaIrregularidades"];

                    foreach (var item in listaExig)
                    {
                        item.AutoIntimacao = novoAuto;
                        Singleton<AutoIntimacaoExigenciaBLL>.Instance.Insert(item);
                    }

                    foreach (var irreg in listaIrreg)
                    {
                        irreg.AutoIntimacao = novoAuto;
                        Singleton<AutoIntimacaoIrregularidadeBLL>.Instance.Insert(irreg);
                    }

                    hfDadosPag.Set("idAuto", novoAuto.Id);
                }
                else
                {
                    var autoIntima = Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(Convert.ToInt32(hfDadosPag.Get("idAuto")));
                    autoIntima.DataIntimacao = dtDataIntima.Date;
                    autoIntima.DataRetorno = dtDataRetorno.Date;
                    autoIntima.Exercicio = DateTime.Now.Year;
                    SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                    FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
                    autoIntima.Fiscal = fiscal;
                    autoIntima.Observacao = memoEnquadra.Text;
                    autoIntima.NumeroIntimacao = String.IsNullOrEmpty(tbNumIntima.Text) ? Singleton<AutoIntimacaoBLL>.Instance.RetornaProximoNumero() : Convert.ToInt32(tbNumIntima.Text);
                    autoIntima.Numero = autoIntima.NumeroIntimacao;
                    autoIntima.Concluido = false;
                    if (!String.IsNullOrEmpty(Convert.ToString(hfDadosPag.Get("idOcorrencia"))))
                    {
                        var fiscaisFisc = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscalizacao(autoIntima.FiscalizacaoOcorrencia.Fiscalizacao.Id);
                        var fiscais = new List<FiscalCDL>();
                        foreach (var item in fiscaisFisc)
                            fiscais.Add(item.Fiscal);

                        if (!fiscais.Contains(fiscal))
                        {
                            var fiscOc = new FiscalizacaoFiscalCDL();
                            fiscOc.DataEnvioFiscal = DateTime.Now;
                            fiscOc.Fiscal = fiscal;
                            fiscOc.Fiscalizacao = autoIntima.FiscalizacaoOcorrencia.Fiscalizacao;
                            fiscOc.FiscalizacaoOcorrencia = autoIntima.FiscalizacaoOcorrencia;
                            fiscOc.FiscalizacaoSetor = null;
                            fiscOc.Usuario = null;
                            Singleton<FiscalizacaoFiscalBLL>.Instance.Insert(fiscOc);
                        }
                    }
                    Singleton<AutoIntimacaoBLL>.Instance.Update(autoIntima);

                    var listaExig = (List<AutoIntimacaoExigenciaCDL>)Session["listaExigencias"];
                    var listaIrreg = (List<AutoIntimacaoIrregularidadeCDL>)Session["listaIrregularidades"];

                    foreach (var item in listaExig)
                    {
                        item.AutoIntimacao = autoIntima;
                        Singleton<AutoIntimacaoExigenciaBLL>.Instance.InsertOrUpdate(item);
                    }

                    foreach (var irreg in listaIrreg)
                    {
                        irreg.AutoIntimacao = autoIntima;
                        Singleton<AutoIntimacaoIrregularidadeBLL>.Instance.InsertOrUpdate(irreg);
                    }
                }

                transc.Commit();
                Master.ApresentarAvisoCallback("Auto de intimação gravado com sucesso!", cbGravarAuto);
            }
            catch (Exception ex)
            {
                transc.Rollback();
                var token = Global.Log(ex);
                Master.ApresentarAvisoCallback("Ocorreu um problema ao tentar gravar o auto de intimação. Erro: " + token, cbGravarAuto);
                throw;
            }
        }
    }
}