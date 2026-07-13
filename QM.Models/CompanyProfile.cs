using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace QM.Models
{
    public class CompanyProfile
    {
        [Key]
        public Guid CompanyProfileId { get; set; }
        [ForeignKey(nameof(Company))]
        public Guid CompanyId { get; set; }
        public string About { get; set; }
        public Company? Company { get; set; }
        [Url]
        public string? InstagramUrl { get; set; }
        [Url]
        public string? XUrl { get; set; }
        [Url]
        public string? YoutubeUrl { get; set; }
        public string? LogoPath { get; set; }
        public string? Location { get; set; }

    }
    public class CompanyProfileUpsertDto
    {
        public Guid CompanyProfileId { get; set; }
        public Guid CompanyId { get; set; }
        public Company? Company { get; set; }
        public string? About { get; set; }
        public string? InstagramUrl { get; set; }
        public string? XUrl { get; set; }
        public string? YoutubeUrl { get; set; }
        public string? LogoPath { get; set; }
        public IFormFile? Logo{ get; set; }
        public string? Location { get; set; }

    }



}
