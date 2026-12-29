using Covid19.DAL.Models;

namespace Covid19.DAL
{
    public class TinhTrangDAL
    {
        public List<TinhTrang> GetAll()
        {
            using var db = new Covid19Context();
            return db.TinhTrangs.OrderBy(t => t.MaTT).ToList();
        }
    }
}