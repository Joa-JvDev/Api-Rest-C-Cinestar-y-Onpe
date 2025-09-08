using System.Data;

namespace apiService.Dto
{
    public class DistritoResponse
    {
        //private (que solo vas a poder usarlo dentro de su misma clase)
        // public (que puedes usarlo donde tu mierdas quieras)
        public int idDistrito { get; set; }
        public string Detalle { get; set; }
        public DistritoResponse(DataRow dr)
        {
            idDistrito = int.Parse(dr["idDistrito"].ToString());
            Detalle = dr["Detalle"].ToString();
        }
    }
}
