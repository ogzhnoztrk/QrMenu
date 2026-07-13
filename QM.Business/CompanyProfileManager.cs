using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using QM.Core.Helpers;
using QM.Data.Repository.IRepository;
using QM.Models;

namespace QM.Business
{
    public class CompanyProfileManager
    {
        private readonly IUnitOfWork _unit;

        public CompanyProfileManager(IUnitOfWork unit)
        {
            _unit = unit;
        }

        public void AddCompanyProfile(CompanyProfileUpsertDto companyProfileUpsertDto)
        {
            var companyProfile = new CompanyProfile
            {
                CompanyProfileId = Guid.NewGuid(),
                CompanyId = companyProfileUpsertDto.CompanyId,
                Company = null,
                About = companyProfileUpsertDto.About,
                Location = companyProfileUpsertDto.Location,
                LogoPath = companyProfileUpsertDto.LogoPath,
                InstagramUrl = companyProfileUpsertDto.InstagramUrl,
                XUrl = companyProfileUpsertDto.XUrl,
                YoutubeUrl = companyProfileUpsertDto.YoutubeUrl
            };
            try
            {
                var isExist = _unit.CompanyProfileRepository.GetFirstOrDefault(x => x.CompanyId == companyProfile.CompanyId);
                if (isExist != null)
                    throw new Exception("Firmaya Ait Profil Tanımlanmış");
                FileOpsHelper fileOpsHelper = new FileOpsHelper();
                if (companyProfileUpsertDto.Logo != null)
                {
                    var fileOps = fileOpsHelper.UploadFileAsync(companyProfileUpsertDto.Logo, $"{companyProfile.CompanyId}/Logo", "logo");
                    companyProfile.LogoPath = fileOps.Result;
                    fileOps.Wait();
                }
                _unit.CompanyProfileRepository.Add(companyProfile);

            }
            catch (Exception ex)
            {

                throw new Exception("HATA:" + ex.Message);
            }
        }

        public void UpdateCompanyProfile(CompanyProfileUpsertDto companyProfileUpsertDto)
        {
            //var companyProfile = new CompanyProfile
            //{
            //    CompanyProfileId = companyProfileUpsertDto.CompanyProfileId,
            //    CompanyId = companyProfileUpsertDto.CompanyId,
            //    Company = null,
            //    About = companyProfileUpsertDto.About,
            //    Location = companyProfileUpsertDto.Location,
            //    LogoPath = companyProfileUpsertDto.LogoPath,
            //    InstagramUrl = companyProfileUpsertDto.InstagramUrl,
            //    XUrl = companyProfileUpsertDto.XUrl,
            //    YoutubeUrl = companyProfileUpsertDto.YoutubeUrl
            //};
            try
            {
                var existProfile = _unit.CompanyProfileRepository.GetFirstOrDefault(x => x.CompanyId == companyProfileUpsertDto.CompanyId);
                existProfile.CompanyProfileId = companyProfileUpsertDto.CompanyProfileId;
                existProfile.CompanyId = companyProfileUpsertDto.CompanyId;
                existProfile.Company = null;
                existProfile.About = companyProfileUpsertDto.About;
                existProfile.Location = companyProfileUpsertDto.Location;
                existProfile.LogoPath = companyProfileUpsertDto.Logo == null ? existProfile.LogoPath : existProfile.LogoPath;
                existProfile.InstagramUrl = companyProfileUpsertDto.InstagramUrl;
                existProfile.XUrl = companyProfileUpsertDto.XUrl;
                existProfile.YoutubeUrl = companyProfileUpsertDto.YoutubeUrl;

                FileOpsHelper fileOpsHelper = new FileOpsHelper();
                if (companyProfileUpsertDto.Logo != null)
                {
                    var fileOps = fileOpsHelper.UploadFileAsync(companyProfileUpsertDto.Logo, $"{existProfile.CompanyId}/Logo", "logo");
                    existProfile.LogoPath = fileOps.Result;
                    fileOps.Wait();
                }
                _unit.CompanyProfileRepository.Update(existProfile);

            }
            catch (Exception ex)
            {

                throw new Exception("HATA:" + ex.Message);
            }
        }
        public CompanyProfile CompanyProfileWithCompanyId(Guid companyId)
        {
            try
            {
                var profile = _unit.CompanyProfileRepository.GetFirstOrDefault(x => x.CompanyId == companyId);
                return profile;
            }
            catch (Exception ex)
            {

                throw new Exception("HATA:" + ex.Message);
            }
        }

        public void DeleteCompanyProfile(Guid companyId)
        {
            try
            {
                var companyProfile = _unit.CompanyProfileRepository.GetFirstOrDefault(x => x.CompanyId == companyId);
                if (companyProfile == null)
                    throw new Exception("Firmaya Ait Profil Bulunamadı");
                FileOpsHelper fileOpsHelper = new FileOpsHelper();
                fileOpsHelper.DeleteFileFromPath(companyProfile.LogoPath);

                _unit.CompanyProfileRepository.Remove(companyProfile);

            }
            catch (Exception ex)
            {

                throw new Exception("HATA:" + ex.Message);
            }
        }
        public CompanyTheme GetCompanyThemeByCompanyId(Guid companyId)
        {
            try
            {
                var cTheme = _unit.CompanyThemeRepository.GetFirstOrDefault(x => x.CompanyId == companyId, "Company,Theme");
                return cTheme;
            }
            catch (Exception ex)
            {
                throw new Exception("HATA: CompanyManager.GetCompanyTheme()", ex);
            }
        }
    }
}
