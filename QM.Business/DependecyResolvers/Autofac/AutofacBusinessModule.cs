using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Autofac;
using QM.Business.Auth;
using QM.Business.Web;
using QM.Data.Repository;
using QM.Data.Repository.IRepository;
using Module = Autofac.Module;

namespace QM.Business.DependecyResolvers.Autofac
{
    public class AutofacBusinessModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<UnitOfWork>().As<IUnitOfWork>().InstancePerDependency();
            builder.RegisterType<CompanyManager>().AsSelf().InstancePerDependency();
            builder.RegisterType<UserManager>().AsSelf().InstancePerDependency();
            builder.RegisterType<RoleManager>().AsSelf().InstancePerDependency();
            builder.RegisterType<AuthManager>().AsSelf().InstancePerDependency();
            builder.RegisterType<CategoryManager>().AsSelf().InstancePerDependency();
            builder.RegisterType<ProductManager>().AsSelf().InstancePerDependency();
            builder.RegisterType<WebContentManager>().AsSelf().InstancePerDependency();
            builder.RegisterType<ThemeManager>().AsSelf().InstancePerDependency();
            builder.RegisterType<CompanyProfileManager>().AsSelf().InstancePerDependency();
        }
    }
}