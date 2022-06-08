using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ServicoVisa
{
    [Serializable]
    public class DocumentoProcesso
    {
        public string NomeDocumento { get; set; }
        public int IdProcesso { get; set; }
        public string Observacao { get; set; }
        public bool TemObservacao { get; set; }
        public string NomeUsuarioObservacao { get; set; }
        public int Situacao { get; set; }
        public int IdDocumentoProcesso { get; set; }
        public bool Enviado { get; set; }
        public DateTime? DataEnvio { get; set; }
        public int? IdArquivo { get; set; }
        public int? IdArquivoCMSDK { get; set; }

        public DocumentoProcesso()
        {

        }

        public DocumentoProcesso(int idDocumentoProcesso)
        {
            Carregar(idDocumentoProcesso);
        }

        public void Carregar(int idDocumentoProcesso)
        {
            string sql = @"select distinct docProc.id,
                                        doc.descricao NOME_ARQUIVO,
                                        docProc.Id_Processo,
                                        docProc.Descricao
                          from vs_doc_processo docProc
                         inner join vs_documento doc
                            on doc.id = docProc.Id_Documento
                         where docProc.id = " + idDocumentoProcesso +
                         " order by doc.descricao";

            Hashtable hash = Singleton<VsDocProcessoBLL>.Instance.ExecutaSqlQueryAsHashtable(sql)[0];

            PopularDocumentoProcesso(hash, this);

        }

        public List<DocumentoProcesso> RetornaDocumentosProcesso(int idProcesso)
        {
            string sql = @"select distinct docProc.id,
                                        doc.descricao NOME_ARQUIVO,
                                        docProc.Id_Processo,
                                        docProc.Descricao
                          from vs_doc_processo docProc
                         inner join vs_documento doc
                            on doc.id = docProc.Id_Documento
                         where id_processo = " + idProcesso + @"
                         order by doc.descricao";

            IList<Hashtable> hashLista = Singleton<VsDocProcessoBLL>.Instance.ExecutaSqlQueryAsHashtable(sql);
            List<DocumentoProcesso> listaRetorno = new List<DocumentoProcesso>();
            if (hashLista == null)
                return listaRetorno;

            foreach (var item in hashLista)
            {
                var documento = new DocumentoProcesso();
                PopularDocumentoProcesso(item, documento);
                listaRetorno.Add(documento);
            }

            return listaRetorno;
        }

        /// <summary>
        /// Popula o documento com o dados retornados da HashTable
        /// </summary>
        /// <param name="item">Dados retornados de um select</param>
        /// <param name="documento">Classe que será populada</param>
        private void PopularDocumentoProcesso(Hashtable item, DocumentoProcesso documento)
        {
            documento.IdDocumentoProcesso = Convert.ToInt32(item["ID"]);
            documento.IdProcesso = Convert.ToInt32(item["ID_PROCESSO"]);
            documento.NomeDocumento = Convert.ToString(item["NOME_ARQUIVO"]);

            var docUpload = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaUltimoDocProcUploadPorIdDocProcesso(documento.IdDocumentoProcesso);
            documento.Situacao = docUpload != null && docUpload.Data_deferimento != null ? (docUpload.Deferido ? 1 : 2) : (docUpload != null ? 0 : 4);
            documento.DataEnvio = docUpload != null ? (DateTime?)docUpload.Data_recebimento : null;
            documento.Enviado = docUpload != null && documento.DataEnvio.HasValue;
            documento.Observacao = docUpload != null ? docUpload.Descricao_deferido : null;
            documento.TemObservacao = !String.IsNullOrWhiteSpace(documento.Observacao);
            var usuario = docUpload != null ? Singleton<UsuarioBLL>.Instance.SelectByKey(docUpload.Id_usuario_deferimento) : null;
            documento.NomeUsuarioObservacao = usuario != null ? usuario.Nome : null;
            documento.IdArquivo = docUpload != null && docUpload.Arquivo != null ? (int?)docUpload.Arquivo.Id : null;
            documento.IdArquivoCMSDK = docUpload != null ? (int?)docUpload.Id_arquivoCmsdk : null;
        }
    }
}