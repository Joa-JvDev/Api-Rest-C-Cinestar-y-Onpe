using System.Data;

namespace apiService.Dto
{
    public class VotosResponse
    {
        public string DPD { get; set; }
        public int TV { get; set; }
        public string PTV { get; set; }
        public int TA { get; set; }
        public string PTA { get; set; }
        public int EH { get; set; }

        public VotosResponse(DataRow dr)
        {
            DPD = dr["DPD"].ToString();
            TV = int.Parse(dr["TV"].ToString());
            PTV = dr["PTV"].ToString();
            TA = int.Parse(dr["TA"].ToString());
            PTA = dr["PTA"].ToString();
            EH = int.Parse(dr["EH"].ToString());
        }




    }
}
