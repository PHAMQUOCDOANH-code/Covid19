using Covid19.DAL;

namespace Covid19.BLL
{
    public class TinhTrangBLL
    {
        private readonly TinhTrangDAL dal = new();

        public List<TinhTrangDTO> LayTatCa() =>
            dal.GetAll().Select(t => new TinhTrangDTO { MaTT = t.MaTT, TenTT = t.TenTT }).ToList();
    }
}