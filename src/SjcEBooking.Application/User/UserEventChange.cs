

using Abp.Dependency;
using Abp.EntityFrameworkCore.Repositories;
using Abp.Events.Bus.Entities;
using Abp.Events.Bus.Handlers;
using Abp.Runtime.Caching;
using SjcEBooking.Application.User.Dto;
using SjcEBooking.DomainService.Authorization;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.App;
using SjcEBooking.DomainService.Share.Po;
using SjcEBooking.SqlServer.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.User
{
    public class UserEventChange :
           IEventHandler<EntityChangedEventData<EBOOKING_SYS_USER>>,
           ITransientDependency
    {
        private readonly ICacheManager _cacheManager;
        public UserEventChange(ICacheManager cacheManager)
        {
            _cacheManager = cacheManager;
        }
        public void HandleEvent(EntityChangedEventData<EBOOKING_SYS_USER> eventData)
        {
            _cacheManager.GetUserQueryAllCache().Clear();
        }
    }

    public static class UserEventChangeExtensions
    {
        public static string UserQueryAllCacheName = "UserQueryAll";
        public static ITypedCache<string, List<UserQueryAllDto>> GetUserQueryAllCache(this ICacheManager cacheManager)
        {
            return cacheManager.GetCache<string, List<UserQueryAllDto>>(UserQueryAllCacheName);
        }
    }
}