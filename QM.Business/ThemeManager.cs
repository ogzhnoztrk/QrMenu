using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QM.Data.Repository.IRepository;
using QM.Models;

namespace QM.Business
{
    public class ThemeManager
    {
        private readonly IUnitOfWork _unit;

        public ThemeManager(IUnitOfWork unit)
        {
            _unit = unit;
        }

        public void AddTheme(Theme theme)
        {
            try
            {
                _unit.ThemeRepository.Add(theme);
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: ThemeManager.AddTheme()", ex);
            }
        }
        public void UpdateTheme(Theme theme)
        {
            try
            {
                _unit.ThemeRepository.Update(theme);
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: ThemeManager.UpdateTheme()", ex);
            }
        }
        public void DeleteTheme(Guid themeId)
        {
            try
            {
                var theme = _unit.ThemeRepository.GetFirstOrDefault(x=>x.ThemeId == themeId);
                _unit.ThemeRepository.Remove(theme);
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: ThemeManager.DeleteTheme()", ex);
            }
        } 
        public IEnumerable<Theme> GetAllThemes()
        {
            try
            {

                return _unit.ThemeRepository.GetAll();
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: ThemeManager.GetAllThemes()", ex);
            }
        }
    
        public Theme GetTheme(Guid themeId)
        {

            try
            {

                return _unit.ThemeRepository.GetFirstOrDefault(x=>x.ThemeId == themeId);
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: ThemeManager.GetAllThemes()", ex);
            }
        }


       




    }
}
