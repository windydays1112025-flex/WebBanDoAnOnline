using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Moq;
using WebBanDoAnOnline.Models;
using WebBanDoAnOnline.Repositories;
using Xunit;

namespace MyApp.Tests
{
    public class GioHangControllerTests
    {
        // Hàm dùng chung để tạo Controller kèm Session giả lập
        private GioHangController CreateController(
            IGioHangRepository repo,
            TaiKhoan sessionUser)
        {
            var controller = new GioHangController(repo);

            var mockSession = new Mock<HttpSessionStateBase>();
            mockSession.Setup(s => s["TaiKhoan"]).Returns(sessionUser);

            var mockHttpContext = new Mock<HttpContextBase>();
            mockHttpContext.Setup(c => c.Session).Returns(mockSession.Object);

            controller.ControllerContext = new ControllerContext(
                mockHttpContext.Object,
                new RouteData(),
                controller);

            return controller;
        }

        [Fact]
        public void Index_ChuaDangNhap_RedirectVeTrangDangNhap()
        {
            // Arrange
            var mockRepo = new Mock<IGioHangRepository>();
            var controller = CreateController(mockRepo.Object, sessionUser: null);

            // Act
            var result = controller.Index() as RedirectToRouteResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("DangNhap", result.RouteValues["action"]);
            Assert.Equal("TaiKhoan", result.RouteValues["controller"]);
        }

        [Fact]
        public void Index_DaDangNhap_TraVeViewVoiDanhSachGioHang()
        {
            // Arrange
            var user = new TaiKhoan { MaTK = 1, TenTK = "khach1" };
            var fakeCart = new List<GioHang>
            {
                new GioHang { MaGio = 1, MaTK = 1, MaSP = 10, SoLuong = 2 }
            };

            var mockRepo = new Mock<IGioHangRepository>();
            mockRepo.Setup(r => r.GetByUser(1)).Returns(fakeCart);

            var controller = CreateController(mockRepo.Object, user);

            // Act
            var result = controller.Index() as ViewResult;

            // Assert
            Assert.NotNull(result);
            var model = Assert.IsType<List<GioHang>>(result.Model);
            Assert.Single(model);
            Assert.Equal(2, model[0].SoLuong);
        }

        [Fact]
        public void ThemGioHang_SanPhamDaCoTrongGio_TangSoLuongLen1VaLuu()
        {
            // Arrange
            var user = new TaiKhoan { MaTK = 1 };
            var existingItem = new GioHang { MaTK = 1, MaSP = 5, SoLuong = 1 };

            var mockRepo = new Mock<IGioHangRepository>();
            mockRepo.Setup(r => r.GetItem(1, 5)).Returns(existingItem);

            var controller = CreateController(mockRepo.Object, user);

            // Act
            var result = controller.ThemGioHang(5) as RedirectToRouteResult;

            // Assert
            Assert.Equal(2, existingItem.SoLuong);
            mockRepo.Verify(r => r.Save(), Times.Once);
            Assert.NotNull(result);
            Assert.Equal("Index", result.RouteValues["action"]);
            Assert.Equal("Menu", result.RouteValues["controller"]);
        }
    }
}