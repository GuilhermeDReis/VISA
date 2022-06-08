using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Model.BLL.Erp;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages
{
    public partial class AutoPenalidadeNovo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void odsPessoa_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var idProcesso = Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idProcesso"].ToString());
            var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(int.Parse(idProcesso.ToString()));
            e.InputParameters["AKey"] = processo.IdPessoa;
        }

        protected void cbConcluir_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<AutoPenalidadeBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                ProcessoCDL processo = CriaProcesso(CarregaAutoInfracao().Pessoa.Id);//Singleton<ProcessoBLL>.Instance.retornaProcessoAleatorioNaoVinculadoAutoPenalidade();//CriaProcesso(CarregaAutoInfracao().Pessoa.Id);//Criação de processo no ERP
                int idpenalidade = Singleton<AutoPenalidadeBLL>.Instance.GravaPenalidade(txtEspecificacao.Text, ListaPenalidades(), ListaDispLegais(), processo, CarregaAutoInfracao(), ListaFiscais());
                trans.Commit();
                Master.MostrarAvisoCallback("Auto de infração criado com sucesso.", cbConcluir);
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar o auto de infração. Erro: " + tk.Token + ".", cbConcluir);
            }
        }

        private AutoInfracaoCDL CarregaAutoInfracao()
        {
            int idAutoInfra = int.Parse(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idAtIn"].ToString()).ToString());
            AutoInfracaoCDL autoInfracao = Singleton<AutoInfracaoBLL>.Instance.SelectByKey(idAutoInfra);
            return autoInfracao;
        }

        private List<FiscalizDispositivoLegalCDL> ListaDispLegais()
        {
            List<FiscalizDispositivoLegalCDL> list = new List<FiscalizDispositivoLegalCDL>();

            for (int i = 0; i > gvDispLegais.VisibleRowCount; i++)
            {
                var id = gvDispLegais.GetRowValues(i, "Id");
                list.Add(Singleton<FiscalizDispositivoLegalBLL>.Instance.SelectByKey(int.Parse(id.ToString())));
            }

            return list;
        }

        private List<PenalidadeItemCDL> ListaPenalidades()
        {
            List<PenalidadeItemCDL> list = new List<PenalidadeItemCDL>();

            for (int i = 0; i > gvPenalidades.VisibleRowCount; i++)
            {
                var id = gvPenalidades.GetRowValues(i, "Id");
                list.Add(Singleton<PenalidadeItemBLL>.Instance.SelectByKey(int.Parse(id.ToString())));
            }

            return list;
        }

        private List<FiscalCDL> ListaFiscais()
        {
            List<FiscalCDL> list = new List<FiscalCDL>();

            for (int i = 0; i > gvFiscais.VisibleRowCount; i++)
            {
                var id = gvFiscais.GetRowValues(i, "Id");
                list.Add(Singleton<FiscalBLL>.Instance.SelectByKey(int.Parse(id.ToString())));
            }

            return list;
        }

        private ProcessoCDL CriaProcesso(int idPessoa)
        {
            int chaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(idPessoa);

            SwFiscTipoProtocoloERPCDL prazo = Singleton<SwFiscTipoProtocoloERPBLL>.Instance.SelectByKey(18);
            string observacao = "Abertura de processo realizado pelo sistema de Vigilância Sanitária (VISA), referente à multa gerada por um auto de penalidade";
            ProcessoCDL processo = Singleton<ProcessoBLL>.Instance.CriaProcessoERP("18", 32, 32003, chaveErp, observacao, txtAutoInfraDesc.Text, "1103", "1103", false, prazo.Prazo);

            return processo;
        }

        protected void txtAutoInfraDesc_Init(object sender, EventArgs e)
        {
            txtAutoInfraDesc.Text = CarregaAutoInfracao().Observacao;
        }

        protected void txtAutoInfracao_Init(object sender, EventArgs e)
        {
            txtAutoInfracao.Text = CarregaAutoInfracao().NumeroInfracao.ToString();
        }
        protected void gvPenalidades_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvPenalidades.DataBind();
        }

        protected void gvFiscais_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvFiscais.DataBind();
        }

        protected void gvDispLegais_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvDispLegais.DataBind();
        }

        protected void gvPessoa_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvPessoa.DataBind();
        }

        protected void hfListas_Load(object sender, EventArgs e)
        {
            if (hfListas.Contains("idPenalidade") && hfListas.Contains("idFiscais") && hfListas.Contains("idDispLegal"))
                return;

            hfListas.Set("idPenalidade", "");
            hfListas.Set("idFiscais", "");
            hfListas.Set("idDispLegal", "");
        }

        protected void gvDispLegais_Load(object sender, EventArgs e)
        {
            if (!hfListas.Contains("idDispLegal"))
                return;
            string ids = hfListas.Get("idDispLegal").ToString();
            List<FiscalizDispositivoLegalCDL> itens = new List<FiscalizDispositivoLegalCDL>();

            if (!String.IsNullOrEmpty(ids))
            {
                var lista = ids.Split(';');

                foreach (string id in lista)
                {
                    if (!String.IsNullOrEmpty(id))
                        itens.Add(Singleton<FiscalizDispositivoLegalBLL>.Instance.SelectByKey(int.Parse(id)));
                }
            }

            gvDispLegais.DataSource = itens;
        }

        protected void gvPenalidades_Load(object sender, EventArgs e)
        {
            if (!hfListas.Contains("idPenalidade"))
                return;
            string ids = hfListas.Get("idPenalidade").ToString();
            List<PenalidadeTipoCDL> itens = new List<PenalidadeTipoCDL>();

            if (!String.IsNullOrEmpty(ids))
            {
                var lista = ids.Split(';');

                foreach (string id in lista)
                {
                    if (!String.IsNullOrEmpty(id))
                        itens.Add(Singleton<PenalidadeTipoBLL>.Instance.SelectByKey(int.Parse(id)));
                }
            }

            gvPenalidades.DataSource = itens;
        }

        protected void gvFiscais_Load(object sender, EventArgs e)
        {
            if (!hfListas.Contains("idFiscais"))
                return;
            string ids = hfListas.Get("idFiscais").ToString();
            List<FiscalCDL> itens = new List<FiscalCDL>();

            if (!String.IsNullOrEmpty(ids))
            {
                var lista = ids.Split(';');

                foreach (string id in lista)
                {
                    if (!String.IsNullOrEmpty(id))
                        itens.Add(Singleton<FiscalBLL>.Instance.SelectByKey(int.Parse(id)));
                }
            }

            gvFiscais.DataSource = itens;
        }
    }
}