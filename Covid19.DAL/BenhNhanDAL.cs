using Covid19.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Covid19.DAL
{
    public class BenhNhanDAL
    {
        public List<BenhNhan> GetAll()
        {
            using var db = new Covid19Context();
            return db.BenhNhans.Include(b => b.TinhTrang).OrderBy(b => b.MaBN).ToList();
        }

        public bool Exists(string maBN)
        {
            using var db = new Covid19Context();
            return db.BenhNhans.Any(b => b.MaBN == maBN);
        }

        public void Add(BenhNhan bn)
        {
            using var db = new Covid19Context();
            db.BenhNhans.Add(bn);
            db.SaveChanges();
        }

        public void Update(BenhNhan bn)
        {
            using var db = new Covid19Context();
            db.BenhNhans.Update(bn);
            db.SaveChanges();
        }
    }
}