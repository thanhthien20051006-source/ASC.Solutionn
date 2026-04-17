using ASC.Web.Configuration;
using ASC.Web.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace ASC.Tests
{
    public class HomeControllerTests
    {
        private readonly Mock<IOptions<ApplicationSettings>> _optionsMock;
        private readonly Mock<ILogger<HomeController>> _loggerMock;

        public HomeControllerTests()
        {
            _optionsMock = new Mock<IOptions<ApplicationSettings>>();
            _loggerMock = new Mock<ILogger<HomeController>>();

            _optionsMock.Setup(ap => ap.Value).Returns(new ApplicationSettings
            {
                ApplicationTitle = "ASC"
            });
        }

        private HomeController CreateController()
        {
            var controller = new HomeController(_loggerMock.Object, _optionsMock.Object);
            var httpContext = new DefaultHttpContext();
            var session = new FakeSession();
            var sessionFeature = new TestSessionFeature { Session = session };
            httpContext.Features.Set<ISessionFeature>(sessionFeature);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };

            controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());

            return controller;
        }

        [Fact]
        public void HomeController_Index_View_Test()
        {
            var controller = CreateController();
            Assert.IsType<ViewResult>(controller.Index());
        }

        [Fact]
        public void HomeController_Index_NoModel_Test()
        {
            var controller = CreateController();
            Assert.Null((controller.Index() as ViewResult)?.ViewData.Model);
        }

        [Fact]
        public void HomeController_Index_Validation_Test()
        {
            var controller = CreateController();
            Assert.Equal(0, (controller.Index() as ViewResult)?.ViewData.ModelState.ErrorCount);
        }
    }
}
