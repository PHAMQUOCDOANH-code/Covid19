using Covid19.DAL;
using Covid19.DAL.Models;

namespace Covid19.BLL
{
    public class BenhNhanBLL
    {
        private readonly BenhNhanDAL dal = new();

        public List<BenhNhanDTO> LayTatCa()
        {
            var ds = dal.GetAll();
            var nguon = ds.ToDictionary(b => b.MaBN, b => b.BNTXG, StringComparer.OrdinalIgnoreCase);

            return ds.Select(b => new BenhNhanDTO
            {
                MaBN = b.MaBN,
                TenBN = b.TenBN,
                MaTT = b.MaTT,
                TenTT = b.TinhTrang?.TenTT ?? "",
                GhiChu = b.GhiChu ?? "",
                BNTXG = b.BNTXG ?? "",
                F = TinhF(b.MaBN, nguon)
            }).ToList();
        }

        private static string TinhF(string maBN, Dictionary<string, string?> nguon)
        {
            var daQua = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string hienTai = maBN;
            int f = 0;
            while (true)
            {
                if (!daQua.Add(hienTai)) return "";
                if (!nguon.TryGetValue(hienTai, out var truoc)) return "";
                if (string.IsNullOrWhiteSpace(truoc)) return "F" + f;
                hienTai = truoc;
                f++;
            }
        }

        public (bool ThanhCong, string ThongBao) CapNhat(BenhNhanDTO x)
        {
            string ma = x.MaBN.Trim().ToUpper();
            string ten = x.TenBN.Trim();

            if (ma == "" || ten == "")
                return (false, "Vui lòng nhập đầy đủ thông tin bệnh nhân!");
            if (ma.Length != 6)
                return (false, "Mã bệnh nhân phải có 6 kí tự!");
            if (ten.Length > 150)
                return (false, "Tên bệnh nhân tối đa 150 kí tự!");
            if (ma.Equals(x.BNTXG, StringComparison.OrdinalIgnoreCase))
                return (false, "Bệnh nhân không thể lây nhiễm từ chính mình!");

            var bn = new BenhNhan
            {
                MaBN = ma,
                TenBN = ten,
                MaTT = x.MaTT,
                GhiChu = string.IsNullOrWhiteSpace(x.GhiChu) ? null : x.GhiChu,
                BNTXG = string.IsNullOrWhiteSpace(x.BNTXG) ? null : x.BNTXG
            };

            if (dal.Exists(ma)) dal.Update(bn);
            else dal.Add(bn);

            return (true, "Cập nhật dữ liệu thành công!");
        }

        public List<BenhNhanDTO> LayTheoTinhTrang(int maTT) =>
            LayTatCa().Where(b => b.MaTT == maTT).ToList();

        public List<ThongKeDTO> ThongKeTheoTinhTrang()
        {
            var ds = LayTatCa();
            return new TinhTrangBLL().LayTatCa()
                .Select(t => new ThongKeDTO { Nhan = t.TenTT, SoLuong = ds.Count(b => b.MaTT == t.MaTT) })
                .ToList();
        }

        public List<ThongKeDTO> ThongKeTheoF() =>
            LayTatCa().Where(b => b.F != "")
                .GroupBy(b => b.F)
                .OrderBy(g => int.Parse(g.Key.Substring(1)))
                .Select(g => new ThongKeDTO { Nhan = g.Key, SoLuong = g.Count() })
                .ToList();
    }
}