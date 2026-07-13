using System.ComponentModel.Design;
using QM.Data.Repository.IRepository;
using QM.Models;

namespace QM.Business
{
    public class CompanyManager
    {
        private readonly IUnitOfWork _unit;
        public CompanyManager(IUnitOfWork unit)
        {
            _unit = unit;
        }

        public void AddCompany(Company company)
        {
            try
            {
                company.ActivateDate = DateTime.Now;
                _unit.CompanyRepository.Add(company);
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: CompanyManager.AddCompany()", ex);
            }
        }
        public void UpdateCompany(Company company) 
        {
            try
            {
                _unit.CompanyRepository.Update(company);
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: CompanyManager.UpdateCompany()", ex);
            }
        }
        public Company GetCompany(Guid id) 
        {
            try
            {
                return _unit.CompanyRepository.GetFirstOrDefault(x=>x.CompanyId == id);
            }
            catch (Exception ex)
            {
                throw new Exception("HATA: CompanyManager.GetCompany()", ex);
            }
        }
        public IEnumerable<Company> GetAllCompanies() 
        {
            try
            {
                return _unit.CompanyRepository.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("HATA: CompanyManager.GetAll()", ex);
            }
        }
        public void DeleteCompany(Guid id) 
        {
            try
            {
                var company = _unit.CompanyRepository.GetFirstOrDefault(x=>x.CompanyId == id);
                _unit.CompanyRepository.Remove(company);
            }
            catch (Exception ex)
            {
                throw new Exception("HATA: CompanyManager.DeleteCompany()", ex);
            }
        }



        #region CompanyThemes   
        public void AddCompanyTheme(CompanyThemeAddDto companyTheme)
        {
            try
            {
                var cTheme = new CompanyTheme
                {
                    CompanyThemeId = Guid.NewGuid(),
                    SubDomainName = companyTheme.SubDomainName,
                    ThemeId = companyTheme.ThemeId,
                    CompanyId = companyTheme.CompanyId,                 
                };

                var IsExistCompany = _unit.CompanyThemeRepository.GetFirstOrDefault(x => x.CompanyId == cTheme.CompanyId);
                var IsExistSubDomain = _unit.CompanyThemeRepository.GetFirstOrDefault(x => x.SubDomainName == cTheme.SubDomainName);

                if (IsExistCompany !=null )
                {
                    throw new Exception("HATA: Şirket adına tanımlı tema bulunmakta");

                }
                if ( IsExistSubDomain != null)
                {
                    throw new Exception("HATA: Subdomain alınmış");

                }

                _unit.CompanyThemeRepository.Add(cTheme);


            }
            catch (Exception ex)
            {
                throw new Exception( ex.Message);
            }
        }
        public CompanyTheme GetCompanyTheme(Guid companyThemeId)
        {
            try
            {
                var cTheme = _unit.CompanyThemeRepository.GetFirstOrDefault(x=>x.CompanyThemeId ==companyThemeId, "Company,Theme");
                return cTheme;
            }
            catch (Exception ex)
            {
                throw new Exception("HATA: CompanyManager.GetCompanyTheme()", ex);
            }
        }      
       
        public IEnumerable<CompanyTheme> GetCompanyThemes()
        {
            try
            {
                var cTheme = _unit.CompanyThemeRepository.GetAll(null,"Company,Theme");
                return cTheme;
            }
            catch (Exception ex)
            {
                throw new Exception("HATA: CompanyManager.GetCompanyTheme()", ex);
            }
        }
        public void UpdateCompanyTheme(CompanyThemeAddDto companyTheme)
        {
            try
            {
                var updateModel = _unit.CompanyThemeRepository.GetFirstOrDefault(x => x.CompanyThemeId == companyTheme.CompanyThemeId);

                updateModel.SubDomainName = companyTheme.SubDomainName;
                updateModel.ThemeId = companyTheme.ThemeId;
                updateModel.CompanyId = companyTheme.CompanyId;


                //var cTheme = new CompanyTheme
                //{
                //    CompanyThemeId = companyTheme.CompanyThemeId,
                //    SubDomainName = companyTheme.SubDomainName,
                //    ThemeId = companyTheme.ThemeId,
                //    CompanyId = companyTheme.CompanyId,
                //};
                var IsExistSubDomain = _unit.CompanyThemeRepository.GetFirstOrDefault(x => x.SubDomainName == updateModel.SubDomainName);

               
                if (IsExistSubDomain != null)
                {
                    if (IsExistSubDomain.SubDomainName != updateModel.SubDomainName)
                    {
                        throw new Exception("HATA: Subdomain alınmış");

                    }

                }
                _unit.CompanyThemeRepository.Update(updateModel);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public void DeleteCompanyTheme(Guid companyThemeId) 
        {
            try
            {
                var cTheme = _unit.CompanyThemeRepository.GetFirstOrDefault(x => x.CompanyThemeId == companyThemeId);

                _unit.CompanyThemeRepository.Remove(cTheme);
            }
            catch (Exception ex)
            {
                throw new Exception("HATA: CompanyManager.AddCompanyTheme()", ex);
            }
        }

        #endregion

    }
}
