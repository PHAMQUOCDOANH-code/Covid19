namespace Covid19.BLL
{
    public class TinhTrangDTO
    {
        public int MaTT { get; set; }
        public string TenTT { get; set; } = "";
    }

    public class BenhNhanDTO
    {
        public string MaBN { get; set; } = "";
        public string TenBN { get; set; } = "";
        public int MaTT { get; set; }
        public string TenTT { get; set; } = "";
        public string GhiChu { get; set; } = "";
        public string BNTXG { get; set; } = "";
        public string F { get; set; } = "";
    }

    public class ThongKeDTO
    {
        public string Nhan { get; set; } = "";
        public int SoLuong { get; set; }
    }
}