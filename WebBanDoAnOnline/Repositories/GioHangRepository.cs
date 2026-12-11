using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using WebBanDoAnOnline.Models;

namespace WebBanDoAnOnline.Repositories
{
    public class GioHangRepository : IGioHangRepository
    {
        private readonly DataClasses1DataContext _db = new DataClasses1DataContext(
            ConfigurationManager.ConnectionStrings["BanDoAnOnlineConnectionString"].ConnectionString);

        public List<GioHang> GetByUser(int maTK) =>
            _db.GioHangs.Where(x => x.MaTK == maTK && x.isDelete != 1).ToList();

        public GioHang GetItem(int maTK, int maSP) =>
            _db.GioHangs.FirstOrDefault(x => x.MaTK == maTK && x.MaSP == maSP);

        public void Add(GioHang item) => _db.GioHangs.InsertOnSubmit(item);

        public void Save() => _db.SubmitChanges();
    }
}