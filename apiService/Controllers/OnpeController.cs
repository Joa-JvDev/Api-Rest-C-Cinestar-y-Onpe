using apiService.Data;
using apiService.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace apiService.Controllers
{
    [ApiController]
    [Route("onpe")]
    public class OnpeController : ControllerBase
    {
        Db db = new Db("onpe");

        [HttpGet("votos/{inicio}/{fin}")]
        public List<VotosResponse> GetVotos(string inicio, string fin)
        {

            db.Sentencia("usp_getVotos " + inicio + "," + fin);
            DataTable dt = db.getDataTable();
            if (dt.Rows.Count == 0) return null;

            List<VotosResponse> votos = new List<VotosResponse>();
            foreach (DataRow dr in dt.Rows)
                votos.Add(new VotosResponse(dr));

            return votos;
        }

        [HttpGet("distritos/{id}")]
        public DistritoResponse GetDistritos(string id)
        {
            db.Sentencia("usp_getDistritos " + id);
            DataTable dt = db.getDataTable();
            if (dt.Rows.Count == 0) return null;
            DataRow dr = dt.Rows[0];
            DistritoResponse distrito = new DistritoResponse(dr);
            return distrito;
        }

    }
}
