using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using System;

namespace Visa.Pages.EmitirProcesso.UserControl
{
    public partial class UcSegundaViaAlvara : System.Web.UI.UserControl
    {
        public VsSolicitacaoSegundaViaCDL SegundaVia { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SegundaVia == null) pnlSegundaVia.Visible = false;
        }

        protected void cbkSegundaViaResumo_Load(object sender, EventArgs e)
        {
            if (SegundaVia == null) return;
            var alvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(SegundaVia.ProcessoOriginal.Id);
            lblDataEmissao.Text = alvara.DataEmissao.HasValue ? alvara.DataEmissao.Value.ToString("dd/MM/yyyy HH:mm:ss") : "Não informada";
            lblDataPeticao.Text = alvara.DataPeticao.HasValue ? alvara.DataPeticao.Value.ToString("dd/MM/yyyy HH:mm:ss") : "Não infromada";
            lblDataValidade.Text = alvara.DataValidade.HasValue ? alvara.DataValidade.Value.ToString("dd/MM/yyyy HH:mm:ss") : "Não informada";
            lblNumeroProcesso.Text = SegundaVia.ProcessoOriginal.ToString();
            lblStatus.Text = alvara.SituacaoAlvaraSanitario();
        }
    }
}