using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage;
using QM.Business;
using QM.Core.Helpers;
using QM.Models;

namespace QM.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="admin")]
    public class ThemeController : ControllerBase
    {
        private readonly ThemeManager _themeManager;

        public ThemeController(ThemeManager themeManager)
        {
            _themeManager = themeManager;
        }
        [HttpPost]
        public IActionResult AddTheme(Theme theme)
        {
            try
            {
                theme.ThemeId = Guid.NewGuid();
                _themeManager.AddTheme(theme);
                return ResultHelper.Result(200, "Veri Eklendi");
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        [HttpPut]
        public IActionResult UpdateTheme(Theme theme)
        {
            try
            {
                _themeManager.UpdateTheme(theme);
                return ResultHelper.Result(200, "Veri Guncellendi");
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        [HttpDelete("{themeId}")]
        public IActionResult DeleteTheme(Guid themeId)
        {
            try
            {
                _themeManager.DeleteTheme(themeId);
                return ResultHelper.Result(200, "Veri Silindi");
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        [HttpGet("all")]
        public IActionResult GetAllThemes()
        {
            try
            {

                var themes = _themeManager.GetAllThemes();
                return ResultHelper.Result(200, "Veriler Eklendi", themes);
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        [HttpGet("{themeId}")]
        public IActionResult GetAllThemes(Guid themeId)
        {
            try
            {

                var themes = _themeManager.GetTheme(themeId);
                return ResultHelper.Result(200, "Veri Getirildi", themes);
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }

    }
}
