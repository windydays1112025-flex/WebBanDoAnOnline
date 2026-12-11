using System.Collections.Generic;
using WebBanDoAnOnline.Models;

namespace WebBanDoAnOnline.Repositories
{
    public interface IGioHangRepository
    {
        List<GioHang> GetByUser(int maTK);
        GioHang GetItem(int maTK, int maSP);
        void Add(GioHang item);
        void Save();
    }
}